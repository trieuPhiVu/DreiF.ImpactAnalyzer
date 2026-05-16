using System.Text;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.ReportDtos;
using DreiF.ImpactAnalyzer.Api.Application.Enums;

namespace DreiF.ImpactAnalyzer.Api.Application.Services;

public static class MermaidGenerator
{
    public static string GenerateGraph(ImpactAnalysisReportDto report, GraphViewStrategy strategy)
    {
        var sb = new StringBuilder();

        // Định nghĩa hướng từ trên xuống
        sb.AppendLine("graph TD");

        // -- 1. ĐỊNH NGHĨA CSS CLASSES (Chuẩn IHK: Tinh tế, rõ ràng) --
        sb.AppendLine("    classDef default fill:#f9f9f9,stroke:#333,stroke-width:1px,color:#333;");
        sb.AppendLine("    classDef kritisch fill:#ffebee,stroke:#c62828,stroke-width:2px,color:#c62828;");
        sb.AppendLine("    classDef hoch fill:#fff3e0,stroke:#ef6c00,stroke-width:2px,color:#ef6c00;");
        sb.AppendLine("    classDef rootNode fill:#e8f5e9,stroke:#2e7d32,stroke-width:3px,color:#1b5e20;");

        // -- 2. VẼ TÂM CHẤN (ROOT NODE) NỔI BẬT LÊN TRƯỚC --
        // Tìm thông tin của thằng gốc trong danh sách Nodes
        var rootNodeInfo = report.Nodes.FirstOrDefault(n => n.AssetId == report.RootAssetId);
        string rootName = rootNodeInfo?.AssetName ?? "Unbekanntes Root Asset";
        string rootIdStr = report.RootAssetId.ToString("N"); // Khử dấu '-'

        sb.AppendLine("\n    %% --- Tâm chấn của sự thay đổi / lỗi ---");
        sb.AppendLine("    subgraph SG_Root [\"Ausgangspunkt / Tâm chấn\"]"); // Thêm cặp vĩ tuyến \" \" ở đây
        sb.AppendLine($"        asset_{rootIdStr}([\"{rootName}\"]):::rootNode"); // Thêm asset_ và \" \" bọc tên
        sb.AppendLine("    end\n");

        // -- 3. LOGIC GOM NHÓM ĐỘNG DỰA TRÊN STRATEGY --
        // Lọc bỏ thằng gốc ra khỏi vòng lặp vẽ nhóm để tránh vẽ trùng
        var impactedNodes = report.Nodes.Where(n => n.AssetId != report.RootAssetId).ToList();

        IEnumerable<IGrouping<string, ImpactedNodeDto>> groupedNodes;

        switch (strategy)
        {
            case GraphViewStrategy.BySystemGroup:
                groupedNodes = impactedNodes.GroupBy(n =>
                    string.IsNullOrWhiteSpace(n.SystemGruppe) ? "Nicht zugewiesen" : n.SystemGruppe);
                break;

            case GraphViewStrategy.ByKritikalitaet:
                groupedNodes = impactedNodes.GroupBy(n =>
                    string.IsNullOrWhiteSpace(n.Kritikalitaet) ? "Normal" : n.Kritikalitaet);
                break;

            case GraphViewStrategy.ByBlastRadius:
            default:
                // Sắp xếp tăng dần theo DepthLevel (F1 -> F2 -> F3)
                groupedNodes = impactedNodes
                    .OrderBy(n => n.DepthLevel)
                    .GroupBy(n => $"Schicht {n.DepthLevel} (Ebene {n.DepthLevel})");
                break;
        }

        // -- 4. TIẾN HÀNH VẼ CÁC SUBGRAPH VÀ NODE BÊN TRONG --
        sb.AppendLine("    %% --- Các hệ thống bị ảnh hưởng ---");
        int groupIndex = 1; // Dùng để tạo ID subgraph an toàn

        foreach (var group in groupedNodes)
        {
            string groupLabel = group.Key;
            string subgraphId = $"SG_Group_{groupIndex++}";

            sb.AppendLine($"    subgraph {subgraphId} [\"{groupLabel}\"]");

            foreach (var node in group)
            {
                // Khử dấu '-' cho ID của Node
                string nodeId = node.AssetId.ToString("N");

                // Chọn hình dáng (Shape)
                string openShape = "(", closeShape = ")"; // Mặc định Web/App (bo góc)
                switch (node.Type)
                {
                    case "DB":
                        openShape = "[(";
                        closeShape = ")]";
                        break; // Hình trụ
                    case "Web":
                        openShape = "([";
                        closeShape = "])";
                        break;
                    case "API":
                    case "DLL":
                        openShape = "{{";
                        closeShape = "}}";
                        break; // Lục giác
                    case "BatchLauf":
                    case "Script":
                        openShape = ">";
                        closeShape = "]";
                        break; // Bình hành
                    case "Infrastructure":
                        openShape = "((";
                        closeShape = "))";
                        break; // Tròn
                }

                // Lắp ráp node: ID + Shape + Tên
                // Thêm asset_ vào trước nodeId để né phốt bắt đầu bằng số
                string nodeDefinition =
                    $"        asset_{nodeId}{openShape}\"{node.AssetName}\"{closeShape}"; // Bọc \" \" quanh tên node

                // Gắn màu sắc (Class)
                if (node.Kritikalitaet == "Kritisch")
                {
                    nodeDefinition += ":::kritisch";
                }
                else if (node.Kritikalitaet == "Hoch")
                {
                    nodeDefinition += ":::hoch";
                }

                sb.AppendLine(nodeDefinition);
            }

            sb.AppendLine("    end");
        }

        // -- 5. VẼ CÁC ĐƯỜNG KẾT NỐI (EDGES) --
        sb.AppendLine("\n    %% --- Các đường phụ thuộc ---");

        // Loại bỏ các mũi tên trùng lặp (nếu có) để hình đỡ rối
        List<DependencyEdgeDto> distinctEdges = report.Edges;

        foreach (var edge in distinctEdges)
        {
            // Đồng bộ thêm asset_ vô cả đầu lẫn đít của mũi tên
            string quellId = "asset_" + edge.QuellAssetId.ToString("N");
            string zielId = "asset_" + edge.ZielAssetId.ToString("N");

            // Đường in đậm nếu IstKritisch = true, ngược lại đường nét đứt mỏng
            string arrow = edge.IstKritisch ? "==>" : "-.->";

            // Text gắn trên mũi tên
            string label = string.IsNullOrWhiteSpace(edge.Nutzungskontext)
                ? ""
                : $"|{edge.Nutzungskontext}|";

            sb.AppendLine($"    {quellId} {arrow}{label} {zielId}");
        }

        return sb.ToString();
    }

    public static string GenerateCycleGraph(CycleDetailsDto cycleInfo)
    {
        var sb = new StringBuilder();

        // Dùng đồ thị dạng vòng (để nó tự dàn layout cho đẹp với các đồ thị xoay vòng)
        // Hoặc giữ nguyên 'graph TD' (Top-Down) tùy ông, Mermaid tự lo khoản uốn lượn
        sb.AppendLine("graph TD");

        // -- 1. ĐỊNH NGHĨA CSS (Nhấn mạnh sự nguy hiểm của vòng lặp) --
        sb.AppendLine("    classDef cycleNode fill:#ffebee,stroke:#c62828,stroke-width:3px,color:#c62828;");

        // -- 2. BÓC TÁCH NODE TỪ EDGES --
        // Gom tất cả ID và Tên từ đầu Quell (Nguồn) và Ziel (Đích) vào một Dictionary để tự động lọc trùng
        var uniqueNodes = new Dictionary<Guid, string>();
        foreach (var edge in cycleInfo.Edges)
        {
            uniqueNodes.TryAdd(edge.QuellAssetId, edge.QuellAssetName);
            uniqueNodes.TryAdd(edge.ZielAssetId, edge.ZielAssetName);
        }

        // -- 3. VẼ CÁC THÀNH PHẦN (NODES) --
        sb.AppendLine("\n    %% --- Các thành phần dính líu tới vòng lặp ---");
        foreach (var node in uniqueNodes)
        {
            // Khử dấu '-' và thêm asset_ y như cũ để né phốt Mermaid
            string nodeIdStr = "asset_" + node.Key.ToString("N");
            string nodeName = node.Value;

            // Cứ mặc định xài hình ([ ]) bo góc cho mượt, áp luôn class đỏ lè
            sb.AppendLine($"    {nodeIdStr}([\"{nodeName}\"]):::cycleNode");
        }

        // -- 4. VẼ CÁC MẮT XÍCH (EDGES) TẠO THÀNH VÒNG --
        sb.AppendLine("\n    %% --- Các mũi tên khép kín vòng lặp ---");
        foreach (var edge in cycleInfo.Edges)
        {
            string quellId = "asset_" + edge.QuellAssetId.ToString("N");
            string zielId = "asset_" + edge.ZielAssetId.ToString("N");

            // Vòng lặp thì mũi tên in đậm ==> cho nó dằn mặt
            // Có bọc thêm \" \" quanh label để lỡ NutzungsKontext có ký tự lạ nó không bể font
            string label = string.IsNullOrWhiteSpace(edge.Nutzungskontext)
                ? ""
                : $"|\"{edge.Nutzungskontext}\"|";

            sb.AppendLine($"    {quellId} ==>{label} {zielId}");
        }

        // -- 5. NHUỘM ĐỎ CÁC MŨI TÊN --
        // Đổi toàn bộ màu đường line trong cái đồ thị này thành màu đỏ luôn
        sb.AppendLine("\n    %% --- Đổi màu mũi tên ---");
        sb.AppendLine("    linkStyle default stroke:#c62828,stroke-width:2px,color:#c62828;");

        return sb.ToString();
    }
}
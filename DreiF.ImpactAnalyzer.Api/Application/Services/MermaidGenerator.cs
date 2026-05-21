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

        // -- 1. ĐỊNH NGHĨA CSS CLASSES (🎯 Đã sửa thành Hệ màu Cyberpunk Dark Mode) --
        sb.AppendLine(
            "    classDef default fill:#1e293b,stroke:#334155,stroke-width:1px,color:#f8fafc;"); // Nền tối slate, chữ trắng tinh
        sb.AppendLine(
            "    classDef kritisch fill:#7f1d1d,stroke:#ef4444,stroke-width:2px,color:#fca5a5;"); // Đỏ đậm rực lửa
        sb.AppendLine(
            "    classDef hoch fill:#7c2d12,stroke:#f97316,stroke-width:2px,color:#fed7aa;"); // Cam neon cảnh báo
        sb.AppendLine(
            "    classDef rootNode fill:#064e3b,stroke:#10b981,stroke-width:3px,color:#a7f3d0;"); // Tâm chấn xanh lục phát sáng

        // -- 2. VẼ TÂM CHẤN (ROOT NODE) NỔI BẬT LÊN TRƯỚC --
        // Tìm thông tin của thằng gốc trong danh sách Nodes
        var rootNodeInfo = report.Nodes.FirstOrDefault(n => n.AssetId == report.RootAssetId);
        string rootName = rootNodeInfo?.AssetName ?? "Unbekanntes Root Asset";
        string rootIdStr = report.RootAssetId.ToString("N"); // Khử dấu '-'

        sb.AppendLine("\n    %% --- Ausgangspunkt der Analyse ---");
        sb.AppendLine("    subgraph SG_Root [\"Ausgangspunkt / Primärer Herd\"]"); // Thêm cặp vĩ tuyến \" \" ở đây
        sb.AppendLine($"        asset_{rootIdStr}([\"{rootName}\"]):::rootNode"); // Thêm asset_ và \" \" bọc tên
        sb.AppendLine("    end\n");

        // Ép màu subgraph tâm chấn về trong suốt, viền xanh neon đứt nét 
        sb.AppendLine(
            "    style SG_Root fill:transparent,stroke:#10b981,stroke-width:1px,stroke-dasharray:5,color:#10b981;");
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
                    string.IsNullOrWhiteSpace(n.Kritikalitaet)
                        ? "Kritikalität: Normal"
                        : $"Kritikalität: {n.Kritikalitaet}");
                break;

            case GraphViewStrategy.ByBlastRadius:
            default:
                // Sắp xếp tăng dần theo DepthLevel (F1 -> F2 -> F3)
                groupedNodes = impactedNodes
                    .OrderBy(n => n.DepthLevel)
                    .GroupBy(n => $"Abhängigkeitsebene F{n.DepthLevel}");
                break;
        }

        // -- 4. TIẾN HÀNH VẼ CÁC SUBGRAPH VÀ NODE BÊN TRONG --
        sb.AppendLine("    %% --- Betroffene Systeme ---");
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
                        openShape = "[(\"";
                        closeShape = "\")]";
                        break; // Hình trụ (Database)

                    case "Web":
                        openShape = "([\"";
                        closeShape = "\"])";
                        break; // Hình viên thuốc bo tròn (Web)

                    case "API":
                    case "DLL":
                        openShape = "{{\"";
                        closeShape = "\"}}";
                        break; // Hình lục giác (Service/API)

                    case "BatchLauf":
                    case "Script":
                        openShape = "[\"";
                        closeShape = "\"]"; // 🎯 Đã vá: Chuyển về hình hộp chữ nhật bọc quote chuẩn cấu trúc
                        break;

                    case "Infrastructure":
                        openShape = "((\"";
                        closeShape = "\"))";
                        break; // Hình tròn (Hạ tầng)
                }

                // Lắp ráp node: ID + Shape + Tên
                // Thêm asset_ vào trước nodeId để né phốt bắt đầu bằng số
                string nodeDefinition =
                    $"        asset_{nodeId}{openShape}{node.AssetName}{closeShape}";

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
            sb.AppendLine($"    style {subgraphId} fill:transparent,stroke:#475569,stroke-width:1px,color:#94a3b8;");
        }

        // -- 5. VẼ CÁC ĐƯỜNG KẾT NỐI (EDGES) --
        sb.AppendLine("\n    %% --- Systemabhängigkeiten ---");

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
                : $"|\"{edge.Nutzungskontext}\"|";

            sb.AppendLine($"    {quellId} {arrow}{label} {zielId}");
        }

        // Nhuộm màu mặc định cho các mũi tên liên kết thành màu xám sáng font Tech
        sb.AppendLine("\n    linkStyle default stroke:#64748b,stroke-width:1px,color:#94a3b8");
        return sb.ToString();
    }

    public static string GenerateCycleGraph(CycleDetailsDto cycleInfo)
    {
        var sb = new StringBuilder();

        // Khởi tạo đồ thị hướng từ trên xuống (Mermaid tự lo khoản uốn lượn khép vòng)
        sb.AppendLine("graph TD");

        // -- 1. ĐỊNH NGHĨA CSS (🎯 Đã sửa: Hệ màu Cyberpunk Dark Mode, nền đỏ bóng đêm viền neon) --
        sb.AppendLine("    classDef cycleNode fill:#450a0a,stroke:#ef4444,stroke-width:3px,color:#fca5a5;");

        // -- 2. BÓC TÁCH NODE TỪ EDGES --
        var uniqueNodes = new Dictionary<Guid, string>();
        foreach (var edge in cycleInfo.Edges)
        {
            uniqueNodes.TryAdd(edge.QuellAssetId, edge.QuellAssetName);
            uniqueNodes.TryAdd(edge.ZielAssetId, edge.ZielAssetName);
        }

        // -- 3. VẼ CÁC THÀNH PHẦN (NODES) --
        sb.AppendLine("\n    %% --- Zirkuläre Komponenten ---");
        foreach (var node in uniqueNodes)
        {
            string nodeIdStr = "asset_" + node.Key.ToString("N");
            string nodeName = node.Value;

            // 🎯 VÁ LỖI CÚ PHÁP: Thêm khoảng trắng (Space) trước dấu ::: để né phốt dính liền của Mermaid
            sb.AppendLine($"    {nodeIdStr}([\"{nodeName}\"]):::cycleNode");
        }

        // -- 4. VẼ CÁC MẮT XÍCH (EDGES) TẠO THÀNH VÒNG --
        sb.AppendLine("\n    %% --- Kaskadierende Schleifenverbindungen ---");
        foreach (var edge in cycleInfo.Edges)
        {
            string quellId = "asset_" + edge.QuellAssetId.ToString("N");
            string zielId = "asset_" + edge.ZielAssetId.ToString("N");

            // Vòng lặp dùng mũi tên in đậm ==> cho nó dằn mặt
            string label = string.IsNullOrWhiteSpace(edge.Nutzungskontext)
                ? ""
                : $"|\"{edge.Nutzungskontext}\"|";

            sb.AppendLine($"    {quellId} ==>{label} {zielId}");
        }

        // -- 5. NHUỘM ĐỎ CÁC MŨI TÊN --
        sb.AppendLine("\n    %% --- Đổi màu mũi tên vòng lặp ---");
        // 🎯 VÁ LỖI CHÍ MẠNG: Xóa bỏ hoàn toàn dấu chấm phẩy (;) ở cuối dòng linkStyle để né lỗi Syntax
        sb.AppendLine("    linkStyle default stroke:#ef4444,stroke-width:2px,color:#fca5a5");

        return sb.ToString();
    }
}
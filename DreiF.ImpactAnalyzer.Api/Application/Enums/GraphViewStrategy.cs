namespace DreiF.ImpactAnalyzer.Api.Application.Enums;

public enum GraphViewStrategy
{
    /// <summary> Nhóm theo độ sâu đệ quy - Bán kính ảnh hưởng (Schicht/Blast Radius) </summary>
    ByBlastRadius = 1,

    /// <summary> Nhóm theo phân hệ nghiệp vụ (Systemgruppe/Domain View) </summary>
    BySystemGroup = 2,

    /// <summary> Nhóm theo mức độ nghiêm trọng (Kritikalitätsstufe/Triage View) </summary>
    ByKritikalitaet = 3
}
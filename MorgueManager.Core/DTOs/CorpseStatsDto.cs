namespace MorgueManager.Core.DTOs
{
    /// <summary>
    /// Th?ng kê nhanh cho danh sách thi th?
    /// </summary>
    public class CorpseStatsDto
    {
        public int TotalRecords { get; set; }
        public int InStorageCount { get; set; }
        public int ReceivedCount { get; set; }
        public int HandedOverCount { get; set; }
        public int OverdueCount { get; set; }
    }
}

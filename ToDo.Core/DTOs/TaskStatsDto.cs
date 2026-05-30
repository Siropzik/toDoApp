namespace ToDo.Core.DTOs
{
    public class TaskStatsDto
    {
        public int TotalCount { get; set; }
        public int CompletedCount { get; set; }
        public int PendingCount { get; set; }
    }
}

using GymStudioOS.Models.Gym.Data;

namespace GymStudioOS.Models.Gym.View
{
    public class ManageScheduleVm
    {
        public int? GymId { get; set; }
        public int? BranchId { get; set; }
        public List<WeekScheduleVm> WeeklySchedule { get; set; } = new();
        public List<WeekScheduleVm> UpcomingSchedule { get; set; } = new();
    }

    public class WeekScheduleVm
    {
        public DayOfWeek DayOfWeek { get; set; }
        public List<ClassSessionVm> Sessions { get; set; } = new();
    }
    public class ClassSessionVm
    {
        public int SessionId { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan Duration { get; set; }
        public int Capacity { get; set; }
        public string TrainerName { get; set; } = string.Empty;
        public int BookedCount { get; set; }
        public int AvailableSlots => Math.Max(0, Capacity - BookedCount);
        public string BranchName { get; set; } = string.Empty;
    }
}

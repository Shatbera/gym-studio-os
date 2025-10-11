using GymStudioOS.Models.Gym.Data;

namespace GymStudioOS.Models.Gym.View
{
    public class ManageStaffVm
    {
        public int TotalStaff { get; set; }
        public int ActiveStaff { get; set; }
        public int HoursThisWeek { get; set; }
        public double AverageRating { get; set; }
        public IEnumerable<StaffProfileListItemVm> Staff { get; set; } = new List<StaffProfileListItemVm>();
    }

    public class StaffProfileListItemVm
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTime JoinedAt { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public double Rating { get; set; } = 0.0;
    }
}

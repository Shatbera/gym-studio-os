using GymStudioOS.Models.Gym.Data;

namespace GymStudioOS.Models.Gym.View
{
    public class ManageBranchesVm
    {
        public int TotalLocations { get; set; }
        public int TotalMembers { get; set; }
        public decimal TotalRevenue { get; set; }
        public double RevenueIncreasePercent { get; set; }
        public double AverageRating { get; set; }
        
        public IEnumerable<BranchDetailVm> Branches { get; set; } = new List<BranchDetailVm>();
    }

    public class BranchDetailVm
    {
        public int BranchId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
        
        public TimeSpan OpeningTime { get; set; }
        public TimeSpan ClosingTime { get; set; }

        public string ManagerFirstName { get; set; } = string.Empty;
        public string ManagerLastName { get; set; } = string.Empty;
        public string ManagerTitle { get; set; } = "Location Manager";

        public int MemberCount { get; set; }
        public decimal Revenue { get; set; }
        public int ClassCount { get; set; }
        public int StaffCount { get; set; }
        public double UtilizationRate { get; set; }
        public double CustomerRating { get; set; }
        public List<string> Amenities { get; set; } = new List<string>();
    }
}
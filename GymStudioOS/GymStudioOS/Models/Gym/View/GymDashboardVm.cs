using System.ComponentModel.DataAnnotations;
using GymStudioOS.Models.Gym.Data;

namespace GymStudioOS.Models.Gym.View
{
    public class GymDashboardVm
    {
        public string GymName { get; set; } = string.Empty;
        public int TotalMembers { get; set; }
        public int TotalRevenue { get; set; }
        public int ClassBookingsThisMonth { get; set; }
        public double RetentionRate { get; set; }
    }
}

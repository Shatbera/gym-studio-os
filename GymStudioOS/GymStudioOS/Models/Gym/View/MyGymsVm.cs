namespace GymStudioOS.Models.Gym.View
{
    public class MyGymsVm
    {
        public List<GymSummaryVm> Gyms { get; set; } = new();
    }

    public class GymSummaryVm
    {
        public int GymId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }
}

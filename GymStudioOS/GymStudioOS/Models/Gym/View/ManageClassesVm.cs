using System.Collections.Generic;
using GymStudioOS.Models.Gym.Data;

namespace GymStudioOS.Models.Gym.View
{
	public class ManageClassesVm
	{
		public List<ClassSummaryVm> Classes { get; set; } = new();
	}

	public class ClassSummaryVm
	{
		public int ClassId { get; set; }
		public string Name { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public int Capacity { get; set; }
        public int DurationMinutes { get; set; } = 60;
	}
}

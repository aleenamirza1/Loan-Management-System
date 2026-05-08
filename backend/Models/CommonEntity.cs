using System.Text.Json.Serialization;

namespace LoanManagementSystem.Models
{
	public class CommonEntity
	{
		[JsonIgnore]
		public int CreatedBy { get; set; }

		[JsonIgnore]
		public int UpdatedBy { get; set; }

		[JsonIgnore]
		public DateTime? CreatedOn { get; set; }

		[JsonIgnore]
		public DateTime? UpdatedOn { get; set; }
	}
}
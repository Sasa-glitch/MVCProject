using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment2.Entities
{
    public class Membership: BaseEntity
    {
        public Member Member { get; set; } = default!;
        public int MemberId { get; set; }
        public Plan Plan { get; set; } = default!;
        public int PlanId { get; set; }
        public DateTime StartDate { get; set; } = default!;
        public DateTime EndDate { get; set; } = default!;
        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "UpComing" : EndDate > DateTime.Now ? "Active" : "Expeired";

    }
}

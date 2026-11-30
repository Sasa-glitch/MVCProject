using Assignment3.Entities.Enums;

namespace Assignment3.Entities
{
    public class Trainer: GymParticipant
    {
        
        public DateTime HireDate { get; set; }
        public Spacialities Spacialities { get; set; }
        public ICollection<Session> Sessions { get; set; } = default!;
    }
}

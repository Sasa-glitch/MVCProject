namespace Assignment2.Entities
{
    public class Member: GymParticipant
    {
        public string? Photo { get; set; }
        public ICollection<Membership> Memberships { get; set; } = default!;
    }
}

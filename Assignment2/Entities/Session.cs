namespace Assignment2.Entities
{
    public class Session: BaseClass
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity { get; set; }
        public string Description { get; set; } = string.Empty;


    }
}

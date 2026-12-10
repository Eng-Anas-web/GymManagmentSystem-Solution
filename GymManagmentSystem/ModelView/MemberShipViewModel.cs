namespace GymManagmentSystem.ModelView
{
    public class MemberShipViewModel
    {
        public int MemberId { get; set; }
        public string? MemberName { get; set; }
        public string? PlainName  { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? Status { get; set; }
        public int ReminingDays => Math.Max(0 ,(int)Math.Ceiling((EndDate - DateTime.Now).TotalDays));
    }
}

namespace GymManagmentSystem.ModelView
{
    public class AnlayticsViewModel
    {
        public int TotalMembers { get; set; }
        public int ActiveMembers { get; set; }
        public int TotalTrainers { get; set; }
        public int ActivePlans { get; set; }
        public int UpcomingSessions { get; set; }
        public int OngionSessions { get; set; }
        public int CompletedSessions { get; set; }
        public int TotalSessions => UpcomingSessions + OngionSessions + CompletedSessions;
        public int ActicveMembersPrecentage => TotalMembers == 0 ? 0 : (int)Math.Round(ActiveMembers * 100.0 / TotalMembers);
    }
}

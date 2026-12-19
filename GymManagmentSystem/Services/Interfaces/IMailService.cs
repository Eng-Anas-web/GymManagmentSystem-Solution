using GymManagmentSystem.MailHelper;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmail(Email email);
    }
}

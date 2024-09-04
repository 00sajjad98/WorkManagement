using WorkManagement.Services.Enums;

namespace WorkManagement.Services.Interfaces
{
    public interface IAlertService
    {
        object ShowAlert(SweetAlertIcon sweetAlertIcon, string title, string text);

    }
}

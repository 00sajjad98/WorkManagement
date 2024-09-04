using Newtonsoft.Json;
using WorkManagement.Services.Enums;
using WorkManagement.Services.Interfaces;

namespace WorkManagement.Services.Implementation
{
    public class AlertService : IAlertService
    {
        public object ShowAlert(SweetAlertIcon sweetAlertIcon, string title, string text)
        {
            object alertContent = new
            {
                text = text,
                title = title,
                sweetAlertIcon = sweetAlertIcon.ToString()
            };
            return JsonConvert.SerializeObject(alertContent);
        }
    }
}

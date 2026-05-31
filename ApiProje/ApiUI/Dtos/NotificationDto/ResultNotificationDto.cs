using Microsoft.AspNetCore.Mvc;

namespace ApiUI.Dtos.NotificationDto
{
    public class ResultNotificationDto
    {
        public int NotificationID { get; set; }
        public string Description { get; set; }
        public string IconUrl { get; set; }
        public DateTime Date { get; set; }
        public bool IsRead { get; set; }
    }
}

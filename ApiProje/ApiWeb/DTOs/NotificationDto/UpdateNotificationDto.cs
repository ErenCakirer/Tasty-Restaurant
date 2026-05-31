namespace ApiWeb.DTOs.NotificationDto
{
    public class UpdateNotificationDto
    {

        public int NotificationID { get; set; }
        public string Description { get; set; }
        public string IconUrl { get; set; }
        public DateTime Date { get; set; }
        public bool IsRead { get; set; }
    }
}

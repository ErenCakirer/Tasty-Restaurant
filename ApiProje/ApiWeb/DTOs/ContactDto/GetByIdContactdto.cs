namespace ApiWeb.DTOs.ContactDto
{
    public class GetByIdContactdto

    {
        public int ContactID { get; set; }
        public string MapLocation { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Mail { get; set; }
        public string OpenHours { get; set; }
    }
}

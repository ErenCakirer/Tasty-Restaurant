using ApiWeb.Context;
using ApiWeb.DTOs.NotificationDto;
using ApiWeb.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ApiContext _context;

        public NotificationController(IMapper mapper, ApiContext context)
        {
            _mapper = mapper;
            _context = context;
        }
        [HttpGet]
        public IActionResult NotificationList()
        {
            var values = _context.Notifications.ToList();
            return Ok(_mapper.Map<List<ResultNotificationDto>>(values));
        }
        [HttpPost]
        public IActionResult CreateNotification(CreateNotificationDto createNotificationDto)
        {
            var value = _mapper.Map<Notification>(createNotificationDto);
            _context.Notifications.Add(value);
            _context.SaveChanges();
            return Ok("Ekleme Başarılı.");
        }
        [HttpDelete]
        public IActionResult DeleteNotification(int id)
        {
            var value = _context.Notifications.Find(id);
            _context.Notifications.Remove(value);
            _context.SaveChanges();
            return Ok("Silme Başarılı.");

        }
        [HttpGet("GetNotification")]
        public IActionResult GetNotification()
        {
            var values = _context.Notifications.ToList();
            return Ok(_mapper.Map<List<GetByIdNotificationDto>>(values));
        }
        [HttpPut]
        public IActionResult UpdateNotification(Notification Notification)
        {
            _context.Notifications.Update(Notification);
            _context.SaveChanges();
            return Ok("Güncellendi.");
        }
    }
}


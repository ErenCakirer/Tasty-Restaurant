using ApiWeb.Context;
using ApiWeb.DTOs.ContactDto;
using ApiWeb.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly ApiContext _context;

        public ContactController(ApiContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult ContactList()
        {
            var values = _context.Contacts.ToList();
            return Ok(values);
        }
        [HttpPost]
        public IActionResult CreateContact(CreateContact createContact)
        {
            Contact contact=new Contact();
            contact.Mail=createContact.Mail;
            contact.Address=createContact.Address;
            contact.Phone=createContact.Phone;
            contact.MapLocation=createContact.MapLocation;
            contact.OpenHours=createContact.OpenHours;
            _context.Contacts.Add(contact);
            _context.SaveChanges();
            return Ok("Ekleme Başarılı.");

        }
        [HttpDelete]
        public IActionResult DeleteContact(int id)
        {
            var value = _context.Contacts.Find(id);
            _context.Contacts.Remove(value);
            _context.SaveChanges();
            return Ok("Silme Başarılı.");

        }
        [HttpGet("GetContact")]
        public IActionResult GetContact(int id)
        {
            var value = _context.Contacts.Find(id);
            return Ok(value);
        }
        [HttpPut]
        public IActionResult UpdateContact(UpdateContactdto updateContactdto)
        {
            Contact contact = new Contact();
            contact.Mail = updateContactdto.Mail;
            contact.Address = updateContactdto.Address;
            contact.Phone = updateContactdto.Phone;
            contact.MapLocation = updateContactdto.MapLocation;
            contact.OpenHours = updateContactdto.OpenHours;
            _context.Contacts.Update(contact);
            _context.SaveChanges();
            return Ok("Güncelleme Başarılı.");
        }
    }
}

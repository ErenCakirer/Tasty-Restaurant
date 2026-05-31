using ApiWeb.Context;
using ApiWeb.DTOs.FeatureDto;
using ApiWeb.DTOs.MessageDto;
using ApiWeb.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ApiContext _context;

        public MessagesController(IMapper mapper, ApiContext context)
        {
            _mapper = mapper;
            _context = context;
        }
        [HttpGet]
        public IActionResult MessageList()
        {
            var values = _context.Messages.ToList();
            return Ok(_mapper.Map<List<ResultMessageDto>>(values));
        }
        [HttpPost]
        public IActionResult CreateMessage(CreateMessageDto createMessageDto)
        {
            var value = _mapper.Map<Message>(createMessageDto);
            _context.Messages.Add(value);
            _context.SaveChanges();
            return Ok("Mesaj Eklendi.");
        }
        [HttpDelete]
        public IActionResult DeleteMessage(int id)
        {
            var value = _context.Messages.Find(id);
            _context.Messages.Remove(value);
            _context.SaveChanges();
            return Ok("Mesaj Silindi.");

        }
        [HttpGet("GetMessage")]
        public IActionResult GetMessage(int id) 
        {
 
            var value = _context.Messages.Find(id);

            if (value == null)
            {
                return NotFound("Mesaj bulunamadı.");
            }
            var mappedValue = _mapper.Map<GetByIdMessageDto>(value);

            return Ok(mappedValue);
        }
        [HttpPut]
        public IActionResult UpdateMessage(UpdateMessageDto updateMessageDto)
        {
            var value=_mapper.Map<Message>(updateMessageDto);
            _context.Messages.Update(value);
            _context.SaveChanges();
            return Ok(" Mesaj Güncellendi.");
        }
        [HttpGet("MessageListByIsReadFalse")]
        public IActionResult MessageListByIsReadFalse()
        {
            var value=_context.Messages.Where(x=>x.IsRead==false).ToList();
            return Ok(value);
        }
    }
}

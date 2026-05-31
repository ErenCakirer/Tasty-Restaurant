using ApiWeb.Context;
using ApiWeb.Entities;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class TastyEventsController : ControllerBase
{
    private readonly ApiContext _context; 

    public TastyEventsController(ApiContext context)
    {
        _context = context; 
    }

    [HttpGet]
    public IActionResult TastyEventList()
    {
        var values = _context.Events.ToList();
        return Ok(values);
    }

    [HttpPost]
    public IActionResult CreateTastyEvent(Event tastyEvent)
    {
        _context.Events.Add(tastyEvent);
        _context.SaveChanges();
        return Ok("Etkinlik Ekleme Başarılı.");
    }

    [HttpDelete("{id}")] 
    public IActionResult DeleteTastyEvent(int id)
    {
        var value = _context.Events.Find(id);
        if (value == null) return NotFound("Etkinlik bulunamadı."); 

        _context.Events.Remove(value);
        _context.SaveChanges();
        return Ok("Silme Başarılı.");
    }

    [HttpGet("{id}")]
    public IActionResult GetTastyEvent(int id)
    {
        var value = _context.Events.Find(id);
        if (value == null) return NotFound();
        return Ok(value);
    }

    [HttpPut]
    public IActionResult UpdateTastyEvent(Event tastyEvent) 
    {
      
        _context.Events.Update(tastyEvent);
        _context.SaveChanges();
        return Ok("Güncellendi.");
    }
}

using ApiWeb.Context;
using ApiWeb.DTOs.ReservationDto;
using ApiWeb.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace ApiWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationsController : Controller
    {
        private readonly ApiContext _context;
        private readonly IMapper _mapper;

        public ReservationsController(ApiContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult ReservationList()
        {
            var values = _context.Reservations.ToList();
            return Ok(values);
        }
        [HttpPost]
        public IActionResult CreateReservation(CreateReservationDto createReservationDto)
        {
            var value = _mapper.Map<Reservation>(createReservationDto);
            _context.Reservations.Add(value);
            _context.SaveChanges();
            return Ok("Rezervasyon Ekleme Başarılı.");
        }
        [HttpDelete]
        public IActionResult DeleteReservation(int id)
        {
            var value = _context.Reservations.Find(id);
            _context.Reservations.Remove(value);
            _context.SaveChanges();
            return Ok("Silme Başarılı.");

        }
        [HttpGet("GetReservation")]
        public IActionResult GetReservation(int id)
        {
            var value = _context.Reservations.Find(id);
            return Ok(value);
        }
        [HttpPut]
        public IActionResult UpdateReservation(UpdateReservationDto updateReservationDto)
        {
            var value = _mapper.Map<Reservation>(updateReservationDto);
            _context.Reservations.Update(value);
            _context.SaveChanges();
            return Ok("Güncelleme Başarılı.");
        }
        [HttpGet("GetTotalCustomerCount")]
        public IActionResult GetTotalCustomerCount()
        {
            var value = _context.Reservations.Sum(x => x.CountofPeople);
            return Ok(value);
        }

      
        [HttpGet("GetTotalReservationCount")]
        public IActionResult GetTotalReservationCount()
        {
            var value = _context.Reservations.Count();
            return Ok(value);
        }

      
        [HttpGet("GetPendingReservations")]
        public IActionResult GetPendingReservations()
        {
            var value = _context.Reservations.Where(x=>x.ReservationStatus=="Beklemede").Count();
            return Ok(value);
        }
        [HttpGet("GetApprovedReservations")]
        public IActionResult GetApprovedReservation()
        {
            var value = _context.Reservations.Where(x => x.ReservationStatus == "Onaylandı").Count();
            return Ok(value);
        }
        [HttpGet("GetRevenueChartData")]
        public IActionResult GetRevenueChartData()
        {
          
            var months = Enumerable.Range(0, 4)
                .Select(i => DateTime.Today.AddMonths(-i))
                .Select(d => new { Year = d.Year, Month = d.Month, Name = d.ToString("MMM") })
                .Reverse()
                .ToList();

            var labels = months.Select(m => m.Name).ToList();
            var incomeData = new List<int>();
            var expenseData = new List<int>();

            foreach (var month in months)
            {
            
                var approvedCount = _context.Reservations.Count(x =>
                    x.ReservationDate.Year == month.Year &&
                    x.ReservationDate.Month == month.Month &&
                    x.ReservationStatus == "Onaylandı");

                var cancelledCount = _context.Reservations.Count(x =>
                    x.ReservationDate.Year == month.Year &&
                    x.ReservationDate.Month == month.Month &&
                    x.ReservationStatus == "İptal Edildi");

                incomeData.Add(approvedCount);
                expenseData.Add(cancelledCount);
            }

        
            var totalCustomers = _context.Reservations.Sum(x => x.CountofPeople);
            var totalReservations = _context.Reservations.Count();
            var approvedReservations = _context.Reservations.Count(x => x.ReservationStatus == "Onaylandı");
            var pendingReservations = _context.Reservations.Count(x => x.ReservationStatus == "Beklemede");
            var cancelledReservations = _context.Reservations.Count(x => x.ReservationStatus == "İptal Edildi");

            return Ok(new
            {
                Labels = labels,
                Income = incomeData,
                Expense = expenseData,
                TotalCustomers = totalCustomers,
                TotalIncome = totalReservations,
                ProjectCompleted = approvedReservations, 
                TotalExpense = cancelledReservations, 
                NewCustomers = pendingReservations 
            });
        }
    }
}

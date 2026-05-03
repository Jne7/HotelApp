using HotelApp.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {

        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.TotalClientes = _context.Clientes.Count();
            ViewBag.TotalHabitaciones = _context.Habitaciones.Count();
            ViewBag.TotalReservas = _context.Reservas.Count();

            ViewBag.ReservasActivas = _context.Reservas
                .Count(r => r.FechaEntrada <= DateTime.Today && r.FechaSalida >= DateTime.Today);
            return View();
        }
    }
}

using gymmanagement.DAL.Date.DbcontextS;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using gymmanagement.DAL.Repository.Interface;
using gymmanagement.DAL.Repository.Class;
using gymmanagement.DAL.Date.Models;
namespace gymmanagement.pl.Controllers
{
    public class plansController : Controller
    {
        private readonly IGenericRepository<plan> planRepository;
        public plansController(IGenericRepository<plan> planRepository)
        {
            this.planRepository = planRepository;
        }

        public async Task< IActionResult> Index(CancellationToken ct)
        {
            var plan = await planRepository.GetAllyAsync(ct : ct);
            return View(plan);
        }


        public async Task <IActionResult>Details(int id,CancellationToken ct)
        {
            var plan = await planRepository.GetByIdAsync(id, ct);

            if (plan == null)
            {
                return RedirectToAction(nameof(Index));

            }
           return View(plan);
            
            
         

        }
    }
}

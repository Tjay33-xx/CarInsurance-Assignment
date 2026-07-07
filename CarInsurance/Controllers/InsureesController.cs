using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarInsurance.Data;
using CarInsurance.Models;

namespace CarInsurance.Controllers
{
    public class InsureesController : Controller
    {
        private readonly InsuranceContext _context;

        public InsureesController(InsuranceContext context)
        {
            _context = context;
        }


        // GET: Insurees
        public async Task<IActionResult> Index()
        {
            return View(await _context.Insurees.ToListAsync());
        }



        // GET: Insurees/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var insuree = await _context.Insurees
                .FirstOrDefaultAsync(m => m.Id == id);

            if (insuree == null)
            {
                return NotFound();
            }

            return View(insuree);
        }




        // GET: Insurees/Create
        public IActionResult Create()
        {
            return View();
        }





        // POST: Insurees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Insuree insuree)
        {

            if (ModelState.IsValid)
            {

                decimal quote = 50;



                // AGE CALCULATION

                int age = DateTime.Today.Year - insuree.DateOfBirth.Year;


                if (insuree.DateOfBirth.Date >
                    DateTime.Today.AddYears(-age))
                {
                    age--;
                }



                if (age <= 18)
                {
                    quote += 100;
                }
                else if (age <= 25)
                {
                    quote += 50;
                }
                else
                {
                    quote += 25;
                }





                // CAR YEAR

                if (insuree.CarYear < 2000)
                {
                    quote += 25;
                }


                if (insuree.CarYear > 2015)
                {
                    quote += 25;
                }





                // CAR MAKE AND MODEL

                if (string.Equals(
                    insuree.CarMake,
                    "Porsche",
                    StringComparison.OrdinalIgnoreCase))
                {

                    quote += 25;


                    if (string.Equals(
                        insuree.CarModel,
                        "911 Carrera",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        quote += 25;
                    }

                }





                // SPEEDING TICKETS

                quote += insuree.SpeedingTickets * 10;




                // DUI

                if (insuree.DUI == true)
                {
                    quote = quote * 1.25m;
                }



                // COVERAGE

                if (insuree.CoverageType == "Full")
                {
                    quote = quote * 1.50m;
                }





                // SAVE QUOTE

                insuree.Quote = Math.Round(quote, 2);



                _context.Add(insuree);

                await _context.SaveChangesAsync();


                return RedirectToAction(nameof(Index));

            }


            return View(insuree);
        }






        // GET: Insurees/Edit/5

        public async Task<IActionResult> Edit(int? id)
        {

            if (id == null)
            {
                return NotFound();
            }


            var insuree = await _context.Insurees.FindAsync(id);


            if (insuree == null)
            {
                return NotFound();
            }


            return View(insuree);
        }






        // POST: Insurees/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit(
            int id,
            Insuree insuree)
        {

            if (id != insuree.Id)
            {
                return NotFound();
            }


            if (ModelState.IsValid)
            {

                try
                {
                    _context.Update(insuree);

                    await _context.SaveChangesAsync();
                }

                catch (DbUpdateConcurrencyException)
                {

                    if (!InsureeExists(insuree.Id))
                    {
                        return NotFound();
                    }

                    else
                    {
                        throw;
                    }

                }


                return RedirectToAction(nameof(Index));

            }


            return View(insuree);
        }








        // GET: Insurees/Delete/5

        public async Task<IActionResult> Delete(int? id)
        {

            if (id == null)
            {
                return NotFound();
            }


            var insuree = await _context.Insurees
                .FirstOrDefaultAsync(m => m.Id == id);


            if (insuree == null)
            {
                return NotFound();
            }


            return View(insuree);
        }








        // POST: Insurees/Delete/5

        [HttpPost, ActionName("Delete")]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> DeleteConfirmed(int? id)
        {

            var insuree = await _context.Insurees.FindAsync(id);


            if (insuree != null)
            {
                _context.Insurees.Remove(insuree);
            }


            await _context.SaveChangesAsync();


            return RedirectToAction(nameof(Index));
        }







        // ADMIN VIEW

        public async Task<IActionResult> Admin()
        {

            return View(
                await _context.Insurees.ToListAsync()
            );

        }







        private bool InsureeExists(int id)
        {
            return _context.Insurees.Any(e => e.Id == id);
        }

    }
}
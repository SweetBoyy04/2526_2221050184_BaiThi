using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using baithi.Data;
using baithi.Models;

namespace baithi.Controllers
{
    public class TinhThanhController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TinhThanhController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TinhThanh
        public async Task<IActionResult> Index()
        {
            return View(await _context.TinhThanhs.ToListAsync());
        }

        // GET: TinhThanh/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tinhThanh = await _context.TinhThanhs
                .FirstOrDefaultAsync(m => m.MaTinh == id);
            if (tinhThanh == null)
            {
                return NotFound();
            }

            return View(tinhThanh);
        }

        // GET: TinhThanh/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TinhThanh/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaTinh,TenTinh")] TinhThanh tinhThanh)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tinhThanh);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tinhThanh);
        }

        // GET: TinhThanh/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tinhThanh = await _context.TinhThanhs.FindAsync(id);
            if (tinhThanh == null)
            {
                return NotFound();
            }
            return View(tinhThanh);
        }

        // POST: TinhThanh/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("MaTinh,TenTinh")] TinhThanh tinhThanh)
        {
            if (id != tinhThanh.MaTinh)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tinhThanh);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TinhThanhExists(tinhThanh.MaTinh))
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
            return View(tinhThanh);
        }

        // GET: TinhThanh/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tinhThanh = await _context.TinhThanhs
                .FirstOrDefaultAsync(m => m.MaTinh == id);
            if (tinhThanh == null)
            {
                return NotFound();
            }

            return View(tinhThanh);
        }

        // POST: TinhThanh/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var tinhThanh = await _context.TinhThanhs.FindAsync(id);
            if (tinhThanh != null)
            {
                _context.TinhThanhs.Remove(tinhThanh);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TinhThanhExists(string id)
        {
            return _context.TinhThanhs.Any(e => e.MaTinh == id);
        }
    }
}

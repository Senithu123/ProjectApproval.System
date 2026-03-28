using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project_Approval_System.Data;
using Project_Approval_System.Models;

namespace Project_Approval_System.Controllers
{
    public class ProjectProposalsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProjectProposalsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ProjectProposals
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.ProjectProposals
                .Include(p => p.Student)
                .Include(p => p.Supervisor)
                .Where(p => p.Status != "Matched");

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: ProjectProposals/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projectProposal = await _context.ProjectProposals
                .Include(p => p.Student)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (projectProposal == null)
            {
                return NotFound();
            }

            return View(projectProposal);
        }

        // GET: ProjectProposals/Create
        public IActionResult Create()
        {
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "Name");
            return View();
        }

        // POST: ProjectProposals/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Abstract,TechnicalStack,ResearchArea,Status,StudentId")] ProjectProposal projectProposal)
        {
            if (ModelState.IsValid)
            {
                _context.Add(projectProposal);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "Name", projectProposal.StudentId);
            return View(projectProposal);
        }

        // GET: ProjectProposals/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projectProposal = await _context.ProjectProposals.FindAsync(id);
            if (projectProposal == null)
            {
                return NotFound();
            }

            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "Name", projectProposal.StudentId);
            return View(projectProposal);
        }

        // POST: ProjectProposals/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Abstract,TechnicalStack,ResearchArea,Status,StudentId,SupervisorId")] ProjectProposal projectProposal)
        {
            if (id != projectProposal.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(projectProposal);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProjectProposalExists(projectProposal.Id))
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

            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "Name", projectProposal.StudentId);
            return View(projectProposal);
        }

        // GET: ProjectProposals/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projectProposal = await _context.ProjectProposals
                .Include(p => p.Student)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (projectProposal == null)
            {
                return NotFound();
            }

            return View(projectProposal);
        }

        // POST: ProjectProposals/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var projectProposal = await _context.ProjectProposals.FindAsync(id);
            if (projectProposal != null)
            {
                _context.ProjectProposals.Remove(projectProposal);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Match(int id)
        {
            var project = await _context.ProjectProposals.FindAsync(id);

            if (project == null)
            {
                return NotFound();
            }

            project.SupervisorId = 1;
            project.Status = "Matched";

            _context.Update(project);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> MatchedProjects()
        {
            var matchedProjects = _context.ProjectProposals
                .Include(p => p.Student)
                .Include(p => p.Supervisor)
                .Where(p => p.Status == "Matched");

            return View(await matchedProjects.ToListAsync());
        }

        private bool ProjectProposalExists(int id)
        {
            return _context.ProjectProposals.Any(e => e.Id == id);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_Approval_System.Data;
using Project_Approval_System.Models;

namespace Project_Approval_System.Controllers
{
    [Authorize]
    public class ProjectProposalsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProjectProposalsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ProjectProposals
        [Authorize(Roles = "Admin,Supervisor,Student")]
        public async Task<IActionResult> Index()
        {
            var query = _context.ProjectProposals
                .Include(p => p.Student)
                .Include(p => p.Supervisor)
                .AsQueryable();

            if (User.IsInRole("Student"))
            {
                var email = User.Identity?.Name;
                query = query.Where(p => p.Student != null && p.Student.Email == email);
            }
            else
            {
                query = query.Where(p => p.Status != "Matched");
            }

            return View(await query.ToListAsync());
        }

        // GET: ProjectProposals/Details/5
        [Authorize(Roles = "Admin,Supervisor,Student")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projectProposal = await _context.ProjectProposals
                .Include(p => p.Student)
                .Include(p => p.Supervisor)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (projectProposal == null)
            {
                return NotFound();
            }

            if (User.IsInRole("Student"))
            {
                var currentUserEmail = User.Identity?.Name;
                if (projectProposal.Student == null || projectProposal.Student.Email != currentUserEmail)
                {
                    return Forbid();
                }
            }

            if ((User.IsInRole("Supervisor") || User.IsInRole("Admin")) &&
                projectProposal.Status == "Pending")
            {
                projectProposal.Status = "Under Review";
                _context.Update(projectProposal);
                await _context.SaveChangesAsync();
            }

            return View(projectProposal);
        }

        // GET: ProjectProposals/Create
        [Authorize(Roles = "Student")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: ProjectProposals/Create
        [Authorize(Roles = "Student")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Abstract,TechnicalStack,ResearchArea")] ProjectProposal projectProposal)
        {
            if (ModelState.IsValid)
            {
                var currentUserEmail = User.Identity?.Name;

                var student = await _context.Students
                    .FirstOrDefaultAsync(s => s.Email == currentUserEmail);

                if (student == null)
                {
                    ModelState.AddModelError("", "No matching student record found for the logged-in user.");
                    return View(projectProposal);
                }

                projectProposal.StudentId = student.Id;
                projectProposal.Status = "Pending";

                _context.Add(projectProposal);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(projectProposal);
        }

        // GET: ProjectProposals/Edit/5
        [Authorize(Roles = "Admin,Supervisor,Student")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projectProposal = await _context.ProjectProposals
                .Include(p => p.Student)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (projectProposal == null)
            {
                return NotFound();
            }

            if (User.IsInRole("Student"))
            {
                var currentUserEmail = User.Identity?.Name;
                if (projectProposal.Student == null ||
                    projectProposal.Student.Email != currentUserEmail ||
                    projectProposal.Status == "Matched")
                {
                    return Forbid();
                }
            }

            return View(projectProposal);
        }

        // POST: ProjectProposals/Edit/5
        [Authorize(Roles = "Admin,Supervisor,Student")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Abstract,TechnicalStack,ResearchArea,Status,StudentId,SupervisorId")] ProjectProposal projectProposal)
        {
            if (id != projectProposal.Id)
            {
                return NotFound();
            }

            var existing = await _context.ProjectProposals
                .Include(p => p.Student)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (existing == null)
            {
                return NotFound();
            }

            if (User.IsInRole("Student"))
            {
                var currentUserEmail = User.Identity?.Name;
                if (existing.Student == null ||
                    existing.Student.Email != currentUserEmail ||
                    existing.Status == "Matched")
                {
                    return Forbid();
                }
            }

            if (ModelState.IsValid)
            {
                existing.Title = projectProposal.Title;
                existing.Abstract = projectProposal.Abstract;
                existing.TechnicalStack = projectProposal.TechnicalStack;
                existing.ResearchArea = projectProposal.ResearchArea;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(projectProposal);
        }

        // GET: ProjectProposals/Delete/5
        [Authorize(Roles = "Admin,Supervisor,Student")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projectProposal = await _context.ProjectProposals
                .Include(p => p.Student)
                .Include(p => p.Supervisor)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (projectProposal == null)
            {
                return NotFound();
            }

            if (User.IsInRole("Student"))
            {
                var currentUserEmail = User.Identity?.Name;
                if (projectProposal.Student == null ||
                    projectProposal.Student.Email != currentUserEmail ||
                    projectProposal.Status == "Matched")
                {
                    return Forbid();
                }
            }

            return View(projectProposal);
        }

        // POST: ProjectProposals/Delete/5
        [Authorize(Roles = "Admin,Supervisor,Student")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var projectProposal = await _context.ProjectProposals
                .Include(p => p.Student)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (projectProposal == null)
            {
                return NotFound();
            }

            if (User.IsInRole("Student"))
            {
                var currentUserEmail = User.Identity?.Name;
                if (projectProposal.Student == null ||
                    projectProposal.Student.Email != currentUserEmail ||
                    projectProposal.Status == "Matched")
                {
                    return Forbid();
                }
            }

            _context.ProjectProposals.Remove(projectProposal);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: ProjectProposals/Match/5
        [Authorize(Roles = "Supervisor,Admin")]
        public async Task<IActionResult> Match(int id)
        {
            var proposal = await _context.ProjectProposals
                .FirstOrDefaultAsync(p => p.Id == id);

            if (proposal == null)
            {
                return NotFound();
            }

            var supervisorEmail = User.Identity?.Name;

            var supervisor = await _context.Supervisors
                .FirstOrDefaultAsync(s => s.Email == supervisorEmail);

            if (supervisor == null)
            {
                TempData["Error"] = "Supervisor record not found.";
                return RedirectToAction(nameof(Index));
            }

            if (!string.Equals(proposal.ResearchArea, supervisor.ExpertiseArea, StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "You can only match projects in your expertise area.";
                return RedirectToAction(nameof(Index));
            }

            proposal.SupervisorId = supervisor.Id;
            proposal.Status = "Matched";

            _context.Update(proposal);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: ProjectProposals/MatchedProjects
        [Authorize(Roles = "Admin,Supervisor,Student")]
        public async Task<IActionResult> MatchedProjects()
        {
            var query = _context.ProjectProposals
                .Include(p => p.Student)
                .Include(p => p.Supervisor)
                .Where(p => p.Status == "Matched")
                .AsQueryable();

            if (User.IsInRole("Student"))
            {
                var email = User.Identity?.Name;
                query = query.Where(p => p.Student != null && p.Student.Email == email);
            }

            return View(await query.ToListAsync());
        }

        private bool ProjectProposalExists(int id)
        {
            return _context.ProjectProposals.Any(e => e.Id == id);
        }
    }
}
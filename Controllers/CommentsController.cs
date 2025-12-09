using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using CampusTicketSystem.DTOs;
using CampusTicketSystem.Models;
using CampusTicketSystem.Services;

namespace CampusTicketSystem.Controllers
{
    [Authorize]
    public class CommentsController : Controller
    {
        private readonly ICommentService _commentService;
        private readonly ITicketService _ticketService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CommentsController(
            ICommentService commentService,
            ITicketService ticketService,
            UserManager<ApplicationUser> userManager)
        {
            _commentService = commentService;
            _ticketService = ticketService;
            _userManager = userManager;
        }

        // POST: Comments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCommentDto createCommentDto)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            if (ModelState.IsValid)
            {
                var comment = await _commentService.CreateCommentAsync(createCommentDto, user.Id);
                if (comment != null)
                    return RedirectToAction("Details", "Tickets", new { id = createCommentDto.TicketId });
            }

            return RedirectToAction("Details", "Tickets", new { id = createCommentDto.TicketId });
        }

        // GET: Comments/Edit/5
        [Authorize(Roles = "Admin,Support")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var comment = await _commentService.GetCommentByIdAsync(id.Value);
            if (comment == null)
                return NotFound();

            var updateDto = new UpdateCommentDto { Content = comment.Content };
            ViewBag.TicketId = comment.TicketId;

            return View(updateDto);
        }

        // POST: Comments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Support")]
        public async Task<IActionResult> Edit(int id, UpdateCommentDto updateCommentDto)
        {
            if (ModelState.IsValid)
            {
                var comment = await _commentService.UpdateCommentAsync(id, updateCommentDto);
                if (comment != null)
                    return RedirectToAction("Details", "Tickets", new { id = comment.TicketId });
            }

            return View(updateCommentDto);
        }

        // GET: Comments/Delete/5
        [Authorize(Roles = "Admin,Support")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var comment = await _commentService.GetCommentByIdAsync(id.Value);
            if (comment == null)
                return NotFound();

            return View(comment);
        }

        // POST: Comments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Support")]
        public async Task<IActionResult> DeleteConfirmed(int id, int ticketId)
        {
            await _commentService.DeleteCommentAsync(id);
            return RedirectToAction("Details", "Tickets", new { id = ticketId });
        }
    }
}

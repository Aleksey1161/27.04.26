using Microsoft.AspNetCore.Mvc;
using SchoolHub.Services;
using SchoolHub.ViewModels;
using System.Reflection;

namespace SchoolHub.Controllers
{
    public class AdminProjectsController : Controller
    {
        private readonly IProjectService _projectService;
        private readonly ICurrentUserService _currentUserService;

        public AdminProjectsController(IProjectService projectService, ICurrentUserService currentUserService)
        {
            _projectService = projectService;
            _currentUserService = currentUserService;
        }

        public IActionResult Index()
        {
            if (!_currentUserService.IsAuthenticated(HttpContext))
            {
                return Redirect("/Index");
            }
            var project = _projectService.GetAllProjects();
            return View(project);
        }

        public IActionResult Details(int id)
        {
            if (!_currentUserService.IsAuthenticated(HttpContext))
            {
                return Redirect("/Index");
            }

            var project = _projectService.GetProjectById(id);

            if (project == null)
            {
                return RedirectToAction("Index");
            }
            return View(project);
        }

        public IActionResult Edit(int id)
        {
            if (!_currentUserService.IsAuthenticated(HttpContext))
            {
                return RedirectToPage("/Index");
            }

            var project = _projectService.GetProjectById(id);

            if (project == null)
            {
                return RedirectToAction("Index");
            }

            var viewModel = new AdminProjectEditViewModel

            {
                Id = project.Id,
                Title = project.Title,
                Description = project.Description,
                Category = project.Category,
                Status = project.Status,
            };
            return View(project);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(AdminProjectEditViewModel model)
        {
            if (!_currentUserService.IsAuthenticated(HttpContext))
            {
                return RedirectToPage("/Index");
            }
            
            if (ModelState.IsValid)
            {
                return View(model);
            }

            var project = _projectService.GetProjectById(model.Id);

            if (project == null)
            {
                return RedirectToPage("Index");
            }
            project.Title = model.Title;
            project.Description = model.Description;    
            project.Category = model.Category;
            project.Status = model.Status;
            _projectService.UpdateProject(project);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            if (!_currentUserService.IsAuthenticated(HttpContext))
            {
                return RedirectToPage("/Index");
            }

            var project = _projectService.GetProjectById(id);

            if (project == null)
            {
                return RedirectToAction("Index");
            }
            return View(project);
        }
        public IActionResult DeleteConfirmed(AdminProjectEditViewModel model)
        {
            if (!_currentUserService.IsAuthenticated(HttpContext))
            {
                return RedirectToPage("/Index");
            }

            if (ModelState.IsValid)
            {
                return View(model);
            }

            var project = _projectService.GetProjectById(model.Id);

            if (project == null)
            {
                return RedirectToPage("Index");
            }
            _projectService.DeleteProject(project);
            return RedirectToAction("Index");
        }
    }
}

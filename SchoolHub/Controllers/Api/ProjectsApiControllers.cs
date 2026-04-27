using Microsoft.AspNetCore.Mvc;
using SchoolHub.DTOS;
using SchoolHub.Models;
using SchoolHub.Services;

namespace SchoolHub.Controllers.Api
{
    [ApiController]
    [Route("api/projects")]
    public class ProjectsApiController : ControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly ICurrentUserService _currentUserService;

        public ProjectsApiController(
            IProjectService projectService,
            ICurrentUserService currentUserService
        )
        {
            _projectService = projectService;
            _currentUserService = currentUserService;
        }

        //GET /api/projects
        [HttpGet]
        public ActionResult<List<ProjectsDto>> GetAll()
        {
            var projects = _projectService.GetAllProjects();
            var result = projects.Select(project => ToDto(project)).ToList();
            return Ok(result);
        }

        //GET /api/projects/5
        [HttpGet("{id}")]
        public ActionResult<ProjectsDto> GetById(int id)
        {
            var project = _projectService.GetProjectById(id);

            if (project == null)
            {
                return NotFound(new
                {
                    message = "Проект не найден"
                });
            }

            return Ok(ToDto(project));
        }

        //POST /api/projects
        [HttpPost]
        public ActionResult<ProjectsDto> Create(CreateProjectDto dto)
        {
            var userId = _currentUserService.GetCurrentUserId(HttpContext);

            if (userId == null)
            {
                return Unauthorized(new
                {
                    message = "Для создания проекта нужно войти в аккаунт"
                });
            }

            var project = new Project
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                CreatedAt = DateTime.Now,
                AuthorId = userId.Value
            };

            _projectService.AddProject(project);

            var createdProject = _projectService.GetProjectById(project.Id);

            if (createdProject == null)
            {
                return BadRequest(new
                {
                    message = "Проект был создан, но его не удалось загрузить"
                });
            }

            return CreatedAtAction(
                nameof(GetById),
                new { id = createdProject.Id },
                ToDto(createdProject)
            );
        }

        //PUT /api/projects/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateProjectDto dto)
        {
            var userId = _currentUserService.GetCurrentUserId(HttpContext);

            if (userId == null)
            {
                return Unauthorized(new
                {
                    message = "Для редактирование проекта нужно войти в аккаунт"
                });
            }

            var project = _projectService.GetProjectById(id);

            if (project == null)
            {
                return NotFound(new
                {
                    message = "Проект не найден"
                });
            }

            if (project.AuthorId != userId.Value)
            {
                return Forbid();
            }

            if (project.Status == "Завершён")
            {
                return BadRequest(new
                {
                    message = "Завершённый проект нельзя редактировать"
                });
            }

            project.Title = dto.Title;
            project.Description = dto.Description;
            project.Category = dto.Category;
            project.Status = dto.Status;

            _projectService.UpdateProject(project);

            return NoContent();
        }

        //DELETE /api/projects/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var userId = _currentUserService.GetCurrentUserId(HttpContext);

            if (userId == null)
            {
                return Unauthorized(new
                {
                    message = "Для удаления проекта нужно войти в аккаунт"
                });
            }

            var project = _projectService.GetProjectById(id);

            if (project == null)
            {
                return NotFound(new
                {
                    message = "Проект не найден"
                });
            }

            if (project.AuthorId != userId.Value)
            {
                return Forbid();
            }

            _projectService.DeleteProject(project);

            return NoContent();
        }

        public static ProjectsDto ToDto(Project project)
        {
            return new ProjectsDto
            {
                Id = project.Id,
                Title = project.Title,
                Description = project.Description,
                Category = project.Category,
                Status = project.Status,
                CreatedAt = project.CreatedAt,
                AuthorId = project.AuthorId,
                AuthorName = project.Author?.Name
            };
        }
    }
}

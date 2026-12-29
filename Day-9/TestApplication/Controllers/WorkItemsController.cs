using Microsoft.AspNetCore.Mvc;
using ItemManagement.Models.Domain;
using ItemManagement.Models.DTOs;
using ItemManagement.Models.Enums;
using ItemManagement.Repository;

namespace TestApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkItemsController : ControllerBase
    {
        private readonly IWorkItemRepository _repository;

        public WorkItemsController(IWorkItemRepository repository)
        {
            _repository = repository;
        }

        [HttpPost]
        public async Task<IActionResult> CreateWorkItem(CreateWorkItemDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                return BadRequest("Title cannot be empty.");

            if (dto.DueDate.Date < DateTime.Today)
                return BadRequest("Due date cannot be in the past.");

            var workItem = new WorkItem
            {
                Title = dto.Title.Trim(),
                Description = dto.Description,
                Priority = dto.Priority,
                DueDate = dto.DueDate,
                Status = WorkItemStatus.Pending
            };

            await _repository.Add(workItem);

            return CreatedAtAction(
                nameof(GetWorkItemById),
                new { id = workItem.Id },
                workItem);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllWorkItems()
        {
            var items =await _repository.GetAll();

            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetWorkItemById([FromRoute] string id)
        {
            var item =await _repository.GetById(id);

            if (item == null)
                return NotFound("Work item not found.");

            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWorkItem(
            [FromRoute] string id,
            UpdateWorkItemDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                return BadRequest("Title cannot be empty.");

            if (dto.DueDate.Date < DateTime.Today)
                return BadRequest("Due date cannot be in the past.");

            if (dto.Priority < 1 || dto.Priority > 5)
                return BadRequest("Priority must be between 1 and 5.");

            var item = await _repository.GetById(id);

            if (item == null)
                return NotFound("Work item not found.");

            item.Title = dto.Title.Trim();
            item.Description = dto.Description;
            item.Priority = dto.Priority;
            item.DueDate = dto.DueDate;

            await _repository.Update(item);

            return Ok(item);
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> ChangeStatus(
            [FromRoute] string id,
            UpdateStatusDto dto)
        {
            var item = await _repository.GetById(id);

            if (item == null)
                return NotFound("Work item not found.");

            bool isValidTransition =
                (item.Status == WorkItemStatus.Pending &&
                 dto.Status == WorkItemStatus.InProgress)
                ||
                (item.Status == WorkItemStatus.InProgress &&
                 dto.Status == WorkItemStatus.Completed);

            if (!isValidTransition)
                return BadRequest("Invalid status transition.");

            item.Status = dto.Status;

            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkItem([FromRoute] string id)
        {
            bool deleted = await _repository.Delete(id);

            if (!deleted)
                return NotFound("Work item not found.");

            return NoContent();
        }

        [HttpGet("filter/status")]
        public async Task<IActionResult> FilterByStatus(WorkItemStatus status)
        {
            var items = (await _repository.GetAll())
                .Where(x => x.Status == status)
                .ToList();

            if (!items.Any())
            {
                return NotFound("Work item not found.");
            }

            return Ok(items);
        }

        [HttpGet("filter/priority")]
        public async Task<IActionResult> FilterByPriority(int priority)
        {
            if (priority < 1 || priority > 5)
                return BadRequest("Priority must be between 1 and 5.");

            var items = (await _repository.GetAll())
                .Where(x => x.Priority == priority)
                .ToList();

            return Ok(items);
        }
        
    }
}
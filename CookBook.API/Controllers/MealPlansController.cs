using CookBook.Application.Services.Interfaces;
using CookBook.Contracts.MealPlans.Requests;
using CookBook.Contracts.MealPlans.Responses;
using CookBook.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CookBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MealPlansController : ControllerBase
{
    private readonly IMealPlanService _mealPlanService;

    public MealPlansController(IMealPlanService mealPlanService)
    {
        _mealPlanService = mealPlanService;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MealPlanResponse>> GetById(Guid id)
    {
        var mealPlan = await _mealPlanService.GetMealPlanByIdAsync(id);
        if (mealPlan == null)
            return NotFound();

        return Ok(MapToResponse(mealPlan));
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<MealPlanResponse>>> GetByUserId(Guid userId)
    {
        var plans = await _mealPlanService.GetMealPlansByUserIdAsync(userId);
        return Ok(plans.Select(MapToResponse));
    }

    [HttpPost]
    public async Task<ActionResult<MealPlanResponse>> Create(CreateMealPlanRequest request)
    {
        var entity = new MealPlan
        {
            UserId = request.UserId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Items = request.Items.Select(i => new MealPlanItem
            {
                RecipeId = i.RecipeId,
                CreateRecipeNameSnapshot = i.CreateRecipeNameSnapshot,
                Date = i.Date,
                MealType = i.MealType
            }).ToList()
        };

        var createdForReturn = await _mealPlanService.CreateMealPlanAsync(entity);
        var response = MapToResponse(createdForReturn);

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, MealPlanResponse request)
    {
         // В идеале UpdateRequest, но пока используем Response как модель или создадим отдельную.
         // Для скорости возьмем маппинг с Response (или лучше создать UpdateMealPlanRequest)
         // Ладно, маппим руками для простоты обратно в entity
         
         var entity = new MealPlan
         {
             Id = id,
             UserId = request.UserId,
             StartDate = request.StartDate,
             EndDate = request.EndDate,
             Items = request.Items.Select(i => new MealPlanItem
             {
                 RecipeId = i.RecipeId,
                 CreateRecipeNameSnapshot = i.CreateRecipeNameSnapshot,
                 Date = i.Date,
                 MealType = i.MealType
             }).ToList()
         };

        await _mealPlanService.UpdateMealPlanAsync(entity);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mealPlanService.DeleteMealPlanAsync(id);
        return NoContent();
    }

    private static MealPlanResponse MapToResponse(MealPlan plan)
    {
        return new MealPlanResponse
        {
            Id = plan.Id,
            UserId = plan.UserId,
            StartDate = plan.StartDate,
            EndDate = plan.EndDate,
            CreatedAt = plan.CreatedAt,
            UpdatedAt = plan.UpdatedAt,
            Items = plan.Items.Select(i => new MealPlanItemDto
            {
                RecipeId = i.RecipeId,
                CreateRecipeNameSnapshot = i.CreateRecipeNameSnapshot,
                Date = i.Date,
                MealType = i.MealType
            }).ToList()
        };
    }
}

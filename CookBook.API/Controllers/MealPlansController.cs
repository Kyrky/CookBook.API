using MediatR;
using CookBook.Contracts.Features.MealPlans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CookBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MealPlansController : ControllerBase
{
    private readonly IMediator _mediator;

    public MealPlansController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public ActionResult<IEnumerable<MealPlanDto>> GetAll()
    {
        // TODO: Implement MealPlans CQRS queries
        var mealPlans = new List<MealPlanDto>();
        return Ok(mealPlans);
    }
}
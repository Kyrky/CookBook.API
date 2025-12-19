using System.Linq.Expressions;
using CookBook.Domain.Entities;

namespace CookBook.Domain.Interfaces.Repositories;

public interface IRecipeRepository : IRepository<Recipe>, IPagedRepository<Recipe>
{
    // Recipe-specific methods can be added here if needed
    Task<IEnumerable<Recipe>> GetByCategoryAsync(string category);
    Task<IEnumerable<Recipe>> GetByCuisineAsync(string cuisine);
    Task<IEnumerable<Recipe>> SearchByNameAsync(string searchTerm);
}

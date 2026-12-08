using LibraryManagement.Api.Entities;
using Microsoft.AspNetCore.Http.HttpResults;

namespace LibraryManagement.Api.Endpoints;

public static class CategoriesEndpoints
{
	private static List<Category> _categories =
	[ 
		new Category() { Id = 1, Name = "Biography"},
		new Category() { Id = 2, Name = "Novel"}
	];

	public static void MapCategoryEndpoints(this IEndpointRouteBuilder app) {
		var group = app
			.MapGroup("/api/categories")
			.WithTags("Categories");

		group.MapGet("/", GetAll);
			//.Produces<List<Category>>(StatusCodes.Status200OK)
			//.Produces(StatusCodes.Status404NotFound);

		group.MapGet("/{id:int}", GetById)
			.WithName("GetCategoryById")
			.ProducesProblem(StatusCodes.Status404NotFound);
		//.Produces<Category>(StatusCodes.Status200OK)
		//.Produces(StatusCodes.Status404NotFound);
		group.MapPost("/", Create)
			.ProducesProblem(StatusCodes.Status400BadRequest)
			.ProducesProblem(StatusCodes.Status409Conflict);

		group.MapPut("/{id:int}", Update)
			.ProducesProblem(StatusCodes.Status400BadRequest)
			.ProducesProblem(StatusCodes.Status404NotFound)
			.ProducesProblem(StatusCodes.Status409Conflict);

		group.MapDelete("/{id:int}", Delete)
			.ProducesProblem(StatusCodes.Status404NotFound);
	}

	private static async Task<Ok<List<Category>>> GetAll()
	{
		var categories = _categories;
		return TypedResults.Ok(categories);
	}

	private static async Task<Results<Ok<Category>, ProblemHttpResult>> GetById(int id)
	{
		var category = _categories.FirstOrDefault(x => x.Id == id);

		if(category == null)
		{
			return TypedResults.Problem(
				detail: $"Category with id '{id}' does not exist.",
				statusCode: StatusCodes.Status404NotFound);
		}

		return TypedResults.Ok(category);
	}

	private static async Task<Results<CreatedAtRoute<Category>, ProblemHttpResult>> Create(Category category)
	{
		if(string.IsNullOrWhiteSpace(category.Name))
		{
			return TypedResults.Problem(
				detail: "Category name cannot be empty.",
				statusCode: StatusCodes.Status400BadRequest);
		}

		if(_categories.Any(x => x.Id == category.Id))
		{
			return TypedResults.Problem(
				detail: $"A category with id '{category.Id}' already exist.",
				statusCode: StatusCodes.Status409Conflict);
		}

		if(_categories.Any(x => x.Name == category.Name))
		{
			return TypedResults.Problem(
				detail: $"A category with name '{category.Name}' already exist.",
				statusCode: StatusCodes.Status409Conflict);
		}

		_categories.Add(category);

		return TypedResults.CreatedAtRoute(
			category,
			"GetCategoryById",
			new {id = category.Id});
	}

	private static async Task<Results<Ok<Category>, ProblemHttpResult>> Update(int id, Category category)
	{
		if(string.IsNullOrWhiteSpace(category.Name))
		{
			return TypedResults.Problem(
				detail: "Category name cannot be empty.",
				statusCode: StatusCodes.Status400BadRequest);
		}

		var existingCategory = _categories.FirstOrDefault(x => x.Id == id);

		if (existingCategory is null)
		{
			return TypedResults.Problem(
				detail: $"A category with id {id} has not been found.",
				statusCode: StatusCodes.Status404NotFound);
		}

		if (_categories.Any(x => x.Id != id && x.Name == category.Name))
		{
			return TypedResults.Problem(
				detail: $"A category with name {category.Name} already exist.",
				statusCode: StatusCodes.Status409Conflict);
		}

		existingCategory.Name = category.Name;

		return TypedResults.Ok(existingCategory);
	}

	private static async Task<Results<NoContent, ProblemHttpResult>> Delete(int id) 
	{
		var categoryToBeDeleted = _categories.FirstOrDefault(x => x.Id == id);

		if (categoryToBeDeleted is null)
		{
			return TypedResults.Problem(
				detail: $"A category with id {id} has not been found.",
				statusCode: StatusCodes.Status404NotFound);
		}

		_categories.Remove(categoryToBeDeleted);

		return TypedResults.NoContent();
	}
}

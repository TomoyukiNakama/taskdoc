using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using TaskDoc.Api.Auth;
using TaskDoc.Api.Projects;
using TaskDoc.Contracts.Projects;

namespace TaskDoc.Api.Endpoints;

/// <summary>
/// Projects. Any signed-in user may list and create them for now: per-project members and permissions
/// (docs/spec.md, section 4) are not designed yet.
/// </summary>
public static class ProjectEndpoints
{
    public const int MaxNameLength = 100;
    public const int MaxDescriptionLength = 2000;

    public static IEndpointRouteBuilder MapProjectEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/projects").WithTags("Projects");

        group.MapGet("/", ListAsync);
        group.MapPost("/", CreateAsync);

        return routes;
    }

    private static async Task<Ok<ProjectDto[]>> ListAsync(ProjectRepository projects, CancellationToken ct) =>
        TypedResults.Ok((await projects.ListAsync(ct)).Select(p => p.ToDto()).ToArray());

    private static async Task<Results<Created<ProjectDto>, ValidationProblem>> CreateAsync(
        CreateProjectRequest request, ClaimsPrincipal user, ProjectRepository projects, TimeProvider clock,
        CancellationToken ct)
    {
        var name = request.Name?.Trim() ?? "";
        var description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

        var errors = new Dictionary<string, string[]>();
        if (name.Length is 0 or > MaxNameLength)
        {
            errors[nameof(request.Name)] = [$"プロジェクト名は 1〜{MaxNameLength} 文字で入力してください。"];
        }

        if (description?.Length > MaxDescriptionLength)
        {
            errors[nameof(request.Description)] = [$"説明は {MaxDescriptionLength} 文字以内で入力してください。"];
        }

        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors);
        }

        var id = await projects.InsertAsync(name, description, user.GetUserId(), clock.GetUtcNow(), ct);
        var created = (await projects.FindByIdAsync(id, ct))!.ToDto();
        return TypedResults.Created($"/api/projects/{id}", created);
    }
}

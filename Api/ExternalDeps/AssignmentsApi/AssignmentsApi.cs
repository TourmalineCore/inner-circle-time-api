using Application.ExternalDeps.AssignmentsApi;
using Application.SharedDtos;

namespace Api.ExternalDeps.AssignmentsApi;

internal class AssignmentsApi : IAssignmentsApi
{
    private static readonly List<ProjectDto> MockedProjects = new()
        {
            new ProjectDto { Id = 1, Name = "L1" },
            new ProjectDto { Id = 2, Name = "L2" },
            new ProjectDto { Id = 3, Name = "L3" },
            new ProjectDto { Id = 4, Name = "Inner Circle" },
            new ProjectDto { Id = 5, Name = "Sensei" },
            new ProjectDto { Id = 6, Name = "ML" },
            new ProjectDto { Id = 7, Name = "Branding" },
            new ProjectDto { Id = 8, Name = "Infrastructure" },
            new ProjectDto { Id = 9, Name = "Operations" },
            new ProjectDto { Id = 10, Name = "Management" },
            new ProjectDto { Id = 11, Name = "D*d Home" },
            new ProjectDto { Id = 12, Name = "The Office" },
            new ProjectDto { Id = 13, Name = "Home" },
            new ProjectDto { Id = 14, Name = "Talks & Workshops" },
            new ProjectDto { Id = 15, Name = "Pelican" },
            new ProjectDto { Id = 16, Name = "Wiki" },
            new ProjectDto { Id = 17, Name = "Flamingo" },
            new ProjectDto { Id = 18, Name = "To-Dos" },
            new ProjectDto { Id = 19, Name = "Aikedo" },
            new ProjectDto { Id = 20, Name = "Sales" },
            new ProjectDto { Id = 21, Name = "L4" },
            new ProjectDto { Id = 22, Name = "Koala" },
            new ProjectDto { Id = 23, Name = "Amir" },
        };

    // for now it is implemented as a mock but later it will be an internal request to assignments-api
    // notes for future:
    // method will return employee projects by date
    // we will extract token inside method and pass it to assignments-api by which that api will understand which employee we should return the projects for
    public async Task<List<ProjectDto>> GetEmployeeProjectsByPeriodAsync(
        DateOnly startDate,
        DateOnly endDate
    )
    {
        return await Task.FromResult(MockedProjects);
    }

    public async Task<ProjectDto> GetEmployeeProjectAsync(long projectId)
    {
        var project = await Task.FromResult(MockedProjects.Find(x => x.Id == projectId));

        if (project == null)
        {
            throw new ArgumentException($"This project id was not found: {projectId}");
        }

        return project;
    }

    public Task<List<ProjectDto>> GetAllProjectsAsync()
    {
        return Task.FromResult(MockedProjects.ToList());
    }
}

using MEALTeam.Feedbacks;
using MEALTeam.Projects;
using MEALTeam.Projects.LogicalFrameworks;
using MEALTeam.Projects.LogicalFrameworks.Activities;
using MEALTeam.Projects.LogicalFrameworks.Indicators;
using MEALTeam.Users;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.Identity;

namespace MEALTeam.Data;
public class FakeDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IGuidGenerator _guidGenerator;
    private readonly IRepository<Project, Guid> _projectRepository;
    private readonly IRepository<Feedback, Guid> _feedbackRepository;
    private readonly IRepository<IdentityUser, Guid> _usersRepository;
    private readonly IRepository<LogicalFramework, Guid> _logicalFrameworkRepository;
    private readonly IRepository<LogicalFrameworkItem, Guid> _logicalFrameworkItemRepository;
    private readonly IRepository<Indicator, Guid> _indicatorRepository;
    private readonly IRepository<IndicatorValue, Guid> _indicatorValueRepository;
    private readonly ILogger<FakeDataSeedContributor> _logger;
    private readonly IdentityUserManager _userManager;

    public FakeDataSeedContributor(
        IGuidGenerator guidGenerator,
        IRepository<Project, Guid> projectRepository,
        IRepository<LogicalFramework, Guid> logicalFrameworkRepository,
        IRepository<LogicalFrameworkItem, Guid> logicalFrameworkItemRepository,
        IRepository<Indicator, Guid> indicatorRepository,
        IRepository<IndicatorValue, Guid> indicatorValueRepository,
        ILogger<FakeDataSeedContributor> logger,
        IRepository<IdentityUser, Guid> usersRepository,
        IdentityUserManager userManager,
        IRepository<Feedback, Guid> feedbackRepository)
    {
        _guidGenerator = guidGenerator;
        _projectRepository = projectRepository;
        _logicalFrameworkRepository = logicalFrameworkRepository;
        _logicalFrameworkItemRepository = logicalFrameworkItemRepository;
        _indicatorRepository = indicatorRepository;
        _indicatorValueRepository = indicatorValueRepository;
        _logger = logger;
        _usersRepository = usersRepository;
        _userManager = userManager;
        _feedbackRepository = feedbackRepository;
    }

    public async Task SeedAsync(DataSeedContext context)
    {
        if (await _projectRepository.GetCountAsync() > 0)
        {
            return; // Already seeded
        }

        _logger.LogInformation("Seeding mock project data...");

        // Create a project
        var projectId = _guidGenerator.Create();
        var project = new Project(
            id: projectId,
            name: "Health Outreach Program",
            startDate: DateTime.Today.AddDays(-30),
            endDate: DateTime.Today.AddMonths(6),
            description: "A public health initiative targeting rural areas.",
            location: "Region X",
            priority: ProjectPriority.High
        );

        var project2 = new Project(
            id: _guidGenerator.Create(),
            name: "Power & Electicity Outreach Program",
            startDate: DateTime.Today.AddDays(-30),
            endDate: DateTime.Today.AddMonths(6),
            description: "A public power initiative targeting rural areas.",
            location: "Region Y",
            priority: ProjectPriority.High
        );

        var project3 = new Project(
            id: _guidGenerator.Create(),
            name: "Water Outreach Program",
            startDate: DateTime.Today.AddDays(-30),
            endDate: DateTime.Today.AddMonths(6),
            description: "A public Water initiative targeting rural areas.",
            location: "Region Z",
            priority: ProjectPriority.High
        );

        await _projectRepository.InsertAsync(project);
        await _projectRepository.InsertAsync(project2);
        await _projectRepository.InsertAsync(project3);

        // Create Logical Framework
        var logicalFrameworkId = _guidGenerator.Create();
        var logicalFramework = new LogicalFramework(
            id: logicalFrameworkId,
            projectId: projectId,
            status: LogicalFrameworkStatus.Approved
        );

        await _logicalFrameworkRepository.InsertAsync(logicalFramework);

        // Link Logical Framework to Project
        await _projectRepository.UpdateAsync(project);

        // Create Logical Framework Items (Goal -> Outcome -> Output -> Activity)
        var goal = LogicalFrameworkItem.Create(logicalFrameworkId, LogicalFrameworkItemType.Goal, "Improve Public Health", ActivityStatus.Planned, "High-level objective", null, null);
        await _logicalFrameworkItemRepository.InsertAsync(goal);

        var outcome = LogicalFrameworkItem.Create(logicalFrameworkId, LogicalFrameworkItemType.Outcome, "Increased awareness of hygiene practices", ActivityStatus.Planned, null, null, null, goal.Id);
        await _logicalFrameworkItemRepository.InsertAsync(outcome);

        var output = LogicalFrameworkItem.Create(logicalFrameworkId, LogicalFrameworkItemType.Output, "Conduct training sessions", ActivityStatus.Planned, null, null, null, outcome.Id);
        await _logicalFrameworkItemRepository.InsertAsync(output);

        var activity = LogicalFrameworkItem.Create(logicalFrameworkId, LogicalFrameworkItemType.Activity, "Distribute hygiene kits", ActivityStatus.Planned, null, DateTime.Today, DateTime.Today.AddDays(14), output.Id);
        await _logicalFrameworkItemRepository.InsertAsync(activity);

        // Create Indicator
        var indicatorId = _guidGenerator.Create();
        var indicator = new Indicator(
            id: indicatorId,
            projectId: projectId,
            name: "Number of hygiene kits distributed",
            description: "Tracks distribution efforts",
            type: IndicatorType.Quantitative,
            unit: IndicatorUnit.Number,
            baseline: 0,
            target: 1000,
            frequencyOfMeasurement: MeasurementFrequency.Monthly
        );

        await _indicatorRepository.InsertAsync(indicator);

        // Create Indicator Values
        var indicatorValue1 = new IndicatorValue(
            id: _guidGenerator.Create(),
            indicatorId: indicator.Id,
            measurementDate: DateTime.Today.AddDays(-10),
            value: 200,
            collectedByUserId: _guidGenerator.Create(),
            notes: "Initial distribution"
        );

        var indicatorValue2 = new IndicatorValue(
            id: _guidGenerator.Create(),
            indicatorId: indicator.Id,
            measurementDate: DateTime.Today,
            value: 350,
            collectedByUserId: _guidGenerator.Create(),
            notes: "Second phase"
        );

        var indicatorValue3 = new IndicatorValue(
            id: _guidGenerator.Create(),
            indicatorId: indicator.Id,
            measurementDate: DateTime.Today,
            value: 10010,
            collectedByUserId: _guidGenerator.Create(),
            notes: "Second phase"
        );

        await _indicatorValueRepository.InsertAsync(indicatorValue1);
        await _indicatorValueRepository.InsertAsync(indicatorValue2);
        await _indicatorValueRepository.InsertAsync(indicatorValue3);

        var feedback1 = new Feedback(
    id: _guidGenerator.Create(),
    content: "Great outreach program but needs more volunteers.",
    priority: FeedbackPriority.Medium,
    category: FeedbackCategory.Quality,
    dateReceived: DateTime.Today.AddDays(-15),
    projectId: projectId, // from your first project
    volunteerId: null
);

        var feedback2 = new Feedback(
            id: _guidGenerator.Create(),
            content: "Electricity supply was unstable during the last phase.",
            priority: FeedbackPriority.High,
            category: FeedbackCategory.Access,
            dateReceived: DateTime.Today.AddDays(-10),
            projectId: project2.Id,
            volunteerId: _guidGenerator.Create() // simulate volunteer
        );

        var feedback3 = new Feedback(
            id: _guidGenerator.Create(),
            content: "Water quality testing needs to be more frequent.",
            priority: FeedbackPriority.Low,
            category: FeedbackCategory.Quality,
            dateReceived: DateTime.Today.AddDays(-5),
            projectId: project3.Id,
            volunteerId: null
        );

        await _feedbackRepository.InsertAsync(feedback1);
        await _feedbackRepository.InsertAsync(feedback2);
        await _feedbackRepository.InsertAsync(feedback3);

        _logger.LogInformation("Seeding complete.");
    }
}   
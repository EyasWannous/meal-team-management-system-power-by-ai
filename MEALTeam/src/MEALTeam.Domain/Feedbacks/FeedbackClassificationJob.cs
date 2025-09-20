using MEALTeam.KoboToolBoxClients;
using MEALTeam.Notifications;
using System;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;

namespace MEALTeam.Feedbacks;

public class FeedbackClassificationJob : AsyncBackgroundJob<FeedbackClassificationJobArgs>, ITransientDependency
{
    private readonly IKoboToolBoxClient _koboToolBoxClient;
    private readonly IRepository<Feedback, Guid> _feedbackRepository;
    private readonly IBackgroundJobManager _backgroundJobManager;
    private readonly UserNotificationManager _userNotificationManager;

    public FeedbackClassificationJob(
        IKoboToolBoxClient koboToolBoxClient,
        IRepository<Feedback, Guid> feedbackRepository,
        IBackgroundJobManager backgroundJobManager,
        UserNotificationManager userNotificationManager)
    {
        _koboToolBoxClient = koboToolBoxClient;
        _feedbackRepository = feedbackRepository;
        _backgroundJobManager = backgroundJobManager;
        _userNotificationManager = userNotificationManager;
    }

    public override async Task ExecuteAsync(FeedbackClassificationJobArgs args)
    {
        var feedback = await _feedbackRepository.GetAsync(args.FeedbackId);

        var @class = await _koboToolBoxClient.PredictSentimentAsync(feedback.Content);

        feedback.SetClassification(@class.Prediction);

        if (string.Equals(@class.Prediction, "Positive", StringComparison.OrdinalIgnoreCase))
        {
            feedback.SetPriority(FeedbackPriority.Low);
        }
        
        if (string.Equals(@class.Prediction, "Neutral", StringComparison.OrdinalIgnoreCase))
        {
            feedback.SetPriority(FeedbackPriority.Medium);
        }

        if (string.Equals(@class.Prediction, "Negative", StringComparison.OrdinalIgnoreCase))
        {
            feedback.SetPriority(FeedbackPriority.High);

            var urgency = await _koboToolBoxClient.PredictSentimentForNigativeAsync(feedback.Content);

            feedback.SetUrgencyForNegative(urgency.Predictions.First().PredictedLabel);

            if (string.Equals(urgency.Predictions.First().PredictedLabel, "Urgent", StringComparison.OrdinalIgnoreCase))
            {
                feedback.SetPriority(FeedbackPriority.Critical);

                await _userNotificationManager.CreateNotificationForSpecificUsersInProjectAsync(feedback.ProjectId, "Urgent Feedback", feedback.Content);
            }
        }

        await _feedbackRepository.UpdateAsync(feedback);
    }
}

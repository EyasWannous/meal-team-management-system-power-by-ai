using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MEALTeam.Feedbacks;
public class CreateUpdateFeedbackDto
{
    [Required]
    public string Content { get; set; }

    public FeedbackPriority? Priority { get; set; }

    public FeedbackCategory? Category { get; set; }

    public DateTime? DateReceived { get; set; }

    [Required]
    public Guid ProjectId { get; set; }
}
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Features.Reviews.Commands.AddReview
{
    public record AddReviewCommand(
    Guid UserId,
    Guid PlaceId,
    int Rating,
    string Comment
    ) : IRequest<bool>;
}

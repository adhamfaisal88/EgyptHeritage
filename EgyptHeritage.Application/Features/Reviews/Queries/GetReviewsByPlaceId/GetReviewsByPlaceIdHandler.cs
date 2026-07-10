using EgyptHeritage.Application.Abstractions.IRepositories;
using EgyptHeritage.Domain.Entites;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Features.Reviews.Queries.GetReviewsByPlaceId
{
    public class GetReviewsByPlaceIdHandler : IRequestHandler<GetReviewsByPlaceIdQuery, IEnumerable<Review>>
    {

        private readonly IReviewRepository _reviewRepository;


        public GetReviewsByPlaceIdHandler(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }


        public async Task<IEnumerable<Review>> Handle(GetReviewsByPlaceIdQuery request, CancellationToken cancellationToken)
        {
            return await _reviewRepository.GetByPlaceIdAsync(request.PlaceId);
        }
    }
}

using EgyptHeritage.Application.Abstractions.IRepositories;
using EgyptHeritage.Domain.Entites;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Features.Reviews.Commands.AddReview
{
    public class AddReviewHandler : IRequestHandler<AddReviewCommand, bool>
    {
        private readonly IReviewRepository _reviewRepository;


        public AddReviewHandler(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }



        public async Task<bool> Handle(AddReviewCommand request, CancellationToken cancellationToken)
        {
           
            var review = new Review
            {
                UserId = request.UserId,
                PlaceId = request.PlaceId,
                Rating = request.Rating,
                Comment = request.Comment
            };

            await _reviewRepository.AddAsync(review);
            return true;
        }
    }
}

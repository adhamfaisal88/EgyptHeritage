using EgyptHeritage.Application.Abstractions.IRepositories;
using EgyptHeritage.Domain.Entites;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Features.Places.Queries.GetPlaceById
{
    public class GetPlaceByIdHandler : IRequestHandler<GetPlaceByIdQuery, Place?>
    {

        private readonly IPlaceRepository _placeRepository;



        public GetPlaceByIdHandler(IPlaceRepository placeRepository)
        {
            _placeRepository = placeRepository;
        }


        public async Task<Place?> Handle(GetPlaceByIdQuery request, CancellationToken cancellationToken)
        {
            return await _placeRepository.GetByIdAsync(request.Id);
        }
    }
}

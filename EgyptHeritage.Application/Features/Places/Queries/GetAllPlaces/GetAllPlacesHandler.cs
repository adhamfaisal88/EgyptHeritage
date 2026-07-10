using MediatR;
using EgyptHeritage.Domain.Entites;
using EgyptHeritage.Application.Abstractions.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Features.Places.Queries.GetAllPlaces
{
    public class GetAllPlacesHandler : IRequestHandler<GetAllPlacesQuery, IEnumerable<Place>>
    {

        private readonly IPlaceRepository _placeRepository;


        public GetAllPlacesHandler(IPlaceRepository placeRepository)
        {
            _placeRepository = placeRepository;
        }



        public async Task<IEnumerable<Place>> Handle(GetAllPlacesQuery request, CancellationToken cancellationToken)
        {
            return await _placeRepository.GetAllAsync();
        }
    }
}

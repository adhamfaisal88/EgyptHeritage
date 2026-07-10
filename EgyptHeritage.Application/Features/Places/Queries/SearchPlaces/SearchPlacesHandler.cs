using EgyptHeritage.Application.Abstractions.IRepositories;
using EgyptHeritage.Domain.Entites;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Features.Places.Queries.SearchPlaces
{
    public class SearchPlacesHandler : IRequestHandler<SearchPlacesQuery, IEnumerable<Place>>
    {
        private readonly IPlaceRepository _placeRepository;


        public SearchPlacesHandler(IPlaceRepository placeRepository)
        {
            _placeRepository = placeRepository;
        }



        public async Task<IEnumerable<Place>> Handle(SearchPlacesQuery request, CancellationToken cancellationToken)
        {
            return await _placeRepository.SearchAsync(request.Keyword);
        }
    }
}

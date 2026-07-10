using MediatR;
using EgyptHeritage.Domain.Entites;
using EgyptHeritage.Application.Abstractions.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Features.Audioes.Queries.GetAudioByPlaceId
{
    public class GetAudioByPlaceIdHandler : IRequestHandler<GetAudioByPlaceIdQuery, Audio?>
    {

        private readonly IAudioRepository _audioRepository;

        public GetAudioByPlaceIdHandler(IAudioRepository audioRepository)
        {
            _audioRepository = audioRepository;
        }


        public async Task<Audio?> Handle(GetAudioByPlaceIdQuery request, CancellationToken cancellationToken)
        {
            return await _audioRepository.GetByPlaceIdAsync(request.PlaceId);
        }
    }
}

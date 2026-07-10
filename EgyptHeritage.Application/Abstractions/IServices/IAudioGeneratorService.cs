using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Abstractions.IServices
{
    public interface IAudioGeneratorService
    {
        Task<string> GenerateAudioAsync(string script, string language);
    }
}

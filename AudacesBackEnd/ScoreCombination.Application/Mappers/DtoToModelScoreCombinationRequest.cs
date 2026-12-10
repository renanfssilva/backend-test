using Mapster;
using ScoreCombination.Application.Dtos;
using ScoreCombination.Domain.Entities;

namespace ScoreCombination.Application.Mappers
{
    public class DtoToModelScoreCombinationRequest : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ScoreCombinationRequestMap(config);
        }

        private static void ScoreCombinationRequestMap(TypeAdapterConfig config)
        {
            config.NewConfig<ScoreCombinationRequestDto, ScoreCombinationRequest>()
                .Map(dest => dest.Sequence, src => src.Sequence)
                .Map(dest => dest.Target, src => src.Target);
        }
    }
}

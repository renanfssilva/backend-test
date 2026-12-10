using Mapster;
using ScoreCombination.Application.Dtos;
using ScoreCombination.Domain.Entities;

namespace ScoreCombination.Application.Mappers
{
    public class ModelToDtoScoreCombinationRequest : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ScoreCombinationRequestDtoMap(config);
        }

        private static void ScoreCombinationRequestDtoMap(TypeAdapterConfig config)
        {
            config.NewConfig<ScoreCombinationRequest, ScoreCombinationRequestDto>()
                .Map(dest => dest.Sequence, src => src.Sequence)
                .Map(dest => dest.Target, src => src.Target);
        }
    }
}

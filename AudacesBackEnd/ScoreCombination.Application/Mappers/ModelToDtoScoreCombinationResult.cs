using Mapster;
using ScoreCombination.Application.Dtos;
using ScoreCombination.Domain.Entities;

namespace ScoreCombination.Application.Mappers
{
    public class ModelToDtoScoreCombinationResult : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ScoreCombinationResultDtoMap(config);
        }

        private static void ScoreCombinationResultDtoMap(TypeAdapterConfig config)
        {
            config.NewConfig<ScoreCombinationResult, ScoreCombinationResultDto>()
                .Map(dest => dest.Combination, src => src.Combination);
        }
    }
}

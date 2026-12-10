using Mapster;
using ScoreCombination.Application.Dtos;
using ScoreCombination.Domain.Entities;

namespace ScoreCombination.Application.Mappers
{
    public class DtoToModelScoreCombinationResult : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ScoreCombinationResultMap(config);
        }

        private static void ScoreCombinationResultMap(TypeAdapterConfig config)
        {
            config.NewConfig<ScoreCombinationResultDto, ScoreCombinationResult>()
                .Map(dest => dest.Combination, src => src.Combination);
        }
    }
}

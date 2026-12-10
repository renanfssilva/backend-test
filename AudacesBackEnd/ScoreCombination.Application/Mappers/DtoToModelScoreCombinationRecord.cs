using Mapster;
using ScoreCombination.Application.Dtos;
using ScoreCombination.Domain.Entities;

namespace ScoreCombination.Application.Mappers
{
    public class DtoToModelScoreCombinationRecord : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ScoreCombinationRecordMap(config);
        }

        private static void ScoreCombinationRecordMap(TypeAdapterConfig config)
        {
            config.NewConfig<ScoreCombinationRecordDto, ScoreCombinationRecord>()
                .Ignore(dest => dest.Id)
                .Map(dest => dest.Sequence, src => string.Join(',', src.Sequence))
                .Map(dest => dest.Target, src => src.Target)
                .Map(dest => dest.Combination, src => string.Join(',', src.Combination))
                .Map(dest => dest.Date, src => src.Date);
        }
    }
}

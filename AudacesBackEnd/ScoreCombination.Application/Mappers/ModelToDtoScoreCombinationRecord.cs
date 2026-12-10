using System;
using System.Linq;
using Mapster;
using ScoreCombination.Application.Dtos;
using ScoreCombination.Domain.Entities;

namespace ScoreCombination.Application.Mappers
{
    public class ModelToDtoScoreCombinationRecord : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ScoreCombinationRecordDtoMap(config);
        }

        private static void ScoreCombinationRecordDtoMap(TypeAdapterConfig config)
        {
            config.NewConfig<ScoreCombinationRecord, ScoreCombinationRecordDto>()
                .Map(dest => dest.Sequence, src => src.Sequence.Split(',', StringSplitOptions.TrimEntries).Select(long.Parse).ToList())
                .Map(dest => dest.Target, src => src.Target)
                .Map(dest => dest.Combination, src => src.Combination.Split(',', StringSplitOptions.TrimEntries).Select(long.Parse).ToList())
                .Map(dest => dest.Date, src => src.Date);
        }
    }
}

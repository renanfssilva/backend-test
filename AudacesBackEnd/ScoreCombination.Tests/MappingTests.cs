using System;
using System.Collections.Generic;
using Mapster;
using MapsterMapper;
using ScoreCombination.Application.Dtos;
using ScoreCombination.Application.Mappers;
using ScoreCombination.Domain.Entities;
using Xunit;

namespace ScoreCombination.Tests
{
    public class MappingTests
    {
        private readonly IMapper _mapper;

        public MappingTests()
        {
            var config = new TypeAdapterConfig();
            config.Scan(typeof(ModelToDtoScoreCombinationRecord).Assembly);
            config.Compile();
            _mapper = new Mapper(config);
        }

        [Fact]
        public void ShouldMapRecordToDtoSplittingSequenceAndCombination()
        {
            var date = new DateTime(2021, 3, 30);
            var record = new ScoreCombinationRecord { Id = 7, Sequence = "5, 20, 2, 1", Target = 47, Combination = "20,2", Date = date };

            var dto = _mapper.Map<ScoreCombinationRecordDto>(record);

            Assert.Equal(new List<long> { 5, 20, 2, 1 }, dto.Sequence);
            Assert.Equal(new List<long> { 20, 2 }, dto.Combination);
            Assert.Equal(47, dto.Target);
            Assert.Equal(date, dto.Date);
        }

        [Fact]
        public void ShouldMapRecordDtoToEntityJoiningSequenceAndCombination()
        {
            var dto = new ScoreCombinationRecordDto { Sequence = new List<long> { 5, 20 }, Target = 25, Combination = new List<long> { 5, 20 }, Date = DateTime.Today };

            var record = _mapper.Map<ScoreCombinationRecord>(dto);

            Assert.Equal(0, record.Id);
            Assert.Equal("5,20", record.Sequence);
            Assert.Equal("5,20", record.Combination);
            Assert.Equal(25, record.Target);
        }

        [Fact]
        public void ShouldMapRequestAndResultBothWays()
        {
            var request = _mapper.Map<ScoreCombinationRequest>(new ScoreCombinationRequestDto { Sequence = new List<long> { 1, 2 }, Target = 3 });
            Assert.Equal(new List<long> { 1, 2 }, request.Sequence);
            Assert.Equal(3, request.Target);

            var requestDto = _mapper.Map<ScoreCombinationRequestDto>(request);
            Assert.Equal(new List<long> { 1, 2 }, requestDto.Sequence);

            var result = _mapper.Map<ScoreCombinationResultDto>(new ScoreCombinationResult { Combination = new List<long> { 1, 2 } });
            Assert.Equal(new List<long> { 1, 2 }, result.Combination);

            var entity = _mapper.Map<ScoreCombinationResult>(result);
            Assert.Equal(new List<long> { 1, 2 }, entity.Combination);
        }
    }
}

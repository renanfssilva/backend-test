using Autofac;
using Mapster;
using MapsterMapper;
using ScoreCombination.Application;
using ScoreCombination.Application.Interfaces;
using ScoreCombination.Application.Mappers;
using ScoreCombination.Domain.Interfaces.Repositories;
using ScoreCombination.Domain.Interfaces.Services;
using ScoreCombination.Domain.Services;
using ScoreCombination.Infrastructure.Data.Repositories;

namespace ScoreCombination.Infrastructure.CrossCutting.IOC
{
    public class ConfigurationIoc
    {
        public static void Load(ContainerBuilder builder)
        {
            builder.RegisterType<ApplicationServiceRecord>().As<IApplicationServiceRecord>();
            builder.RegisterType<ServiceRecord>().As<IServiceRecord>();
            builder.RegisterType<RepositoryRecord>().As<IRepositoryRecord>();
            builder.Register(context => {
                var config = new TypeAdapterConfig();
                config.Apply(new DtoToModelScoreCombinationRecord());
                config.Apply(new DtoToModelScoreCombinationResult());
                config.Apply(new DtoToModelScoreCombinationRequest());
                config.Apply(new ModelToDtoScoreCombinationRecord());
                config.Apply(new ModelToDtoScoreCombinationResult());
                config.Apply(new ModelToDtoScoreCombinationRequest());
                return config;
            }).SingleInstance();

            builder.Register(context => new Mapper(context.Resolve<TypeAdapterConfig>())).As<IMapper>()
                .InstancePerLifetimeScope();
        }
    }
}

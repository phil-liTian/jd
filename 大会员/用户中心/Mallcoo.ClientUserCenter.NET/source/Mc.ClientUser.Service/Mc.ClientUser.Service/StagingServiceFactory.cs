using System;
using Mc.HF.Staging.Client.Services;
using MongoDB.Repository;

namespace Mc.HF.Staging.Client.Factories
{
    public class StagingServiceFactory
    {
        private static Lazy<IStagingService> LazyInstance = new Lazy<IStagingService>(() => new StagingServiceFactory().GetStagingService());
        public StagingServiceFactory()
        {
        }

        public static IStagingService Instance => LazyInstance.Value;


        private IStagingService GetStagingService() => RepositoryContainer.Resolve<IStagingService>();

    }
}

using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.ExportProviders
{
    public static class ExportProviderContainer
    {
        public static IExportProvider GetProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services,ExportTaskType type)
        {
            switch (type)
            {
                case ExportTaskType.OfflineOrder:
                    return ObjectFactory.GetInstance<OfflineOrderExportProvider>(_services);
                case ExportTaskType.OfflineRefund:
                    return ObjectFactory.GetInstance<OffLineRefundExportProvider>(_services);
                default: throw new NotImplementedException();
            }
        }
    }
}

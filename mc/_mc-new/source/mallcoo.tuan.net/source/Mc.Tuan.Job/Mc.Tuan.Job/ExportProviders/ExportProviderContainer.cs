using Mc.Tuan.Enum;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.Job.ExportProviders
{
    public static class ExportProviderContainer
    {
        public static IExportProvider GetProvider(ExportEnum type)
        {
            switch (type)
            {
                case ExportEnum.Order:
                    return GlobalAppContext.ServiceProvider.GetRequiredService<OrderExportProvider>();
                case ExportEnum.OrderItem:
                    return GlobalAppContext.ServiceProvider.GetRequiredService<OrderItemExportProvider>();
                case ExportEnum.RefundOrder:
                    return GlobalAppContext.ServiceProvider.GetRequiredService<RefundExportProvider>();
                case ExportEnum.GroupOrder:
                    return GlobalAppContext.ServiceProvider.GetRequiredService<GroupOrderExportProvider>();
                case ExportEnum.EnterpriseConfig:
                    return GlobalAppContext.ServiceProvider.GetRequiredService<EnterpriseConfigExportProvider>();
                case ExportEnum.TuanShareDetail:
                    return GlobalAppContext.ServiceProvider.GetRequiredService<ShareOrderExportProvider>();
                case ExportEnum.TuanList:
                    return GlobalAppContext.ServiceProvider.GetRequiredService<TuanListExportProvider>();
                default: throw new NotImplementedException();
            }
        }
    }
}

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Mc.ClientUser.ESRepository
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddESRepository(this IServiceCollection services)
        {
            services.TryAddScoped<UserRepo_ES>();
            services.TryAddScoped<MallCardRepo_ES>();
            services.TryAddScoped<AddMemberRepo_ES>();
            services.TryAddScoped<GradeRecordRepo_ES>();
            services.TryAddScoped<CsTicketBonusRepo_ES>();
            services.TryAddScoped<PosTicketBonusRepo_ES>();
            services.TryAddScoped<BonusHistoryUserRepo_ES>();
            services.TryAddScoped<ConsBonusHistoryRepo_ES>();
            services.TryAddScoped<ReturnBonusHistoryRepo_ES>();
            services.TryAddScoped<ConsumeBonusCheckRecordRepo_ES>();

            return services;
        }
    }
}

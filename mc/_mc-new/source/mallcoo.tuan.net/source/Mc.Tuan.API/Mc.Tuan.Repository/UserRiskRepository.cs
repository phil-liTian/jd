using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using Mc.Tuan.Util.Cache;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.Repository
{
    /// <summary>
    /// 用户风险等级的功能
    /// 本方法后面在想办法增加用户风险等级的功能，暂时只提供行或者不行
    /// </summary>
    [DependencyIoc(typeof(IUserRiskRepository))]
    public class UserRiskRepository : IUserRiskRepository
    {
        IDistributedCache distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();
        string riskFormat = "UserRisk:{0}:{1}";

        /// <summary>
        /// 查询用户会员等级是否满足
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public bool CheckUserRisk(long mallId, long userId, UserRiskLevel userRiskLevel)
        {
            string riskValue = distributedCache.Get(string.Format(riskFormat, mallId, userId));
            if (string.IsNullOrEmpty(riskValue))
            {
                return false;
            }

            int userRiskCache;
            if (int.TryParse(riskValue, out userRiskCache))
            {
                return userRiskCache >= (int)userRiskLevel;
            }
            return false;
        }

        /// <summary>
        /// 设置用户的风险等级
        /// 这个逻辑有很多的问题
        /// todo:这个逻辑不支持覆盖和提升等级
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="userRiskLevel"></param>
        public void SetUserRisk(long mallId, long userId, TimeSpan timeSpan, UserRiskLevel userRiskLevel = UserRiskLevel.Four)
        {
            distributedCache.Set(string.Format(riskFormat, mallId, userId), ((int)userRiskLevel).ToString(), timeSpan);
        }

    }
}

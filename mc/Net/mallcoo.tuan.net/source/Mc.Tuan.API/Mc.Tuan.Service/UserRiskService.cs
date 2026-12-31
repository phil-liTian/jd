using Mc.Tuan.Code;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.Service
{
    /// <summary>
    /// 用户风险服务
    /// </summary>
    [DependencyIoc(typeof(IUserRiskService))]
    public class UserRiskService : IUserRiskService
    {
        private IUserRiskRepository userRiskRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IUserRiskRepository>();

        public bool CheckUserRisk(long mallId, long userId, UserRiskLevel userRiskLevel)
        {
            return userRiskRepository.CheckUserRisk(mallId, userId, userRiskLevel);
        }

        /// <summary>
        /// 分析返回数据，目前只有一个目的，就是添加黑名单
        /// </summary>
        /// <param name="response"></param>
        public void AnalysisResponse(long mallId, long userId, int code)
        {
            if (code == (int)APIResponseCode.TuanNotStarted)
            {
                userRiskRepository.SetUserRisk(mallId, userId, TimeSpan.FromSeconds(600), UserRiskLevel.Four);
            }
        }
    }
}

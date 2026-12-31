using Mc.MemberPro.Entity;
using Mc.MemberPro.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.MP.Service
{
    /// <summary>
    /// 配置相关service
    /// </summary>
    public class ConfigService
    {
        #region Init
        /// <summary>
        /// 付费会员配置表仓储
        /// </summary>
        private readonly MemberPlusConfigRepo memberPlusConfigRep;

        public ConfigService(MemberPlusConfigRepo memberPlusConfigRepo)
        {
            this.memberPlusConfigRep = memberPlusConfigRepo;
        }
        #endregion

        #region 获取商场是否开启退款审核
        /// <summary>
        /// 获取商场是否开启退款审核
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<bool> IsRefundAudit(long mallID)
        {
            MemberPlusConfig config = await memberPlusConfigRep.GetByMall(mallID);
            if (config == null)
            {
                return false;
            }

            return config.IsRefundAudit;
        }
        #endregion
    }
}

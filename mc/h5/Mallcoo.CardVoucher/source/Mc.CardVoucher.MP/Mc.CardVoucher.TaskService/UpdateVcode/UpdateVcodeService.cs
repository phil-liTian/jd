using Mc.CardVoucher.MP.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService
{
    /// <summary>
    /// Vcode null update
    /// </summary>
    public class UpdateVcodeService
    {
        #region 初始化

        /// <summary>
        /// 卡券信息服务
        /// </summary>
        private static CardVoucherInfoService cviService = new CardVoucherInfoService();

        #endregion

        #region 启动

        /// <summary>
        /// 启动
        /// </summary>
        /// <returns></returns>
        public async Task Start()
        {
            try
            {
                await cviService.CouponVcodeUpdate().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Mallcoo.Extensions.NLogFactory.Instance.Info("UpdateVcodeService Error，Message：{0}", ex.ToString());
            }
        }

        #endregion
    }
}

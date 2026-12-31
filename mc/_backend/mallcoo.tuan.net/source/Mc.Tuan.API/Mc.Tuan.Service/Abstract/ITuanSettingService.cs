using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Service.Abstract
{
    /// <summary>
    /// 团购配置服务
    /// </summary>
    public interface ITuanSettingService
    {
        /// <summary>
        /// 查询团购配置
        /// </summary>
        /// <returns></returns>
        TuanSetting GetTuanSetting();
        /// <summary>
        /// 判断是否使用新支付流程
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        bool UseNewPay(long mallId);
    }
}

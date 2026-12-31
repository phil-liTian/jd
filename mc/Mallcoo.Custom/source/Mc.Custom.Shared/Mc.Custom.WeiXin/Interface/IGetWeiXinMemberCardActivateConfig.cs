using Mc.Custom.Entity.WeiXin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.WeiXin.Interface
{
    public interface IGetWeiXinMemberCardActivateConfig
    {
        /// <summary>
        /// 获取微信会员卡开卡字段配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<WeiXinMemberCardActivateConfig> GetWeiXinMemberCardActivateConfigAsync(long mallId);
    }
}

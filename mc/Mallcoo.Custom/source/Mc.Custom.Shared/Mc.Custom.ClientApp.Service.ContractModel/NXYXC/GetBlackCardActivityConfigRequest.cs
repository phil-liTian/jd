using Mc.ClientUser.Enum;
using Mc.Custom.Enum.YXC;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.NXYXC 
{
    /// <summary>
    /// 漕河泾 印象城  获取 黑卡活动配置
    /// </summary>
    public class GetBlackCardActivityConfigRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public string QRData { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID};uid:{UID}";
        }
    }

    public class BlackCardActivityConfigModel
    {
        /// <summary>
        /// 页面背景图片
        /// </summary>
        public string BGImage { get; set; }

        /// <summary>
        /// 当前会员卡名称（等级）
        /// </summary>
        public string CardTitle { get; set; }

        /// <summary>
        /// 会员卡等级
        /// </summary>
        public CardLevel CardLevel { get; set; }

        /// <summary>
        /// 领取状态 0:未领取 1:该二维码已被领取 2:当前用户领取该二维码 3;当前用户已有领取记录
        /// </summary>
        public int ReceiveStatus { get; set; }

        /// <summary>
        /// 活动状态 1:正常 -1：已过期   -2：已禁用   -3：已删除
        /// </summary>
        public int ActivityCode { get; set; }

    }



}

using Mc.ClientUser.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model
{
    /// <summary>
    /// 会员冻结/解冻消息发布订阅
    /// </summary>
    public class MQMallCardChangeStatus
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_Mobile) && _Mobile.StartsWith("Phone"))
                {
                    return "";
                }

                return _Mobile;
            }

            set { _Mobile = value; }
        }
        /// <summary>
        ///手机号
        /// </summary>
        private string _Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 第三方会员ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        ///状态（冻结/解冻状态）
        /// </summary>
        public Mall.Enum.Status UpdateStatus { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 冻结/解冻时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 操作人ID
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Updator { get; set; }
    }
}

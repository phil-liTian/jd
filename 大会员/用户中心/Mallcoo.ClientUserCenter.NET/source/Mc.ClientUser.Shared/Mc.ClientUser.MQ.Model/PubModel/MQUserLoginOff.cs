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
    /// 用户注销发布订阅
    /// </summary>
    public class MQUserLoginOff
    {
        /// <summary>
        /// 项目ID
        /// </summary>
        public long ProjectType { get; set; }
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
        /// 注销类型
        /// </summary>
        public UserLoginOffType LoginOffType { get; set; }
        /// <summary>
        /// 注销方式
        /// </summary>
        public UserLoginOffWays LoginOffWays { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
        /// <summary>
        /// 会员ID
        /// </summary>
        public long MallCardID { get; set; }
        /// <summary>
        /// 会员卡上外部ID
        /// </summary>
        public string MallCardRefID { get; set; }
        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string MallCardNo { get; set; }
        /// <summary>
        /// 注销时间
        /// </summary>
        public DateTime CreateTime { get; set; }

    }
}

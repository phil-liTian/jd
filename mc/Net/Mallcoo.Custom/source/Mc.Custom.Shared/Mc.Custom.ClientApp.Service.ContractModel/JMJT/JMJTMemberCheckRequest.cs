using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.JMJT
{
    public class JMJTMemberCheckRequest: BaseRequest
    {
        /// <summary>
        /// ID
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 业务类型
        /// </summary>
        public PQRBusinessType BusinessType { get; set; }

        /// <summary>
        /// 二维码使用场景ID（商场入口处；大厅；中庭等）
        /// </summary>
        public string SceneID { get; set; }
        /// <summary>
        /// 二维码使用场景（商场入口处；大厅；中庭等）
        /// </summary>
        public string Scene { get; set; }

        /// <summary>
        /// 系统自动生成（唯一，以PQR为前缀13位），用于获取微信Ticket  PQR+GUID
        /// </summary>
        public string PQRID { get; set; }
        /// <summary>
        /// 投放点、商家名称（商场入口处；大厅；中庭等）
        /// </summary>
        public string Location { get; set; }
        /// <summary>
        /// 投放点ID
        /// </summary>
        public long LocationID { get; set; }

        /// <summary>
        /// 活动类型（现有业务）
        /// </summary>
        public ActivityType? ActivityType { get; set; }
        /// <summary>
        /// 活动ID（现有业务）
        /// </summary>
        public long? ActivityID { get; set; }
        /// <summary>
        /// 活动名称（现有业务）
        /// </summary>
        public string ActivityName { get; set; }
        /// <summary>
        /// 活动内容（现有业务）
        /// </summary>
        public string ActivityContent { get; set; }
        /// <summary>
        /// 活动开始时间（现有业务）
        /// </summary>
        public DateTime? ActivityStartTime { get; set; }
        /// <summary>
        /// 活动结束（现有业务）
        /// </summary>
        public DateTime? ActivityEndTime { get; set; }

        /// <summary>
        ///用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        ///微信OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 是否是第一次关注
        /// </summary>
        public bool IsFirstTime { get; set; }

        /// <summary>
        ///关联MallCard表
        /// </summary>
        public long? MallCardID { get; set; }
        /// <summary>
        ///卡ID
        /// </summary>
        public string CardID { get; set; }
        /// <summary>
        ///卡No
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        ///商场
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 投放商家
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        public override string verify()
        {
            if (string.IsNullOrEmpty(OpenID))
            {
                return "openId不能为空！";
            }
            if (string.IsNullOrEmpty(Location))
            {
                return "投放点不能为空！";
            }
            return base.verify();
        }
    }
}

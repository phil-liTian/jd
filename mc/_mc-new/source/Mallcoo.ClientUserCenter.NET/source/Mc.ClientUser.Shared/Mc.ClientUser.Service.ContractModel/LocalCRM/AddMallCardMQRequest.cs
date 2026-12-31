using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel.LocalCRM
{
    public class AddMallCardMQRequest : RequestModel
    {
        /// <summary>
        ///// 商场id
        ///// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 卡类别代码 （线下crm卡样ID）
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 线下CRM会员关联ID
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 卡级Level
        /// </summary>
        public CardLevel CardLevel { get; set; }

        /// <summary>
        /// 积分(当前拥有的)
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///数据来源
        /// </summary>
        public DataSource? DataSource { get; set; }
        /// <summary>
        /// 用户资料
        /// </summary>
        public UserInfoModel UserInfo { get; set; }

        /// <summary>
        /// 是否会籍项目，1代表是，其他代表不是
        /// </summary>
        public int? HjProject { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.UnionPay
{
    public class PayMemberModifyModel
    {
        /// <summary>
        /// 用户openId 必填
        /// </summary>
        public string OpenId { get; set; }
        /// <summary>
        /// 渠道类型 必填
        /// </summary>
        public string ChannelType { get; set; }
        /// <summary>
        /// 商户识别码 必填
        /// </summary>
        public string MctCode { get; set; }
        /// <summary>
        /// 卡模板编码 必填
        /// </summary>
        public string MbrSysCode { get; set; }
        /// <summary>
        /// 会员卡号 必填 
        /// </summary>
        public string MbrCardNo { get; set; }
        /// <summary>
        /// 开卡时间 必填
        /// </summary>
        public string OpenDate { get; set; }

        //使用默认即可，不操作
        /// <summary>
        /// 有效期
        /// </summary>
        public string ValidDate { get; set; } = "2038-01-19 03:14:07";


        /// <summary>
        /// 等级
        /// </summary>
        public string Level { get; set; }
        /// <summary>
        /// 积分全量值
        /// </summary>
        public string Bonus { get; set; }
        /// <summary>
        /// 积分变动值
        /// </summary>
        public string AddBonus { get; set; }
        /// <summary>
        /// 余额全量值
        /// </summary>
        public string Balance { get; set; }
        /// <summary>
        /// 余额变动值
        /// </summary>
        public string AddBalance { get; set; }
        /// <summary>
        /// 自定义类型一的最新数值
        /// </summary>
        public string CustomFieldValue1 { get; set; }
        /// <summary>
        /// 自定义类型二的最新数值
        /// </summary>
        public string CustomFieldValue2 { get; set; }
        /// <summary>
        /// 自定义类型三的最新数值
        /// </summary>
        public string CustomFieldValue3 { get; set; }
    }
}

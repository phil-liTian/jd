using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.WeiXin.ContractModels
{
    public class WeiXinMemberCardActivateRequest
    {
        /// <summary>
        /// 会员卡编号
        /// </summary>
        public string membership_number { get; set; }
        /// <summary>
        /// 领取会员卡用户获得的code
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 卡券ID,自定义code卡券必填
        /// </summary>
        public string card_id { get; set; }
        /// <summary>
        /// 商家自定义会员卡背景图
        /// </summary>
        public string background_pic_url { get; set; }
        /// <summary>
        /// 激活后的有效起始时间
        /// </summary>
        public uint? activate_begin_time { get; set; }
        /// <summary>
        /// 激活后的有效截至时间
        /// </summary>
        public uint? activate_end_time { get; set; }
        /// <summary>
        /// 初始积分，不填为0。
        /// </summary>
        public int? init_bonus { get; set; }
        /// <summary>
        /// 积分同步说明。
        /// </summary>
        public string init_bonus_record { get; set; }
        /// <summary>
        /// 初始余额，不填为0。
        /// </summary>
        public int? init_balance { get; set; }
        public string init_custom_field_value1 { get; set; }
        public string init_custom_field_value2 { get; set; }
        public string init_custom_field_value3 { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WeiXin
{
    public class WeiXinMemberCardConfigModel
    {
        public long MallID { get; set; }
        /// <summary>
        /// 会员卡ID
        /// </summary>
        public string card_id { get; set; }
        /// <summary>
        /// 开卡组件url
        /// </summary>
        public string url { get; set; }
        /// <summary>
        /// 会员卡默认卡样
        /// </summary>
        public string background_pic_url { get; set; }
        /// <summary>
        /// 各卡等级的会员卡卡样
        /// </summary>
        public Dictionary<long, string> background_pic_urls { get; set; }
        /// <summary>
        /// 是否支持积分
        /// </summary>
        public bool supply_bonus { get; set; }
        /// <summary>
        /// 信息栏显示等级
        /// </summary>
        public bool custom_field_level { get; set; }
    }
}

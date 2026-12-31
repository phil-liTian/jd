using Mc.Custom.Entity.HJ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HJ
{
    public class HJComponentsConfigModel
    {
        public long ID { get; set; }
        public List<ContentModel> WeekGoodChoiceList { get; set; }

        /// <summary>
        /// 个人中心-会员活动
        /// </summary>
        public List<ContentModel> MemberActivityList { get; set; }
        /// <summary>
        /// 首页定制-荟聚服务
        /// </summary>
        public List<ContentModel> HJServiceList{ get; set; }
        public long MallId { get; set; }

    }
}

using Mc.Custom.Enum.JMJT;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.ParkMall
{
    public class ShareItConfigResponse
    {

        /// <summary>
        /// 海报标题
        /// </summary>
        public string PosterTitle { get; set; }
        /// <summary>
        /// 海报图片
        /// </summary>
        public string PosterImg { get; set; }
        /// <summary>
        /// 分享标题
        /// </summary>
        public string ShareItTitle { get; set; }
        /// <summary>
        /// 分享图片
        /// </summary>
        public string ShareItImg { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime Begin { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime End { get; set; }

        /// <summary>
        /// 活动状态
        /// </summary>
        public ActivityStatus status
        {
            get
            {
                DateTime now = DateTime.Now;
                if (now < Begin)
                {
                    return ActivityStatus.未开始;
                }
                if (now >= Begin && now < End)
                {
                    return ActivityStatus.进行中;
                }
                if (now >= End)
                {
                    return ActivityStatus.已结束;
                }
                return ActivityStatus.None;
            }
        }
    }
}

using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class APPAdvertisementModel : RequestModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// APP广告名称
        /// </summary>
        public string AdvertisementName { get; set; }

        /// <summary>
        /// 广告类型
        /// </summary>
        public AdvertisementType AdvertisementType { get; set; }

        /// <summary>
        /// 上线时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 下线时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 动画效果
        /// </summary>
        public AnimationEffectsType AnimationEffects { get; set; }
        
        /// <summary>
        /// 跳转地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 广告图
        /// </summary>
        public string AdvertisementPhoto { get; set; }

        /// <summary>
        /// 背景图片
        /// </summary>
        public string BGColor { get; set; }
    }

    public class GetAPPAdvertisementRequest : RequestModel
    {
        public long MallID { get; set; }

        public long AppID { get; set; }
    }

    public class APPAdvertisementResponse : ResponseModel<APPAdvertisementModel>
    {

    }
}

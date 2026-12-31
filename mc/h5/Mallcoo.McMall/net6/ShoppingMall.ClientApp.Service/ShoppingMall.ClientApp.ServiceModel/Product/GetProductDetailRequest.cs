using Raven.Rpc.IContractModel;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Product
{

    /// <summary>
    /// 获取商品详情接口
    /// </summary>
    public class GetProductDetailRequest : UserLocalModel
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 秒杀活动ID
        /// </summary>
        public long SeckillID { get; set; } = 0;

        /// <summary>
        /// 商品规格值ID集合
        /// </summary>
        public string PropertyValueIds { get; set; } = null;
    
        /// <summary>
        /// 是否支持秒杀活动
        /// </summary>
        public bool SupportSeckill { get; set; }=false;

        /// <summary>
        /// 是否支持拼团活动
        /// </summary>
        public bool SupportGA { get; set; }=false;

        /// <summary>
        /// 拼团活动ID
        /// </summary>
        public long GaID { get; set; } = 0;

        /// <summary>
        /// 拼团订单ID
        /// </summary>
        public long GOrderID { get; set; } = 0;

        /// <summary>
        /// 来源
        /// </summary>
        public DeliveryChannelType platform = 0;

        /// <summary>
        /// 版本号 2.0开始
        /// </summary>
        public int Version { get; set; } = 2;
    }

    public class UserLocalModel : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户地址
        /// </summary>
        public long UserAddressID { get; set; }

        /// <summary>
        /// 所属省份名称
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所属城市名称
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所属街区名称
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// 所属乡镇、街道名称
        /// </summary>
        public string Town { get; set; }
    }
}

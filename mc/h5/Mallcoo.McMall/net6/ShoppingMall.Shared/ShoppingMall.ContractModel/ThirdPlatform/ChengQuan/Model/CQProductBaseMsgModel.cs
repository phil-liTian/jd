using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Model
{
    /// <summary>
    /// 商品基础信息/价格变更消息实体
    /// </summary>
    public class CQProductBaseMsgModel
    {
        /// <summary>
        /// 商品sku
        /// </summary>
        public long SkuId { get; set; }

        /// <summary>
        /// 商品类型
        /// </summary>
        public int Type { get; set; }

        public CQProductBaseMsgModel()
        {
        }

        public CQProductBaseMsgModel(long skuId, int type)
        {
            SkuId = skuId;
            Type = type;
        }
    }
}

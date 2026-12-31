using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Model
{
    public class CQProductStateMsgModel:CQProductBaseMsgModel
    {
        /// <summary>
        /// 上下架状态 10 上架 20 下架
        /// </summary>
        public int SkuState { get; set; }

        public CQProductStateMsgModel()
        {
        }

        public CQProductStateMsgModel(long skuId, int type,int skuState)
        {
            SkuState = skuState;
            SkuId = skuId;
            Type = type;
        }
    }
}

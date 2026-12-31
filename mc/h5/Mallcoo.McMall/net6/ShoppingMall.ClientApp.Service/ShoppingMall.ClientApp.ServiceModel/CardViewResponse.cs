using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 查看卡信息用DTO
    /// </summary>
    public class CardViewResponse
    {
        public List<CardViewSModel> CardViewSModelList { get; set; }
    }

    /// <summary>
    /// 查看卡信息接口返回数据实体
    /// </summary>
    public class CardViewSModel
    {
        /// <summary>
        /// 卡面号
        /// </summary>
        public string CardFaceNo { get; set; }

        /// <summary>
        /// 发行面值
        /// </summary>
        public long ParValue { get; set; }
    }
}

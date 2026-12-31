using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XHJ
{
    public class IapmGiftResponse : ResponseModel<List<IapmGiftModel>>
    {
        public IapmGiftResponse()
        {
            Data = new List<IapmGiftModel>();
            Code = 1;
        }
    }

    /// <summary>
    /// 商品列表
    /// </summary>
    public class IapmGiftModel
    {
        /// <summary>
        /// 商品id
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 商品名
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 商品封面
        /// </summary>
        public string cover_url { get; set; }
        /// <summary>
        /// 商品价格
        /// </summary>
        public string price { get; set; }
        /// <summary>
        /// 下架倒计时
        /// </summary>
        public string count_down { get; set; }
        /// <summary>
        /// 商品详情购买页在小程序的页面路径
        /// </summary>
        public string url { get; set; }
        /// <summary>
        /// 是否秒杀商品:1=是,0=否
        /// </summary>
        public int is_kill_goods { get; set; }
        /// <summary>
        /// 商品创建时间
        /// </summary>
        public string created_at { get; set; }
        /// <summary>
        /// 商品更新时间
        /// </summary>
        public string updated_at { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string AppID { get; set; }
    }

    public class IapmGiftRequest : BaseMallIdRequest
    {
        public string PageIndex { get; set; }
        public string PageSize { get; set; }
    }

}

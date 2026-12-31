using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Request
{
    /// <summary>
    /// 获取商品列表
    /// </summary>
    public class GetProductListRequest:BaseRequest
    {
        /// <summary>
        /// 第几页
        /// </summary>
        public int page { get; set; }
        
        /// <summary>
        /// 每页数量
        /// </summary>
        public int list_rows { get; set; }

        /// <summary>
        /// 商品id
        /// </summary>
        public string supply_goods_id { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string goods_name { get; set; }

        ///// <summary>
        ///// 是否分销过(即调用过商品详情接口)，大于0搜索，不传或者为0不搜索
        ///// 默认为0 
        ///// </summary>
        //public int is_distribution { get; set; }

        ///// <summary>
        ///// 上架开始时间搜索(单位时间戳，秒)
        ///// </summary>
        //public string start_time { get; set; }

        ///// <summary>
        ///// 上架结束时间搜索(单位时间戳，秒)
        ///// </summary>
        //public string end_time { get; set; }

        ///// <summary>
        ///// 城市搜索，多个以英文逗号分隔
        ///// </summary>
        //public string city { get; set; }

        public GetProductListRequest() {
            this.page = 1;
            this.list_rows = 20;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.WxMini.Response
{

    /// <summary>
    /// 查询运单轨迹
    /// </summary>
    public class ExpressPathGetModel: BaseResponse
    {

        /// <summary>
        /// 用户openid
        /// </summary>
        public string openid { get; set; }

        /// <summary>
        ///快递公司 ID
        /// </summary>
        public string delivery_id { get; set; }

        /// <summary>
        ///运单 ID
        /// </summary>
        public string waybill_id { get; set; }

        /// <summary>
        /// 	轨迹节点数量
        /// </summary>
        public int path_item_num { get; set; }

        /// <summary>
        /// 轨迹节点列表
        /// </summary>
        public List<PathItem> path_item_list { get; set; }

        /// <summary>
        ///  状态 2 已取消
        /// </summary>
        public int waybill_id_status { get; set; }
    }


    /// <summary>
    /// 轨迹节点列表
    /// </summary>
    public class PathItem
    {

        /// <summary>
        /// 轨迹节点 Unix 时间戳
        /// </summary>
        public long action_time { get; set; }

        /// <summary>
        /// 轨迹节点类型
        /// </summary>
        public long action_type { get; set; }

        /// <summary>
        /// 轨迹节点详情
        /// </summary>
        public string action_msg { get; set; }
    }

}

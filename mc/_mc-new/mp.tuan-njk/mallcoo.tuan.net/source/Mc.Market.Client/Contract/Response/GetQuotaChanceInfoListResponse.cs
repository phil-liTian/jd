using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Market.Client.Contract.Response
{

    /// <summary>
    /// 获取全局限量购机会型活动返回结果
    /// </summary>
    public class GetQuotaChanceInfoListResponse
    {

       public List<GetQuotaChanceInfoListModel> activityList { get; set; }

        public long totalSize { get; set; }

    }


    public class GetQuotaChanceInfoListModel
    {
        /// <summary>
        /// 团购ID
        /// </summary>
        public long id { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long mallId { get; set; }

        /// <summary>
        /// 活动分类
        /// </summary>
        public int type { get; set; }
        /// <summary>
        /// 标签名称
        /// </summary>
        public string tagName { get; set; }
        /// <summary>
        /// 参加活动商品数量
        /// </summary>
        public int goodsNumber { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public string createTime { get; set; }
    }

}

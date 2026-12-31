using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class DeliverTemplateSearch
    {
        /// <summary>
        /// 运费模板名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 省
        /// </summary>
        public int Shen { get; set; }

        /// <summary>
        /// 市
        /// </summary>
        public int Shi { get; set; }

        /// <summary>
        /// 区
        /// </summary>
        public int Qu { get; set; }

        /// <summary>
        /// 发货时间
        /// </summary>
        public int SendTime { get; set; }


        /// <summary>
        /// 是否包邮
        /// </summary>
        public int BaoYou { get; set; }

        /// <summary>
        /// 运费模板状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 关键字
        /// </summary>
        public string KeyWords { get; set; }

        /// <summary>
        /// 层级类别
        /// </summary>
        public TierType TierType { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 分页大小
        /// </summary>
        public int PageSize { get; set; }

        public long ShopId { get; set; }

        public long MallID { get; set; }

        public long GroupID { get; set; }

        public DeliverTemplateSearch()
        {
            this.PageSize = 10;
        }
    }
}

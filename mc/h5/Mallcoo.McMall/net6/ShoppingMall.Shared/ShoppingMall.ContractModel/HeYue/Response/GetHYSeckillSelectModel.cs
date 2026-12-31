using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.HeYue.Response
{
    /// <summary>
    /// 获取下拉选择数据
    /// </summary>
    public class GetHYSeckillSelectModel
    {
        /// <summary>
        /// 活动Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public long Sort { get; set; }
    }
}

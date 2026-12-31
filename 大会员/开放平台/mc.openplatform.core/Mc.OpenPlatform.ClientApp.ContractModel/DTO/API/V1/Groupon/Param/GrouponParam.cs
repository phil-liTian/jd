using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/****************************************************************

*   作者：景江涛
*   创建时间：2018/3/27 15:41:25
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Groupon.Param
{
   public class GrouponParam
    {
      
        /// <summary>
        /// 团购类型(1.普通； 2.拼团；3.秒杀)
        /// </summary>
        public int? TuanType { get; set; }

        /// <summary>
        /// 分类编号
        /// </summary>
        public long ? CategoryID { get; set; }

        /// <summary>
        /// pageIndex
        /// </summary>
        public int? PageIndex { get; set; }
        /// <summary>
        /// pageSize
        /// </summary>
        public int? PageSize { get; set; }
        /// <summary>
        /// 构造参数
        /// </summary>
        public GrouponParam()
        {
            PageIndex = 0;
            PageSize = 10;
        }

    }
}

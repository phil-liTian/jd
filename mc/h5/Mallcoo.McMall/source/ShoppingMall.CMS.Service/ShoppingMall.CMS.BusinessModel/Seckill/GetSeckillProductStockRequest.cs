using ShoppingMall.Enum.PutInProduct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class GetSeckillProductStockRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }


        /// <summary>
        /// 投放Id集合
        /// </summary>
        public List<long> PutInIds { get; set; }

        /// <summary>
        /// 投放类型
        /// </summary>
        public PutTypeEnum PutType { get; set; }

        /// <summary>
        /// 数据验证
        /// </summary>
        public void Verify()
        {
            if (MallId == 0)
            {
                throw new Exception("商场Id 必填");
            }
            if ( (PutInIds == null || PutInIds.Count == 0))
            {
                throw new Exception("PutInIds参数需任填一个");
            }
            if (PutType == 0)
            {
                throw new Exception("PutType 必填");
            }
        }
    }
}

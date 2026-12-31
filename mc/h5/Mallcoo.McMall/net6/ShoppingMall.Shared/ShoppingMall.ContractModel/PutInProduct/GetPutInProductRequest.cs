using ShoppingMall.Enum.PutInProduct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.PutInProduct
{
    /// <summary>
    /// 获取库存投放记录 request
    /// </summary>
    public class GetPutInProductRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        ///  第三方id 如秒杀活动Id
        /// </summary>
        public string ThirdID { get; set; }

        /// <summary>
        /// 投放Id集合
        /// </summary>
        public List<long> PutInIds { get; set; }

        /// <summary>
        /// 投放类型
        /// </summary>
        public int PutType { get; set; }

        /// <summary>
        /// 数据验证
        /// </summary>
        public void Verify() {
            if (MallId == 0) {
                throw new Exception("商场Id 必填");
            }
            if (string.IsNullOrEmpty(ThirdID) && (PutInIds==null|| PutInIds.Count == 0)) {
                throw new Exception("ThirdID或PutInIds参数需任填一个");
            }
            if (PutType==0)
            {
                throw new Exception("PutType 必填");
            }
        }
    }
}

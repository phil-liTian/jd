using ShoppingMall.Enum;
using ShoppingMall.Enum.PutInProduct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel
{
    /// <summary>
    /// 投放接口请求参数
    /// </summary>
    public class PutInProductRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 第三方id 如秒杀活动Id
        /// </summary>
        public string ThirdID { get; set; }
        /// <summary>
        /// 第三方名称 如秒杀活动名称
        /// </summary>
        public string ThirdName { get; set; }

        /// <summary>
        /// 投放类型
        /// </summary>
        public int PutType { get; set; }

        /// <summary>
        /// 添加独立库存的商品
        /// </summary>
        public IEnumerable<AddItem> AddCollection { get; set; }
        /// <summary>
        /// 更新独立库存的商品
        /// </summary>
        public IEnumerable<UpdateItem> UpdCollection { get; set; }
        /// <summary>
        /// 需要删除还回去的库存
        /// </summary>
        public IEnumerable<DeleteItem> DelCollection { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OperateTime { get; set; }
        /// <summary>
        /// 操作人Id
        /// </summary>
        public long OperaterID { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Operater { get; set; }

        /// <summary>
        /// 基础数据校验
        /// </summary>
        public void Verification() {
            if (MallID == 0) {
                throw new Exception("商场Id必填");
            }
            if (string.IsNullOrEmpty(ThirdID)) {
                throw new Exception("活动ID必填");
            }
            if (PutType == (int)PutTypeEnum.None) {
                throw new Exception(" 投放类型必填");
            }
            if ((AddCollection == null || AddCollection.Count() == 0) && (UpdCollection == null || UpdCollection.Count() == 0) && (DelCollection == null || DelCollection.Count() == 0)) {
                throw new Exception("请传入需要处理的商品");
            }
            if (UpdCollection != null && UpdCollection.Count() > 0) {
                UpdCollection = UpdCollection.Where(o => o.Stock != 0);
            }
        }
    }
    /// <summary>
    /// 基础数据
    /// </summary>
    public  class BaseItem
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }
        /// <summary>
        /// 商品prduct_spec表id
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// 活动子项ID
        /// </summary>
        public string ChildItemId { get; set; }
        /// <summary>
        /// 库存
        /// </summary>
        public long Stock { get; set; }
    }

    /// <summary>
    /// 添加独立库存的商品
    /// </summary>
    public class AddItem : BaseItem
    {
        /// <summary>
        /// 商品的来源
        /// </summary>
        public ProductSource ProductSource { get; set; }
    }
    /// <summary>
    /// 更新独立库存的商品
    /// </summary>
    public class UpdateItem : BaseItem
    {
        /// <summary>
        /// 新增或者减少的库存
        /// </summary>
       // public long Stock { get; set; }

    }

    /// <summary>
    /// 需要删除还回去的库存
    /// </summary>
    public class DeleteItem : BaseItem
    {
        /// <summary>
        /// 需要还的库存
        /// </summary>
        //public long Stock { get; set; }
    }
}

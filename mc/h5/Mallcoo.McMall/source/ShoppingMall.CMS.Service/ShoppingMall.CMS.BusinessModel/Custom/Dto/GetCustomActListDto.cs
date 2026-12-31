using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Dto
{
    /// <summary>
    /// 获取定制商品活动列表
    /// </summary>
    public class GetCustomActListDto
    {
        /// <summary>
        /// 关联活动Id
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public ActTypeEnum ActType { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 订单笔数
        /// </summary>
        public int OrderNumber { get; set; }

        /// <summary>
        /// 总交易额
        /// </summary>
        public double OrderAmount { get; set; }

        /// <summary>
        /// 是否上线
        /// </summary>
        public bool IsOnline { get; set; }


        /// <summary>
        /// 生产车间
        /// </summary>
        public WorkShopEnum WorkShopType { get; set; }


        private string _WorkShopTypeDesc { get; set; }

        /// <summary>
        /// 生产车间描述
        /// </summary>
        public string WorkShopTypeDesc {
            get
            {
                if (this.WorkShopType!=0)
                {
                    return this.WorkShopType.GetDescription();
                }
                return "";
            }
            set
            {
                _WorkShopTypeDesc = value;
            }

        }
    }
}

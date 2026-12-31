using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YiJia.Tenant.Enum;

namespace YiJia.Tenant.ContractModel
{
    public class ShopSalesRequest : BaseShopRequest
    {
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 开始时间-对比
        /// </summary>
        public DateTime? CompareStartTime { get; set; }
        /// <summary>
        /// 结束时间-对比
        /// </summary>
        public DateTime? CompareEndTime { get; set; }
    }

    public class ShopContractRequest : BaseShopRequest
    {
        /// <summary>
        /// 到期时间
        /// </summary>
        public DateTime? ExpireStartTime { get; set; }


        /// <summary>
        /// 到期时间
        /// </summary>
        public DateTime? ExpireEndTime { get; set; }
    }

    public class BaseShopRequest : RequestModel {
        public long MallID { get; set; } = 0;
        /// <summary>
        /// 楼层名称
        /// </summary>
        public string FloorName { get; set; }
        /// <summary>
        /// 一级业态
        /// </summary>
        public string FirstCategory { get; set; }
        /// <summary>
        /// 二级业态
        /// </summary>
        public string SecondCategory { get; set; }
        /// <summary>
        /// 三级业态
        /// </summary>
        public List<string> ThirdCategorys { get; set; }

        /// <summary>
        /// 商户
        /// </summary>
        public List<ShopItemModel> Shops { get; set; }

        /// <summary>
        /// 同比 环比等
        /// </summary>
        public ContrastType ContrastType { get; set; } = ContrastType.nocontrast;
    }


    public class ShopDefendRequest : ShopContractRequest {
        /// <summary>
        /// 店铺名称
        /// </summary>
        public string ShopName { get; set; }
    }

    public class ShopDefendPageRequest : ShopDefendRequest
    {
        /// <summary>
        /// 页码 从1开始 为0不分页
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 数量
        /// </summary>
        public int PageSize { get; set; } = 5;
    }

    public class UpdateShopRequest : RequestModel
    {
        public int ID { get; set; }

        /// <summary>
        /// 启用日期
        /// </summary>
        public string EfftiveDate { get; set; }

        /// <summary>
        /// 到期日期
        /// </summary>
        public string ExpiredDate { get; set; }
    }
}

using Mc.Mall.Service.ContractModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{

    #region 拼团订单列表

    public class GroupOrderSearch
    {
        /// <summary>
        /// 集团Id
        /// </summary>
        public long GroupID { get; set; }   

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 拼团活动名称
        /// </summary>
        public string GroupActivityName { get; set; }

        /// <summary>
        /// 开团时间开始 - GroupOrder.CreateTime < thisTime
        /// </summary>
        public DateTime? CreateTimeStart { get; set; }

        /// <summary>
        /// 开团时间截止 - GroupOrder.CreateTime > thisTime
        /// </summary>
        public DateTime? CreateTimeEnd { get; set; }

        /// <summary>
        /// 成团时间开始- GroupOrderStatus=GroupOrderStatus.Success && GroupOrder.UpdateTime < thisTime
        /// </summary>
        public DateTime? CompleteTimeStart { get; set; }

        /// <summary>
        ///  成团时间开始- GroupOrderStatus=GroupOrderStatus.Success && GroupOrder.UpdateTime > thiisTime
        /// </summary>
        public DateTime? CompleteTimeEnd { get; set; }

        /// <summary>
        /// 团长名称
        /// </summary>
        public string LeaderName { get; set; }

        /// <summary>
        /// 团长手机号
        /// </summary>
        public string LeaderMobile { get; set; }

        /// <summary>
        /// 是否开启团长优惠 (0| 全部 1|有 2|没有)
        /// </summary>
        public int IsParentDiscount { get; set; }

        /// <summary>
        /// 拼团类型 普通团 | 阶梯团
        /// </summary>
        public GAType? GAType { get; set; }

        /// <summary>
        /// 拼团订单状态
        /// </summary>
        public GroupOrderStatus? GroupOrderStatus { get; set; }

        /// <summary>
        /// 完成类型
        /// </summary>
        public CompleteType? CompleteType { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }


        /// <summary>
        /// 拼单编号
        /// </summary>
        public string GroupOrderNo { get; set; }

        public GroupOrderSearch()
        {
            this.PageIndex = 1;
            this.PageSize = 10;
        }
    }

    public class GroupOrderDomain
    {
        /// <summary>
        /// 拼团订单集合
        /// </summary>
        public List<GroupOrder> GroupOrders { get; set; }

        /// <summary>
        /// 商场商户信息集合
        /// </summary>
        public List<ShopInfoModel> Shops { get; set; }

        /// <summary>
        /// 拼团订单总数量，用于分页
        /// </summary>
        public long OrderCount { get; set; }

        public GroupOrderDomain()
        {
            this.GroupOrders = new List<GroupOrder>();
            this.Shops = new List<ShopInfoModel>();
        }
    }

    #endregion


}

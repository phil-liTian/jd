using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    public class ExpressList
    {
        public ExpressSModel ExpressInfo { get; set; }
        public List<ExpressFollowSModel> ExpressFollowList { get; set; }
        public List<ExpressSModel> ExpressInfoList { get; set; }
        
    }

    /// <summary>
    /// 物流信息
    /// </summary>
    public class ExpressSModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        #region 商场 及 商家
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商家ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }
        #endregion

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 快递公司编号
        /// </summary>
        public string CompanyCode { get; set; }
        /// <summary>
        /// 快递公司名称
        /// </summary>
        public string CompanyName { get; set; }
        /// <summary>
        /// 快递单号
        /// </summary>
        public string ExpressNumber { get; set; }
        /// <summary>
        /// 快递单当前的状态
        /// </summary>
        public ExpressCurrentStatus CurrentStatus { get; set; }
        ///// <summary>
        ///// 快递单当前的状态名称 在途；揽件；疑难；签收；
        ///// </summary>
        //public string StateName { get; set; }
        /// <summary>
        /// 接口返回消息
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// 查询结果状态
        /// </summary>
        public ExpressCheckStatus CheckStatus { get; set; }
        /// <summary>
        /// 失败次数，该单据创建时间推后30天内失败的次数
        /// </summary>
        public int ErrorNumber { get; set; }
        /// <summary>
        /// 发货地
        /// </summary>
        public string AddressFrom { get; set; }
        /// <summary>
        /// 收货地
        /// </summary>
        public string AddressTo { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

    }

    /// <summary>
    /// 物流明细
    /// </summary>
    public class ExpressFollowSModel {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 快递主表ID
        /// </summary>
        public long ExpressID { get; set; }

        /// <summary>
        /// 快递公司编号
        /// </summary>
        public string CompanyCode { get; set; }

        /// <summary>
        /// 快递公司名称
        /// </summary>
        public string CompanyName { get; set; }
        /// <summary>
        /// 快递单号
        /// </summary>
        public string ExpressNumber { get; set; }

        /// <summary>
        /// 每条跟踪信息的时间
        /// </summary>
        public DateTime FollowTime { get; set; }

        /// <summary>
        /// 每条跟综信息的描述
        /// </summary>
        public string ExpressContext { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}

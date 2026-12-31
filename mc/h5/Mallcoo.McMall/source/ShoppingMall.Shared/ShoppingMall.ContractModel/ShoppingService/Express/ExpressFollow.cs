using Raven.Rpc.IContractModel;
using ShoppingMall.ContractModel.ShoppingService.Order;
using ShoppingMall.Enum.Express;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ShoppingService.Express
{
    /// <summary>
    /// 获取物流信息请求Request
    /// </summary>
    public class ExpressFollowRequest : RequestModel
    {
        /// <summary>
        /// 订单ID 主要是积分商城使用
        /// </summary>
        public long OrderId { get; set; }

        /// <summary>
        /// 退单订单ID 主要是积分商城使用
        /// </summary>
        public long ReturnOrderId { get; set; }

        /// <summary>
        /// 物流记录Id
        /// </summary>
        public long ExpressId { get; set; }

        /// <summary>
        /// 业务来源
        /// </summary>
        public SourceType SourceType { get; set; }

        /// <summary>
        /// 物流公司Code
        /// </summary>
        public string ExpressCompanyCode { get; set; }
        /// <summary>
        /// 物流单号
        /// </summary>
        public string ExpressNumber { get; set; }

        public ExpressFollowRequest() {
            SourceType = SourceType.Shopping;
        }

    }



    /// <summary>
    ///  获取物流信息请求Request
    /// </summary>
    public class ExpressFollowResponse
    {
        
       
        /// <summary>
        /// 默认显示第一个快递单号的 每条跟综信息的描述集合
        /// </summary>
        public List<ExpressFollowInfo> ExpressFollows { get; set; }

       /// <summary>
       ///  多个快递单号的情况下 
       /// </summary>
        public List<ExpressInfo> ExpressList {get;set;}
    }


    


    /// <summary>
    /// 物理记录集合
    /// </summary>
    public class ExpressInfo {
        /// <summary>
        /// 物流记录Id
        /// </summary>
        public long ExpressId { get; set; }

        /// <summary>
        /// 物流公司
        /// </summary>
        public string ExpressCompony { get; set; }

        /// <summary>
        /// 物流公司Code
        /// </summary>
        public string ExpressComponyCode { get; set; }
        /// <summary>
        /// 物流单号
        /// </summary>
        public string ExpressNumber { get; set; }
    }

    /// <summary>
    /// 每条跟综信息的描述
    /// </summary>
    public class ExpressFollowInfo
    {
        /// <summary>
        /// 更新时间 yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string FollowTime { get; set; }
        /// <summary>
        /// 每条跟综信息的描述
        /// </summary>
        public string ExpressConetext { get; set; }
    }
}

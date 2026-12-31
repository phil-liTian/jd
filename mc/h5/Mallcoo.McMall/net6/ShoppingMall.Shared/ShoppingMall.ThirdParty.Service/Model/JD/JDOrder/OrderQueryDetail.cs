using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDOrder
{
    /// <summary>
    ///商品供应链下单，入参
    /// </summary>
    public class OrderQueryDetailRequest : BaseRequest
    {
        /// <summary>
        /// 订单号
        /// </summary>
       public string orderNo { get; set; }

        /// <summary>
        /// 需要的客户端信息
        /// </summary>
        public ClientInfo clientInfo { get; set; }

        public OrderQueryDetailRequest(long uid)
        {
            var ServerInfo = Common.CommonUtil.GetLocalServerInfo();

            this.clientInfo = new ClientInfo()
            {
                userId = uid.ToString(),
                userIP = ServerInfo.Item2,
                serverName = ServerInfo.Item1,
                serverIP = ServerInfo.Item2,
            };
        }

        /// <summary>
        /// 入参检测
        /// </summary>
        /// <returns></returns>
        public override bool InvalidParams()
        {
            return true;
        }

        /// <summary>
        /// 回参特殊处理
        /// </summary>
        /// <param name="JsonResponse"></param>
        /// <returns></returns>
        public override string DisposeResponseContent(string JsonResponse)
        {
            return JsonResponse;
        }
    }


    /// <summary>
    /// 获商品供应链下单，回参
    /// </summary>
    public class OrderQueryDetailResponse
    {
        /// <summary>
        /// 生成的订单号
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 订单状态 100已下单 200订单取消 400待发货 410已发货 500确认收货
        /// </summary>
        public JDOrderStatus orderStatus { get; set; }

        /// <summary>
        /// 订单创建时间
        /// </summary>
        public string createOrderDate { get; set; }

        /// <summary>
        /// 收货人姓名
        /// </summary>
        public string receiverName { get; set; }

        /// <summary>
        /// 收货人地址
        /// </summary>
        public string receiverAddress { get; set; }

        /// <summary>
        /// 收货人姓名
        /// </summary>
        public string receiverPhone { get; set; }

        /// <summary>
        /// 收货信息详情
        /// </summary>
        public string receiverAddressDetail { get; set; }

        /// <summary>
        /// 支付状态 100 未支付 200已支付 300已退款 310退款中
        /// </summary>
        public JDPayStatus payStatus { get; set; }

        /// <summary>
        /// 订单商品内容列表
        /// </summary>
        public List<OrderProductDto> orderProductDtoList { get; set; }

    }

    /// <summary>
    /// 订单商品内容
    /// </summary>
    public class OrderProductDto {

        /// <summary>
        /// 江湖商品编号
        /// </summary>
        public string skuId { get; set; }

        /// <summary>
        /// 商品文案
        /// </summary>
        public string productName { get; set; }
    }
}

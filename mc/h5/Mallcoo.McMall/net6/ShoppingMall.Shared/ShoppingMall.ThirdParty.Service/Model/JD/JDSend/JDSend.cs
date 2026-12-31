using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend
{
    public class JDSendRequst : BaseRequest
    {
        public string VendorCode { get; set; }

        public string VendorName { get; set; }

        public int WayBillCount { get; set; }

        public string VendorOrderCode { get; set; }

        public WaybillAddress FromAddress { get; set; }

        public WaybillAddress ToAddress { get; set; }

        public decimal Weight { get; set; }

        public decimal Volume { get; set; }

        public string GoodsName { get; set; }

        public decimal GoodsMoney { get; set; }

        public int PayType { get; set; }

        public string pin { get; set; }

        public decimal ShouldPayMoney { get; set; }

        public bool NeedGuarantee { get; set; }

        public decimal GuaranteeMoney { get; set; }
        
        public List<ProductDetailDTO> ProductDetailDTOList { get; set; }

        public string PickUpStartTime { get; set; }

        public string PickUpEndTime { get; set; }

        public bool GenerateSmallNo { get; set; }

        public string JobSerialNo { get; set; }

        public int WayBillType { get; set; }

        public string Source { get; set; }

        public string OrderProductType { get; set; }

        public string OrderSubmitTime { get; set; }

        public string ExpectFinishTime { get; set; }

        public int GoodsType { get; set; }

        public string SalePlatform { get; set; }

        /// <summary>
        /// 是否门店发货
        /// </summary>
        public bool AssignShop { get; set; }

        /// <summary>
        /// 门店类型，当AssignShop为true时，必填，默认为VA
        /// </summary>
        public string ShopChannel { get; set; }

        /// <summary>
        /// 商家编码，当门店发货时必填
        /// </summary>
        public string ChannelVendorCode { get; set; }

        /// <summary>
        /// 商家的门店编码，当门店发货时，必填
        /// </summary>
        public string ChannelShopCode { get; set; }

        /// <summary>
        /// 运营类型 1及时单 2预约单 指定门店下单, 必填
        /// 运营类型，当门店发货时，必填，当前只支持1，及时单
        /// </summary>
        public int OperateType { get; set; }

        public string ProductType { get; set; }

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

        public JDSendRequst()
        {
            pin = "1";
        }
    }

    public class WaybillAddress
    {
        public string Address { get; set; }

        public string Contact { get; set; }

        public string Phone { get; set; }

        public string Mobile { get; set; }

        public string Longitude { get; set; }

        public string Latitude { get; set; }

        public string CoordinateType { get; set; }

    }

    public class ProductDetailDTO
    {
        public string ProductName { get; set; }

        public int ProductCount { get; set; }

    }

    public class Data
    {
        /// <summary>
        /// 
        /// </summary>
        public string waybillCode { get; set; }
    }

    public class Content
    {
        /// <summary>
        /// 
        /// </summary>
        public Data data { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int statusCode { get; set; }
        /// <summary>
        /// 推送接单管道异常,原因:生产调度异常,生产调度系统接口返回系统异常，错误原因:无可配送的承运商
        /// </summary>
        public string statusMessage { get; set; }

        public Content()
        {
            statusCode = -1; //默认失败
        }
    }

    public class Response
    {
        /// <summary>
        /// 
        /// </summary>
        public Content content { get; set; }
        /// <summary>
        /// 0，表示调用成功
        /// </summary>
        public int code { get; set; }

        public Response()
        {
            content = new Content();
        }
    }

    public class ResultDTO
    {
        /// <summary>
        /// 
        /// </summary>
        public Response response { get; set; }

        public ResultDTO()
        {
            response = new Response();
        }
    }
}

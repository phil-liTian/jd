using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDOrder
{
    /// <summary>
    ///商品供应链下单，入参
    /// </summary>
    public class OrderCreateRequest : BaseRequest
    {
        /// <summary>
        /// cartReq
        /// </summary>
        public CartReq cartReq { get; set; }

        /// <summary>
        /// 订单信息
        /// </summary>
        public OrderParam orderParam { get; set; }

        /// <summary>
        /// 需要的客户端信息
        /// </summary>
        public ClientInfo clientInfo { get; set; }
        
        public OrderCreateRequest(long uid)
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
    /// CartReq信息
    /// </summary>
    public class CartReq
    {
        public List<SkuReq> skuList { get; set; }
    }

    /// <summary>
    /// 商品规格Req
    /// </summary>
    public class SkuReq
    {
        /// <summary>
        /// 商品skuId
        /// </summary>
        public long sku { get; set; }

        /// <summary>
        /// 购买的商品数量
        /// </summary>
        public long num { get; set; }

        /// <summary>
        /// 商品名称，请utf-8 url编码
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal discountPrice { get; set; }
    }

    /// <summary>
    /// 订单参数
    /// </summary>
    public class OrderParam
    {
        /// <summary>
        /// 订单渠道值 ；1：众筹订单，2：VOP订单，0或空：其他订单
        /// </summary>
        public int channel { get; set; }

        /// <summary>
        /// 订单备注
        /// </summary>
        public string remark { get; set; }

        /// <summary>
        /// 地址信息
        /// </summary>
        public Address address { get; set; }

        /// <summary>
        /// 发票
        /// </summary>
        public Invoice invoice { get; set; }

        /// <summary>
        /// 运费
        /// </summary>
        public Freight freight { get; set; }

    }

    #region 地址

    public class Address
    {
        /// <summary>
        /// 对应收货地址id，可以不传
        /// </summary>
        public long addressId { get; set; }

        /// <summary>
        /// 收货人姓名，必传
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 省id
        /// </summary>
        public long provinceId { get; set; }

        /// <summary>
        /// 城市id
        /// </summary>
        public long cityId { get; set; }

        /// <summary>
        /// 县id
        /// </summary>
        public long countyId { get; set; }

        /// <summary>
        /// 乡id
        /// </summary>
        public long townId { get; set; }

        /// <summary>
        /// 省
        /// </summary>
        public string provinceName { get; set; }

        /// <summary>
        /// 城市
        /// </summary>
        public string cityName { get; set; }

        /// <summary>
        /// 县
        /// </summary>
        public string countyName { get; set; }

        /// <summary>
        /// 乡
        /// </summary>
        public string townName { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        public string addressDetail { get; set; }

        /// <summary>
        /// 邮编
        /// </summary>
        public string postCode { get; set; }

        /// <summary>
        /// 手机
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        public string phone { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string email { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        public double longitude { get; set; }

        /// <summary>
        /// 维度
        /// </summary>
        public double latitude { get; set; }

    }
    
    #endregion

    #region 发票

    public class Invoice
    {
        public NormalInvoice normalInvoice { get; set; }
    }

    public class NormalInvoice
    {
        /// <summary>
        /// 发票title,4=个人，5=单位
        /// </summary>
        public int selectedInvoiceType { get; set; }

        /// <summary>
        /// 公司名
        /// </summary>
        public string companyName { get; set; }
    }

    #endregion

    #region 运费

    public class Freight
    {
        public GeneralFreight generalFreight { get; set; }
    }

    public class GeneralFreight
    {
        /// <summary>
        /// freight运费金额
        /// </summary>
        public decimal freight { get; set; }
    }

    #endregion

    #region 用户信息

    public class ClientInfo
    {
        /// <summary>
        /// 用户唯一标识
        /// </summary>
        public string userId { get; set; }

        /// <summary>
        /// 用户的ip
        /// </summary>
        public string userIP { get; set; }

        /// <summary>
        /// 服务器名称
        /// </summary>
        public string serverName { get; set; }

        /// <summary>
        /// 服务器ip
        /// </summary>
        public string serverIP { get; set; }

        /// <summary>
        /// 浏览器UA
        /// </summary>
        public string userAgent { get; set; }
    }

    #endregion

    /// <summary>
    /// 获商品供应链下单，回参
    /// </summary>
    public class OrderCreateResponse
    {
        /// <summary>
        /// 生成的订单号
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 提交的商品数量
        /// </summary>
        public long submitSkuNum { get; set; }

        /// <summary>
        /// 订单信息
        /// </summary>
        public string orderInfo { get; set; }

        /// <summary>
        /// 没有库存商品列表
        /// </summary>
        public List<long> noStockSkuList { get; set; }

        /// <summary>
        /// 订单应收金额
        /// </summary>
        public decimal receivableAmount { get; set; }
    }
}

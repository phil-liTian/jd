
using System;
using System.Collections.Generic;
using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 生成支付单接口参数模型
    /// </summary>
    public class PayOrderRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long ProjectId { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 订单标题
        /// </summary>
        public string OrderDes { get; set; }
        /// <summary>
        /// 交易发起人
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 过期时间（分钟）
        /// </summary>
        public int ExpireMintues { get; set; }
        /// <summary>
        /// 应用类型（交易中心）
        /// </summary>
        public int PayTarget { get; set; }
        /// <summary>
        /// 支付成功时跳转的Url
        /// </summary>
        public string ReturnUrl { get; set; }
        /// <summary>
        /// 交易创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 扩展字段，比如停车的时长等信息序列化后的字符串
        /// </summary>
        public string ExtendStr { get; set; }
        /// <summary>
        /// 折扣信息 
        /// </summary>
        public Dictionary<string, decimal> DiscountList { get; set; }
        /// <summary>
        /// 订单详细信息，可包含如团购ID等信息
        /// </summary>
        public Dictionary<string, string> Body { get; set; }
        /// <summary>
        /// 支付账号路由规则
        /// </summary>
        public Dictionary<string, string> RouteParam { get; set; }
        /// <summary>
        /// 订单类型
        /// </summary>
        public string OrderType { get; set; }
        /// <summary>
        /// 车场扩展（车场专用）
        /// </summary>
        public ParkingExtenssion ParkingExtend { get; set; }
        /// <summary>
        /// 是否仅支持平安付
        /// </summary>
        public bool AllowPaPayOnly { get; set; }

        #region 2020.11.26 新增字段

        /// <summary>
        /// 商品类型
        /// </summary>
        public GoodsType GoodsType { get; set; }

        /// <summary>
        /// 支付场景
        /// </summary>
        public TradeScene TradeScene { get; set; }

        #endregion

        /// <summary>
        /// 指定用户信息
        /// </summary>
        public UserAuth UserAuth { get; set; }

        /// <summary>
        /// 验证支付单请求参数
        /// </summary>
        /// <param name="request"></param>
        /// <param name="errMsg"></param>
        /// <returns></returns>
        public static bool Validate(PayOrderRequest request, out string errMsg)
        {
            errMsg = string.Empty;
            if (request == null)
            {
                errMsg = $"{nameof(request)}对象不能为空;";
                return false;
            }
            //支持0元订单
            //if (Math.Round(request.Amount, 2) < 0.01M)
            //    errMsg += "订单金额必须大于0";
            if (string.IsNullOrEmpty(request.OrderNo))
                errMsg += "订单号不能为空;";
            var expireTime = request.CreateTime.AddMinutes(request.ExpireMintues);
            if (expireTime < DateTime.Now)
                errMsg += $"过期时间必须大于{DateTime.Now:yyyy-MM-dd HH:mm:ss};";
            if (request.MallId < 1)
                errMsg += "商场ID不能小于1;";
            return string.IsNullOrEmpty(errMsg);
        }
        /// <summary>
        /// tracing关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return OrderNo;
        }
    }

    /// <summary>
    /// 用户身份信息
    /// </summary>
    public class UserAuth
    {
        /// <summary>
        /// 是否验证用户身份
        /// </summary>
        public bool CheckUserAuth { get; set; }

        /// <summary>
        /// 用户真实姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 身份证Id
        /// </summary>
        public string IdCardNo { get; set; }

    }

    /// <summary>
    /// 车场扩展信息
    /// </summary>
    public class ParkingExtenssion
    {
        /// <summary>
        /// 是否支持支付宝免密支付
        /// </summary>
        public bool AllowNoSecPay { get; set; }
        /// <summary>
        /// 是否支持微信免密支付
        /// </summary>
        public bool AllowWxNoSecPay { get; set; }
        /// <summary>
        /// 是否允许招行无感停车
        /// </summary>
        public bool AllowCmbNoSecPay { get; set; }

        /// <summary>
        /// 是否允许京东无感停车
        /// </summary>
        public bool AllowJdNoSecPay { get; set; }

        /// <summary>
        /// 是否使用微信免密支付
        /// </summary>
        public bool CanUseWxSecPay { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNumber { get; set; }
        /// <summary>
        /// 支付宝车场ID
        /// </summary>
        public string AliParkingId { get; set; }
        /// <summary>
        /// 猫酷车场ID
        /// </summary>
        public string ParkingId { get; set; }
        /// <summary>
        /// 计费时长
        /// </summary>
        public int ChargingTime { get; set; }

        /// <summary>
        /// 京东代扣协议号
        /// </summary>
        public string JdNoSecAgrNo { get; set; }
        /// <summary>
        /// 停车地点
        /// </summary>
        public string ParkPlace { get; set; }

        /// <summary>
        /// 车牌颜色
        /// </summary>
        public string PlateColor { get; set; }
        /// <summary>
        /// 停车场名称
        /// </summary>
        public string ParkingName { get; set; }
        /// <summary>
        /// 停车场设备id
        /// </summary>
        public string DeviceId { get; set; }
        /// <summary>
        /// 停车入场Id
        /// </summary>
        public string ParkingEntryId { get; set; }
        /// <summary>
        /// 入场时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 出场时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 是否支持微信支付分免密支付
        /// </summary>
        public bool AllowWxPointNosecPay { get; set; }
        /// <summary>
        /// 是否能使用微信支付分免密支付
        /// </summary>
        public bool CanUseWxPointNosecPay { get; set; }

        /// <summary>
        /// 支付宝进场流水号
        /// </summary>
        public string AliSerialNo { get; set; }
        /// <summary>
        /// 猫酷车牌颜色，后续车牌颜色统一使用这个字段
        /// </summary>
        public PlateColorType? PlateColorType { get; set; }

        /// <summary>
        /// 车场停车费唯一ID，线下停车场Id，如果外部支付渠道需要传入此字段可以传入
        /// </summary>
        public string FeeID { get; set; }

        /// <summary>
        /// 缴费后可停留时长（分钟），如果外部支付渠道需要传入此字段可以传入
        /// </summary>
        public int DelayTime { get; set; }
    }
}

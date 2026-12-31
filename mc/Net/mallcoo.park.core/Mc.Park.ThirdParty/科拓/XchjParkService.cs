using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 西城后街商业广场 昆山 11604 11603
    /// </summary>
    public class XchjParkService : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数

        public XchjParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private async Task Init(string method, int index)
        {
            Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);

            //去掉其他两个停车场的配置
            string temp = "";
            if (IsProduct)
            {
                temp = Config.ProConfig.ParkFeeUrl;
                if (temp.Split(';').Length > index)
                {
                    Config.ProConfig.ParkFeeUrl = temp.Split(';')[index];
                }
            }
            else
            {
                temp = Config.PreConfig.ParkFeeUrl;
                if (temp.Split(';').Length > index)
                {
                    Config.PreConfig.ParkFeeUrl = temp.Split(';')[index];
                }
            }
        }

        #region 停车费查询
        /// <summary>
        /// 停车费查询接口 科拓
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="barcode"></param>
        /// <param name="cardID"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <param name="freeMinutes"></param>
        /// <param name="freeAmount"></param>
        /// <param name="couponId"></param>
        /// <param name="parkId"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                //发送请求
                result = await HttpRequestUtil.SendRequest(MallID, ParkFeeEncryptKey, "yyyyMMdd", "GetParkingPaymentInfo", new
                {
                    parkId = parkId,
                    plateNo = plateNo,
                    freeMinutes = freeMinutes,
                    freeAmount = freeAmount
                }, 1, IsProduct, Config, pid: PID);

                if (result.Code == 1)
                {
                    //响应结果
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["feeId"],//停车场交易号                          
                            EntryTime = DateTime.ParseExact((string)contentJO["entryTime"], "yyyy-MM-dd HH:mm:ss", null),//入场时间
                            ParkingMinutes = (int)contentJO["parkingMinutes"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["totalAmount"], // 单位(分)                          
                            ParkingFee = (double)contentJO["unPayAmount"], // 单位(分)
                            FreeAmount = (double)contentJO["deductionAmount"], // 优惠总金额
                            PaidAmount = (double)contentJO["paidAmount"], // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = (string)contentJO["resMsg"];
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }
            }
            catch (Exception ex)
            {
                err = string.Format("接口异常：{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region 支付停车费
        /// <summary>
        /// 停车费支付接口 科拓
        /// </summary>
        /// <param name="order">车费订单</param>
        /// <returns></returns>
        public override async Task<ResponseModel<bool>> PayParkingFee(ParkFeeOrder order)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                string payType = "0";//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliMinPay: 
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                        payType = "1";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "2";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "3";
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = "4";
                        break;
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, ParkFeeEncryptKey, "yyyyMMdd", "PayParkingFee", new
                        {
                            parkId = order.ThirdParkCode,
                            feeId = order.FeeID,
                            plateNo = order.PlateNo,
                            payTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            unPayAmount = order.ParkingFee,//本次结算金额
                            amount = order.OrderPrice,//支付金额
                            deductionAmount = order.FreeAmount,//优惠总金额
                            payType = payType
                        }, 1, IsProduct, Config, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"resCode\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((int)contentJO["resCode"] == 0)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["resMsg"];
                        }
                    }
                    else
                    {
                        err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                    }

                    //只有获取数据出错时延迟
                    if (!res.Data)
                    {
                        await Task.Delay(retryInterval * 1000);
                    }
                }
            }
            catch (Exception ex)
            {
                err = string.Format("接口异常:{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion
    }
}


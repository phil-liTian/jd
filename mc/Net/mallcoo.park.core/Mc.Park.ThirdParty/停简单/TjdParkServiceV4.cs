using Mc.Park.BaseRepository;
using Mc.Park.Entity;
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
    /// 停简单
    /// </summary>
    public class TjdParkServiceV4 : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 11944 颐堤港 对比TjdParkServiceV3 新增停简单结算通知接口（缴费放行调用成功后调用）
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public TjdParkServiceV4(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private async Task<string> Init(string method, Dictionary<string, string> dataDict)
        {
            Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);
            string partner = string.Empty;
            string secret = string.Empty;
            if (IsProduct)
            {
                partner = Config.ProConfig.ParkEncryptKey;
                secret = Config.ProConfig.ParkFeeEncryptKey;
            }
            else
            {
                partner = Config.PreConfig.ParkEncryptKey;
                secret = Config.PreConfig.ParkFeeEncryptKey;
            }
            var pars = new Dictionary<string, string>();
            pars.Add("version", "1.0");
            pars.Add("partner", partner);
            pars.Add("timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            pars.Add("charset", "utf-8");
            pars.Add("service", method);

            if (dataDict != null)
            {
                foreach (var d in dataDict)
                {
                    pars.Add(d.Key, d.Value);
                }
            }

            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = secret
            };
            string sign = verifier.GetSign(pars);

            pars.Add("sign", sign);
            pars.Add("signType", "md5");
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(pars);
            return json;
        }

        #region 停车费查询
        /// <summary>
        /// 停车费查询接口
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
                var dataDict = new Dictionary<string, string>();
                //dataDict.Add("service", "parkhub.order.infoForFreeMins");
                if (!string.IsNullOrEmpty(plateNo))
                {
                    dataDict.Add("carNum", plateNo);
                }
                else
                {
                    dataDict.Add("tradeId", barcode);
                }
                dataDict.Add("freeMins", freeMinutes.ToString());
                //var pars = GeneratePars(dataDict);
                var pars = await Init("parkhub.order.infoForFreeMins", dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() { pars }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["isSuccess"] == 0 && contentJO["returnCode"].ToString().Equals("T", StringComparison.OrdinalIgnoreCase))
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["tradeId"],//停车场交易号      
                            FeeAttachID = (string)contentJO["accountId"],//订单核算id
                            EntryTime = DateTime.ParseExact((string)contentJO["inDt"], "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                            ParkingMinutes = ((int)contentJO["parkTime"]).ConvertUnit('/'),    // 停车时长（分钟）
                            ParkingTotalFee = ((double)contentJO["totalAmount"]).ConvertUnit(), // 单位(分)                          
                            ParkingFee = ((double)contentJO["unPayAmount"]).ConvertUnit(), // 单位(分)
                            FreeAmount = ((double)contentJO["freeMinsAmount"]).ConvertUnit() + freeAmount, // 优惠总金额
                            PaidAmount = ((double)contentJO["paidAmount"]).ConvertUnit(), // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = (string)contentJO["errorMSG"];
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
        /// 停车费支付接口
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
                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                string payType = "5013";//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
                        payType = "5014";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxPointNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "5013";
                        break;
                }
                //对象处理
                var deductionList = new List<object>();
                string busId = string.Empty;
                if (order.OrderPrice > 0)//有结算
                {
                    if (string.IsNullOrEmpty(order.PlateNo)) //无牌车不需要身份验证
                    {
                        deductionList.Add(new
                        {
                            outTradeNo = order.OrderTradeNo,
                            amount = order.OrderPrice / 100.0,
                            type = "0",
                            channel = payType
                        });
                    }
                    else
                    {
                        deductionList.Add(new
                        {
                            outTradeNo = order.OrderTradeNo,
                            amount = order.OrderPrice / 100.0,
                            type = "0",
                            channel = payType,
                            identityType = "03",
                            identityId = order.PlateNo,
                        });
                    }

                    #region 有结算
                    var dataDict = new Dictionary<string, string>();
                    dataDict.Add("tradeId", order.FeeID);
                    dataDict.Add("deductionAmount", (order.OrderPrice / 100.0).ToString("f2"));
                    dataDict.Add("outTradeNo", order.OrderTradeNo);
                    dataDict.Add("accountId", order.FeeAttachID);
                    busId=  await PayParkingFeeSettlement(dataDict);
                    #endregion
                }
                if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                {
                    foreach (var item in order.DeductionDetails)
                    {
                        var channel = "2206";
                        switch (item.OrderRecord)
                        {
                            //可选值：  type = 0时：5013 = 微信、5014 = 支付宝、5015 = 抵扣其他 type = 1时：2202 = 会员等级、2203 = 会员积分、2204 = 会员卡券、2205 = 会员补贴、2206 = 会员其
                            case "1": channel = "2205"; break;//商场补贴
                            case "2":
                            case "10":
                            case "11":
                                channel = "2202"; 
                                break;//会员权益
                            case "3":
                            case "14":
                                channel = "2204"; break;//券
                            case "4":
                            case "9":
                                channel = "2203"; break;//积分
                        }
                        if (item.Amount > 0)
                        {

                            if (string.IsNullOrEmpty(order.PlateNo))//无牌车不需要身份验证
                            {
                                deductionList.Add(new
                                {
                                    outTradeNo = Guid.NewGuid().ToString("N"),
                                    amount = item.Amount / 100.0,
                                    type = "1",//item.Type,// 可选值：0=抵扣、1=优惠券 
                                    couponType = "0",//type = 1时必填，可选值：0 = 金额、1 = 时长、2 = 全免、3 = 时间区间
                                    channel = channel
                                });
                            }
                            else
                            {
                                deductionList.Add(new
                                {
                                    outTradeNo = Guid.NewGuid().ToString("N"),
                                    amount = item.Amount / 100.0,
                                    type = "1",//item.Type,// 可选值：0=抵扣、1=优惠券 
                                    couponType = "0",//type = 1时必填，可选值：0 = 金额、1 = 时长、2 = 全免、3 = 时间区间
                                    channel = channel,
                                    identityType = "03",
                                    identityId = order.PlateNo,
                                });
                            }
                        }
                        if (item.Minutes > 0)
                        {
                            if (string.IsNullOrEmpty(order.PlateNo))//无牌车不需要身份验证
                            {
                                deductionList.Add(new
                                {
                                    outTradeNo = Guid.NewGuid().ToString("N"),
                                    minutes = item.Minutes,
                                    type = "1",//item.Type,// 可选值：0=抵扣、1=优惠券 
                                    couponType = "1",//type = 1时必填，可选值：0 = 金额、1 = 时长、2 = 全免、3 = 时间区间
                                    channel = channel
                                });
                            }
                            else
                            {
                                deductionList.Add(new
                                {
                                    outTradeNo = Guid.NewGuid().ToString("N"),
                                    minutes = item.Minutes,
                                    type = "1",//item.Type,// 可选值：0=抵扣、1=优惠券 
                                    couponType = "1",//type = 1时必填，可选值：0 = 金额、1 = 时长、2 = 全免、3 = 时间区间
                                    channel = channel,
                                    identityType = "03",
                                    identityId = order.PlateNo,
                                });
                            }

                        }
                    }
                }


                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var dataDict = new Dictionary<string, string>();
                        dataDict.Add("tradeId", order.FeeID);
                        dataDict.Add("accountId", order.FeeAttachID);
                        dataDict.Add("prePayType", "3");//：3=三方合作方支付、20=手机场内支付
                        dataDict.Add("giveFreeTimeOut", "true");
                        dataDict.Add("detailList", Newtonsoft.Json.JsonConvert.SerializeObject(deductionList));//：3=三方合作方支付、20=手机场内支付
                        var pars = await Init("parkhub.order.deductionForDetail", dataDict);//无结算
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>() { pars }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"isSuccess\":\"0\",\"returnCode\":\"T\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["isSuccess"] == 0 && contentJO["returnCode"].ToString().Equals("T", StringComparison.OrdinalIgnoreCase))
                        {
                            res.Data = true;
                            err = "";
                            //结算通知,产生微信支付调用
                            if (order.OrderPrice > 0)
                            {
                                var writeOffDetail = new
                                {
                                    busId= busId,
                                    settlAccountsAmount= (order.OrderPrice / 100.0).ToString("f2")
                                };
                                var dic = new Dictionary<string, string>();
                                dic.Add("settlAccountsId", order.OrderTradeNo);
                                dic.Add("settlAccountsAmount", (order.OrderPrice / 100.0).ToString("f2"));
                                dic.Add("tripartitePaymentId", order.PaymentPlatformTradeNo);
                                dic.Add("channel", "05");
                                dic.Add("writeOffCount", "1");
                                dic.Add("writeOffDetail", Newtonsoft.Json.JsonConvert.SerializeObject(writeOffDetail)); 
                                await SettlementNotice(dic);
                            }
                        }
                        else
                        {
                            err = (string)contentJO["errorMSG"];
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

        #region （颐堤港对账使用）

        //缴费有结算接口，失败需要回滚
        public async Task<string> PayParkingFeeSettlement(Dictionary<string, string> dataDict)
        {
            string err = string.Empty;
            ResponseModel<bool> res = new ResponseModel<bool>();
            var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFeeSettlement");
            int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
            int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
            for (int i = -1; (i < retryCount) && !res.Data; i++)
            {
                var pars = await Init("parkhub.order.deduction", dataDict);
                var result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFeeSettlement", new List<string>() { pars }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["isSuccess"] == 0 && contentJO["returnCode"].ToString().Equals("T", StringComparison.OrdinalIgnoreCase))
                    {
                        res.Data = true;
                        err = "";
                        return (string)contentJO["prePayId"];
                    }
                    else
                    {
                        err = (string)contentJO["errorMSG"];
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
            if (!string.IsNullOrEmpty(err))
                throw new Exception(err);
            else
                return err;
        }
        //结算通知，失败无需回滚
        public async Task SettlementNotice(Dictionary<string, string> dataDict)
        {
            try
            {
                var pars = await Init("parkhub.settle.settlement", dataDict);
                var result = await HttpRequestUtil.SendRequest(MallID, "SettlementNotice", new List<string>() { pars }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["isSuccess"] == 0 && contentJO["returnCode"].ToString().Equals("T", StringComparison.OrdinalIgnoreCase))
                    {
                        //TODO
                    }
                }
            }
            catch (Exception ex)
            {
                //TODO
            }
        }
        #endregion

        #endregion


        #region 车辆停放位置
        /// <summary>
        /// 车辆停放位置查询接口
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="plateNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(string parkId, string plateNo, int pageIndex = 1, int pageSize = 4)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();

            try
            {
                pageIndex = pageIndex > 1 ? pageIndex - 1 : 0;//从零开始
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>
                {
                    parkId.ToString(),
                    plateNo,
                    pageIndex.ToString(),
                    pageSize.ToString()
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        JArray array = (JArray)contentJO["data"]["list"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {

                            res.Data = new List<CarLocInfo>();
                            foreach (var pls in array)
                            {
                                res.Data.Add(new CarLocInfo()
                                {
                                    //ParkID = (int)pls["parkId"],
                                    ParkName = (string)pls["parkName"],
                                    AreaName = (string)pls["area"],//区域
                                    SpaceNo = (string)pls["spaceNo"],//停车位编号
                                    PlateNo = string.IsNullOrWhiteSpace((string)pls["plateNo"]) ? "" : (string)pls["plateNo"],
                                    FloorName = (string)pls["floorName"],//楼层名称
                                    CarImage = (string)pls["image"],//车辆图片
                                    EntryTime = (string)pls["entryTime"],//进场时间
                                    ParkingMinutes = (string)pls["parkMinutes"],//已停放时长
                                });
                            }
                        }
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

        #region 空余车位数
        /// <summary>
        /// 空余车位数查询接口
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="floorId"></param>
        /// <param name="areaId"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<FreeSpaceNumInfo>>> GetFreeSpaceNum(string parkId = "-1", int floorId = -1, int areaId = -1)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<FreeSpaceNumInfo>> res = new ResponseModel<List<FreeSpaceNumInfo>>();

            try
            {
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("pmParkId", parkId);
                var pars = await Init("park.getCurrentPotCountByParkId", dataDict);

                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string> { pars }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["returnCode"] == "T")
                    {
                        res.Data = new List<FreeSpaceNumInfo>();

                        res.Data.Add(new FreeSpaceNumInfo()
                        {
                            ParkCode = (string)contentJO["pmRealTimePark"]["pmParkId"],
                            ParkName = (string)contentJO["pmRealTimePark"]["parkName"],
                            FreeSpaceNum = (int)contentJO["pmRealTimePark"]["restCount"]//剩余车位数
                        });
                    }
                    else
                    {
                        err = (string)contentJO["returnMsg"];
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
    }
}

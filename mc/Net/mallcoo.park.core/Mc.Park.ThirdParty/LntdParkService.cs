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
    public class LntdParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 构造函数  岭南天地 10778
        /// </summary>
        /// <param name="mid"></param>
        public LntdParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {
        }
        #endregion

        #region 登录取令牌
        private async Task<ResponseModel<string>> LoginForToken()
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            string cacheKey = string.Format("{0}_{1}", MallID, "LntdToken_2");
            var cacheObj = Cache.ParkLoginTokenCache.Instance.Get(cacheKey);
            if (cacheObj != null)
            {
                res.Data = cacheObj.Token;
                return res;
            }

            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, "LoginForToken", new List<string> {
                    MerchantId
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 20000)
                    {
                        res.Data = (string)contentJO["token"];
                        cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, cacheKey, res.Data);
                        await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddMinutes(110));
                    }
                    else
                    {
                        err = (string)contentJO["message"];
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


        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        public MethodConfig MethodConfig { get; private set; }

        #region Header中添加验证信息
        private async Task Init(string method, string token)
        {
            Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));
            
            string headsTemp = MethodConfig.Headers.Replace("{0}", token);
            MethodConfig.Headers = headsTemp;
        }

        #endregion


        #region 查询停车费
        /// <summary>
        /// 查询停车费
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <param name="freeMinutes"></param>
        /// <param name="freeAmount"></param>
        /// <param name="cardID"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                var token = await LoginForToken();
                await Init("GetParkingPaymentInfo", token.Code == 1 ? token.Data : "");
                MethodConfig.RelativeUrl = string.Format(MethodConfig.RelativeUrl, parkId, plateNo, freeAmount, freeMinutes);

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string> {
                }, 1, IsProduct, Config, MethodConfig, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response); 
                    if ((int)contentJO["resCode"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["feeId"],//停车场交易号   
                            PlateNo = string.IsNullOrEmpty(plateNo) ? "" : plateNo,
                            Barcode = barcode,
                            EntryTime = DateTime.Parse((string)contentJO["entryTime"]),//入场时间
                            ParkingMinutes = (int)contentJO["parkingMinutes"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["totalAmount"], // 单位(分)                          
                            ParkingFee = (double)contentJO["unPayAmount"], // 单位(分)
                            FreeAmount = (double)((decimal)contentJO["deductionAmount"]), // 优惠总金额单位(分) 
                            PaidAmount = (double)((decimal)contentJO["paidAmount"]), // 已经支付过的金额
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
        /// 支付停车费
        /// </summary>
        /// <param name="order">订单</param>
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
                string payType = "0";//2--微信，1-----支付宝
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                        payType = "1";
                        break;
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                        payType = "3";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "2";
                        break;
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                var token = await LoginForToken();
                await Init("PayParkingFee", token.Code == 1 ? token.Data : "");

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {

                        //对象处理
                        var deduction = new List<DeductionDetail_WS>();
                        if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                        {
                            foreach (var item in order.DeductionDetails)
                            {
                                DeductionDetail_WS model = new DeductionDetail_WS();
                                model.Amount = item.Amount;
                                model.Identify = item.Identify;
                                model.Minutes = item.Minutes;
                                model.Type = item.Type;
                                deduction.Add(model);
                            }
                        }
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           order.ThirdParkCode,
                           order.FeeID,
                           order.OrderTradeNo,
                           order.PaymentPlatformTradeNo,
                           order.PlateNo,
                           order.Barcode,
                           DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                           order.ParkingFee.ToString(),
                           order.OrderPrice.ToString(),
                           order.FreeAmount.ToString(),
                           Newtonsoft.Json.JsonConvert.SerializeObject(deduction),
                           order.PayChannel.ToString(),
                           payType,
                           Newtonsoft.Json.JsonConvert.SerializeObject(order.MemberInfo),
                        }, 1, IsProduct, Config, MethodConfig, pid: PID);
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
                // pageIndex = pageIndex > 1 ? pageIndex - 1 : 0;　//无分页
                var paramStr = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    serviceId = "3c.park.querycarparkingspot",
                    requestType = "DATA",
                    attributes = new
                    {
                        parkCode = parkId,
                        carNo = plateNo  //.IndexOf("-") > -1 ? plateNo : plateNo.Insert(1, "-") //车牌特殊处理 捷惠通寻车车牌不用做特殊处理
                    }
                });
                var token = await LoginForToken();
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string> {
                   MerchantId,
                   token.Data,
                   EncryptHelper.StrToMd5All(string.Concat(paramStr, ParkEncryptKey)),
                   paramStr
                }, 0, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resultCode"] == 0)
                    {
                        //if ((int)contentJO["dataItems"][0]["attributes"]["retcode"] == 0)
                        //{
                        res.Data = new List<CarLocInfo>();
                        res.Data.Add(new CarLocInfo()
                        {
                            AreaName = (string)contentJO["dataItems"][0]["attributes"]["areaName"],
                            FloorName = (string)contentJO["dataItems"][0]["attributes"]["floor"],
                            SpaceNo = (string)contentJO["dataItems"][0]["attributes"]["parkPlaceCode"],
                            PlateNo = string.IsNullOrWhiteSpace((string)contentJO["dataItems"][0]["attributes"]["carNo"]) ? "" : (string)contentJO["dataItems"][0]["attributes"]["carNo"],
                        });
                        //}
                        //else
                        //{
                        //    err = (string)contentJO["dataItems"][0]["attributes"]["retmsg"];
                        //}
                    }
                    else
                    {
                        err = (string)contentJO["message"];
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
                var token = await LoginForToken();
                await Init("GetFreeSpaceNum", token.Code == 1 ? token.Data : "");

                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string> { parkId.ToString() }, 0, IsProduct, Config, MethodConfig, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 20000)
                    {
                        res.Data = new List<FreeSpaceNumInfo>();
                        res.Data.Add(new FreeSpaceNumInfo()
                        {
                            ParkCode = (string)contentJO["data"]["parkId"],
                            ParkName = (string)contentJO["data"]["parkName"],
                            FreeSpaceNum = (int)contentJO["data"]["freeLots"]//剩余车位数
                        });
                        //JArray array = (JArray)contentJO["data"];
                        //if (array == null || array.Count == 0)
                        //    err = "无相关记录";
                        //else
                        //{
                        //    res.Data = new List<FreeSpaceNumInfo>();
                        //    for (int i = 0; i < array.Count; i++)
                        //    {
                        //        res.Data.Add(new FreeSpaceNumInfo()
                        //        {
                        //            ParkCode = (string)array[i]["parkId"],
                        //            ParkName = (string)array[i]["parkName"],
                        //            FreeSpaceNum = (int)array[i]["freeLots"]//剩余车位数
                        //        });
                        //    }
                        //}
                    }
                    else
                    {
                        err = (string)contentJO["msg"];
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

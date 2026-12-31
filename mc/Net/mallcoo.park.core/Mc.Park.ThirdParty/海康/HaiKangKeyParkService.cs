using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 海康，用密钥，有登录版
    /// </summary>
    public class HaiKangKeyParkService : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public HaiKangKeyParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public string Sign { get; private set; }
        public MethodConfig MethodConfig { get; private set; }

        private async Task SetHeader(string method, string token)
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            string appKey = string.Empty;
            string appSecret = string.Empty;
            string header = string.Format(MethodConfig.Headers, token);
            MethodConfig.Headers = header;
        }

        private async Task<ResponseModel<string>> LoginForToken()
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, "LoginForToken", new List<string> {
                    MerchantId,
                    ParkFeeEncryptKey
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    res.Data = (string)contentJO["access_token"];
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
                var token = await LoginForToken();
                await SetHeader("GetParkingPaymentInfo", token.Data);

                var pars = new Dictionary<string, object>();
                pars.Add("parkSyscode", parkId);
                if (!string.IsNullOrWhiteSpace(plateNo))
                {
                    pars.Add("plateNo", plateNo);
                }
                else
                {
                    pars.Add("cardNo", barcode);
                }
                if (freeAmount > 0)
                {
                    pars.Add("deductRuleType", 0);
                    pars.Add("deductContent", int.Parse(freeAmount.ToString()));
                }
                else if (freeMinutes > 0)
                {
                    pars.Add("deductRuleType", 4);
                    pars.Add("deductContent", freeMinutes.ToString());
                }
                var postdata = JsonConvert.SerializeObject(pars);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   postdata
                }, 1, IsProduct, Config, MethodConfig, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["code"] == "0")
                    {
                        var dataJO = contentJO["data"];
                        // 查询结果，根据返回字段来确认是否为首次缴费，还是超时缴费。（计算费用逻辑不同）
                        // calcType (0:首次缴费，1:超时缴费)

                        int calcType = 0;
                        try
                        {
                            int.TryParse((string)dataJO["calcType"], out calcType);
                        }
                        catch {}
                        if (calcType == 0)
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)dataJO["billSyscode"],//停车场交易号                          
                                EntryTime = DateTime.Parse((string)dataJO["enterTime"]),
                                ParkingMinutes = (int)dataJO["parkTime"],    // 停车时长（分钟）
                                ParkingTotalFee = ((double)dataJO["totalCost"]).ConvertUnit(), // 单位(分)                         
                                ParkingFee = ((double)dataJO["supposeCost"] + ((double)dataJO["currentDeduceCost"])).ConvertUnit(), // 单位(分)
                                FreeAmount = ((double)dataJO["currentDeduceCost"]).ConvertUnit(), // 优惠总金额
                                PaidAmount = 0, // 已经支付过的金额
                            };
                        }
                        else
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)dataJO["billSyscode"],//停车场交易号                          
                                EntryTime = DateTime.Parse((string)dataJO["enterTime"]),
                                ParkingMinutes = (int)dataJO["parkTime"],    // 停车时长（分钟）
                                ParkingTotalFee = ((double)dataJO["totalCost"]).ConvertUnit(), // 单位(分)                          
                                ParkingFee = ((double)dataJO["supposeCost"] + ((double)dataJO["currentDeduceCost"])).ConvertUnit(), // 单位(分)
                                FreeAmount = ((double)dataJO["currentDeduceCost"]).ConvertUnit(), // 优惠总金额
                                PaidAmount = ((double)dataJO["deduceCost"] + (double)dataJO["paidCost"]).ConvertUnit(), // 已经支付过的金额
                            };
                        }
                    }
                    else
                    {
                        err = (string)contentJO["msg"];
                        if ((string)contentJO["code"] == "0x00072202")
                        {
                            err = $"车辆[{plateNo}]尚未入场，若确认已进场，可通知车场补录进场信息";
                        }
                        else if ((string)contentJO["code"] == "0x02e33001")
                        {
                            err = $"你已经使用过优惠券，请不要再选择优惠券。";
                        }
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
            //Init("PayParkingFee");
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var token = await LoginForToken();
                        await SetHeader("PayParkingFee", token.Data);

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           order.FeeID,
                           (order.OrderPrice/100.0).ToString()
                        }, 1, IsProduct, Config, MethodConfig, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((string)contentJO["code"] == "0")
                        {
                            res.Data = true;
                            err = "";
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
        public override async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(string parkId, string plateNo, int pageIndex = 1, int pageSize = 15)
        {
            string err = string.Empty;

            plateNo = plateNo.Substring(1);
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();
            try
            {
                var token = await LoginForToken();
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>{
                    token.Data,
                    "1",
                    "",
                    plateNo,
                    null,
                    null,
                    null,
                    pageIndex.ToString(),
                    pageSize.ToString()
                }, 0, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 0)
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
                                    PlateNo = (string)pls["plateNo"],
                                    ParkID = int.Parse(parkId),
                                    ParkName = (string)pls["parkName"],
                                    SpaceNo = ((string)pls["spaceNo"]).Replace("#", "-"),//停车位编号
                                    FloorName = (string)pls["floorName"],//楼层名称
                                    CarImage = (string)pls["spacePicUri"],//车辆图片
                                    ParkingMinutes = (string)pls["parkingTime"],//已停放时长
                                });
                            }
                        }
                    }
                    else
                    {
                        err = (string)contentJO["errorMessage"];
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


        #region 获取空余车位 ->> 用来获取车库信息
        /// <summary>
        /// 获取空余车位
        /// </summary>
        /// <param name="floorId">楼层ID ( >0: 查询指定楼层的空余车位数0：查询所有楼层的空余车位数(分组)-1：不使用楼层作为条件来分组显示；)</param>
        /// <param name="areaId">分区ID ( >0：查询指定区域的空余车位数0：查询所有区域的空余车位数(分组)-1：不使用区域作为条件来分组显示；)</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<ParkingSpaceStatus>>> GetSpaceInfo(int parkId = 1, string floorId = "-1")
        {
            string err = string.Empty; ;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<ParkingSpaceStatus>> res = new ResponseModel<List<ParkingSpaceStatus>>();

            try
            {
                var token = await LoginForToken();
                await SetHeader("GetSpaceInfo", token.Data);

                result = await HttpRequestUtil.SendRequest(MallID, "GetSpaceInfo", new List<string>()
                {
                   
                }, 1, IsProduct, Config, MethodConfig, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["code"] == "0")
                    {
                        JArray array = (JArray)contentJO["data"];
                        res.Data = new List<ParkingSpaceStatus>();
                        res.Data.Add(new ParkingSpaceStatus()
                        {
                            ParkID = parkId,
                            SpaceNo = (string)array[0]["parkIndexCode"],
                            Status = 0
                        });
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
    }
}

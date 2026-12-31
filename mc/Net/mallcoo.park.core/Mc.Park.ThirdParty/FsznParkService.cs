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
    public class FsznParkService : BaseParkService
    {
        #region 构造函数 
        /// <summary>
        /// 构造函数 
        /// 厂商：富士智能 测试|10288
        /// </summary>
        /// <param name="mid"></param>
        public FsznParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region 登录
        /// <summary>
        /// 用户登录（获取用户信息）
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        protected async Task<ResponseModel<UserInfo>> UserLogin()
        {
            ResponseModel<UserInfo> res = new ResponseModel<UserInfo>();
            ResponseModel<ParkExternCall> result = null;
            string err = string.Empty;

            try
            {
                var paramData = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    thridCode = MerchantId,//e2ec686ccb4e4043bb5d211079c927d6 物业编码
                    thridType = 4,
                    timestamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString()
                });
                result = await HttpRequestUtil.SendRequest(MallID, "WebPayUserLogin", new List<string>()
                {
                    MerchantId.ToString(),
                    1.ToString(),
                    "/UsersLogin/WebPayUserLogin",
                    EncryptHelper.RSAEncryptByASN(ParkFeeEncryptKey, paramData)
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 200 && (string)contentJO["userMsg"] == "OK!")
                    {
                        JObject user = JObject.Parse(contentJO["result"].ToString());
                        res.Data = new UserInfo()
                        {
                            Token = EncryptHelper.RSADecryptByASN(ParkFeeEncryptKey, user["token"].ToString()),
                            UserCode = user["userCode"].ToString()
                        };
                    }
                    else
                    {
                        err = (string)contentJO["userMsg"];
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
            var userInfo = await UserLogin();
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                //时间戳
                string timestamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString();
                //签名
                string sign = string.Format("timestamp={0}&token={1}&userCode={2}", timestamp, userInfo.Data.Token, userInfo.Data.UserCode);
                var paramData = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    sign = EncryptHelper.StrToMd5All(sign),
                    timestamp = timestamp,
                    userCode = userInfo.Data.UserCode,
                    carNo = plateNo,
                    parkingCode = parkId
                });
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                    userInfo.Data.UserCode,
                    "/WapPayV3/ApiGetParkInfoV2",
                    EncryptHelper.EncodeCBC(paramData, userInfo.Data.Token),
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 200)
                    {
                        JObject parkPaymentInfo = JObject.Parse(EncryptHelper.DecodeCBC(contentJO["result"].ToString(), userInfo.Data.Token));
                        var dataType = (int)parkPaymentInfo["dataType"];
                        if (dataType == 1 || dataType == 2)
                        {
                            err = "该车为月卡车/储值车,无需线上缴费。";
                        }
                        else
                        {
                            JObject data = JObject.Parse(parkPaymentInfo["jsonParam"].ToString());
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)data["recordCode"],//停车场交易号                          
                                EntryTime = DateTime.Parse((string)data["beginTime"]),
                                ParkingMinutes = (int)(DateTime.Parse((string)data["chargeableTime"]) - DateTime.Parse((string)data["beginTime"])).TotalMinutes,    // 停车时长（分钟）
                                ParkingTotalFee = (double)data["parkingFee"] * 100, // 单位(分)                          
                                ParkingFee = (double)data["parkingFee"] * 100, // 单位(分)
                                FreeAmount = freeAmount, // 优惠总金额
                                PaidAmount = 0, // 已经支付过的金额
                            };
                        }
                    }
                    else
                    {
                        err = (string)contentJO["userMsg"];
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
            var userInfo = await UserLogin();
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;

                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        //时间戳
                        string timestamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString();
                        //签名
                        string sign = string.Format("timestamp={0}&token={1}&userCode={2}", timestamp, userInfo.Data.Token, userInfo.Data.UserCode);
                        var paramData = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            sign = EncryptHelper.StrToMd5All(sign),
                            timestamp = timestamp,
                            userCode = userInfo.Data.UserCode,
                            amount = (order.ParkingTotalFee / 100.0).ToString("f2"),//应缴金额
                            actualAmount = (order.ParkingFee / 100.0).ToString("f2"),//实缴金额
                            deductionAmount = (order.FreeAmount / 100.0).ToString("f2"),//抵扣金额
                            reason = "",//抵扣原因
                            dealNo = order.OrderNo,//交易编号
                            payStyle = 1,//交易方式
                            carNo = order.PlateNo,//车牌号
                            parkingCode = order.ThirdParkCode,//停车场编码
                            cardNo = "",//停车卡号
                            recordCode = order.FeeID//停车记录编码
                        });

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           userInfo.Data.UserCode,
                           "/ThridParty/ApiThridPartyTemporaryCardPay",
                           EncryptHelper.EncodeCBC(paramData, userInfo.Data.Token)
                        }, 1, IsProduct, pid: PID);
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

                        if ((int)contentJO["code"] == 200)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["userMsg"];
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
                pageIndex = pageIndex > 1 ? pageIndex - 1 : 0;//从零开始
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>
                {
                    plateNo,
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["Code"] == 0)
                    {
                        JArray array = JArray.Parse(contentJO["Describe"].ToString());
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
                                    //ParkName = (string)pls["parkName"],
                                    AreaName = (string)pls["LC"],//区域
                                    SpaceNo = ((string)pls["ParkingNo"]),//停车位编号
                                    PlateNo = string.IsNullOrWhiteSpace((string)pls["CarPlateNo"]) ? "" : (string)pls["CarPlateNo"],
                                    FloorName = (string)pls["FL"],//楼层名称
                                    CarImage = ((string)pls["PictureByte"]).IndexOf("base64") > 0 ? ((string)pls["PictureByte"]) : ("data:img/jpg;base64," + (string)pls["PictureByte"]),//车辆图片
                                    EntryTime = (string)pls["entryTime"],//进场时间
                                                                         //ParkingMinutes = (string)pls["parkMinutes"],//已停放时长
                                });
                            }
                        }
                    }
                    else
                    {
                        err = "无相关记录";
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

public class UserInfo
{
    public string Token { get; set; }

    public string UserCode { get; set; }
}
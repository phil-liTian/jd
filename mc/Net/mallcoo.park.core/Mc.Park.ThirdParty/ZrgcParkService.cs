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
    /// 瑞安中润广场
    ///  车场供应商：海康威视
    /// </summary>
    public class ZrgcParkService : BaseParkService
    {
        #region 构造函数   
        /// <summary>
        /// 11484 11483
        /// </summary>
        /// <param name="mid"></param>
        public ZrgcParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion


        #region 加密
        /// <summary>
        /// 加密
        /// </summary>
        /// <returns></returns>
        public static string Encrypt(string str)
        {
            System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create();
            byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(str));
            string hexDigitsString = "0123456789ABCDEF";

            int j = bytes.Length;
            char[] chars = new char[j * 2];
            int k = 0;
            for (int i = 0; i < bytes.Length; i++)
            {
                byte b = bytes[i];
                chars[k++] = hexDigitsString.ElementAt(b >> 4 & 0xf);
                chars[k++] = hexDigitsString.ElementAt(b & 0xf);
            }

            return new String(chars);
        }

        #endregion

        #region 获取默认用户UUID
        /// <summary>
        /// 获取默认用户UUID
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        protected async Task<ResponseModel<UserInfo>> UserLogin()
        {
            ResponseModel<UserInfo> res = new ResponseModel<UserInfo>();
            ResponseModel<ParkExternCall> result = null;
            string err = string.Empty;

            //try
            //{
                long time = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000);
                var preParam = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    appkey = ParkEncryptKey,
                    time = time
                });
                string Uri = $"/openapi/service/base/user/getDefaultUserUuid";
                string token = $"{Uri}{preParam}{Token}";
                string MD5 = EncryptHelper.StrToMd5All(token);

                result = await HttpRequestUtil.SendRequest(MallID, "WebPayUserLogin", new List<string>()
                {
                    ParkEncryptKey,
                    time.ToString(),
                    MD5
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["errorCode"] == 0)
                    {
                        res.Data = new UserInfo()
                        {
                            UserCode = contentJO["data"].ToString()
                        };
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
            //}
            //catch (Exception ex)
            //{
            //    err = string.Format("接口异常：{0}", ex.Message);
            //}
            //finally
            //{
            //    HandleRes(err, res, result);
            //}
            if (!string.IsNullOrEmpty(err))
                throw new Exception(err);
            return res;
        }
        #endregion


        #region 获取停车场
        protected async Task<ResponseModel<ParkInfo>> GetParkUUID(string opUserUuid)
        {
            ResponseModel<ParkInfo> res = new ResponseModel<ParkInfo>();
            ResponseModel<ParkExternCall> result = null;
            string err = string.Empty;

            //try
            //{
                long time = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000);
                var preParam = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    appkey = ParkEncryptKey,
                    time = time,
                    opUserUuid = opUserUuid
                });
                string Uri = $"/openapi/service/pms/res/getParkingInfos";
                string token = $"{Uri}{preParam}{Token}";
                string MD5 = EncryptHelper.StrToMd5All(token);

                result = await HttpRequestUtil.SendRequest(MallID, "WebPayGetParkUUID", new List<string>()
                {
                    ParkEncryptKey,
                    time.ToString(),
                    opUserUuid,
                    MD5
                }, 1, IsProduct, pid: PID);
            
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["errorCode"] == 0)
                    {
                        JArray array = (JArray)contentJO["data"];
                        if (array == null || array.Count == 0)
                        {
                            err = "无相关记录";
                        }
                        else
                        {
                            res.Data = new ParkInfo()
                            {
                                parkUuid = (string)array[0]["parkUuid"],
                                parkName = (string)array[0]["parkName"]
                            };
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
            //}
            //catch (Exception ex)
            //{
            //    err = string.Format("接口异常：{0}", ex.Message);
            //}
            //finally
            //{
            //    HandleRes(err, res, result);
            //}
            if (!string.IsNullOrEmpty(err))
                throw new Exception(err);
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
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();

            try
            {
                var userInfo = await UserLogin();
                string opUserUuid = (userInfo != null && userInfo.Data != null ? userInfo.Data.UserCode : "");
                var parkInfo = await GetParkUUID(opUserUuid);

                parkId = (parkInfo != null && parkInfo.Data != null ? parkInfo.Data.parkUuid : "");

                long time = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000);

                var preParam = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    appkey = ParkEncryptKey,
                    time = time,
                    opUserUuid = opUserUuid,
                    parkUuid = parkId,
                    plateNo = plateNo
                });
                string Uri = $"/openapi/service/pms/charge/getChargeBill";
                string token = $"{Uri}{preParam}{Token}";
                string MD5 = EncryptHelper.StrToMd5All(token);

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>
                {
                    ParkEncryptKey,
                    time.ToString(),
                    opUserUuid,
                    parkId,
                    plateNo,
                    MD5
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["errorCode"] == 0)
                    {
                        var dataJO = contentJO["data"];
                        if (!string.IsNullOrEmpty((string)dataJO["enterTime"]))
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)dataJO["preBillUuid"],//停车场交易号                          
                                EntryTime = DateTime.ParseExact((string)dataJO["enterTime"], "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                                ParkingMinutes = (int)dataJO["parkingTime"],    // 停车时长（分钟）
                                ParkingTotalFee = ((double)dataJO["totalCost"]).ConvertUnit('*'), // 单位(分)                          
                                ParkingFee = ((double)dataJO["cost"]).ConvertUnit('*'), // 单位(分)
                                FreeAmount = freeAmount, // 优惠总金额
                                PaidAmount = ((double)dataJO["paidCost"]).ConvertUnit('*'), // 已经支付过的金额
                            };
                        }
                        else
                        {
                            err = "车辆不在场内";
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
                var userInfo = await UserLogin();

                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;


                string opUserUuid = (userInfo != null && userInfo.Data != null ? userInfo.Data.UserCode : "");
                long time = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000);

                //优惠金额<=应收金额
                double freeAmount = order.FreeAmount > order.ParkingFee ? order.ParkingFee : order.FreeAmount;

                var preParam = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    appkey = ParkEncryptKey,
                    time = time,
                    opUserUuid = opUserUuid,
                    preBillUuid = order.FeeID,
                    totalCost = order.ParkingTotalFee.ConvertUnit('/').ToString("f2"),
                    //realCost = order.OrderPrice.ConvertUnit('/').ToString("f2"),
                    realCost = order.ParkingTotalFee.ConvertUnit('/').ToString("f2"),
                    cost = order.OrderPrice.ConvertUnit('/').ToString("f2"),
                    //reductCost = freeAmount.ConvertUnit('/').ToString("f2")
                });
                string Uri = $"/openapi/service/pms/charge/payVehilceBill";
                string token = $"{Uri}{preParam}{Token}";
                string MD5 = EncryptHelper.StrToMd5All(token);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           ParkEncryptKey,
                           time.ToString(),
                           opUserUuid,
                           order.FeeID,
                           order.ParkingTotalFee.ConvertUnit('/').ToString("f2"),
                           //order.OrderPrice.ConvertUnit('/').ToString("f2"),
                           order.ParkingTotalFee.ConvertUnit('/').ToString("f2"),
                           order.OrderPrice.ConvertUnit('/').ToString("f2"),
                           //freeAmount.ConvertUnit('/').ToString("f2"),
                           MD5
                        }, 1, IsProduct, pid: PID);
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
                        if ((int)contentJO["errorCode"] == 0)
                        {
                            res.Data = true;
                            err = "";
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




        public class UserInfo
        {
            public string UserCode { get; set; }
        }

        public class ParkInfo
        {
            public string parkUuid { get; set; }

            public string parkName { get; set; }

        }
    }
}


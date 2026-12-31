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
    public class LjgjParkService : BaseParkService
    {
        #region 构造函数 10095
        /// <summary>
        /// 构造函数  测试|10096   正式|10095
        /// </summary>
        /// <param name="mid"></param>
        public LjgjParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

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
            //pageIndex = pageIndex > 1 ? pageIndex - 1 : 0;//从零开始
            string time = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
            string token = string.Format("/webapi/service/pms/getCarLocListplateNo={0}&pageNo={1}&pageSize={2}&appkey={3}&time={4}{5}", System.Web.HttpUtility.UrlEncode(plateNo).ToUpper(), pageIndex, pageSize, ParkEncryptKey, time, Token);
            string MD5 = EncryptHelper.StrToMd5All(token);
            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>
                {
                    plateNo,
                    pageIndex.ToString(),
                    pageSize.ToString(),
                    ParkEncryptKey,
                    time,
                    MD5
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["errorCode"] == 0)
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
                                    ParkID = (int)pls["parkId"],
                                    ParkName = (string)pls["parkName"],
                                    SpaceNo = ((string)pls["spaceNo"]).Replace("#", "-"),//停车位编号
                                    FloorName = (string)pls["floorName"],//楼层名称
                                    CarImage = (string)pls["carImage"],//车辆图片
                                    EntryTime = (string)pls["inTime"],//进场时间
                                    ParkingMinutes = (string)pls["parkTime"],//已停放时长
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
                string time = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
                string token = string.Format("/webapi/service/pms/getFreeSpaceNumpageNo=1&pageSize=15&parkId=1&floorId=0&appkey={0}&time={1}{2}", ParkEncryptKey, time, Token);
                string MD5 = EncryptHelper.StrToMd5All(token);

                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string> {
                    ParkEncryptKey,
                    time,
                    MD5
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["errorCode"] == 0)
                    {
                        JArray array = (JArray)contentJO["data"]["list"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            res.Data = new List<FreeSpaceNumInfo>();
                            for (int i = 0; i < array.Count; i++)
                            {
                                res.Data.Add(new FreeSpaceNumInfo()
                                {
                                    ParkID = (int)array[i]["parkId"],
                                    ParkCode = (string)array[i]["parkId"],
                                    ParkName = (string)array[i]["parkName"],
                                    FreeSpaceNum = (int)array[i]["freeSpaceNum"]//剩余车位数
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
                string time = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
                string token = string.Format("/webapi/service/pms/getParkingPaymentInfoparkId={0}&plateNo={1}&appkey={2}&time={3}{4}", parkId, System.Web.HttpUtility.UrlEncode(plateNo).ToUpper(), ParkEncryptKey, time, Token);
                string MD5 = EncryptHelper.StrToMd5All(token);

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string> {
                    parkId.ToString(),
                    plateNo,
                    ParkEncryptKey,
                    time,
                    MD5
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["errorCode"] == 0)
                    {
                        JObject array = (JObject)contentJO["data"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)array["chargeIndexCode"],//停车场交易号                          
                                EntryTime = DateTime.ParseExact((string)array["entryTime"], "yyyyMMddHHmmss", null),//入场时间
                                ParkingMinutes = (int)array["elapsedTime"],    // 停车时长（分钟）
                                ParkingTotalFee = (double)array["totalCost"] * 100.0, // 单位(分)                          
                                ParkingFee = (double)array["realCost"] * 100.0, // 单位(分)
                                FreeAmount = freeAmount, // 优惠总金额
                                PaidAmount = Math.Ceiling(((double)array["totalCost"] - (double)array["realCost"]) * 100.0), // 已经支付过的金额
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
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
                var publickey = await getPublicKey();//获取公钥

                if (string.IsNullOrWhiteSpace(publickey))
                {
                    err = "获取公钥失败";
                }
                else
                {
                    //加密解析
                    receiptBillRequest pay = new receiptBillRequest()
                    {
                        chargeIndexCode = order.FeeID,
                        totalCost = (order.ParkingTotalFee / 100.0).ToString("f2"),
                        realCost = (order.ParkingFee / 100.0).ToString("f2"),
                        cost = (order.ParkingFee / 100.0).ToString("f2")
                    };

                    var xml = CommonHelper.XmlSerialize(pay, Encoding.UTF8);
                    string billXml = EncryptHelper.RsAEncrypt(publickey, xml);
                    string time = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
                    var json = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        appkey = ParkEncryptKey,
                        time = time,
                        billXml = billXml
                    });
                    string token = string.Format("/webapi/service/pms/payParkingFee{0}{1}", json.ToString(), Token);
                    string MD5 = EncryptHelper.StrToMd5All(token);//拼接在url后

                    //post请求
                    for (int i = -1; (i < retryCount) && !res.Data; i++)
                    {
                        if (order.ParkingFee > 0)
                        {
                            result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>
                            {
                                MD5,
                                ParkEncryptKey,
                                time,
                                billXml
                            }, 1, IsProduct, pid: PID);
                        }
                        else
                        {
                            result = new ResponseModel<ParkExternCall>();
                            result.Data = new ParkExternCall();
                            result.Data.Response = "{\"errorCode\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                        }

                        if (result.Code == 1)
                        {
                            JObject contentJO = JObject.Parse(result.Data.Response);

                            if ((string)contentJO["errorCode"] == "0")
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

        #region 获取支付公钥 以便支付使用
        /// <summary>
        /// 获取支付公钥 以便支付使用
        /// </summary>
        /// <returns></returns>
        public async Task<string> getPublicKey()
        {
            string err = string.Empty;
            string pubilcKey = string.Empty;

            try
            {
                ResponseModel<ParkExternCall> result = null;
                string time = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
                string token = string.Format("/webapi/service/pms/getPublicKeyappkey={0}&time={1}{2}", ParkEncryptKey, time, Token);
                string MD5 = EncryptHelper.StrToMd5All(token);

                result = await HttpRequestUtil.SendRequest(MallID, "GetPublicKey", new List<string> {
                    ParkEncryptKey,
                    time,
                    MD5
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["errorCode"] == "0")
                    {
                        JObject array = (JObject)contentJO["data"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            pubilcKey = (string)array["publicKey"];
                            pubilcKey = EncryptHelper.RSAPublicKeyJava2DotNet(pubilcKey);
                        }
                    }
                    else
                    {
                        if ((string)contentJO["errorMessage"] != null)
                        {
                            err = (string)contentJO["errorMessage"];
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
            //finally
            //{
            //    HandleRes(err, res, result);
            //}

            return pubilcKey;
        }
        #endregion

        public class receiptBillRequest
        {
            public receiptBillRequest() { }

            public string chargeIndexCode { get; set; }
            public string totalCost { get; set; }
            public string realCost { get; set; }
            public string cost { get; set; }
        }
    }
}

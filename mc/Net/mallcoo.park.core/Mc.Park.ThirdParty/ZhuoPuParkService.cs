using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    ///【11843】【丰台大悦春风里】
    /// </summary>
    public class ZhuoPuParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 【11843】【丰台大悦春风里】
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public ZhuoPuParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private Tuple<string,string> Init(string method, Dictionary<string, object> dataDict)
        {
            string key;
            if (IsProduct)
            {
                key = Config.ProConfig.ParkFeeEncryptKey;
            }
            else
            {
                key = Config.PreConfig.ParkFeeEncryptKey;
            }
            var json = JsonConvert.SerializeObject(dataDict);
            var data = Encrypt3DES(json, key);
            var obj = new { data = data };
            return new Tuple<string, string>(JsonConvert.SerializeObject(obj),json); 
        }

        private static string Encrypt3DES(string a_strString, string a_strKey = "3des")
        {
            var encoder = Encoding.GetEncoding(936);
            System.Security.Cryptography.TripleDESCryptoServiceProvider DES = new System.Security.Cryptography.TripleDESCryptoServiceProvider();
            DES.Key = encoder.GetBytes(a_strKey);
            DES.Mode = System.Security.Cryptography.CipherMode.CBC;
            DES.Padding = System.Security.Cryptography.PaddingMode.PKCS7;
            DES.IV = encoder.GetBytes(DateTime.Now.ToString("yyyyMMdd"));
            System.Security.Cryptography.ICryptoTransform DESEncrypt = DES.CreateEncryptor();
            byte[] Buffer = encoder.GetBytes(a_strString);

            return Convert.ToBase64String(DESEncrypt.TransformFinalBlock(Buffer, 0, Buffer.Length));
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
                var dataDict = new Dictionary<string, object>();
                dataDict.Add("parkCode", parkId);
                if (!string.IsNullOrEmpty(plateNo))
                {
                    dataDict.Add("plateNo", plateNo);
                }
                else if (!string.IsNullOrEmpty(cardNo))
                {
                    dataDict.Add("cardNo", cardNo);
                }
                else {
                    dataDict.Add("deviceCode", barcode);
                }
                var data = Init("getParkingPaymentInfo", dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() {
                    data.Item1
                }, 1, IsProduct,postData:data.Item2, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        var dataArr = JArray.Parse(contentJO["data"].ToString());
                        var dataJO = dataArr[0];
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["orderNo"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)dataJO["entryTime"]),
                            ParkingMinutes = (int)dataJO["elapsedTime"],    // 停车时长（分钟）
                            ParkingTotalFee = ((double)dataJO["totalFee"]), // 单位(分)                          
                            ParkingFee = ((double)dataJO["payable"]) , // 单位(分) 应付金额（优惠前）
                            FreeAmount = freeAmount, // shouldPay|实付金额（优惠后）
                            PaidAmount = ((double)dataJO["payedFee"]), // 已经支付过的金额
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
            /*
             */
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

                int payType = 3;//修改的是PayTypeDict
                if (order.OrderPrice == 0)
                {
                    payType = 3;
                }
                else
                {
                    switch (order.PayType)
                    {
                        case Park.Enum.PayType.AliAppPay:
                        case Park.Enum.PayType.AliWapPay:
                        case Park.Enum.PayType.AliPay:
                        case Park.Enum.PayType.AliPayWap:
                        case Park.Enum.PayType.AliNoSec:
                        case Park.Enum.PayType.AliJsPay:
                        case Park.Enum.PayType.AliMinPay:
                            payType =1;
                            break;
                        case Park.Enum.PayType.UnionPayAllWay:
                        case Park.Enum.PayType.UnionPay:
                        case Park.Enum.PayType.UnionPayControl:
                            payType = 1;
                            break;
                        case Park.Enum.PayType.WeixinPay:
                        case Park.Enum.PayType.MpPay:
                        case Park.Enum.PayType.WftWx:
                        case Park.Enum.PayType.WxNoSec:
                        case Park.Enum.PayType.WxMin:
                            payType = 1;
                            break;
                    }
                }

                var dataDict = new Dictionary<string, object>();
                dataDict.Add("parkId", order.ThirdParkCode);
                dataDict.Add("feeId", order.FeeID);
                dataDict.Add("orderNo", order.OrderNo);
                dataDict.Add("thirdTradeNo", order.OrderTradeNo);
                dataDict.Add("plateNo", order.PlateNo);
                if (!string.IsNullOrEmpty(order.Barcode))
                {
                    dataDict.Add("barcode", order.Barcode);
                }
                dataDict.Add("unpayAmount", order.ParkingFee);
                dataDict.Add("payTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                dataDict.Add("amount", order.OrderPrice);
                dataDict.Add("payChannel", 0);//线上支付
                dataDict.Add("payType", payType);
                var deduction = new List<object>();
                if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                {
                    foreach (var item in order.DeductionDetails)
                    {
                        int type = 3;
                        if (item.Type == Enum.DeductionType.Allowance)
                            type = 3;
                        else if (item.Type == Enum.DeductionType.Bonus)
                            type = 0;
                        else if (item.Type == Enum.DeductionType.Coupon)
                            type = 1;
                        else if (item.Type == Enum.DeductionType.Right)
                            type = 3;
                        var model = new
                        {
                            Type = type,
                            Identify = item.Identify,
                            Minutes = item.Minutes,
                            Amount = item.Amount,                                                   
                        };
                        deduction.Add(model);
                    }
                    dataDict.Add("deductionDetails", deduction);
                    dataDict.Add("deductionAmount", order.DeductionDetails.Sum(x => x.Amount));
                }
                else
                {
                    dataDict.Add("deductionAmount", "0");
                }
                var memberInfo = new { 
                    Mobile=order.MemberInfo.Mobile,
                    CardNo=order.MemberInfo.CardNo,
                    CardGrade = order.MemberInfo.CardGrade,
                    Bonus=order.MemberInfo.Bonus
                };
                dataDict.Add("memberInfo", memberInfo);
                var data = Init("payParkingFee", dataDict);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            data.Item1
                        }, 1, IsProduct,postData:data.Item2, pid: PID);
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

        #region 找车
        /// <summary>
        /// 找车
        /// </summary>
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
                #region 替换车牌号中的中文
                string pattern = @"[\u4e00-\u9fbb]";
                var plateNo1 = Regex.Replace(plateNo, pattern, "");
                #endregion

                var ts = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000);
                var cmd = "getCarLocList";
                var secrect = ParkEncryptKey;
                var sign = EncryptHelper.StrToMd5All(cmd + ts + secrect).ToLower();
                var obj = new
                {
                    data = new
                    {
                        count = 10,
                        plateNo = plateNo
                    },
                    cmd = cmd,
                    ts = ts,
                    sign = sign
                };
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>()
                {
                   JsonConvert.SerializeObject(obj)
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((bool)contentJO["success"])
                    {
                        var dataArr = JArray.Parse(contentJO["content"].ToString());
                        var dataJO = dataArr[0];
                        res.Data = new List<CarLocInfo>();
                        if (dataJO!=null)
                        {
                            res.Data.Add(new CarLocInfo()
                            {
                                ParkID = int.Parse(parkId),
                                FloorName = (string)dataJO["floorName"],//楼层名称
                                SpaceNo = (string)dataJO["spaceNo"],//停车位编号
                                PlateNo = plateNo,//车牌号
                                CarImage = (string)dataJO["carImage"],//车辆图片
                                EntryTime = (string)dataJO["inTime"],//进场时间
                                ParkingMinutes = (string)dataJO["parkTime"],//已停放时长
                            });
                        }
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

        #region 获取空余车位数
        /// <summary>
        /// 获取空余车位数
        /// </summary>
        /// <returns></returns>
        public override async Task<ResponseModel<List<FreeSpaceNumInfo>>> GetFreeSpaceNum(string parkId = "-1", int floorId = -1, int areaId = -1)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<FreeSpaceNumInfo>> res = new ResponseModel<List<FreeSpaceNumInfo>>();

            try
            {
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkId", parkId);
                var ts = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
                dataDict.Add("serviceCode", "getFreeSpaceNum");
                dataDict.Add("ts", ts);
                dataDict.Add("reqId", ts);
                ParameterVerifier verifier = new ParameterVerifier
                {
                    SignAnd = "&" + ParkEncryptKey
                };
                string sign = verifier.GetSign(dataDict);

                dataDict.Add("appId", Token);
                dataDict.Add("key", sign);
                var json = JsonConvert.SerializeObject(dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string>
                {
                    json
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        var dataJO = JObject.Parse(contentJO["data"].ToString());
                        res.Data = new List<FreeSpaceNumInfo>();
                        res.Data.Add(new FreeSpaceNumInfo()
                        {
                            ParkID = (int)dataJO["parkId"],
                            ParkCode = (string)dataJO["parkId"],
                            ParkName = (string)dataJO["parkName"],
                            FreeSpaceNum = (int)dataJO["freeSpaceNum"]//剩余车位数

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


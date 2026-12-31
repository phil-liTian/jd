using Mc.ClientUser.Service.ContractModel;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    public class SltParkServiceV2 : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 三里屯太古里 11124 11125
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public SltParkServiceV2(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private async Task<Tuple<string, InterfaceConfig>> Init(string method, Dictionary<string, string> dataDict, string parkCode)
        {
            var config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);
            var MethodConfig = config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));
            string secret = string.Empty;
            string iv = string.Empty;
            string parkFeeUrl = string.Empty;
            //string parkUrl = string.Empty;
            if (IsProduct)
            {
                if (config.ProConfig.ParkFeeUrl.Contains(";"))
                {
                    if (parkCode == "100111251")//南区
                    {
                        parkFeeUrl = config.ProConfig.ParkFeeUrl.Split(';')[0];
                        //parkUrl = config.ProConfig.ParkUrl.Split(';')[0];
                    }
                    else if (parkCode == "100111252")//北区
                    {
                        parkFeeUrl = config.ProConfig.ParkFeeUrl.Split(';')[1];
                        //parkUrl = config.ProConfig.ParkUrl.Split(';')[1];
                    }
                    config.ProConfig.ParkFeeUrl = parkFeeUrl;
                    //config.ProConfig.ParkUrl = parkUrl;
                }
                secret = config.ProConfig.ParkFeeEncryptKey.Split(',')[0];
                iv = config.ProConfig.ParkFeeEncryptKey.Split(',')[1];
            }
            else
            {
                if (config.PreConfig.ParkFeeUrl.Contains(";"))
                {
                    if (parkCode == "100111251")//南区
                    {
                        parkFeeUrl = config.PreConfig.ParkFeeUrl.Split(';')[0];
                        //parkUrl = config.PreConfig.ParkUrl.Split(';')[0];
                    }
                    else if (parkCode == "100111252")//北区
                    {
                        parkFeeUrl = config.PreConfig.ParkFeeUrl.Split(';')[1];
                        //parkUrl = config.PreConfig.ParkUrl.Split(';')[1];
                    }
                    config.PreConfig.ParkFeeUrl = parkFeeUrl;
                    //config.PreConfig.ParkUrl = parkUrl;

                }
                secret = config.PreConfig.ParkFeeEncryptKey.Split(',')[0];
                iv = config.PreConfig.ParkFeeEncryptKey.Split(',')[1];
            }
            var json = JsonConvert.SerializeObject(dataDict);
            var body = AESEncrypt(json, secret, iv);
            string sign = EncryptHelper.StrToMd5All(string.Format("{0}&{1}", body, secret));

            string headsTemp = MethodConfig.Headers.Replace("{a}", sign.ToLower());
            MethodConfig.Headers = headsTemp;

            return new Tuple<string, InterfaceConfig>(body, config);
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
                //0|非会员,1|银卡,2|金卡,3|黑卡,4|黑钻卡
                int vipGrade = 0;
                try
                {
                    if (!string.IsNullOrEmpty(memberMobile) || !string.IsNullOrEmpty(cardNo))
                    {
                        MallCardGetResponse mallCardRes = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = MallID, Mobile = memberMobile, CardNO = cardNo });
                        if (mallCardRes.Code == 1 && mallCardRes.Data != null)
                        {
                            switch (mallCardRes.Data.CardTitle)
                            {
                                case "银卡":
                                    vipGrade = 1;
                                    break;
                                case "金卡":
                                    vipGrade = 2;
                                    break;
                                case "黑卡":
                                    vipGrade = 3;
                                    break;
                                case "黑钻卡":
                                    vipGrade = 4;
                                    break;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                }

                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkId", parkId);
                dataDict.Add("plateNo", plateNo);
                dataDict.Add("barcode", barcode ?? "");
                dataDict.Add("freeMinutes", freeMinutes.ToString());
                dataDict.Add("freeAmount", freeAmount.ToString());

                dataDict.Add("memberGrade", vipGrade.ToString());
                var data = await Init("GetParkingPaymentInfo", dataDict, parkId);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   data.Item1
                }, 1, IsProduct, pid: PID, config: data.Item2, postData: JsonConvert.SerializeObject(dataDict));

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["feeId"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)contentJO["entryTime"]),
                            ParkingMinutes = (int)contentJO["parkingMinutes"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["totalAmount"], // 单位(分)                          
                            ParkingFee = (double)contentJO["unPayAmount"], // 单位(分)
                            FreeAmount = (double)contentJO["deductionAmount"], // 优惠总金额
                            PaidAmount = (double)contentJO["paidAmount"], // 已经支付过的金额
                            FeeAttachID = (string)contentJO["dzfpid"],//用于电子发票id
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
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                string payType = "0";//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliMinPay:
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

                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkId", order.ThirdParkCode);
                dataDict.Add("feeId", order.FeeID);
                dataDict.Add("orderNo", order.OrderTradeNo);
                dataDict.Add("thirdTradeNo", order.PaymentPlatformTradeNo ?? "");
                dataDict.Add("plateNo", order.PlateNo);
                dataDict.Add("barcode", order.Barcode ?? "");
                dataDict.Add("payTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                dataDict.Add("unPayAmount", order.ParkingFee.ToString());
                dataDict.Add("amount", order.OrderPrice.ToString());
                dataDict.Add("deductionAmount", order.FreeAmount.ToString());
                //dataDict.Add("deductionDetails", freeAmount.ToString());
                dataDict.Add("payChannel", order.PayChannel.ToString());
                dataDict.Add("payType", payType);
                //var feeTimeOffset3 = !string.IsNullOrEmpty(order.StandardFeeTimeOffset3) ? order.StandardFeeTimeOffset3 : "0";//停车券
                //var feeTimeOffset12 = !string.IsNullOrEmpty(order.CustomFeeTimeOffset12) ? order.CustomFeeTimeOffset12 : "0";//积分优惠时长（单位：分钟）必填，如无，填0
                //dataDict.Add("jifenMerch", (int.Parse(feeTimeOffset3) + int.Parse(feeTimeOffset12)).ToString());
                //会员权益（黑钻卡没优惠）和定制会员权益（黑钻卡）开关都开了
                var _freejifen = 0;
                var _freeHuiyuan = 0;
                if ((!string.IsNullOrEmpty(order.StandardFeeTimeOffset9) && !"0".Equals(order.StandardFeeTimeOffset9)) || (!string.IsNullOrEmpty(order.StandardFeeTimeOffset3) && !"0".Equals(order.StandardFeeTimeOffset3)) ||
                    (!string.IsNullOrEmpty(order.CustomFeeTimeOffset12) && !"0".Equals(order.CustomFeeTimeOffset12.Trim('.'))))//时长
                {
                    var feeTimeOffset3 = !string.IsNullOrEmpty(order.StandardFeeTimeOffset3) ? order.StandardFeeTimeOffset3 : "0";//停车券
                    var feeTimeOffset12 = !string.IsNullOrEmpty(order.CustomFeeTimeOffset12) ? order.CustomFeeTimeOffset12.Trim('.') : "0";//定制积分
                    var feeTimeOffset9 = !string.IsNullOrEmpty(order.StandardFeeTimeOffset9) ? order.StandardFeeTimeOffset9 : "0";//积分pro
                    dataDict.Add("jifenMerch", (int.Parse(feeTimeOffset3) + int.Parse(feeTimeOffset12) + int.Parse(feeTimeOffset9)).ToString());
                }
                else//金额
                {
                    var amountOffset3 = !string.IsNullOrEmpty(order.StandardFeeAmountOffest3) ? order.StandardFeeAmountOffest3 : "0";//停车券
                    var amountOffset12 = !string.IsNullOrEmpty(order.CustomFeeAmountOffest12) ? order.CustomFeeAmountOffest12.Trim('.') : "0";//定制积分
                    var amountOffset9 = !string.IsNullOrEmpty(order.StandardFeeAmountOffest9) ? order.StandardFeeAmountOffest9 : "0";//积分pro
                    _freejifen = (int.Parse(amountOffset3) + int.Parse(amountOffset12) + int.Parse(amountOffset9)) > order.ParkingFee ? (int)order.ParkingFee : (int.Parse(amountOffset3) + int.Parse(amountOffset12) + int.Parse(amountOffset9));
                    dataDict.Add("jifenMerch", _freejifen.ToString());
                }
                if ((!string.IsNullOrEmpty(order.StandardFeeTimeOffset2) && !"0".Equals(order.StandardFeeTimeOffset2)) ||
                    (!string.IsNullOrEmpty(order.CustomFeeTimeOffset11) && !"0".Equals(order.CustomFeeTimeOffset11.Trim('.'))))//时长
                {
                    var feeTimeOffset2 = !string.IsNullOrEmpty(order.StandardFeeTimeOffset2) ? order.StandardFeeTimeOffset2 : "0";//会员权益
                    var feeTimeOffset11 = !string.IsNullOrEmpty(order.CustomFeeTimeOffset11) ? order.CustomFeeTimeOffset11.Trim('.') : "0";//定制会员权益(黑钻卡)
                    dataDict.Add("huiyuanMerch", (int.Parse(feeTimeOffset2) + int.Parse(feeTimeOffset11)).ToString());
                }
                else//金额
                {
                    var amountOffset2 = !string.IsNullOrEmpty(order.StandardFeeAmountOffest2) ? order.StandardFeeAmountOffest2 : "0";//会员权益
                    var amountOffset11 = !string.IsNullOrEmpty(order.CustomFeeAmountOffest11) ? order.CustomFeeAmountOffest11.Trim('.') : "0";//定制会员权益(黑钻卡)
                    if (_freejifen == 0)
                    {
                        _freeHuiyuan = (int.Parse(amountOffset2) + int.Parse(amountOffset11)) > order.ParkingFee ? (int)order.ParkingFee : (int.Parse(amountOffset2) + int.Parse(amountOffset11));
                    }
                    else if (_freejifen > 0 && _freejifen < order.ParkingFee)
                    {
                        var remain = (int)order.ParkingFee - _freejifen;
                        _freeHuiyuan = (int.Parse(amountOffset2) + int.Parse(amountOffset11)) > remain ? remain : (int.Parse(amountOffset2) + int.Parse(amountOffset11));
                    }
                    dataDict.Add("huiyuanMerch", _freeHuiyuan.ToString());
                }
                //dataDict.Add("memberInfo", freeAmount.ToString());
                var data = await Init("PayParkingFee", dataDict, order.ThirdParkCode);
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        //对象处理
                        //var deduction = new List<DeductionDetail_WS>();
                        //if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                        //{
                        //    foreach (var item in order.DeductionDetails)
                        //    {
                        //        DeductionDetail_WS model = new DeductionDetail_WS();
                        //        model.Amount = item.Amount;
                        //        model.Identify = item.Identify;
                        //        model.Minutes = item.Minutes;
                        //        model.Type = item.Type;
                        //        deduction.Add(model);
                        //    }
                        //}

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           //order.ThirdParkCode,
                           //order.FeeID,
                           //order.OrderTradeNo,
                           //order.PaymentPlatformTradeNo,
                           //order.PlateNo,
                           //order.Barcode,
                           //DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                           //order.ParkingFee.ToString(),
                           //order.OrderPrice.ToString(),
                           //order.FreeAmount.ToString(),
                           //Newtonsoft.Json.JsonConvert.SerializeObject(deduction),
                           //order.PayChannel.ToString(),
                           //payType,
                           //Newtonsoft.Json.JsonConvert.SerializeObject(order.MemberInfo),you will have a different view after eating the delicious food
                           data.Item1
                        }, 1, IsProduct, pid: PID, config: data.Item2, postData: JsonConvert.SerializeObject(dataDict));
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
            res.Data = new List<CarLocInfo>();

            try
            {
                pageIndex = pageIndex > 1 ? pageIndex - 1 : 0;//从零开始
                //因为接口地址不同，所以需要调多次
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkId", "-1");
                dataDict.Add("plateNo", plateNo.ToUpper());
                dataDict.Add("pageIndex", pageIndex.ToString());
                dataDict.Add("pageSize", pageSize.ToString());
                var data = await Init("GetCarLocInfoList", dataDict, parkId);

                InterfaceConfig config = data.Item2;

                var urls = IsProduct ? config.ProConfig.ParkUrl.Split(';') : config.PreConfig.ParkUrl.Split(';');
                for (int i = 0; i < urls.Length; i++)
                {
                    if (IsProduct)
                        config.ProConfig.ParkUrl = urls[i];
                    else
                        config.PreConfig.ParkUrl = urls[i];

                    result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>
                    {
                       data.Item1
                    }, 0, IsProduct, pid: PID, config: config, postData: JsonConvert.SerializeObject(dataDict));

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["resCode"] == 0)
                        {
                            JArray array = (JArray)contentJO["data"];
                            if (array == null || array.Count == 0)
                                err = "无相关记录";
                            else
                            {
                                foreach (var pls in array)
                                {
                                    var parkIdStr = (string)pls["parkId"];
                                    var pre = string.IsNullOrWhiteSpace(parkIdStr) ? "" : parkIdStr.Substring(parkIdStr.Length - 1);
                                    res.Data.Add(new CarLocInfo()
                                    {
                                        ParkID = (int)pls["parkId"],
                                        ParkName = (string)pls["parkName"],
                                        AreaName = (string)pls["Area"],//区域
                                        SpaceNo = pre + (string)pls["spaceNo"],//停车位编号,加前缀区分南北车场同一车位号
                                        PlateNo = "",//PlateNo = string.IsNullOrWhiteSpace((string)pls["plateNo"]) ? plateNo : (string)pls["plateNo"],
                                        FloorName = (string)pls["floorName"],//楼层名称
                                        CarImage = (string)pls["image"],//车辆图片
                                                                        //EntryTime = (string)pls["entryTime"],//进场时间
                                                                        //ParkingMinutes = (string)pls["parkMinutes"],//已停放时长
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
            }
            catch (Exception ex)
            {
                err = string.Format("接口异常：{0}", ex.Message);
            }
            finally
            {
                if (res.Data?.Count > 0)//轮循2个结果拼接起来，没有数据第三方返回的resCode!=0
                {
                    err = "";
                }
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
                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string> { parkId.ToString() }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        JArray array = (JArray)contentJO["data"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            res.Data = new List<FreeSpaceNumInfo>();
                            for (int i = 0; i < array.Count; i++)
                            {
                                res.Data.Add(new FreeSpaceNumInfo()
                                {
                                    ParkCode = (string)array[i]["parkId"],
                                    ParkName = (string)array[i]["parkName"],
                                    FreeSpaceNum = (int)array[i]["freeSpaceNum"]//剩余车位数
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

        /// <summary>
        /// 加密 128位
        /// </summary>
        /// <param name="input"></param>
        /// <param name="key"></param>
        /// <param name="iv"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static string AESEncrypt(string input, string key, string iv)
        {
            // Check arguments.
            if (input == null || input.Length <= 0)
                throw new ArgumentNullException(nameof(input));
            if (key == null || key.Length <= 0)
                throw new ArgumentNullException(nameof(key));
            if (iv == null || iv.Length <= 0)
                throw new ArgumentNullException(nameof(iv));
            byte[] encrypted;


            // Create an Aes object
            // with the specified key and IV.
            using (var aesAlg = Aes.Create())
            {
                if (aesAlg == null) return null;
                aesAlg.Key = Encoding.UTF8.GetBytes(key);
                aesAlg.IV = Encoding.UTF8.GetBytes(iv);

                // Create the streams used for encryption.
                using (var msEncrypt = new MemoryStream())
                {
                    // Create an encryptor to perform the stream transform.
                    using (var csEncrypt = new CryptoStream(msEncrypt, aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV), CryptoStreamMode.Write))
                    {
                        using (var swEncrypt = new StreamWriter(csEncrypt))
                        {
                            //Write all data to the stream.
                            swEncrypt.Write(input);
                        }

                        encrypted = msEncrypt.ToArray();
                    }
                }
            }

            return Convert.ToBase64String(encrypted);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <param name="key"></param>
        /// <param name="iv"></param>
        /// <returns></returns>
        public static string AESDecrypt(string input, string key, string iv)
        {
            // Check arguments.
            if (input == null || input.Length <= 0)
                throw new ArgumentNullException(nameof(input));
            if (key == null || key.Length <= 0)
                throw new ArgumentNullException(nameof(key));
            if (iv == null || iv.Length <= 0)
                throw new ArgumentNullException(nameof(iv));

            // Declare the string used to hold
            // the decrypted text.
            string plaintext;

            // Create an Aes object
            // with the specified key and IV.
            using (var aesAlg = Aes.Create())
            {
                if (aesAlg == null) return null;
                aesAlg.Key = Encoding.UTF8.GetBytes(key);
                aesAlg.IV = Encoding.UTF8.GetBytes(iv);

                // Create the streams used for decryption.
                using (var msDecrypt = new MemoryStream(Convert.FromBase64String(input)))
                {
                    // Create a decryptor to perform the stream transform.
                    using (var csDecrypt = new CryptoStream(msDecrypt, aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV), CryptoStreamMode.Read))
                    {
                        using (var srDecrypt = new StreamReader(csDecrypt))
                        {
                            // Read the decrypted bytes from the decrypting stream
                            // and place them in a string.
                            plaintext = srDecrypt.ReadToEnd();
                        }
                    }
                }
            }

            return plaintext;
        }
    }
}

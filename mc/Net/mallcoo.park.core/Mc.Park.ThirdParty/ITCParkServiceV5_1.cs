using Mc.ClientUser.Service.ContractModel;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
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
    /// <summary>
    ///  ITCParkServiceV5 基础上，添加会员卡等级
    ///  定制服务，固定会员卡等级
    /// </summary>
    public class ITCParkServiceV5_1 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        ///  
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public ITCParkServiceV5_1(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private string cardId = "4940";

        /// <summary>
        /// 车场编号1,车场编号2
        /// </summary>
        /// <param name="parkId"></param>
        /// <returns>0|GetParkingPaymentInfo,1|GetParkingPaymentInfo1</returns>
        public int GetIndex(string parkId)
        {
            if (string.IsNullOrEmpty(MerchantId))
                return 0;
            int index = MerchantId.Split(',').ToList().IndexOf(parkId);
            return index;
        }

        /// <summary>
        /// des64解密
        /// </summary>
        /// <param name="encrypt">密文</param>
        /// <param name="key">密钥(8位长度的字符串)</param>
        /// <returns>明文</returns>
        public string DecryptString(string pToDecrypt)
        {
            DESCryptoServiceProvider des = new DESCryptoServiceProvider();
            byte[] inputByteArray = new byte[pToDecrypt.Length / 2];
            for (int x = 0; x < pToDecrypt.Length / 2; x++)
            {
                int i = (Convert.ToInt32(pToDecrypt.Substring(x * 2, 2), 16));
                inputByteArray[x] = (byte)i;
            }

            des.Key = UTF8Encoding.UTF8.GetBytes(ParkEncryptKey);//***************key与加密时的Key保持一致
            des.IV = UTF8Encoding.UTF8.GetBytes(Token);//*****************skey与加密时的IV保持一致

            MemoryStream ms = new MemoryStream();

            CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(), CryptoStreamMode.Write);
            cs.Write(inputByteArray, 0, inputByteArray.Length);
            cs.FlushFinalBlock();

            StringBuilder ret = new StringBuilder();
            return Encoding.UTF8.GetString(ms.ToArray());
        }

        /// <summary>
        /// 将获取到的时间转换成分钟
        /// </summary>
        /// <param name="total"></param>
        /// <returns></returns>
        public int Date(string total)
        {
            int hour = 0;
            int Minute = 0;


            if (total.Contains("天"))
            {
                string[] time = total.Split(new string[] { "天", "小时", "分钟" }, StringSplitOptions.RemoveEmptyEntries);
                if (time.Length == 3)
                {
                    hour = int.Parse(time[0]) * 24 + int.Parse(time[1]);
                    Minute = hour * 60 + int.Parse(time[2]);
                }
                else if (time.Length == 2)
                {
                    hour = int.Parse(time[0]) * 24;
                    Minute = hour * 60 + int.Parse(time[1]);
                }
            }
            else if (total.Contains("小时"))
            {
                string[] time = total.Split(new string[] { "小时", "分钟" }, StringSplitOptions.RemoveEmptyEntries);
                hour = int.Parse(time[0]);
                Minute = hour * 60;
                if (time.Length > 1)
                {
                    Minute = Minute + int.Parse(time[1]);
                }
            }
            else if (total.Contains("分钟"))
            {
                string[] time = total.Split(new string[] { "分钟" }, StringSplitOptions.RemoveEmptyEntries);
                Minute = int.Parse(time[0]);
            }
            return Minute;
        }

        private string getCardNo()
        {
            string cardIdRes = cardId;
            if (IsProduct && !string.IsNullOrWhiteSpace(Config.PreConfig.MerchantId))
            {
                cardIdRes = Config.PreConfig.MerchantId;
            }
            else if (!IsProduct && !string.IsNullOrWhiteSpace(Config.ProConfig.MerchantId))
            {
                cardIdRes = Config.ProConfig.MerchantId;
            }

            return cardIdRes;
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
                var method = GetIndex(parkId) == 0 ? "GetParkingPaymentInfo" : "GetParkingPaymentInfo1";
                var minutes = (freeMinutes / 60).ToString("f0");
                var freeAmountStr = freeAmount.ConvertUnit('/').ToString("f2");

                var cardNoOrigin = getCardNo();
                var mallcooDiamondCard = "0";

                if (!string.IsNullOrWhiteSpace(cardNo) && !string.IsNullOrWhiteSpace(memberMobile))
                {
                    var mallCardRes = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { CardNO = cardNo, MallID = Config.MallID, Mobile = memberMobile });
                    var mallCard = mallCardRes.Data;
                    if (mallCard != null && mallCard.CardTypeID != null)
                    {
                        mallcooDiamondCard = (cardNoOrigin == mallCard.CardTypeID.ToString() ? "1" : "0");
                    }
                }

                result = await HttpRequestUtil.SendRequest(MallID, method, new List<string>()
                {
                   "Pay",
                   "7",
                   plateNo,
                   "公众号",
                   minutes,
                   freeAmountStr,
                   mallcooDiamondCard
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    //解密返回数据
                    string decryptResult = DecryptString(result.Data.Response);
                    JObject contentJO = JObject.Parse(decryptResult);
                    if (contentJO["resCode"].ToString() == "200")
                    {
                        var contentJOD = contentJO["data"];
                        string offlineDeduction = string.Empty;
                        freeAmount += (double)contentJOD["HourToMoney"] * 100;
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJOD["out_trade_no"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)contentJOD["Clintime"]),
                            ParkingMinutes = Date((string)contentJOD["total_m_t"]),    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJOD["total_amount"] * 100, // 单位(分)                          
                            ParkingFee = (double)contentJOD["total_amount"] * 100, // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = 0, // 已经支付过的金额
                            OfflineDeduction = offlineDeduction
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
            string sign = string.Empty;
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
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.WxMin:
                        payType = "3";
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = "4";
                        break;
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                var method = GetIndex(order.ThirdParkCode) == 0 ? "PayParkingFee" : "PayParkingFee1";
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {

                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, method, new List<string>()
                        {
                          "UpdateOrderForMK",
                          order.FeeID,
                          order.PaymentPlatformTradeNo,
                          "002",
                          (Math.Round(order.TotalDiscount/100.0,2)).ToString(),
                          (((decimal)order.ParkingFee - (decimal)order.FreeAmount)/100<0?0:((decimal)order.ParkingFee - (decimal)order.FreeAmount)/100).ToString()
                        }, 1, IsProduct, pid: PID);
                        if (result.Code == 1)
                        {
                            //解密返回数据
                            string decryptResult = DecryptString(result.Data.Response);
                            result.Data.Response = decryptResult;
                        }
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"resCode\":\"200\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if (contentJO["resCode"].ToString() == "200")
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
                //string json = "{\"action\":\"Find\",\"plate_no\":"+plateNo+"}";
                //string data = DES64Encrypt(json);//{"action":"Find","plate_no":"{0}"}
                //string data = EncodeCBC(json); 

                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string> {
                   plateNo
                }, 0, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    //解密返回数据
                    string decryptResult = DecryptString(result.Data.Response);
                    JObject contentJO = JObject.Parse(decryptResult); ;
                    if (contentJO["resCode"].ToString() == "200")
                    {
                        var contentJOD = contentJO["data"];

                        res.Data = new List<CarLocInfo>();
                        res.Data.Add(new CarLocInfo()
                        {
                            //AreaName = (string)contentJO["dataItems"][0]["attributes"]["areaName"],
                            FloorName = (string)contentJOD["floor"],
                            SpaceNo = (string)contentJOD["number"],
                            PlateNo = plateNo,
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

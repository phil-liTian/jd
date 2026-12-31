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
    public class ITCParkServiceV2 : BaseParkService //已废弃 使用ITCParkService
    {
        #region 构造函数
        /// <summary>
        /// ITC车场 11277
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public ITCParkServiceV2(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        /// <summary>
        /// des64加密
        /// </summary>
        /// <param name="message">明文</param>
        /// <param name="key">密钥(8位长度的字符串)</param>
        /// <returns>密文</returns>
        public string DES64Encrypt(string message,PaddingMode paddingMode = PaddingMode.PKCS7)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                DES des = new DESCryptoServiceProvider();
                des.Key = Encoding.UTF8.GetBytes(ParkEncryptKey);
                des.IV = Encoding.UTF8.GetBytes(Token);
                des.Mode = CipherMode.ECB;////兼容其他语言的Des加密算法
                des.Padding = paddingMode;//自动补0 
                byte[] bytes = Encoding.UTF8.GetBytes(message);
                byte[] resultBytes = des.CreateEncryptor().TransformFinalBlock(bytes, 0, bytes.Length);
                return Convert.ToBase64String(resultBytes);
            }
            return "";
        }

        /// <summary>
        /// 加密CBC
        /// </summary>
        /// <param name="Text"></param>
        /// <returns></returns>
        public string EncodeCBC(string Text)
        {
            string result = string.Empty;
            if (Text != null && Text != "" )
            {
                System.Text.Encoding utf8 = System.Text.Encoding.UTF8;
                byte[] key = Convert.FromBase64String(ParkEncryptKey);
                byte[] iv = Encoding.UTF8.GetBytes(Token); //new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };      //当模式为ECB时，IV无用
                //byte[] iv = utf8.GetBytes("1234567800000000");
                byte[] data = utf8.GetBytes(Text);
                byte[] str3 = Des3EncodeCBC(key, iv, data);
                result = Convert.ToBase64String(str3);
            }
            return result;

        }

        /// <summary>
        /// DES3 CBC模式加密
        /// </summary>
        /// <param name="key">密钥</param>
        /// <param name="iv">IV</param>
        /// <param name="data">明文的byte数组</param>
        /// <returns>密文的byte数组</returns>
        public byte[] Des3EncodeCBC(byte[] key, byte[] iv, byte[] data)
        {
            //复制于MSDN
            try
            {
                // Create a MemoryStream.
                MemoryStream mStream = new MemoryStream();
                TripleDESCryptoServiceProvider tdsp = new TripleDESCryptoServiceProvider();
                tdsp.Mode = CipherMode.CBC;             //默认值
                tdsp.Padding = PaddingMode.PKCS7;       //默认值
                CryptoStream cStream = new CryptoStream(mStream,
                    tdsp.CreateEncryptor(key, iv),
                    CryptoStreamMode.Write);
                cStream.Write(data, 0, data.Length);
                cStream.FlushFinalBlock();
                byte[] ret = mStream.ToArray();

                // Close the streams.
                cStream.Close();
                mStream.Close();

                // Return the encrypted buffer.
                return ret;
            }
            catch (CryptographicException e)
            {
                Console.WriteLine("A Cryptographic error occurred: {0}", e.Message);
                return null;
            }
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
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   "Pay",
                   "7",
                   plateNo,
                   "公众号"
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    //解密返回数据
                    string decryptResult = DecryptString(result.Data.Response);
                    JObject contentJO = JObject.Parse(decryptResult); ;
                    if (contentJO["resCode"].ToString() == "200")
                    {
                        var contentJOD = contentJO["data"];
                        string offlineDeduction = string.Empty;
                        if (freeAmount > 0 && ((double)contentJOD["total_amount"] % 7 > 0))//首小时15元，之后每半小时7元
                        {
                            freeAmount += 100;
                        }
                        if (((double)contentJOD["total_amount"] % 7 > 0))//首小时15元，之后每半小时7元
                        {
                            offlineDeduction = "首小时补贴：1元";
                        }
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


                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {

                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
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

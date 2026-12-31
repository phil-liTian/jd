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
    /// 北京龙湖大兴街
    /// </summary>
    class bjlhParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 商场ID    龙湖北京大兴天街（2.0正式mallid=10548 2.0测试mallid=10549）
        /// 1.0已对接（1.0mallid=210） 正式接口地址：http://syhyif.longfor.com:7010/
        /// storeID=132
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public bjlhParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region 配套函数
        public static string StrToMd5ToUpper(string s)
        {
            System.Security.Cryptography.MD5 md5 = new System.Security.Cryptography.MD5CryptoServiceProvider();
            byte[] data = System.Text.Encoding.UTF8.GetBytes(s);//将字符编码为一个字节序列 
            byte[] md5data = md5.ComputeHash(data);//计算data字节数组的哈希值 
            md5.Clear();
            string str = "";
            for (int i = 0; i < md5data.Length; i++)
            {
                str += md5data[i].ToString("x").PadLeft(2, '0');
            }
            return str.ToUpper();
        }

        public static long ConvertDateTimeToUnixTimeStamp(DateTime time)
        {
            return (time.ToUniversalTime().Ticks - 621355968000000000) / 10000000;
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
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(
            string plateNo, string barcode, string cardNo,
            string memberCardID = "", string memberCardNo = "",
            string memberMobile = "", int freeMinutes = 0,
            double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                string UserName = "test";
                string parkSecretKey = "AIPARKER";
                string pId = "2015091501";
                long Timestamp = ConvertDateTimeToUnixTimeStamp(DateTime.Now);
                string Token = StrToMd5ToUpper(string.Format("{0}{1}{2}", UserName, Timestamp, parkSecretKey));
                //string data = string.Format("plateNo={0}", System.Web.HttpUtility.UrlEncode(plateNo).ToUpper());
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   pId,//pId
                   plateNo.ToUpper(),
                   UserName,//UserName
                   Token,//Token
                   Timestamp.ToString()//Timestamp
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        var data = contentJO["data"].First();
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)data["SerialNumber"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)data["inTime"]),
                            ParkingMinutes = (int)data["stayTime"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)data["totalAmount"], // 单位(分)        总金额                   
                            ParkingFee = (double)data["payable"], // 单位(分)  应付金额（减去优惠金额）
                            FreeAmount = (double)data["disccountAmount"], // 优惠总金额
                            //PaidAmount = (double)contentJO["paidAmount"], // 已经支付过的金额
                            PaidAmount = 0
                        };
                    }
                    else
                    {
                        err = (string)contentJO["resMsg"];
                    }

                    if (res.Data != null)
                    {
                        res.Data.FreeAmount = freeAmount;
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
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        string UserName = "test";
                        string parkSecretKey = "AIPARKER";
                        string pId = "2015091501";
                        long Timestamp = ConvertDateTimeToUnixTimeStamp(DateTime.Now);
                        string Token = StrToMd5ToUpper(string.Format("{0}{1}{2}", UserName, Timestamp, parkSecretKey));
                        //string data = string.Format("plateNo={0}", System.Web.HttpUtility.UrlEncode(plateNo).ToUpper());
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           pId,//pId
                           UserName,//UserName
                           Token,//Token
                           Timestamp.ToString(),//Timestamp
                           order.FeeID,//流水号
                           order.PayTime.HasValue?order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss"):DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),//支付时间(yyyy-MM-dd HH:mm:ss)
                           order.OrderNo,//支付订单号（商户唯一订单）
                           order.ParkingFee.ToString("##0"),//支付金额,单位为分
                           order.FreeAmount.ToString("##0"),//抵扣金额,单位为分
                           "0",//免费时长，，单位秒
                           "3",//支付方式(3：微信 ),这个地方有点问题，因为和龙湖那边的枚举不同
                           "0",//积分
                           "0",//积分抵扣金额, 单位为分
                           "0",//积分抵扣多少时间，单位分钟
                           //order.Bonus.ToString("##0"),//积分
                           //order.BonusAmountOffset.ToString("##0"),//积分抵扣金额, 单位为分
                           //order.BonusTimeOffset.ToString("##0"),//积分抵扣多少时间，单位分钟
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

    }
}

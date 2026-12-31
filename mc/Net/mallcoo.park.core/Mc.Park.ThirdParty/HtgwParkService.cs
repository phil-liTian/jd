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
    public class HtgwParkService : BaseParkService
    {
        #region 构造函数 
        /// <summary>
        /// 11269 红唐购物中心 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public HtgwParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        /// <summary>  
        /// 根据GUID获取16位的唯一字符串  
        /// </summary>  
        /// <param name=\"guid\"></param>  
        /// <returns></returns>  
        public string GuidTo16String()
        {
            long i = 1;
            foreach (byte b in Guid.NewGuid().ToByteArray())
                i *= ((int)b + 1);
            return string.Format("{0:x}", i - DateTime.Now.Ticks);
        }

        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string sign = string.Empty;
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                #region 获取报文头head
                string mid = GuidTo16String();
                StringBuilder str = new StringBuilder();
                Dictionary<string, object> dic = new Dictionary<string, object>();
                dic.Add("mcode", "200106");
                dic.Add("mid", mid);
                dic.Add("date", DateTime.Now.Date.ToString("yyyyMMdd"));
                dic.Add("time", DateTime.Now.ToString("HHmmss"));
                dic.Add("ver", "0001");
                dic.Add("msgatr", "20");
                dic.Add("safeflg", "11");
                foreach (var item in dic.Keys)
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        str.AppendFormat("{0}={1}&", item, dic[item].ToString());
                    }
                }
                str.AppendFormat("key={0}", ParkEncryptKey);
                sign = EncryptHelper.StrToMd5All(str.ToString()).ToUpper();
                dic.Add("mac", sign);
                #endregion

                #region 获取内容体body
                Dictionary<string, object> dicBody = new Dictionary<string, object>();
                dicBody.Add("system", 8);
                dicBody.Add("vehicleno", plateNo);
                dicBody.Add("cardno", barcode);
                dicBody.Add("payment", -1);
                dicBody.Add("paymode", -1);
                dicBody.Add("coupon_type", 0);//0：按小时优惠(第三方不能同时用时长和金额，所以权益都用时长抵扣)
                dicBody.Add("coupon_value", freeMinutes);
                #endregion


                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   Newtonsoft.Json.JsonConvert.SerializeObject(dic),
                   Newtonsoft.Json.JsonConvert.SerializeObject(dicBody),
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    var contentHead = contentJO["head"][0];
                    if (contentHead["rcode"].ToString() == "0000")
                    {
                        var contentJOD = contentJO["body"][0];
                        res.Data = new ParkingFeeInfo()
                        {
                            //FeeId = (string)contentJOD[""],//停简单交易号                          
                            EntryTime = DateTime.ParseExact((string)contentJOD["indate"] + (string)contentJOD["intime"], "yyyyMMddHHmmss", null),//入场时间
                            ParkingMinutes = (int)(double)contentJOD["times"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJOD["totalfee"] * 100, // 单位(分)                          
                            ParkingFee = ((double)contentJOD["lastfee"] + (double)contentJOD["discfee"]) * 100, // 单位(分)
                            FreeAmount = (double)contentJOD["discfee"] * 100, // 优惠总金额
                            PaidAmount = (double)contentJOD["historyfee"] * 100, //  已经支付过的金额
                            FeeAttachID = (string)contentJOD["lastfee"],
                        };
                    }
                    else
                    {
                        err = (string)contentHead["desc"];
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
                #region 获取报文头head
                string mid = GuidTo16String();
                StringBuilder str = new StringBuilder();
                Dictionary<string, object> dic = new Dictionary<string, object>();
                dic.Add("mcode", "200107");
                dic.Add("mid", mid);
                dic.Add("date", DateTime.Now.Date.ToString("yyyyMMdd"));
                dic.Add("time", DateTime.Now.ToString("HHmmss"));
                dic.Add("ver", "0001");
                dic.Add("msgatr", "20");
                dic.Add("safeflg", "11");
                foreach (var item in dic.Keys)
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        str.AppendFormat("{0}={1}&", item, dic[item].ToString());
                    }
                }
                str.AppendFormat("key={0}", ParkEncryptKey);
                sign = EncryptHelper.StrToMd5All(str.ToString()).ToUpper();
                dic.Add("mac", sign);
                #endregion

                #region 获取内容体body
                Dictionary<string, object> dicBody = new Dictionary<string, object>();
                dicBody.Add("system", 8);
                dicBody.Add("vehicleno", order.PlateNo);
                dicBody.Add("cardno", order.Barcode);
                //dicBody.Add("payfee", (order.ParkingFee / 100).ToString());
                dicBody.Add("coupon_type", 0);//0：按小时优惠(单位：分钟)
                dicBody.Add("coupon_value", order.DeductionDetails.Sum(x => x.Minutes));
                dicBody.Add("payfee", order.FeeAttachID);
                dicBody.Add("paymode", 5);
                dicBody.Add("paydate", DateTime.Now.Date.ToString("yyyyMMdd"));
                dicBody.Add("paytime", DateTime.Now.ToString("HHmmss"));

                #endregion

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {

                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                          Newtonsoft.Json.JsonConvert.SerializeObject(dic),
                          Newtonsoft.Json.JsonConvert.SerializeObject(dicBody),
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
                        var contentHead = contentJO["head"][0];
                        if (contentHead["rcode"].ToString() == "0000")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentHead["desc"];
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
                string sign = string.Empty;
                #region 获取报文头head
                string mid = GuidTo16String();
                StringBuilder str = new StringBuilder();
                Dictionary<string, object> dic = new Dictionary<string, object>();
                dic.Add("mcode", "200112");
                dic.Add("mid", mid);
                dic.Add("date", DateTime.Now.Date.ToString("yyyyMMdd"));
                dic.Add("time", DateTime.Now.ToString("HHmmss"));
                dic.Add("ver", "0001");
                dic.Add("msgatr", "20");
                dic.Add("safeflg", "11");
                foreach (var item in dic.Keys)
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        str.AppendFormat("{0}={1}&", item, dic[item].ToString());
                    }
                }
                str.AppendFormat("key={0}", ParkEncryptKey);
                sign = EncryptHelper.StrToMd5All(str.ToString()).ToUpper();
                dic.Add("mac", sign);
                #endregion

                #region 获取内容体body
                Dictionary<string, object> dicBody = new Dictionary<string, object>();
                dicBody.Add("vehicleno", plateNo);
                dicBody.Add("needphoto", "0");
                #endregion

                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>()
                {
                   Newtonsoft.Json.JsonConvert.SerializeObject(dic),
                   Newtonsoft.Json.JsonConvert.SerializeObject(dicBody),
                }, 0, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    var contentHead = contentJO["head"][0];
                    if (contentHead["rcode"].ToString() == "0000")
                    {
                        var contentJOD = contentJO["body"][0];
                        res.Data = new List<CarLocInfo>();
                        
                        var carLocInfo = new CarLocInfo()
                        {
                            //ParkID = (int)pls["parkId"],
                            //ParkName = (string)pls["parkName"],
                            //AreaName = (string)pls["area"],//区域
                            SpaceNo = (string)contentJOD["pointname"],//停车位编号
                            PlateNo = string.IsNullOrWhiteSpace((string)contentJOD["plateNo"]) ? plateNo : (string)contentJOD["plateNo"],
                            FloorName = ((string)contentJOD["pointremark"]).IndexOf(' ') >-1
                            ? ((string)contentJOD["pointremark"]).Substring(0, ((string)contentJOD["pointremark"]).IndexOf(' '))
                            : (string)contentJOD["pointremark"],//楼层名称
                            CarImage = (string)contentJOD["photourl"],//车辆图片
                            //EntryTime = DateTime.ParseExact((string)contentJOD["date"] + (string)contentJOD["time"], "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture).ToString(),//进场时间
                        };
                        if (!string.IsNullOrEmpty((string)contentJOD["date"]))
                        {
                            carLocInfo.EntryTime = DateTime.ParseExact((string)contentJOD["date"] + (string)contentJOD["time"], "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture).ToString();//进场时间
                        }
                        res.Data.Add(carLocInfo);
                    }
                    else
                    {
                        err = (string)contentHead["desc"];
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

using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mc.Park.ThirdParty
{
    public class FsznParkService_V2 : BaseParkService
    {

        #region 构造函数 
        /// <summary>
        /// 构造函数 
        /// 厂商：富士智能 商场ID 测试|10708
        /// </summary>
        /// <param name="mid"></param>
        public FsznParkService_V2(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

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

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                    plateNo
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    XmlDocument docRoot = new XmlDocument();
                    docRoot.XmlResolver = null;
                    docRoot.LoadXml(result.Data.Response);
                    XmlElement root = docRoot.DocumentElement;
                    StringReader Reader = new StringReader(root.InnerText);
                    docRoot.Load(Reader);
                    root = docRoot.DocumentElement;

                    string code = GetNodeInnerText(root.GetElementsByTagName("Code"));
                    string CarNo = GetNodeInnerText(root.GetElementsByTagName("CarNo"));
                    string ComeTime = GetNodeInnerText(root.GetElementsByTagName("ComeTime"));
                    string LastFeeTime = GetNodeInnerText(root.GetElementsByTagName("LastFeeTime"));
                    string ComeName = GetNodeInnerText(root.GetElementsByTagName("ComeName"));
                    string PicPath = GetNodeInnerText(root.GetElementsByTagName("PicPath"));
                    string GoTime = GetNodeInnerText(root.GetElementsByTagName("GoTime"));
                    string ParkFee = GetNodeInnerText(root.GetElementsByTagName("ParkFee"));
                    if (code == "0")
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = "",//停车场交易号                          
                            EntryTime = DateTime.Parse(ComeTime),
                            ParkingMinutes = (int)DateTime.Parse(GoTime).Subtract(DateTime.Parse(ComeTime)).TotalMinutes,    // 停车时长（分钟）
                            ParkingTotalFee = double.Parse(ParkFee).ConvertUnit('*'), // 单位(分)                          
                            ParkingFee = double.Parse(ParkFee).ConvertUnit('*'), // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = 0, // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = (code == "1" ? "不在场内" : "系统错误");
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
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           order.PlateNo,//"7777777",
                           order.EntryTime,//"2018-05-17 11:20:00",
                           DateTime.Parse(order.EntryTime).AddMinutes(order.ParkingMinutes).ToString("yyyy-MM-dd HH:mm:ss"),//"2018-05-17 11:32:00",
                           order.ParkingFee.ConvertUnit('/').ToString(),//"1",
                           "0",
                           "0",
                           "",
                           "0"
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
                        XmlDocument docRoot = new XmlDocument();
                        docRoot.XmlResolver = null;
                        docRoot.LoadXml(result.Data.Response);
                        XmlElement root = docRoot.DocumentElement;
                        StringReader Reader = new StringReader(root.InnerText);
                        docRoot.Load(Reader);
                        root = docRoot.DocumentElement;
                        string code = GetNodeInnerText(root.GetElementsByTagName("Code"));
                        if (code == "0")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = "";
                            switch (code)
                            {
                                case "1":
                                    err = "车辆未入场";
                                    break;
                                case "2":
                                    err = "计费不一致";
                                    break;
                                case "3":
                                    err = "缴费失败";
                                    break;
                                case "4":
                                    err = "系统错误";
                                    break;
                            }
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


        public static string GetNodeInnerText(XmlNodeList xmlNodeList)
        {
            string result = string.Empty;
            if (xmlNodeList != null && xmlNodeList.Count > 0)
            {
                var code = xmlNodeList[0];
                result = code.InnerText;
            }
            return result;
        }
    }
}

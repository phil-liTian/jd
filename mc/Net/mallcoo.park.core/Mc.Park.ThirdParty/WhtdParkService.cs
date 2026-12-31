using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 五环天地
    /// </summary>
    public class WhtdParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 商场ID  测试|10371   梅州客都汇:测试|10036  正式|10007    欣都龙城:测试|10145  正式|10144
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public WhtdParkService(long mid, bool isProduct = false, long pid = 0)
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
                #region 替换车牌号中的中文
                string pattern = @"[\u4e00-\u9fbb]";
                plateNo = Regex.Replace(plateNo, pattern, "");
                #endregion

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   parkId.ToString(),
                   plateNo,
                   barcode,
                   freeMinutes.ToString(),
                   freeAmount.ToString()
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    XmlDocument doc = new XmlDocument();
                    doc.XmlResolver = null;
                    doc.LoadXml(result.Data.Response);
                    XmlNode node = doc.LastChild.FirstChild.FirstChild;
                    string resCode = node.ChildNodes.Item(0).FirstChild != null ? node.ChildNodes.Item(0).FirstChild.Value : "";

                    /*
                     * 0<resCode>0</resCode>
			            1<resMsg></resMsg>
			            2<feeId>75</feeId>
			            3<entryTime>2018-03-29 14:50:57</entryTime>
			            4<parkMinutes>1398</parkMinutes>
			            5<totalAmount>10</totalAmount>
			            6<unPayAmount>10</unPayAmount>
			            7<deductionAmount>0</deductionAmount>
			            8<paidAmount>0</paidAmount>
			            9<offlineDeduction></offlineDeduction>
                     */
                    if (resCode == "0")
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = node.ChildNodes.Item(2).FirstChild != null ? node.ChildNodes.Item(2).FirstChild.Value : "",//停车场交易号                          
                            EntryTime = node.ChildNodes.Item(3).FirstChild != null ? DateTime.Parse(node.ChildNodes.Item(3).FirstChild.Value) : new DateTime(1990, 1, 1),
                            //ParkingMinutes = 100,//node.ChildNodes.Item(4).FirstChild!=null?int.Parse(node.ChildNodes.Item(4).FirstChild.Value):0,    // 停车时长（分钟）
                            //ParkingTotalFee = 100, //node.ChildNodes.Item(5).FirstChild!=null?double.Parse(node.ChildNodes.Item(5).FirstChild.Value):0, // 单位(分)                          
                            //ParkingFee = 100,//node.ChildNodes.Item(6).FirstChild != null ? double.Parse(node.ChildNodes.Item(6).FirstChild.Value):0, // 单位(分)
                            //FreeAmount = 100,//node.ChildNodes.Item(7).FirstChild != null ? double.Parse(node.ChildNodes.Item(7).FirstChild.Value):0, // 优惠总金额
                            ParkingMinutes = node.ChildNodes.Item(4).FirstChild != null ? int.Parse(node.ChildNodes.Item(4).FirstChild.Value) : 0,    // 停车时长（分钟）
                            ParkingTotalFee = node.ChildNodes.Item(5).FirstChild != null ? double.Parse(node.ChildNodes.Item(5).FirstChild.Value) : 0, // 单位(分)                          
                            ParkingFee = node.ChildNodes.Item(6).FirstChild != null ? double.Parse(node.ChildNodes.Item(6).FirstChild.Value) : 0, // 单位(分)
                            FreeAmount = node.ChildNodes.Item(7).FirstChild != null ? double.Parse(node.ChildNodes.Item(7).FirstChild.Value) : 0, // 优惠总金额
                            PaidAmount = node.ChildNodes.Item(8).FirstChild != null ? double.Parse(node.ChildNodes.Item(8).FirstChild.Value) : 0, // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = node.ChildNodes.Item(1).FirstChild != null ? node.ChildNodes.Item(1).FirstChild.Value : "";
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

                #region 替换车牌号中的中文
                string pattern = @"[\u4e00-\u9fbb]";
                var plateNO = Regex.Replace(order.PlateNo, pattern, "");
                #endregion

                //对象处理
                var deduction = new List<DeductionDetail_WS>();
                if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                {
                    foreach (var item in order.DeductionDetails)
                    {
                        DeductionDetail_WS model = new DeductionDetail_WS();
                        model.Amount = item.Amount;
                        model.Identify = item.Identify;
                        model.Minutes = item.Minutes;
                        model.Type = item.Type;
                        deduction.Add(model);
                    }
                }

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                       {
                           order.ThirdParkCode,
                           order.FeeID,
                           order.OrderTradeNo,
                           order.PaymentPlatformTradeNo,
                           plateNO,
                           order.Barcode,
                           DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                           order.ParkingFee.ToString(),
                           order.OrderPrice.ToString(),
                           order.FreeAmount.ToString(),
                           Newtonsoft.Json.JsonConvert.SerializeObject(deduction),
                           order.PayChannel.ToString(),
                           payType,
                           Newtonsoft.Json.JsonConvert.SerializeObject(order.MemberInfo),
                        }, 1, IsProduct, pid: PID);

                    if (result.Code == 1)
                    {
                        /*
                         <?xml version="1.0" encoding="UTF-8"?>
                        <SOAP-ENV:Envelope
                            xmlns:SOAP-ENV="http://schemas.xmlsoap.org/soap/envelope/"
                            xmlns:SOAP-ENC="http://schemas.xmlsoap.org/soap/encoding/"
                            xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
                            xmlns:xsd="http://www.w3.org/2001/XMLSchema"
                            xmlns:ns="http://tempuri.org/ns.xsd">
                            <SOAP-ENV:Body>
                                <ns:stPayResponse>
                                    <resCode>6</resCode>
                                    <resMsg>?????</resMsg>
                                </ns:stPayResponse>
                            </SOAP-ENV:Body>
                        </SOAP-ENV:Envelope>
                         */
                        XmlDocument doc = new XmlDocument();
                        doc.XmlResolver = null;
                        doc.LoadXml(result.Data.Response);
                        XmlNode node = doc.LastChild.FirstChild.FirstChild;
                        string resCode = node.ChildNodes.Item(0).FirstChild != null ? node.ChildNodes.Item(0).FirstChild.Value : "";
                        /*
                         0<resCode>6</resCode>
                          1<resMsg>?????</resMsg>
                         */
                        if (resCode == "0")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = node.ChildNodes.Item(1).FirstChild != null ? node.ChildNodes.Item(1).FirstChild.Value : "";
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
                    parkId.ToString(),
                    plateNo,
                    pageIndex.ToString(),
                    pageSize.ToString()
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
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
                                    ParkID = (int)pls["parkId"],
                                    ParkName = (string)pls["parkName"],
                                    AreaName = (string)pls["area"],//区域
                                    SpaceNo = (string)pls["spaceNo"],//停车位编号
                                    PlateNo = string.IsNullOrWhiteSpace((string)pls["plateNo"]) ? "" : (string)pls["plateNo"],
                                    FloorName = (string)pls["floorName"],//楼层名称
                                    CarImage = (string)pls["image"],//车辆图片
                                    EntryTime = (string)pls["entryTime"],//进场时间
                                    ParkingMinutes = (string)pls["parkMinutes"],//已停放时长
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
    }
}


//using Mc.Park.Entity;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 青岛万象城停车场
    /// </summary>
    public class QdwxcParkService : BaseParkService
    {
        #region 构造函数 110
        /// <summary>
        ///  商场ID 110
        /// </summary>
        /// <param name="mid"></param>
        public QdwxcParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {
            //MallIDList = new List<long> { 110 };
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

                var opTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var sign = EncryptHelper.StrToMd5All(string.Format("{0}{1}{2}", ParkFeeEncryptKey, opTime, ""));
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string> {
                    plateNo,
                    freeMinutes.ToString(),
                    freeAmount.ToString(),
                    opTime,
                    sign
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    XmlDocument docRoot = new XmlDocument();
                    docRoot.XmlResolver = null;
                    docRoot.LoadXml(result.Data.Response);
                    JObject contentJO = JObject.Parse(docRoot.InnerText);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["feeId"],//停车场交易号                          
                            EntryTime = DateTime.ParseExact((string)contentJO["entryTime"], "yyyy-MM-dd HH:mm:ss", null),//入场时间
                            ParkingMinutes = (int)contentJO["parkingMinutes"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["totalAmount"], // 单位(分)                          
                            ParkingFee = (double)contentJO["unPayAmount"], // 单位(分)
                            FreeAmount = (double)contentJO["deductionAmount"], // 优惠总金额
                            PaidAmount = (double)contentJO["paidAmount"], // 已经支付过的金额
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

                var opTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var sign = EncryptHelper.StrToMd5All(string.Format("{0}{1}{2}", ParkFeeEncryptKey, opTime, order.FeeID));

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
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
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string> {
                            order.FeeID,
                            order.OrderTradeNo,
                            order.PaymentPlatformTradeNo,
                            order.PlateNo,                            
                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            order.ParkingFee.ToString(),
                            order.OrderPrice.ToString(),
                            order.FreeAmount.ToString(),
                            order.PayChannel.ToString(),
                            payType,                        
                            GetDeduDetails(order.DeductionDetails),
                            order.MemberInfo!=null ? order.MemberInfo.Bonus.ToString() : "0",
                            order.MemberInfo!=null ? order.MemberInfo.CardGrade : "",
                            order.MemberInfo!=null ? order.MemberInfo.CardNo : "",
                            order.MemberInfo!=null ? order.MemberInfo.Mobile : "",
                            opTime,
                            sign
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "<s:Envelope xmlns:s=\"http://schemas.xmlsoap.org/soap/envelope/\"><s:Body><PayParkingFeeResponse xmlns=\"http://tempuri.org/\"><PayParkingFeeResult>{\"resCode\":\"0\",\"resMsg\":\"\",\"Introduction\":\"猫酷处理0元逻辑\"}</PayParkingFeeResult></PayParkingFeeResponse></s:Body></s:Envelope>";
                    }

                    if (result.Code == 1)
                    {
                        XmlDocument docRoot = new XmlDocument();
                        docRoot.XmlResolver = null;
                        docRoot.LoadXml(result.Data.Response);
                        JObject contentJO = JObject.Parse(docRoot.InnerText);

                        if ((string)contentJO["resCode"] == "0")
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
                err = string.Format("接口异常：{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }

            return res;
        }

        private string GetDeduDetails(List<DeductionDetail> dedus)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var dedu in dedus)
            {
                if (dedu.Type != Enum.DeductionType.ThirdPrivilege)
                {
                    sb.Append("<DeductionDetail xmlns=\"http://schemas.datacontract.org/2004/07/PkCenterAppEngineService\">");
                    sb.Append(dedu.ToString());
                    sb.Append("</DeductionDetail>");
                }
            }

            return sb.ToString();
        }
        #endregion

        #region 获取车位状态
        /// <summary>
        /// 获取车位状态
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="floorId"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<ParkingSpaceStatus>>> GetSpaceInfo(int parkId = 1, string floorId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<ParkingSpaceStatus>> res = new ResponseModel<List<ParkingSpaceStatus>>();

            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, "GetSpaceInfo", new List<string> { floorId }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if (contentJO["resCode"] != null && (byte)contentJO["resCode"] == 0)
                    {
                        JArray array = (JArray)contentJO["data"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            res.Data = new List<ParkingSpaceStatus>();
                            for (int i = 0; i < array.Count; i++)
                            {
                                res.Data.Add(new ParkingSpaceStatus()
                                {
                                    ParkID = (int)array[i]["parkId"],
                                    //ParkName = (string)array[i]["parkName"],
                                    SpaceNo = (string)array[i]["spaceNo"],//车位号
                                    Status = (int)array[i]["status"]//0:未占用 1:占用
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

        #region 获取空余车位数
        /// <summary>
        /// 获取空余车位数
        /// </summary>
        /// <param name="floorId">楼层ID ( >0: 查询指定楼层的空余车位数0：查询所有楼层的空余车位数(分组)-1：不使用楼层作为条件来分组显示；)</param>
        /// <param name="areaId">分区ID ( >0：查询指定区域的空余车位数0：查询所有区域的空余车位数(分组)-1：不使用区域作为条件来分组显示；)</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<FreeSpaceNumInfo>>> GetFreeSpaceNum(string parkId = "-1", int floorId = -1, int areaId = -1)
        {
            string err = string.Empty; ;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<FreeSpaceNumInfo>> res = new ResponseModel<List<FreeSpaceNumInfo>>();

            try
            {
                var args = new
                {
                    floorId = floorId,
                    areaId = areaId
                };
                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string> { floorId.ToString(), areaId.ToString() }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if (contentJO["resCode"] != null && (byte)contentJO["resCode"] == 0)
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
                                    ParkID = (int)array[i]["parkId"],
                                    ParkCode = (string)array[i]["parkId"],
                                    ParkName = (string)array[i]["parkName"],
                                    //AreaName = (string)array[i]["areaName"],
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
            int totalCount = 0;
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();

            try
            {
                pageIndex = pageIndex > 1 ? pageIndex - 1 : 0;//从零开始
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string> { plateNo, pageIndex.ToString(), pageSize.ToString() }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if (contentJO["resCode"] != null && (byte)contentJO["resCode"] == 0)
                    {
                        JArray array = (JArray)contentJO["data"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            totalCount = (int)contentJO["totalNum"];
                            res.Data = new List<CarLocInfo>();
                            foreach (var pls in array)
                            {
                                res.Data.Add(new CarLocInfo()
                                {
                                    ParkID = (int)pls["parkId"],
                                    ParkName = (string)pls["parkName"],
                                    FloorName = (string)pls["floorName"],//楼层名称
                                    AreaName = (string)pls["area"],//区域
                                    SpaceNo = (string)pls["spaceNo"],//停车位编号
                                    PlateNo = (string)pls["plateNo"],//车牌号
                                    CarImage = (string)pls["carImage"],//车辆图片
                                    EntryTime = (string)pls["inTime"],//进场时间
                                    ParkingMinutes = (string)pls["parkTime"],//已停放时长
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

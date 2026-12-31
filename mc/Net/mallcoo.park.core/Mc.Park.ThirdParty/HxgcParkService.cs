using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 海信广场
    /// 青岛（10290）
    /// 天津（10292）
    /// </summary>
    public class HxgcParkService : BaseParkService
    {
        #region 构造函数
        public HxgcParkService(long mid, bool isProduct = false, long pid = 0)
          : base(mid, isProduct, pid)
        {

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
                //pageIndex = pageIndex > 1 ? pageIndex - 1 : 0;//从零开始
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>
                {
                    plateNo,
                    pageIndex.ToString(),
                    pageSize.ToString()
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    XmlDocument docRoot = new XmlDocument();
                    docRoot.XmlResolver = null;
                    docRoot.LoadXml(result.Data.Response);
                    JObject contentJO = JObject.Parse(docRoot.InnerText);
                    if (contentJO["resCode"] != null && (byte)contentJO["resCode"] == 0)
                    {
                        JArray array = (JArray)contentJO["data"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            //totalCount = (int)contentJO["totalNum"];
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
                                    PlateNo = string.IsNullOrWhiteSpace((string)pls["plateNo"]) ? "" : (string)pls["plateNo"],//车牌号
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
                    XmlDocument docRoot = new XmlDocument();
                    docRoot.XmlResolver = null;
                    docRoot.LoadXml(result.Data.Response);
                    JObject contentJO = JObject.Parse(docRoot.InnerText);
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
                   parkId.ToString(),
                   plateNo,
                   barcode,
                   freeMinutes.ToString(),
                   freeAmount.ToString()
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    XmlDocument docRoot = new XmlDocument();
                    docRoot.XmlResolver = null;
                    docRoot.LoadXml(result.Data.Response);
                    JArray contentJO = JArray.Parse(docRoot.InnerText);
                    if ((int)contentJO[0]["Result"] == 1)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO[0]["ParkId"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)contentJO[0]["StartTime"]),
                            ParkingMinutes = (int)((double)contentJO[0]["Hours"] * 60),    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO[0]["Charge"] * 100.0, // 单位(分)                          
                            ParkingFee = (double)contentJO[0]["Charge"] * 100.0, // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = 0, // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = "车辆不在场";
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
                           order.FeeID,
                           (Math.Round(order.ParkingFee / (double)100.0, 2, MidpointRounding.AwayFromZero)).ToString()
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "[{\"Result\":\"1\",\"Introduction\":\"猫酷处理0元逻辑\"}]";
                    }

                    if (result.Code == 1)
                    {
                        XmlDocument docRoot = new XmlDocument();
                        docRoot.XmlResolver = null;
                        docRoot.LoadXml(result.Data.Response);
                        JArray contentJO = JArray.Parse(docRoot.InnerText);

                        if ((int)contentJO[0]["Result"] == 1)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = "车场方通知失败";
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

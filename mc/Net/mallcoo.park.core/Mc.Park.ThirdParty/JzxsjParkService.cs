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
    public class JzxsjParkService : BaseParkService
    {
        #region 构造函数  
        /// <summary>
        /// 构造函数   10265
        /// </summary>
        /// <param name="mid"></param>
        public JzxsjParkService(long mid, bool isProduct = false, long pid = 0)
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
                    XmlDocument doc = new XmlDocument();
                    doc.XmlResolver = null;
                    doc.LoadXml(result.Data.Response);
                    string parkFeeInfo = doc.InnerText;
                    string code = parkFeeInfo.GetXmlElementText("Code", true);//Code

                    if (parkFeeInfo != null && code == "0")
                    {
                        DateTime comeTime = DateTime.Parse(parkFeeInfo.GetXmlElementText("ComeTime", true));//入场时间
                        DateTime goTime = DateTime.Parse(parkFeeInfo.GetXmlElementText("GoTime", true));//出场时间
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeEndTime = goTime,
                            EntryTime = comeTime,
                            ParkingMinutes = (int)Math.Ceiling((goTime - comeTime).TotalMinutes),
                            ParkingTotalFee = double.Parse(parkFeeInfo.GetXmlElementText("ParkFee", true)) * 100.0,
                            ParkingFee = double.Parse(parkFeeInfo.GetXmlElementText("ParkFee", true)) * 100.0,
                            FreeAmount = freeAmount,
                        };
                    }
                    else if (parkFeeInfo != null && code == "1")
                    {
                        err = "不在场内";
                    }
                    else if (parkFeeInfo != null && code == "2")
                    {
                        err = "系统错误";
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
                          order.PlateNo,
                          order.EntryTime,
                          DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),//本次计费时间(费用精算截止时间)
                          (order.ParkingFee/100.0).ToString("f2")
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
                        XmlDocument doc = new XmlDocument();
                        doc.XmlResolver = null;
                        doc.LoadXml(result.Data.Response);
                        string carInfoNode = doc.InnerText;
                        if (carInfoNode != null && carInfoNode.GetXmlElementText("Code", true) == "0")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = carInfoNode.GetXmlElementText("DetailsInfo", true);
                        }

                        //if (carInfoNode != null && carInfoNode.Length != 0)
                        //{
                        //    if (carInfoNode.Substring(0, 1) == "0")
                        //    {
                        //        res.Data = true;
                        //    }
                        //    else
                        //    {
                        //        err = carInfoNode.Substring(1, carInfoNode.Length - 1);
                        //    }
                        //}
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
        /// 模糊找车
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
                result = await HttpRequestUtil.SendRequest(MallID, ParkEncryptKey, "yyyyMMdd", "GetCarLocInfoList", new
                {
                    plateNo = plateNo,
                    pageIndex = pageIndex,
                    pageSize = pageSize
                }, 0, IsProduct, pid: PID);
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
                                    PlateNo = plateNo,//车牌号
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

        /// <summary>
        /// 精确找车
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        //public override async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(string parkId, string plateNo, int pageIndex = 1, int pageSize = 4)
        //{
        //    string err = string.Empty;
        //    ResponseModel<ParkExternCall> result = null;
        //    ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();

        //    try
        //    {
        //        result = await HttpRequestUtil.SendRequest(MallID, ParkEncryptKey, "yyyyMMdd", "GetCarLocInfoList", new
        //        {
        //            plateNo = plateNo,
        //        }, 0, IsProduct, pid: PID);
        //        if (result.Code == 1)
        //        {
        //            JObject contentJO = JObject.Parse(result.Data.Response);
        //            if (contentJO["resCode"] != null && (byte)contentJO["resCode"] == 0)
        //            {
        //                JObject array = (JObject)contentJO["data"];
        //                if (array == null || array.Count == 0)
        //                    err = "无相关记录";
        //                else
        //                {
        //                    res.Data = new List<CarLocInfo>();
        //                    res.Data.Add(new CarLocInfo()
        //                    {
        //                        ParkID = (int)array["parkId"],
        //                        ParkName = (string)array["parkName"],
        //                        FloorName = (string)array["floorName"],//楼层名称
        //                        AreaName = (string)array["area"],//区域
        //                        SpaceNo = (string)array["spaceNo"],//停车位编号
        //                        PlateNo = (string)array["plateNo"],//车牌号
        //                        CarImage = (string)array["carImage"],//车辆图片
        //                        EntryTime = (string)array["inTime"],//进场时间
        //                        ParkingMinutes = (string)array["parkTime"],//已停放时长
        //                    });
        //                }
        //            }
        //            else
        //            {
        //                err = (string)contentJO["resMsg"];
        //            }
        //        }
        //        else
        //        {
        //            err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        err = string.Format("接口异常：{0}", ex.Message);
        //    }
        //    finally
        //    {
        //        HandleRes(err, res, result);
        //    }

        //    return res;
        //}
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
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<FreeSpaceNumInfo>> res = new ResponseModel<List<FreeSpaceNumInfo>>();

            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, ParkEncryptKey, "yyyyMMdd", "GetFreeSpaceNum", new
                {
                    floorId = floorId,
                    areaId = areaId,
                }, 0, IsProduct, pid: PID);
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

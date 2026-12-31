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
    /// 上海大悦城  紫光   测试：10023 正式：10024
    /// </summary>
    public class ShJoycityParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 商场ID 测试|42   正式|10024
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public ShJoycityParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion


        /// <summary>
        /// 模糊查询停车位列表
        /// </summary>
        /// <param name="plateNo">车牌号</param>
        /// <param name="pageIndex">页码（从0开始)</param>
        /// <param name="pageSize">页面大小</param>
        /// <param name="totalCount">总条数</param>
        /// <param name="err">错误信息</param>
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
                    Token,//appid
                    ParkFeeEncryptKey,//appkey
                    plateNo,
                    parkId.ToString(),
                    pageIndex.ToString(),
                    pageSize.ToString()
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["ChkApi"] == "1" && (string)contentJO["ChkInfo"] == "1" && (string)contentJO["SelectStatus"] == "1")
                    {
                        JArray array = contentJO["List"] as JArray;
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            res.Data = new List<CarLocInfo>();
                            foreach (var pls in array)
                            {
                                string entryTime = TimeHelper.ConvertUnixTimeStampToDateTime((string)pls["CLRCSJ"]).ToString("yyyy-MM-dd HH:mm:ss");//进场时间
                                res.Data.Add(new CarLocInfo()
                                {
                                    PlateNo = (string)pls["CPH"],
                                    CarImage = (string)pls["CLTP"],//车辆图片
                                    EntryTime = entryTime,
                                    FloorName = (string)pls["LCH"],//楼层名称
                                    AreaName =(string)pls["FQH"],//区域
                                    SpaceNo = (string)pls["TCW"],//停车位编号
                                    ParkID = 1,
                                    ParkName = "上海大悦城",
                                    ParkingMinutes = (DateTime.Now - DateTime.Parse(entryTime)).TotalMinutes.ToString("0."),//已停放时长
                                });
                            }
                        }
                    }
                    else
                    {
                        err = "车辆位置查询失败【远程接口返回的数据格式错误】";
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
                   Token,//appid
                   ParkFeeEncryptKey,//appkey
                   parkId.ToString(),
                   plateNo,
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["ChkApi"] == 1
                        && (int)contentJO["ChkInfo"] == 1
                        && (int)contentJO["SelectStatus"] == 1
                        && (int)contentJO["Count"] == 1)
                    {
                        JArray contentRes = (JArray)contentJO["List"];
                        if (contentRes != null && contentRes.Count > 0)
                        {
                            foreach (var contentres in contentRes)
                            {
                                res.Data = new ParkingFeeInfo()
                                {
                                    FeeId = (string)contentres["AccountID"],//停车场交易号                          
                                    EntryTime = TimeHelper.ConvertUnixTimeStampToDateTime((string)contentres["CLRCSJ"]), //入场时间
                                    ParkingMinutes = (int)contentres["TCSC"],    // 停车时长（分钟）
                                    ParkingTotalFee = (double)contentres["YSJE"], // 单位(分)                          
                                    ParkingFee = (double)contentres["SSJE"], // 单位(分)
                                    FreeAmount = freeAmount, // 优惠总金额
                                    PaidAmount = (double)contentres["LocalDiscountMoney"], // 已经支付过的金额
                                };
                            }
                        }
                        else
                        {
                            err = "未能找到停车信息";
                        }
                    }
                    else
                    {
                        err = "未能找到停车信息";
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
                string payType = order.OrderPrice == 0 ? "3" : (Dict.Get_PayTypeDict_Sd(order.PayType)).ToString();
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {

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

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            Token,//appid
                            ParkFeeEncryptKey,//appkey
                            order.ThirdParkCode,
                            order.PlateNo,
                            order.OrderPrice.ToString(),//SSJE
                            order.ParkingTotalFee.ToString(),//YSJE
                            order.ParkingMinutes.ToString(),
                            //Newtonsoft.Json.JsonConvert.SerializeObject(new ParkMemberInfo(order.MemberInfo.Mobile,order.MemberInfo.CardNo,order.MemberInfo.CardGrade,order.MemberInfo.Bonus)),
                            Newtonsoft.Json.JsonConvert.SerializeObject(order.MemberInfo),
                            Newtonsoft.Json.JsonConvert.SerializeObject(deduction),
                            order.FeeID,
                            payType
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

                        if ((int)contentJO["ChkApi"] == 2)
                            err = "KEY验证失败";
                        if ((int)contentJO["ChkInfo"] == 0)
                            err = "传入的参数错误";
                        if ((int)contentJO["SelectStatus"] == 0)
                            err = "查询异常";
                        if ((int)contentJO["StatusCode"] == 1)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                            err = "返回结果错误";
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

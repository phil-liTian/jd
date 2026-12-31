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
    /// 蓝海风-漫巷 10477 10476
    /// </summary>
    public class LhfMgParkService : BaseParkService
    {
        public LhfMgParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }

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
        /// <param name="parkId">车场ID parkCode</param>
        /// <returns></returns>
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            //plateNo = plateNoTest;
            //freeAmount = 100;

            var data = Newtonsoft.Json.JsonConvert.SerializeObject(new
            {
                parkId = parkId,
                plateNo = plateNo,
                barcode = barcode,
                freeMinutes = freeMinutes.ToString(),
                freeAmount = freeAmount.ToString(),
                DiscQrCode ="",
                NeedConnectPointSys=0
            });

            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                  Convert.ToBase64String(Encoding.GetEncoding("GB2312").GetBytes(data))
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    freeAmount = freeAmount < 0 ? 0 : freeAmount;
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["feeId"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)contentJO["entryTime"]),
                            ParkingMinutes = (int)contentJO["parkingMinutes"],    // 停车时长（分钟）
                            ParkingTotalFee = (int)contentJO["totalAmount"], // 单位(分) 总费用                          
                            ParkingFee = (double)contentJO["unPayAmount"], // 单位(分) 还需支付费用  ，支付的时候会减去优惠总金额
                            FreeAmount = (double)contentJO["deductionAmount"], // 优惠总金额
                            PaidAmount = (double)contentJO["paidAmount"],// 已经支付过的金额
                            FeeAttachID = (string)contentJO["In_LogID"],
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

        /// <summary>
        /// 停车费支付接口
        /// </summary>
        /// <param name="order">车费订单</param>
        /// <returns></returns>
        public override async Task<ResponseModel<bool>> PayParkingFee(ParkFeeOrder order)
        {
            //order.PayType = Park.Enum.PayType.AliPay;
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                #region 测试数据

                //order = new ParkFeeOrder()
                //{
                //    FeeID = "20180412154545746238",
                //    ParkingTotalFee = 26,
                //    PayType = PayType.AliAppPay,
                //    ParkingMinutes = 127
                //};

                #endregion

                string payType = "0";//3--微信，1-----支付宝
                if (order.OrderPrice > 0)
                {
                    switch (order.PayType)
                    {
                        case Park.Enum.PayType.AliAppPay:
                        case Park.Enum.PayType.AliWapPay:
                        case Park.Enum.PayType.AliNoSec:
                        case Park.Enum.PayType.AliJsPay:
                        case Park.Enum.PayType.AliPay:
                        case Park.Enum.PayType.AliPayWap:
                            payType = "1";
                            break;
                        case Park.Enum.PayType.WxNoSec:
                        case Park.Enum.PayType.WxMin:
                        case Park.Enum.PayType.WeixinPay:
                        case Park.Enum.PayType.MpPay:
                            payType = "3";
                            break;
                    }
                }

                var data = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    parkId = order.ThirdParkCode,
                    feeId = order.FeeID,
                    plateNo = order.PlateNo,
                    payTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    unPayAmount = order.ParkingFee.ToString(),
                    amount = order.OrderPrice.ToString(),//对方还是要传查费时的payable，所以需要改成orderprice，实际付的钱
                    deductionAmount = order.FreeAmount,
                    payChannel = 0,
                    payType = payType,
                    In_LogID = order.FeeAttachID,
                    barcode = order.Barcode,
                    NeedConnectPointSys =0,
                    iPark_Record_Id_Crm =0
                });

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           Convert.ToBase64String(Encoding.GetEncoding("GB2312").GetBytes(data))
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

                //var obj = Newtonsoft.Json.JsonConvert.SerializeObject(new
                //{
                //    carNumbelong = plateNo.Substring(0,1),
                //    carNumber = plateNo.Substring(1)
                //});


                pageIndex = pageIndex > 1 ? pageIndex - 1 : 0;//从零开始
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>()
                        {
                           plateNo.Substring(0,1),plateNo.Substring(1).ToUpper()
                        }, 0, IsProduct, pid: PID);


                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 1 && contentJO["data"] != null)
                    {
                        JArray array = (JArray)contentJO["data"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {

                            res.Data = new List<CarLocInfo>();
                            foreach (var pls in array)
                            {
                                res.Data.Add(new CarLocInfo()
                                {
                                    //ParkID = (int)contentJO["data"]["parkID"],
                                    ParkName = "",
                                    AreaName = "",//区域
                                    SpaceNo = ((string)pls["carPortCode"]),//停车位编号
                                    PlateNo = string.IsNullOrWhiteSpace((string)pls["carNum"]) ? "" : (string)pls["carNum"],
                                    FloorName = ((string)pls["parkLotName"]),//楼层名称
                                    CarImage = (string)pls["carImgUrl"],//车辆图片
                                    EntryTime = (string)pls["parkStart"],//进场时间
                                    ParkingMinutes = ((int)(DateTime.Now - DateTime.Parse((string)pls["parkStart"])).TotalMinutes).ToString(),//已停放时长(分钟)
                                });
                            }
                        }
                    }
                    else
                    {
                        err = "未查到停车信息";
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

    }
}

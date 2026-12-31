using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 宜泊
    /// https://www.yuque.com/fanxing-sdy1h/xha6qs/pnzall#p777P
    /// </summary>
    public class YiBoParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public YiBoParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        public static ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();

        public MethodConfig MethodConfig { get; private set; }

        #region 初始化配置信息
        private async Task<string> Init(string method, Dictionary<string, string> dataDict)
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));
            
            string WorkSign = ParkFeeEncryptKey;

            string sign = string.Empty;
            string tempData = string.Format("{0}{1}", Newtonsoft.Json.JsonConvert.SerializeObject(dataDict), WorkSign);
            sign = Mc.Park.ThirdParty.Util.EncryptHelper.StrToMd5All(tempData);

            return sign;
        }

        #endregion

        /// <summary>
        /// 宜泊非会员统一卡号
        /// </summary>
        private const string YB_CardNO = "null";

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
                string sign = string.Empty;

                Dictionary<string, string> dic = new Dictionary<string, string>();
                
                string method = "GetParkingPaymentInfo";
                List<string> list = new List<string>();
                cardNo = string.IsNullOrWhiteSpace(cardNo) ? YB_CardNO : cardNo;
                dic.Add("parkCode", parkId);
                dic.Add("carNo", plateNo);
               // dic.Add("extre", cardNo);

                sign = await Init(method, dic);

                list = new List<string>
                {
                    MerchantId,
                    sign,
                    parkId,
                    plateNo,
                  //  cardNo
                };
                //发送请求
                result = await HttpRequestUtil.SendRequest(MallID, method, list, 1, IsProduct, Config, MethodConfig, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["state"] == 0)
                    {
                        var resO = contentJO["result"];

                        dynamic temp = new ExpandoObject();
                        temp.result = resO;
                       // temp.mallCardNo = cardNo;
                        res.Data = new ParkingFeeInfo()
                        {
                          //  FeeId = (string)resO["tradeId"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)resO["enterTime"]),
                            ParkingMinutes = ((int)resO["allTime"]),    // 停车时长（分钟）
                            ParkingTotalFee = ((double)resO["paymentMoney"]).ConvertUnit(), // 单位(分)                          
                            ParkingFee = ((double)resO["paymentMoney"]).ConvertUnit(), // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            FeeAttachID = Newtonsoft.Json.JsonConvert.SerializeObject(temp)
                        };
                    }
                    else
                    {
                        err = (string)contentJO["desc"];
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
                string sign = string.Empty;
                Dictionary<string, string> dic = new Dictionary<string, string>();

                YiBoBackInfo tempO = new YiBoBackInfo();
                dynamic tempExtre = new ExpandoObject();
                string method = "PayParkingFee";

                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == method);
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                string payType = "4";//4其他支付方式
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliNoSec:
                    case Enum.PayType.AliMinPay:
                        payType = "2";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "3";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "1";
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = "4";
                        break;
                }
                
                tempO = Newtonsoft.Json.JsonConvert.DeserializeObject<YiBoBackInfo>(order.FeeAttachID);
                 
                dic.Add("parkCode", order.ThirdParkCode);
                dic.Add("carNo", order.PlateNo);
                dic.Add("payType", payType);
                dic.Add("paymentMoney", tempO.result.paymentMoney.ToString());
                dic.Add("totalMoney", tempO.result.totalMoney.ToString());
                dic.Add("enterTime", tempO.result.enterTime);
                dic.Add("exitTime", tempO.result.exitTime);
                dic.Add("qn", order.OrderTradeNo);

                sign = await Init(method, dic);

                #region
                List<string> list = new List<string>();

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        list = new List<string>
                        {
                            MerchantId,
                            sign,
                            tempO.result.parkCode,
                            tempO.result.carNo,
                            payType,
                            tempO.result.paymentMoney.ToString(),
                            tempO.result.totalMoney.ToString(),
                            tempO.result.enterTime,
                            tempO.result.exitTime,
                            order.OrderTradeNo,
                        };
                        //发送请求
                        result = await HttpRequestUtil.SendRequest(MallID, method, list, 1, IsProduct, Config, MethodConfig, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"state\":\"0\",\"desc\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((int)contentJO["state"] == 0)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["desc"];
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
                #endregion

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
                string sign = string.Empty;
                Dictionary<string, string> dic = new Dictionary<string, string>();

                string method = "GetFreeSpaceNum";
                List<string> list = new List<string>();
                dic.Add("parkCode", parkId);

                sign = await Init(method, dic);

                list = new List<string>
                {
                    MerchantId,
                    sign,
                    parkId
                };

                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", list, 0, IsProduct, methodConfig: MethodConfig, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["state"] == 0)
                    {
                        int numTotal = 0;
                        JArray array = (JArray)contentJO["result"];
                        foreach (var pls in array)
                        {
                            numTotal += (int)pls["num"];
                        }

                        res.Data = new List<FreeSpaceNumInfo>();
                        res.Data.Add(new FreeSpaceNumInfo()
                        {
                            ParkCode = parkId,
                            ParkName = "",
                            FreeSpaceNum = numTotal //剩余车位数
                        });
                    }
                    else
                    {
                        err = (string)contentJO["desc"];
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

class YiBoBackInfo
{
    #region 宜泊

    // <summary>
    /// 结果信息
    /// </summary>
    public YiBoResultInfo result { get; set; }

    #endregion
}

class YiBoResultInfo
{
    public string parkCode { get; set; }

    public string parkName { get; set; }

    public string carNo { get; set; }

    public double paymentMoney { get; set; }

    public double totalMoney { get; set; }

    public string enterTime { get; set; }

    public string exitTime { get; set; }

}
using Mc.Park.BaseRepository;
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
    /// 龙湖重庆时代天街 测试|10611，正式|10612
    /// </summary>
    public class LhCqsdtjParkService : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 龙湖重庆时代天街
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public LhCqsdtjParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private async Task Init(string parkCode)
        {
            Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);
            Dictionary<string, string> urlDict = new Dictionary<string, string>();
            string parkFeeUrl = IsProduct ? Config.ProConfig.ParkFeeUrl : Config.PreConfig.ParkFeeUrl;
           
            string[] urls = parkFeeUrl.Split('|', ',');
            for (int i = 0; i < urls.Length; i += 2)
            {
                urlDict.Add(urls[i], urls[i + 1]);
            }
            if (!urlDict.ContainsKey(parkCode))
            {
                throw new Exception("停车场编号不存在");
            }
            if (IsProduct)
            {
                Config.ProConfig.ParkFeeUrl = urlDict[parkCode];
            }
            else
            {
                Config.PreConfig.ParkFeeUrl = urlDict[parkCode]; ;
            }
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
                await Init(parkId);

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() { plateNo }, 1, IsProduct, Config, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    //var stateJO = contentJO["State"];
                    var dataJO = contentJO["Model"];
                    if ((bool)dataJO["Result"] && dataJO != null)
                    {
                        var deduJO = dataJO["lstDeduction"];
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["ID"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)dataJO["TollBeginTime"]),
                            LeavelTime = DateTime.Parse((string)dataJO["TollEndTime"]),
                            ParkingMinutes = (int)((DateTime)dataJO["TollEndTime"] - (DateTime)dataJO["TollBeginTime"]).TotalMinutes,    // 停车时长（分钟）
                            ParkingTotalFee = ((decimal)dataJO["TranAmount"]).ConvertUnit('*'), // 单位(分)                          
                            ParkingFee = ((decimal)dataJO["CashAmount"]).ConvertUnit('*'), //- (decimal)dataJO["DeductedAmount"] -(decimal)dataJO["DeductedHoursAmount"]).ConvertUnit('*'), // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            //PaidAmount = dataJO["payedMoney"] != null ? ((double)dataJO["payedMoney"]).ConvertUnit() : 0, // 已经支付过的金额
                            //OfflineDeduction = deduJO.ToString(),
                        };
                    }
                    else
                    {
                        err = (string)dataJO["ErrMessage"];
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
                await Init(order.ThirdParkCode);

                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                string pt = "0";
                //if (!Dict.PayTypeDict_Lh.TryGetValue(order.PayType, out pt))
                //    pt = "2";

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            order.PlateNo,
                            order.EntryTime,
                            order.OutTime.HasValue ?order.OutTime.Value.ToString("yyyy-MM-dd HH:mm:ss"):DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            ((decimal)order.ParkingFee).ConvertUnit('/').ToString(),
                            ((decimal)order.OrderPrice).ConvertUnit('/').ToString(),
                            //((decimal)order.FreeAmount).ConvertUnit('*').ToString(),
                            pt,
                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                        }, 1, IsProduct, Config, pid: PID);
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
                        //var stateJO = contentJO["State"];
                        var dataJO = contentJO["Model"];
                        if ((bool)dataJO["Result"] && dataJO != null)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)dataJO["ErrMessage"];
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
/*
 {"State":{"IsSucess":true,"IsError":false,"Code":0,"RecordAffected":0,"Describe":null},"Models":[{"TranAmount":44.0,"CashAmount":34.0,"DeductedAmount":0.0,"DeductedHours":3,"DeductedHoursAmount":10.0,"lstDeduction":[{"ID":3093,"ParkingId":"fff9170e-21a0-478d-9102-78bb06e9ab35","TokenId":"渝BKX499","DeductedType":1,"DeductedHour":3.0,"DeductedAmount":0.0000,"PaperNo":"","OperTime":"2018-04-20T18:11:38.313","OperNo":"System","OperName":"系统分配","MerchantId":"01c05df7-7076-4502-ba72-00574bc44e03","DeductedFrom":2,"Remark":"","Gid":"E89DBAD2-CDB2-4CBA-B71D-4164E28DA1EF","Rid":"9945D7AA-2D81-4233-9FA1-8103FD563296"}],"IsLeaveTimeout":1,"ToPayMinutes":0,"InTime":"2018-05-02T21:07:35","TollBeginTime":"2018-05-02T21:07:35","TollEndTime":"2018-05-04T10:24:29.0122745+08:00","Status":null,"Message":null,"MemberID":null,"MembCardId":null,"BonusCurr":null,"VIPDiscountHours":0,"VIPDiscountAmount":0.0,"DiscountHours":0,"DiscountAmount":0.0,"Result":true,"ErrMessage":"T01151001020A0C0E0F0F0F0F0F0F0F11131517191919191919191919270F00000000","ErrCode":0,"Gid":null,"ID":0,"Rid":null,"IsLegal":true}],"Model":{"TranAmount":44.0,"CashAmount":34.0,"DeductedAmount":0.0,"DeductedHours":3,"DeductedHoursAmount":10.0,"lstDeduction":[{"ID":3093,"ParkingId":"fff9170e-21a0-478d-9102-78bb06e9ab35","TokenId":"渝BKX499","DeductedType":1,"DeductedHour":3.0,"DeductedAmount":0.0000,"PaperNo":"","OperTime":"2018-04-20T18:11:38.313","OperNo":"System","OperName":"系统分配","MerchantId":"01c05df7-7076-4502-ba72-00574bc44e03","DeductedFrom":2,"Remark":"","Gid":"E89DBAD2-CDB2-4CBA-B71D-4164E28DA1EF","Rid":"9945D7AA-2D81-4233-9FA1-8103FD563296"}],"IsLeaveTimeout":1,"ToPayMinutes":0,"InTime":"2018-05-02T21:07:35","TollBeginTime":"2018-05-02T21:07:35","TollEndTime":"2018-05-04T10:24:29.0122745+08:00","Status":null,"Message":null,"MemberID":null,"MembCardId":null,"BonusCurr":null,"VIPDiscountHours":0,"VIPDiscountAmount":0.0,"DiscountHours":0,"DiscountAmount":0.0,"Result":true,"ErrMessage":"T01151001020A0C0E0F0F0F0F0F0F0F11131517191919191919191919270F00000000","ErrCode":0,"Gid":null,"ID":0,"Rid":null,"IsLegal":true}}

     */

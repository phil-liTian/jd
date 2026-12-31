using Mallcoo.Extensions;
using Mallcoo.XmlConfigHelper;
using Mc.Mall.Code;
using Mc.Park.Discount.Service;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service;
using Mc.Park.ThirdParty.Util;
using MongoDB.Driver;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 集团层控制
    ///  在 GhHlgcV2DiscountService 基础上更改，
    ///  支持未查询能够显示对应的优惠规则不可用提示。
    /// </summary>
    [ParameterCheck(true)]
    public class GhHlgcV3LimitDiscountService : HLServiceBase, IDiscountService, IDiscountService1
    {
        public GhHlgcV3LimitDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        /// <summary>
        /// 查询优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.ShowType = 0;
            result.Data.Status = true;
            result.Data.IsShow = true;
            //if (DateTime.Now.ToString("yyyy-MM-dd") == "2018-10-17")
            //{
            //    request.MallID = 10209;
            //}

            if (request == null || string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            string PlateNo = string.Empty;
            long ParkId = 0;
            bool isBarcode = false;

            if (!string.IsNullOrEmpty(request.ExtendFields))
            {
                var extend = JObject.Parse(request.ExtendFields);
                try
                {
                    PlateNo = (string)extend["PlateNo"];
                    long.TryParse(request.BusiID, out ParkId);
                }
                catch (Exception ex) { }
                if (string.IsNullOrWhiteSpace(PlateNo))
                {
                    isBarcode = true;
                    try
                    {
                        PlateNo = (string)extend["Barcode"];
                    }
                    catch (Exception ex) { }
                }
            }

            try
            {
                // 检查限制次数
                var rightset = await GetRightSet();
                if (!isBarcode && rightset != null)
                {
                    if (string.IsNullOrWhiteSpace(request.CardCode))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }

                    if (string.IsNullOrWhiteSpace(PlateNo))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }

                    var res = await CheckDiscountUsedInfo(request.MallID, request.ParkID, rightset, PlateNo, request.UID, request.CardCode);
                    if (res.Item1.Code != 1)
                    {
                        result.Code = res.Item1.Code;
                        result.Message = res.Item1.Message;
                        result.Data.IsShow = true;
                        result.Data.Status = false;
                        result.Data.ListTips = res.Item1.Message;
                        result.Data.RightsList.Add(new RightsModel());
                        return result;
                    }
                }

                var datetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var response = await HttpRequestUtil.SendRequest(request.MallID, "GetDiscounts", new List<string>()
            {
                appId,
                datetime,
                GetSign(datetime, request.MallID),
                request.Mobile,
                PlateNo
            }, 2, ConfigUtil.EnvironmentType == 2, pid: ParkId);

                if (response.Code == 1)
                {
                    var contentJO = JObject.Parse(response.Data.Response);
                    if ((int)contentJO["ReturnCode"] == 0)
                    {
                        if (contentJO.ContainsKey("BenefitList") && contentJO["BenefitList"] is JArray ja)
                        {
                            JArray contentJA = (JArray)contentJO["BenefitList"];
                            if (contentJA?.Count > 0)
                            {
                                foreach (var item in contentJA)
                                {
                                    if ((int)item["RemainUseTimes"] == 0)//剩余使用次数
                                        break;

                                    RightsModel m = new RightsModel();
                                    m.OrderRecord = request.OrderRecord;
                                    m.RightsID = (string)item["BenefitCode"];//权益编号
                                    m.RightsType = (int)item["ParkingFeeType"] == 1 ? 1 : 0;//停车计费类型 1小时，2金额
                                    m.Amount = (int)item["FreeParkingAmount"] * 100;//免费停车金额 元
                                    m.Minutes = (int)item["FreeParkingHours"] * 60;//免费停车小时数
                                    m.RightsName = (string)item["BenefitName"];//权益名称
                                    result.Data.RightsList.Add(m);
                                    break;
                                }
                                // 剩余次数为空
                                if (result.Data.RightsList.Count == 0)
                                {
                                    result.Data.Status = false;
                                    result.Data.ListTips = "暂无会员减免权益";
                                }
                            }
                            else
                            {
                                var msg = (string)contentJO["ReturnMessage"];
                                result.Data.Status = false;
                                result.Data.ListTips = !string.IsNullOrWhiteSpace(msg) ? msg : "暂无会员减免权益。";
                            }
                        }
                        else
                        {
                            var msg = (string)contentJO["ReturnMessage"];
                            result.Data.Status = false;
                            result.Data.ListTips = !string.IsNullOrWhiteSpace(msg) ? msg : "暂无会员减免权益。";
                        }
                    }
                    else
                    {
                        if (canTest(request.Mobile))
                        {
                            RightsModel m = new RightsModel();
                            m.OrderRecord = request.OrderRecord;
                            m.RightsID = "testOne";//奖赏编号
                            m.RightsType = 0;//停车计费类型 1小时，2金额
                            m.Amount = 2;//免费停车金额 元
                            m.Minutes = 0;//免费停车小时数
                            m.RightsName = "奖赏名称";//奖赏名称
                            result.Data.RightsList.Add(m);
                        }
                        else
                        {
                            var msg = (string)contentJO["ReturnMessage"];
                            result.Data.Status = false;
                            result.Data.ListTips = !string.IsNullOrWhiteSpace(msg) ? msg : "暂无会员减免权益。";
                        }
                    }
                }
                else if (response.Code == Code.CodeEnum.ThirdPartyEx.GetValue())
                {
                    //"ErrorCode":1103,"Message":"线下停车场缴费/查询接口异常，重试后仍有疑问，请咨询服务人员"
                    result.Code = Mc.Park.Code.CodeEnum.Exception.GetValue();
                    result.Message = "远程调用超时";
                    result.Data.IsShow = false;
                    return result;
                }
                else
                {
                    if (canTest(request.Mobile))
                    {
                        RightsModel m = new RightsModel();
                        m.OrderRecord = request.OrderRecord;
                        m.RightsID = "testOne";//奖赏编号
                        m.RightsType = 0;//停车计费类型 1小时，2金额
                        m.Amount = 2;//免费停车金额 元
                        m.Minutes = 0;//免费停车小时数
                        m.RightsName = "奖赏名称";//奖赏名称
                        result.Data.RightsList.Add(m);
                    }
                    else
                    {
                        result.Code = CodeEnum.Error.GetValue();
                        result.Message = CodeEnum.Error.GetDesc();
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.ThirdPartyEx.GetValue();
                result.Message = Code.CodeEnum.ThirdPartyEx.GetDesc();
                result.Data.IsShow = false;
            }
            finally
            {
                if (result.Data.IsShow && !result.Data.Status && result.Data.RightsList?.Count == 0)
                {
                    result.Data.RightsList.Add(new RightsModel()
                    {
                        OrderRecord = request.OrderRecord,
                        RightsID = "",
                        Amount = 0,
                        Minutes = 0,
                        RightsType = 0,
                    });
                }
            }
            return result;
        }

        /// <summary>
        /// 查询奖赏
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts1(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.ShowType = 2;
            result.Data.IsShow = true;
            result.Data.Status = true;
            //if (DateTime.Now.ToString("yyyy-MM-dd") == "2018-10-17")
            //{
            //    request.MallID = 10209;
            //}

            if (request == null || string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            string PlateNo = string.Empty;
            long ParkId = 0;
            bool isBarcode = false;

            if (!string.IsNullOrEmpty(request.ExtendFields))
            {
                var extend = JObject.Parse(request.ExtendFields);
                try
                {
                    PlateNo = (string)extend["PlateNo"];
                    long.TryParse(request.BusiID, out ParkId);
                }
                catch (Exception ex) { }
                if (string.IsNullOrWhiteSpace(PlateNo))
                {
                    isBarcode = true;
                    try
                    {
                        PlateNo = (string)extend["Barcode"];
                    }
                    catch (Exception ex) { }
                }
            }
            try
            {
                // 检查限制次数
                var rightset = await GetRightSet();
                if (!isBarcode && rightset != null)
                {
                    if (string.IsNullOrWhiteSpace(request.CardCode))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }

                    if (string.IsNullOrWhiteSpace(PlateNo))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }

                    var res = await CheckDiscountUsedInfo(request.MallID, request.ParkID, rightset, PlateNo, request.UID, request.CardCode);
                    if (res.Item1.Code != 1)
                    {
                        result.Code = res.Item1.Code;
                        result.Message = res.Item1.Message;
                        result.Data.IsShow = true;
                        result.Data.Status = false;
                        result.Data.ListTips = res.Item1.Message;
                        result.Data.RightsList.Add(new RightsModel());
                        return result;
                    }
                }
                var datetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var response = await HttpRequestUtil.SendRequest(request.MallID, "GetRewards", new List<string>()
            {
                appId,
                datetime,
                GetSign(datetime, request.MallID),
                request.Mobile,
                PlateNo
            }, 2, ConfigUtil.EnvironmentType == 2, pid: ParkId);

                if (response.Code == 1)
                {
                    var contentJO = JObject.Parse(response.Data.Response);

                    if ((int)contentJO["ReturnCode"] == 0)
                    {
                        if (contentJO.ContainsKey("RewardList") && contentJO["RewardList"] is JArray ja)
                        {
                            JArray contentJA = (JArray)contentJO["RewardList"];
                            if (contentJA?.Count > 0)
                            {
                                foreach (var item in contentJA)
                                {
                                    if ((int)item["InventoryQuantity"] == 0)//库存数量
                                        continue;

                                    RightsModel m = new RightsModel();
                                    m.OrderRecord = request.OrderRecord;
                                    m.RightsID = (string)item["RewardCode"];//奖赏编号
                                    m.RightsType = (int)item["ParkingFeeType"] == 1 ? 1 : 0;//停车计费类型 1小时，2金额
                                    m.Amount = (int)item["ParkingAmount"] * 100;//免费停车金额 元
                                    m.Minutes = (int)item["ParkingHours"] * 60;//免费停车小时数
                                    m.RightsName = (string)item["RewardName"];//奖赏名称
                                    result.Data.RightsList.Add(m);
                                }
                                // 剩余次数为空
                                if (result.Data.RightsList.Count == 0)
                                {
                                    result.Data.Status = false;
                                    result.Data.ListTips = "暂无会员积分减免权益";
                                }
                            }
                            else
                            {
                                var msg = (string)contentJO["ReturnMessage"];
                                result.Data.Status = false;
                                result.Data.ListTips = !string.IsNullOrWhiteSpace(msg) ? msg : "暂无会员积分减免权益。";
                            }
                        }
                        else
                        {
                            var msg = (string)contentJO["ReturnMessage"];
                            result.Data.Status = false;
                            result.Data.ListTips = !string.IsNullOrWhiteSpace(msg) ? msg : "暂无会员积分减免权益。";
                        }
                    }
                    else
                    {
                        if (canTest(request.Mobile))
                        {
                            RightsModel m = new RightsModel();
                            m.OrderRecord = request.OrderRecord;
                            m.RightsID = "testOne";//奖赏编号
                            m.RightsType = 0;//停车计费类型 1小时，2金额
                            m.Amount = 2;//免费停车金额 元
                            m.Minutes = 0;//免费停车小时数
                            m.RightsName = "奖赏名称";//奖赏名称
                            result.Data.RightsList.Add(m);
                        }
                        else
                        {
                            var msg = (string)contentJO["ReturnMessage"];
                            result.Data.Status = false;
                            result.Data.ListTips = !string.IsNullOrWhiteSpace(msg) ? msg : "暂无会员积分减免权益。";
                        }
                    }
                }
                else
                {
                    if (canTest(request.Mobile))
                    {
                        RightsModel m = new RightsModel();
                        m.OrderRecord = request.OrderRecord;
                        m.RightsID = "testOne";//奖赏编号
                        m.RightsType = 0;//停车计费类型 1小时，2金额
                        m.Amount = 2;//免费停车金额 元
                        m.Minutes = 0;//免费停车小时数
                        m.RightsName = "奖赏名称";//奖赏名称
                        result.Data.RightsList.Add(m);
                    }
                    else
                    {
                        result.Code = CodeEnum.Error.GetValue();
                        result.Message = CodeEnum.Error.GetDesc();
                        result.Data.IsShow = false;
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.ThirdPartyEx.GetValue();
                result.Message = Code.CodeEnum.ThirdPartyEx.GetDesc();
                result.Data.IsShow = false;
            }
            finally
            {
                if (result.Data.IsShow && !result.Data.Status && result.Data.RightsList?.Count == 0)
                {
                    result.Data.RightsList.Add(new RightsModel()
                    {
                        OrderRecord = request.OrderRecord,
                        RightsID = "",
                        Amount = 0,
                        Minutes = 0,
                        RightsType = 0,
                    });
                }
            }
            //result.Data.IsShow = result.Data.RightsList.Count > 0;
            //result.Data.ListTips = "";
            return result;
        }

        /// <summary>
        /// 核销优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            result.Data = new DeductRightsModel();
            ParkFeeOrder order = null;
            string insertID = string.Empty;
            //if (DateTime.Now.ToString("yyyy-MM-dd") == "2018-10-17")
            //{
            //    request.MallID = 10209;
            //}

            if (request == null || string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            try
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                string rightID = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                if (string.IsNullOrEmpty(rightID))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightID = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                if (!string.IsNullOrWhiteSpace(rightID) && (amount > 0 || minutes > 0))
                {
                    bool isBarcode = string.IsNullOrWhiteSpace(order.PlateNo);
                    // 检查限制次数
                    var rightset = await GetRightSet();
                    if (!isBarcode && rightset != null)
                    {
                        string PlateNo = !string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode;
                        InsertXtdDiscountUseInfoModel insertModel = new InsertXtdDiscountUseInfoModel();
                        insertModel.identify = "henglong_V3";
                        insertModel.type = 2;
                        insertModel.minutes = minutes;
                        insertModel.amount = (int)amount;
                        insertModel.rightIds = rightID;
                        insertModel.orderRecord = request.OrderRecord;
                        var res = await CheckDiscountUsedInfo(request.MallID, request.ParkID, rightset, PlateNo, request.UID, request.CardCode, func: InsertDiscountUseInfo, order: order, rightID: rightID, insertModel: insertModel);
                        if (res.Item1.Code != 1)
                        {
                            result.Code = res.Item1.Code;
                            result.Message = res.Item1.Message;
                            return result;
                        }
                        insertID = res.Item2;
                    }

                    var datetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    string parkingCode = string.Concat(order.FeeID, order.CreateTime.ToString("HHmmsss"), $"_V{request.OrderRecord}");
                    try
                    {
                        var response = await HttpRequestUtil.SendRequest(request.MallID, "UseDiscounts", new List<string>()
                    {
                        appId,
                        datetime,
                        GetSign(datetime, request.MallID),
                        request.Mobile,
                        parkingCode,
                        rightID,
                        "",
                        (!string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode)
                    }, 2, ConfigUtil.EnvironmentType == 2, pid: order.ParkID);
                        if (response.Code == 1)
                        {
                            var contentJO = JObject.Parse(response.Data.Response);
                            if ((int)contentJO["ReturnCode"] == 0 && (int)contentJO["BenifitRedempResult"]["RedempResultFlag"] == 0)
                            {
                                //result.Data.RightsID = (string)contentJO["BenifitRedempResult"]["RedempCode"];
                            }
                            else
                            {
                                if (canTest(request.Mobile))
                                {
                                }
                                else
                                {
                                    result.Code = CodeEnum.Fail.GetValue();
                                    result.Message = (string)contentJO["ReturnMessage"];
                                    return result;
                                }
                            }
                        }
                        else if (response.Code == Code.CodeEnum.ThirdPartyEx.GetValue())
                        {
                            //"ErrorCode":1103,"Message":"线下停车场缴费/查询接口异常，重试后仍有疑问，请咨询服务人员"
                            result.Code = Mc.Park.Code.CodeEnum.Exception.GetValue();
                            result.Message = "远程调用超时";
                            return result;
                        }
                        else
                        {
                            if (canTest(request.Mobile))
                            {

                            }
                            else
                            {
                                result.Code = CodeEnum.Error.GetValue();
                                result.Message = CodeEnum.Error.GetDesc();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        result.Code = Code.CodeEnum.ThirdPartyEx.GetValue();
                        result.Message = Code.CodeEnum.ThirdPartyEx.GetDesc();
                        return result;
                    }
                }
                else
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = $"订单优惠项{request.OrderRecord}为空";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.ThirdPartyEx.GetValue();
                result.Message = Code.CodeEnum.ThirdPartyEx.GetDesc();
            }
            finally
            {
                // 删除记录
                if (result.Code != 1 && !string.IsNullOrWhiteSpace(insertID))
                {
                    await jmRightUseInfoRepo.DeleteOneAsync(x => x.ID == insertID);
                    try
                    {
                        NLogFactory.Instance.Warn($"{request.MallID},{insertID},{Newtonsoft.Json.JsonConvert.SerializeObject(request)}");
                    }
                    catch
                    {
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// 核销奖赏
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts1(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            result.Data = new DeductRightsModel();
            ParkFeeOrderLog log = new ParkFeeOrderLog();
            ParkFeeOrder order = null;
            string insertID = string.Empty;
            //if (DateTime.Now.ToString("yyyy-MM-dd") == "2018-10-17")
            //{
            //    request.MallID = 10209;
            //}

            if (request == null || string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            try
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                string rightID = request.RightID;
                double amount = request.Amount;
                int minutes = 0;
                if (string.IsNullOrEmpty(rightID))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightID = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                if (!string.IsNullOrWhiteSpace(rightID) && (amount > 0 || minutes > 0))
                {
                    bool isBarcode = string.IsNullOrWhiteSpace(order.PlateNo);
                    // 检查限制次数
                    var rightset = await GetRightSet();
                    if (!isBarcode && rightset != null)
                    {
                        string PlateNo = !string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode;
                        InsertXtdDiscountUseInfoModel insertModel = new InsertXtdDiscountUseInfoModel();
                        insertModel.identify = "henglong_V31";
                        insertModel.type = 2;
                        insertModel.minutes = minutes;
                        insertModel.amount = (int)amount;
                        insertModel.rightIds = rightID;
                        insertModel.orderRecord = request.OrderRecord;
                        var res = await CheckDiscountUsedInfo(request.MallID, request.ParkID, rightset, PlateNo, request.UID, request.CardCode, func: InsertDiscountUseInfo, order: order, rightID: rightID, insertModel: insertModel);
                        if (res.Item1.Code != 1)
                        {
                            result.Code = res.Item1.Code;
                            result.Message = res.Item1.Message;
                            return result;
                        }
                        insertID = res.Item2;
                    }

                    var datetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    var rids = rightID.Split(',');
                    string data = "";
                    for (int i = 0; i < rids.Length; i++)
                    {
                        data += "{\"RewardCode\":\"" + rids[i] + "\",\"Quantity\":1},";
                    }
                    data = data.TrimEnd(',');
                    data = string.Format("[{0}]", data);
                    string parkingCode = string.Concat(order.FeeID, order.CreateTime.ToString("HHmmsss"), $"_V{request.OrderRecord}");
                    try
                    {
                        var response = await HttpRequestUtil.SendRequest(request.MallID, "UseRewards", new List<string>()
                        {
                            appId,
                            datetime,
                            GetSign(datetime, request.MallID),
                            request.Mobile,
                            parkingCode,
                            "",
                            data,
                            (!string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode)
                        }, 2, ConfigUtil.EnvironmentType == 2, pid: order.ParkID);
                        if (response.Code == 1)
                        {
                            var contentJO = JObject.Parse(response.Data.Response);
                            if ((int)contentJO["ReturnCode"] == 0/* && (int)contentJO["BenifitRedempResult"]["RedempResultFlag"] == 0*/)
                            {
                                //var contentJA = (JArray)contentJO["RewardRedempResultList"];
                                //result.Data.RightsID = (string)contentJA[0]["RedempCode"];
                            }
                            else
                            {
                                if (canTest(request.Mobile))
                                {
                                }
                                else
                                {
                                    result.Code = CodeEnum.Fail.GetValue();
                                    result.Message = (string)contentJO["ReturnMessage"];
                                    return result;
                                }
                            }
                        }
                        else if (response.Code == Code.CodeEnum.ThirdPartyEx.GetValue())
                        {
                            //"ErrorCode":1103,"Message":"线下停车场缴费/查询接口异常，重试后仍有疑问，请咨询服务人员"
                            result.Code = Mc.Park.Code.CodeEnum.Exception.GetValue();
                            result.Message = "远程调用超时";
                            return result;
                        }
                        else
                        {
                            if (canTest(request.Mobile))
                            {

                            }
                            else
                            {
                                result.Code = CodeEnum.Error.GetValue();
                                result.Message = CodeEnum.Error.GetDesc();
                            }
                        }
                    }
                    catch (Exception)
                    {
                        result.Code = Code.CodeEnum.ThirdPartyEx.GetValue();
                        result.Message = Code.CodeEnum.ThirdPartyEx.GetDesc();
                        return result;
                    }
                }
                else
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = $"订单优惠项{request.OrderRecord}为空";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.ThirdPartyEx.GetValue();
                result.Message = Code.CodeEnum.ThirdPartyEx.GetDesc();
            }
            finally
            {
                // 删除记录
                if (result.Code != 1 && !string.IsNullOrWhiteSpace(insertID))
                {
                    await jmRightUseInfoRepo.DeleteOneAsync(x => x.ID == insertID);
                    try
                    {
                        NLogFactory.Instance.Warn($"{request.MallID},{insertID},{Newtonsoft.Json.JsonConvert.SerializeObject(request)}");
                    }
                    catch
                    {
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// 回滚权益优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            ParkFeeOrderLog log = new ParkFeeOrderLog();
            ParkFeeOrder order = null;
            //if (DateTime.Now.ToString("yyyy-MM-dd") == "2018-10-17")
            //{
            //    request.MallID = 10209;
            //}

            if (request == null || string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            try
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                string rightsID = string.Concat(order.FeeID, order.CreateTime.ToString("HHmmsss"), $"_V{request.OrderRecord}");

                if (!string.IsNullOrWhiteSpace(rightsID))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    await jmRightUseInfoRepo.DeleteOneAsync(x => x.OrderTradeNo == order.OrderTradeNo && x.RightID == rightModel.RightsID);

                    var datetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    var response = await HttpRequestUtil.SendRequest(request.MallID, "RollbackDiscounts", new List<string>()
                    {
                        appId,
                        datetime,
                        GetSign(datetime, request.MallID),
                        request.Mobile,
                        rightsID,
                        (!string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode)
                    }, 2, ConfigUtil.EnvironmentType == 2, pid: order.ParkID);
                    if (response.Code == 1)
                    {
                        var contentJO = JObject.Parse(response.Data.Response);
                        if ((int)contentJO["ReturnCode"] == 0)
                        {
                        }
                        else
                        {
                            if (canTest(request.Mobile))
                            {
                            }
                            else
                            {
                                result.Code = CodeEnum.Fail.GetValue();
                                result.Message = (string)contentJO["ReturnMessage"];
                            }
                        }
                    }
                    else if (response.Code == Code.CodeEnum.ThirdPartyEx.GetValue())
                    {
                        //"ErrorCode":1103,"Message":"线下停车场缴费/查询接口异常，重试后仍有疑问，请咨询服务人员"
                        result.Code = Mc.Park.Code.CodeEnum.Exception.GetValue();
                        result.Message = "远程调用超时";
                        return result;
                    }
                    else
                    {
                        if (canTest(request.Mobile))
                        {

                        }
                        else
                        {
                            result.Code = CodeEnum.Error.GetValue();
                            result.Message = CodeEnum.Error.GetDesc();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.ThirdPartyEx.GetValue();
                result.Message = Code.CodeEnum.ThirdPartyEx.GetDesc();
            }
            return result;
        }

        public Task<RollbackStandardRightsResponse> RollbackDiscounts1(RollbackStandardRightsRequest request)
        {
            return RollbackDiscounts(request);
        }


        public const string appId = "Mallcoo";

        ConcurrentDictionary<long, string> secretDic = new ConcurrentDictionary<long, string>();
        //string secret = "SO8zQ4E@Pa7YMl8!J$@#&yh57jPkFxB^^NjMpbb^3kWvMFe!";//"XdeKjU6pG/I=3Xa2Hc6dwMc=YVFkmq7D1jo=arUlgHvSw6k=";
        private string GetSign(string requestTime,long mid)
        {
            string secret = string.Empty;
            if (secretDic.ContainsKey(mid))
                secret = secretDic[mid];
            else
            {
                secret = mid.GetDefaultConfig("hlgc_Secret", "SO8zQ4E@Pa7YMl8!J$@#&yh57jPkFxB^^NjMpbb^3kWvMFe!");
                secretDic[mid] = secret;
            }

            Dictionary<string, string> dic = new Dictionary<string, string>();
            dic.Add("AppId", appId);
            dic.Add("RequestTime", requestTime);

            //测试环境secret
            //if (new long[] { 10209 }.Contains(mid))
            //    secret = "XdeKjU6pG/I=3Xa2Hc6dwMc=YVFkmq7D1jo=arUlgHvSw6k=";

            dic.Add("Secret", secret);
            var para = JoinString(dic);

            var sign = SHA2Encrypt(para);
            return sign;
        }

        private string JoinString(Dictionary<string, string> dic)
        {
            StringBuilder sb = new StringBuilder();
            if (dic != null)
            {
                foreach (var item in dic)
                {
                    sb.Append(string.Format("{0}={1}&", item.Key, item.Value));
                }
            }
            if (sb.Length > 0)
            {
                sb.Remove(sb.Length - 1, 1);
            }
            return sb.ToString();
        }

        /// <summary>
        /// SHA2-256 加密
        /// </summary>
        /// <param name="sourceString">需要加密的字符串</param>
        /// <returns>数字签名</returns>
        public string SHA2Encrypt(string sourceString)
        {
            System.Security.Cryptography.SHA256CryptoServiceProvider sha256CSP = new System.Security.Cryptography.SHA256CryptoServiceProvider();
            byte[] byteTep = System.Text.Encoding.UTF8.GetBytes(sourceString);
            byte[] byteRes = sha256CSP.ComputeHash(byteTep);
            System.Text.StringBuilder sbRes = new System.Text.StringBuilder(byteRes.Length * 2);
            for (int i = 0; i < byteRes.Length; i++)
            {
                sbRes.Append(byteRes[i].ToString("X").PadLeft(2, '0'));
            }
            return sbRes.ToString();
        }
    }
}
/*
 GetDiscounts
 {"m":1,"d":{"RuleName":"港汇优惠","PanelTips":null,"ListTips":null,"IsShow":true,"Status":true,"ShowType":0,"SelectedMaxCount":0,"RightsList":[{"OrderRecord":"11","RightsID":"B00033","RightsName":"一小时停车优惠","RightsType":0,"Amount":2000.0,"Minutes":0}],"Sort":0},"e":null}
UseDiscounts
{"RewardRedempResultList":null,"BenifitRedempResult":{"RedempCode":"BR180813000002","BenefitCode":"B00033","CreateTime":"2018-08-13 11:02:55","RedempResultFlag":0,"RedempResultMessage":null},"AvailablePoints":0,"RedeemedPoints":0,"ReturnCode":0,"ReturnMessage":"权益兑换成功","ReturnTime":"2018-08-13 11:02:52"}
RollbackDiscounts
{"AvailablePoints":24500,"RedeemedPoints":500,"RefundablePoints":0,"UnRefundablePoints":0,"UnRefundableReason":"","ReturnCode":0,"ReturnMessage":null,"ReturnTime":"2018-08-13 13:45:11"}

GetRewards
{"m":1,"d":{"RuleName":"港汇优惠","PanelTips":null,"ListTips":null,"IsShow":true,"Status":true,"ShowType":2,"SelectedMaxCount":0,"RightsList":[{"OrderRecord":"11","RightsID":"R00027","RightsName":"测试用停车券奖赏","RightsType":0,"Amount":500.0,"Minutes":0}],"Sort":0},"e":null}
UseRewards
{"RewardRedempResultList":[{"RedempCode":"R180813000001","RewardCode":"R00027","CreateTime":"2018-08-13 03:11:09","RedempResultFlag":0,"RedempResultMessage":""}],"BenifitRedempResult":null,"AvailablePoints":24500,"RedeemedPoints":500,"ReturnCode":0,"ReturnMessage":"兑换成功","ReturnTime":"2018-08-13 11:11:06"}
RollbackDiscounts
{"AvailablePoints":25000,"RedeemedPoints":0,"RefundablePoints":500,"UnRefundablePoints":0,"UnRefundableReason":"","ReturnCode":0,"ReturnMessage":"操作成功","ReturnTime":"2018-08-13 13:47:16"}
 */

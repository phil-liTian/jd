using Elasticsearch.Net;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.MallcooPay.Entity;
using Mc.MessageCenter.Protocol.Std;
using Mc.Park.BaseRepository;
using Mc.Park.Discount.Service;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.DiscountService.WebApi.StandardService;
using Mc.Park.DiscountService.WebApi.ThirdService;
using Mc.Park.DiscountService.WebApi.Util;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Mc.PayCenter.Protocol.LaKaLa.Std;
using Nest;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.WebApi.DiscountCore
{
    public class DicountFactory : BasicParkService
    {
        public async Task<GetDiscountInitResponse> Query(GetDiscountRequest request)
        {
            GetDiscountInitResponse result = new GetDiscountInitResponse() { Data = new GetDiscountInitModel() };
            //优惠项列表
            List<DiscountSetting> discountSettingList = new List<DiscountSetting>();
            DiscountRuleSetting discountRuleSetting = new DiscountRuleSetting();

            #region 优惠项获取
            if (request.MallID <= 0)
            {
                result.Code = 1;
                result.Message = "无可用配置优惠项";
                return result;
            }
            discountSettingList = await GetDiscountSettingList(request.MallID, request.BusiID, request.BusiType, request.BindUID);
            if (discountSettingList == null || discountSettingList?.Count == 0)
            {
                result.Code = 1;
                result.Message = "无可用配置优惠项";
                return result;
            }
            #endregion

            if (string.IsNullOrEmpty(request.RefID) && string.IsNullOrEmpty(request.CardNo))
            {
                #region 会员信息获取

                UserGetResponse user = new UserGetResponse();
                UserCModel userModel = null;
                MallCardCModel mallCardModel = null;
                bool isUseFall = false, isCardFall = false;
                if (request.UID > 0)
                {
                    try
                    {
                        user = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = request.MallID, UID = request.UID });
                    }
                    catch (Exception ex)
                    {
                        isUseFall = true;
                        user.Code = -1;
                        user.Message = "查询用户中心异常，暂时无法使用用户信息";
                    }
                }
                if (user.Code == 1 && user.Data != null)
                {
                    userModel = user.Data;
                    //获取会员卡
                    try
                    {
                        var mallCardRes = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = true });
                        //添加会员卡冻结判断，提供参数
                        if (mallCardRes.Code == (int)Mall.Code.CodeEnum.MallCardIsNull)
                        {
                            isCardFall = true;
                        }
                        mallCardModel = mallCardRes.Data;
                    }
                    catch (Exception ex)
                    {
                        isUseFall = true;
                        user.Code = -1;
                        user.Message = "查询用户中心异常，暂时无法使用用户信息";
                        //result.Code = -1;
                    }
                }

                request.RefID = (isUseFall ? Code.CodeEnum.Exception.GetDesc() : (mallCardModel != null ? mallCardModel.RefID : ""));
                request.CardNo = (isUseFall ? Code.CodeEnum.Exception.GetDesc() : (mallCardModel != null ? mallCardModel.CardNo : ""));
                request.Mobile = (isUseFall ? Code.CodeEnum.Exception.GetDesc() : (mallCardModel != null ? mallCardModel.Mobile : ""));
                request.CardCode = (isUseFall ? Code.CodeEnum.Exception.GetDesc() : (mallCardModel != null ? mallCardModel.CardCode : ""));
                request.CardTitle = mallCardModel != null ? mallCardModel.CardTitle : "";
                request.CardTypeID = mallCardModel != null ? (mallCardModel.CardTypeID ?? 0) : 0;
                request.Bonus = (isUseFall ? -1 : (isCardFall ? -2 : (mallCardModel != null ? mallCardModel.Bonus : 0)));
                #endregion
            }

            #region 优惠详细获取
            List<RightsRuleModel> resultX = new List<RightsRuleModel>();
            Task<RightsRuleModel>[] tasks = new Task<RightsRuleModel>[discountSettingList.Count];
            long parkID = 0;
            long.TryParse(request.BusiID, out parkID);
            for (int i = 0; i < discountSettingList.Count; i++)
            {
                int j = i;
                GetStandardRightsRequest requestTemp = new GetStandardRightsRequest();
                requestTemp.MallID = request.MallID;
                requestTemp.BusiType = request.BusiType;
                requestTemp.BusiID = request.BusiID;
                requestTemp.ParkID = parkID;
                requestTemp.UID = request.UID;
                requestTemp.isNoSec = request.isNoSec;
                requestTemp.NeedPayAmount = request.NeedPayAmount;
                requestTemp.ParkingMinutes = request.ParkingMinutes;
                requestTemp.ExtendFields = request.ExtendFields;
                requestTemp.RefID = request.RefID;
                requestTemp.CardNo = request.CardNo;
                requestTemp.Mobile = request.Mobile;
                requestTemp.CardTitle = request.CardTitle;
                requestTemp.CardTypeID = request.CardTypeID;
                requestTemp.CardCode = request.CardCode;
                requestTemp.Bonus = request.Bonus;
                requestTemp.OrderRecord = discountSettingList[j].OrderRecord;
                requestTemp.DiscountName = discountSettingList[j].DiscountName;
                string queryUrl = discountSettingList[j].QueryUrl;

#if DEBUG
                //queryUrl = queryUrl.Replace("http://park.discount-t.mallcoo.cn/", "http://localhost:56913/");
                queryUrl = queryUrl.Replace("http://park.discount-t.mallcoo.cn/", "http://parkdiscount.m-t.mallcoo.cn/");
#endif
                if (Util.WebConfig.EnvironmentType == "1")//预发布
                {
                    queryUrl = queryUrl.Replace("http://park.discount.mallcoo.cn/", "http://park.discount-p.mallcoo.cn/");
                }
                if (queryUrl.Contains("/Third/"))
                {
                    requestTemp._ServiceName = queryUrl.Split('=')[1];
                }

                tasks[j] = Task.Run(() => GetDiscountItem(queryUrl, requestTemp));
            }
            Task.WaitAll(tasks);

            tasks.ToList().ForEach(x => resultX.Add(x.Result));
            result.Data.RightsRuleModelList = resultX;
            #endregion

            #region 优惠项限制规则获取
            discountRuleSetting = await discountRuleSettingRepo.GetItem(request.MallID, request.BusiType, request.BusiID);
            if (discountRuleSetting != null)
            {
                if (discountRuleSetting.MutexList?.Count > 0)
                {
                    List<ContractModel.MutexModel> temp = new List<ContractModel.MutexModel>();
                    discountRuleSetting.MutexList.ForEach(x =>
                    {
                        temp.Add(new ContractModel.MutexModel()
                        {
                            OrderRecordList = x.OrderRecordList
                        });
                    });
                    result.Data.DiscountLimit.MutexList = temp;
                }

                if (discountRuleSetting.UpperList?.Count > 0)
                {
                    List<ContractModel.UpperLimitModel> temp = new List<ContractModel.UpperLimitModel>();
                    discountRuleSetting.UpperList.ForEach(x =>
                    {
                        temp.Add(new ContractModel.UpperLimitModel()
                        {
                            OrderRecordList = x.OrderRecordList,
                            UpperAmount = x.UpperAmount
                        });
                    });
                    result.Data.DiscountLimit.UpperList = temp;
                }
            }
            #endregion

            return result;
        }

        /// <summary>
        /// 嵌入铜盾的查询接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetDiscountInitResponse> TDQuery(GetDiscountRequest request)
        {
            GetDiscountInitResponse result = new GetDiscountInitResponse() { Data = new GetDiscountInitModel() };
            //优惠项列表
            List<DiscountSetting> discountSettingList = new List<DiscountSetting>();
            DiscountRuleSetting discountRuleSetting = new DiscountRuleSetting();

            #region 优惠项获取
            if (request.MallID <= 0)
            {
                result.Code = 1;
                result.Message = "无可用配置优惠项";
                return result;
            }
            discountSettingList = await GetDiscountSettingList(request.MallID, request.BusiID, request.BusiType, request.BindUID);
            if (discountSettingList == null || discountSettingList?.Count == 0)
            {
                result.Code = 1;
                result.Message = "无可用配置优惠项";
                return result;
            }
            #endregion
            UserCModel userModel = null;
            MallCardCModel mallCardModel = null;
            if (string.IsNullOrEmpty(request.RefID) && string.IsNullOrEmpty(request.CardNo))
            {
                #region 会员信息获取

                UserGetResponse user = new UserGetResponse();
                bool isUseFall = false, isCardFall = false;
                if (request.UID > 0)
                {
                    try
                    {
                        user = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = request.MallID, UID = request.UID });
                    }
                    catch (Exception ex)
                    {
                        isUseFall = true;
                        user.Code = -1;
                        user.Message = "查询用户中心异常，暂时无法使用用户信息";
                    }
                }
                if (user.Code == 1 && user.Data != null)
                {
                    userModel = user.Data;
                    //获取会员卡
                    try
                    {
                        var mallCardRes = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = true });
                        //添加会员卡冻结判断，提供参数
                        if (mallCardRes.Code == (int)Mall.Code.CodeEnum.MallCardIsNull)
                        {
                            isCardFall = true;
                        }
                        mallCardModel = mallCardRes.Data;
                    }
                    catch (Exception ex)
                    {
                        isUseFall = true;
                        user.Code = -1;
                        user.Message = "查询用户中心异常，暂时无法使用用户信息";
                        //result.Code = -1;
                    }
                }

                request.RefID = (isUseFall ? Code.CodeEnum.Exception.GetDesc() : (mallCardModel != null ? mallCardModel.RefID : ""));
                request.CardNo = (isUseFall ? Code.CodeEnum.Exception.GetDesc() : (mallCardModel != null ? mallCardModel.CardNo : ""));
                request.Mobile = (isUseFall ? Code.CodeEnum.Exception.GetDesc() : (mallCardModel != null ? mallCardModel.Mobile : ""));
                request.CardCode = (isUseFall ? Code.CodeEnum.Exception.GetDesc() : (mallCardModel != null ? mallCardModel.CardCode : ""));
                request.CardTitle = mallCardModel != null ? mallCardModel.CardTitle : "";
                request.CardTypeID = mallCardModel != null ? (mallCardModel.CardTypeID ?? 0) : 0;
                request.Bonus = (isUseFall ? -1 : (isCardFall ? -2 : (mallCardModel != null ? mallCardModel.Bonus : 0)));
                #endregion
            }

            if (request.BusiType == 0)
            {
                string PlateNo = string.Empty;
                string UUID = string.Empty;
                if (!string.IsNullOrEmpty(request.ExtendFields))
                {
                    var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
                    try
                    {
                        PlateNo = (string)extend["PlateNo"];
                        UUID = (string)extend["UUID"];
                    }
                    catch (Exception ex) { }
                }
                #region 铜盾
                string province = string.Empty;
                string city = string.Empty;
                if (!string.IsNullOrWhiteSpace(PlateNo))
                {
                    Mc.Park.Service.LicensePlateAnalyzer.TryParse(PlateNo, out province, out city);
                }
                StringBuilder ext_discount_methods = new StringBuilder();
                StringBuilder ext_points_count = new StringBuilder();
                StringBuilder ext_deduct_points = new StringBuilder();
                StringBuilder ext_coupon_type = new StringBuilder();
                try
                {
                    if (discountSettingList?.Count > 0)
                    {
                        ext_discount_methods.Append($"{String.Join(",", discountSettingList.Select(x => x.DiscountName).ToArray())}");
                    }
                    else
                    {
                        ext_discount_methods.Append("无优惠");
                    }
                    ext_points_count.Append($"{mallCardModel?.Bonus}");
                    // 查询的时候没有可使用优惠的信息
                    ext_deduct_points.Append("");
                    ext_coupon_type.Append("");
                }
                catch { }
                // 铜盾处理
                Mc.Park.Service.ContractModel.TONGDUN.Ext ext = new Mc.Park.Service.ContractModel.TONGDUN.Ext()
                {
                    ext_plate_number = PlateNo,
                    ext_plate_province = province,
                    ext_platep_city = city,
                    ext_discount_methods = ext_discount_methods.ToString(),
                    ext_points_count = ext_points_count.ToString(),
                    ext_deduct_points = ext_deduct_points.ToString(),
                    ext_coupon_type = ext_coupon_type.ToString(),
                    ext_account_level = mallCardModel?.CardTitle,
                    ext_is_member = mallCardModel == null ? "否" : "是"
                };
                Mc.Park.Service.TDIdentifyUtil.Intercept(request.MallID, (request.UID > 0 ? request.UID.ToString() : UUID), 1, ext, request.Mobile, null, 0);

                #endregion
            }

            #region 优惠详细获取
            List<RightsRuleModel> resultX = new List<RightsRuleModel>();
            Task<RightsRuleModel>[] tasks = new Task<RightsRuleModel>[discountSettingList.Count];
            long parkID = 0;
            long.TryParse(request.BusiID, out parkID);
            for (int i = 0; i < discountSettingList.Count; i++)
            {
                int j = i;
                GetStandardRightsRequest requestTemp = new GetStandardRightsRequest();
                requestTemp.MallID = request.MallID;
                requestTemp.BusiType = request.BusiType;
                requestTemp.BusiID = request.BusiID;
                requestTemp.ParkID = parkID;
                requestTemp.UID = request.UID;
                requestTemp.isNoSec = request.isNoSec;
                requestTemp.NeedPayAmount = request.NeedPayAmount;
                requestTemp.ParkingMinutes = request.ParkingMinutes;
                requestTemp.ExtendFields = request.ExtendFields;
                requestTemp.RefID = request.RefID;
                requestTemp.CardNo = request.CardNo;
                requestTemp.Mobile = request.Mobile;
                requestTemp.CardTitle = request.CardTitle;
                requestTemp.CardTypeID = request.CardTypeID;
                requestTemp.CardCode = request.CardCode;
                requestTemp.Bonus = request.Bonus;
                requestTemp.OrderRecord = discountSettingList[j].OrderRecord;
                requestTemp.DiscountName = discountSettingList[j].DiscountName;
                requestTemp.DiscountDetailType = discountSettingList[j].DiscountType.GetValue();
                string queryUrl = discountSettingList[j].QueryUrl;

#if DEBUG
                //queryUrl = queryUrl.Replace("http://park.discount-t.mallcoo.cn/", "http://localhost:56913/");
                queryUrl = queryUrl.Replace("http://park.discount-t.mallcoo.cn/", "http://parkdiscount.m-t.mallcoo.cn/");
#endif
                if (Util.WebConfig.EnvironmentType == "1")//预发布
                {
                    queryUrl = queryUrl.Replace("http://park.discount.mallcoo.cn/", "http://park.discount-p.mallcoo.cn/");
                }
                if (queryUrl.Contains("/Third/"))
                {
                    requestTemp._ServiceName = queryUrl.Split('=')[1];
                }

                tasks[j] = Task.Run(() => GetDiscountItem(queryUrl, requestTemp));
            }
            Task.WaitAll(tasks);

            tasks.ToList().ForEach(x => resultX.Add(x.Result));
            result.Data.RightsRuleModelList = resultX;
            #endregion

            #region 优惠项限制规则获取
            discountRuleSetting = await discountRuleSettingRepo.GetItem(request.MallID, request.BusiType, request.BusiID);
            if (discountRuleSetting != null)
            {
                if (discountRuleSetting.MutexList?.Count > 0)
                {
                    List<ContractModel.MutexModel> temp = new List<ContractModel.MutexModel>();
                    discountRuleSetting.MutexList.ForEach(x =>
                    {
                        temp.Add(new ContractModel.MutexModel()
                        {
                            OrderRecordList = x.OrderRecordList
                        });
                    });
                    result.Data.DiscountLimit.MutexList = temp;
                }

                if (discountRuleSetting.UpperList?.Count > 0)
                {
                    List<ContractModel.UpperLimitModel> temp = new List<ContractModel.UpperLimitModel>();
                    discountRuleSetting.UpperList.ForEach(x =>
                    {
                        temp.Add(new ContractModel.UpperLimitModel()
                        {
                            OrderRecordList = x.OrderRecordList,
                            UpperAmount = x.UpperAmount
                        });
                    });
                    result.Data.DiscountLimit.UpperList = temp;
                }
            }
            #endregion

            return result;
        }

        /// <summary>
        /// 优惠核心配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetDiscountSettingListResponse> GetDiscountSettingList(GetDiscountSettingListRequest request)
        {
            GetDiscountSettingListResponse result = new GetDiscountSettingListResponse() { Data = new List<GetDiscountSettingListModel>() };
            var discountSettingList = await discountSettingRepo.GetList(request.MallID, request.BusiType, request.BusiID);
            if (discountSettingList?.Count > 0)
            {
                discountSettingList.ForEach(item =>
                {
                    result.Data.Add(new GetDiscountSettingListModel()
                    {
                        IsStandard = item.IsStandard,
                        DiscountName = item.DiscountName,
                        QueryUrl = item.QueryUrl,
                        DeductUrl = item.DeductUrl,
                        RollbackUrl = item.RollbackUrl,
                        IsOpen = item.IsOpen,
                        OrderRecord = item.OrderRecord,
                        SortWeight = item.SortWeight,
                        BackUrl = item.BackUrl,
                        BusiType = item.BusiType,
                        BusiID = item.BusiID
                    });
                });

            }

            return result;
        }

        /// <summary>
        /// 优惠核心可用优惠列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetDiscountSettingListResponse> GetMallRightsDiscountList(GetDiscountSettingListRequest request)
        {
            GetDiscountSettingListResponse result = new GetDiscountSettingListResponse() { Data = new List<GetDiscountSettingListModel>() };
            var discountMallRights = await discountMallRightsRepo.GetItem(request.MallID, request.BusiType);
            List<DiscountMallRightsItem> rightsItemList = new List<DiscountMallRightsItem>();
            if (discountMallRights != null)
            {
                rightsItemList = request.mallRightsType == 0 ? discountMallRights.Standard : discountMallRights.Nosec;
            }
            if (discountMallRights != null && rightsItemList?.Count > 0)
            {
                List<string> orderRecords = rightsItemList.Where(x => x.IsOpen).Select(x => x.OrderRecord).ToList();
                var discountSettingList = await discountSettingRepo.GetList(request.MallID, request.BusiType, "", true, orderRecords);
                if (discountSettingList?.Count > 0)
                {
                    discountSettingList.ForEach(item =>
                    {
                        result.Data.Add(new GetDiscountSettingListModel()
                        {
                            IsStandard = item.IsStandard,
                            DiscountName = item.DiscountName,
                            QueryUrl = item.QueryUrl,
                            DeductUrl = item.DeductUrl,
                            RollbackUrl = item.RollbackUrl,
                            IsOpen = item.IsOpen,
                            OrderRecord = item.OrderRecord,
                            SortWeight = item.SortWeight,
                            BackUrl = item.BackUrl,
                            BusiType = item.BusiType,
                            BusiID = item.BusiID
                        });
                    });

                }
            }


            return result;
        }

        /// <summary>
        /// 优惠配置列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="busiID"></param>
        /// <param name="busiType"></param>
        /// <param name="queryType">1|代扣</param>
        /// <returns></returns>
        protected async Task<List<DiscountSetting>> GetDiscountSettingList(long mallID, string busiID, int busiType = 0, long bindUID = 0)
        {
            List<DiscountSetting> discountSettingList = new List<DiscountSetting>();
            var discountMallRights = await discountMallRightsRepo.GetItem(mallID, busiType);
            if (discountMallRights != null)
            {
                List<DiscountMallRightsItem> rightsItemList = bindUID == 0 ? discountMallRights.Standard : discountMallRights.Nosec;
                if (rightsItemList?.Count > 0)
                {
                    List<string> orderRecords = rightsItemList.Where(x => x.IsOpen).Select(x => x.OrderRecord).ToList();
                    if (bindUID > 0)
                    {
                        //用户相关权益（此处车场相关库）
                        var userAuthInfo = await userAuthInfoRepo.GetAsync(x => x.MallID == mallID && x.UID == bindUID);
                        if (userAuthInfo != null && userAuthInfo.AllowOrderRecord != null && userAuthInfo.AllowOrderRecord?.Count > 0)
                        {
                            orderRecords = orderRecords.Intersect(userAuthInfo.AllowOrderRecord).ToList();
                        }
                        else
                        {
                            orderRecords = new List<string>();
                        }
                    }
                    if (orderRecords.Count > 0)
                    {
                        discountSettingList = await discountSettingRepo.GetListForCore(mallID, busiType, busiID, true, orderRecords);
                    }
                }
            }
            return discountSettingList;
        }

        /// <summary>
        /// 获取特定优惠的具体项，后面根据具体情况来看，是否需要简化
        /// </summary>
        /// <param name="url"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RightsRuleModel> GetDiscountItem(string url, GetStandardRightsRequest request)
        {
            RightsRuleModel result = null;

            try
            {
                bool useInner = false;
                if (url.Contains("http://park.discount-t.mallcoo.cn/") || url.Contains("http://park.discount-p.mallcoo.cn/")
                    || url.Contains("http://park.discount.mallcoo.cn/") || url.Contains("http://parkdiscount.m-t.mallcoo.cn/"))
                {
                    var tempData = await HandleInnerFuction(Newtonsoft.Json.JsonConvert.SerializeObject(request), url, request.MallID);
                    useInner = tempData.Item2;
                    if (tempData.Item2)
                    {
                        GetStandardRightsResponse response = Newtonsoft.Json.JsonConvert.DeserializeObject<GetStandardRightsResponse>(tempData.Item1);
                        result = response.Data;
                        if (result != null && string.IsNullOrWhiteSpace(result.RuleName))
                        {
                            result.RuleName = request.DiscountName;
                        }
                    }
                }
                if (!useInner)
                {
                    DiscountService.ContractModel.ResponseModel<ParkExternCall> call = await DoPost(Newtonsoft.Json.JsonConvert.SerializeObject(request), url, request.MallID);


                    if (call.Code == 1)
                    {
                        GetStandardRightsResponse response = Newtonsoft.Json.JsonConvert.DeserializeObject<GetStandardRightsResponse>(call.Data.Response);
                        //if (response.Code == 1)
                        //{
                        //    result = response.Data;
                        //}
                        result = response.Data;
                        if (result != null && string.IsNullOrWhiteSpace(result.RuleName))
                        {
                            result.RuleName = request.DiscountName;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // 超时处理（Status = false,ShowType = -1）
                if (result == null)
                {
                    result = new RightsRuleModel();
                    result.RuleName = request.DiscountName;
                    result.Status = false;
                    result.ShowType = -1;
                }
            }
            if (result == null)
            {
                result = new RightsRuleModel();
                result.RuleName = request.DiscountName;
            }
            else
            {
                result.DiscountDetailType = request.DiscountDetailType;
            }
            return result;
        }

        public async Task<DeductDiscountResponse> Deduct(DeductDiscountRequest request)
        {
            DeductDiscountResponse result = new DeductDiscountResponse() { Data = new DeductDiscountModel() };

            UserCModel userModel = null;
            MallCardCModel mallCardModel = null;
            //优惠项列表
            List<DiscountSetting> discountSettingList = new List<DiscountSetting>();
            try
            {
                if (request.rightsList == null || request.rightsList.Count == 0)
                {
                    result.Code = 1;
                    result.Data.IsSuc = true;
                    return result;
                }

                #region 优惠项获取
                if (request.MallID <= 0)
                {
                    result.Code = 1;
                    result.Message = "无可用配置优惠项";
                    return result;
                }
                discountSettingList = await GetDiscountSettingList(request.MallID, request.BusiID, request.BusiType, request.BindUID);
                discountSettingList = discountSettingList.Where(x => request.rightsList.Select(y => y.OrderRecord).ToList().Contains(x.OrderRecord)).ToList();
                if (discountSettingList.Count == 0)
                {
                    result.Code = 1;
                    result.Message = "无可用配置优惠项";
                    return result;
                }
                #region 检查优惠项是否真实存在
                try
                {
                    var orderRecordHas = request.rightsList.Select(x => x.OrderRecord);
                    if (orderRecordHas.Count() != orderRecordHas.Distinct().Count())
                    {
                        result.Code = Code.CodeEnum.PermissionDenied.GetValue();
                        result.Message = "权益核销失败 discount error";
                        return result;
                    }
                    if (discountSettingList.Count != request.rightsList.Count)
                    {
                        result.Code = Code.CodeEnum.PermissionDenied.GetValue();
                        result.Message = "权益核销失败 discount error";
                        return result;
                    }
                }
                catch {}
                #endregion
                #region 优惠项限制规则获取
                List<ContractModel.MutexModel> mutexModels = new List<ContractModel.MutexModel>();
                List<ContractModel.UpperLimitModel> upperLimitModels = new List<ContractModel.UpperLimitModel>();

                var discountRuleSetting = await discountRuleSettingRepo.GetItem(request.MallID, request.BusiType, request.BusiID);
                if (discountRuleSetting != null)
                {
                    if (discountRuleSetting.MutexList?.Count > 0)
                    {
                        List<ContractModel.MutexModel> temp = new List<ContractModel.MutexModel>();
                        discountRuleSetting.MutexList.ForEach(x =>
                        {
                            temp.Add(new ContractModel.MutexModel()
                            {
                                OrderRecordList = x.OrderRecordList
                            });
                        });
                        mutexModels = temp;
                    }

                    if (discountRuleSetting.UpperList?.Count > 0)
                    {
                        List<ContractModel.UpperLimitModel> temp = new List<ContractModel.UpperLimitModel>();
                        discountRuleSetting.UpperList.ForEach(x =>
                        {
                            temp.Add(new ContractModel.UpperLimitModel()
                            {
                                OrderRecordList = x.OrderRecordList,
                                UpperAmount = x.UpperAmount
                            });
                        });
                        upperLimitModels = temp;
                    }
                }
                if (mutexModels?.Count > 0)
                {
                    var OrderRecords = request.rightsList.Select(x => x.OrderRecord).ToList();
                    for (int i = 0; i < OrderRecords.Count; i++)
                    {
                        var itemO = OrderRecords[i];
                        for (int j = 0; j < mutexModels.Count; j++)
                        {
                            var nMutexModels = mutexModels[j];
                            if (nMutexModels.OrderRecordList?.Count > 0 && nMutexModels.OrderRecordList.Contains(itemO))
                            {
                                var tempOM = OrderRecords.Intersect(nMutexModels.OrderRecordList).ToList();
                                if (tempOM?.Count > 1)
                                {
                                    result.Code = Code.CodeEnum.PermissionDenied.GetValue();
                                    result.Message = "权益互斥，核销失败";
                                    return result;
                                }

                            }
                        }
                    }
                }
                if (upperLimitModels?.Count > 0)
                {
                    var OrderRecords = request.rightsList.Select(x => x.OrderRecord).ToList();
                    for (int i = 0; i < OrderRecords.Count; i++)
                    {
                        var itemO = OrderRecords[i];
                        for (int j = 0; j < upperLimitModels.Count; j++)
                        {
                            var upperModels = upperLimitModels[j];
                            var tempOM = OrderRecords.Intersect(upperModels.OrderRecordList).ToList();
                            if (tempOM?.Count > 0)
                            {
                                // 获取对应OrderRecord核销值，与上限值进行判断
                                var currentModel = request.rightsList.Where(x => tempOM.Contains(x.OrderRecord) && x.RightsType == 0).ToList();
                                var sumAmount = currentModel.Sum(x => x.Amount);
                                if (sumAmount > upperModels.UpperAmount)
                                {
                                    result.Code = Code.CodeEnum.PermissionDenied.GetValue();
                                    result.Message = "权益使用超过当前上限，核销失败";
                                    return result;
                                }
                            }
                        }
                    }
                }
                #endregion

                #endregion

                #region 会员信息获取,校验用户
                // if (string.IsNullOrEmpty(request.RefID) && string.IsNullOrEmpty(request.CardNo))
                {
                    UserGetResponse user = new UserGetResponse();
                    bool isUseFall = false, isCardFall = false;
                    if (request.UID > 0)
                    {
                        try
                        {
                            user = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = request.MallID, UID = request.UID });
                        }
                        catch (Exception ex)
                        {
                            isUseFall = true;
                            user.Code = -1;
                            user.Message = "查询用户中心异常，暂时无法使用用户信息";
                            request.UID = 0;
                        }
                    }
                    if (user.Code == 1 && user.Data != null)
                    {
                        userModel = user.Data;
                        //获取会员卡
                        try
                        {
                            var mallCardRes = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = true });
                            //添加会员卡冻结判断，提供参数
                            if (mallCardRes.Code == (int)Mall.Code.CodeEnum.MallCardIsNull)
                            {
                                isCardFall = true;
                            }
                            mallCardModel = mallCardRes.Data;
                        }
                        catch (Exception ex)
                        {
                            isUseFall = true;
                            user.Code = -1;
                            user.Message = "查询用户中心异常，暂时无法使用用户信息";
                            //result.Code = -1;
                        }
                    }
                    else
                    {
                        // 用户检验失败，重置用户
                        request.UID = 0;
                    }
                    request.RefID = (isUseFall ? Code.CodeEnum.Exception.GetDesc() : (mallCardModel != null ? mallCardModel.RefID : ""));
                    request.CardNo = (isUseFall ? Code.CodeEnum.Exception.GetDesc() : (mallCardModel != null ? mallCardModel.CardNo : ""));
                    request.Mobile = (isUseFall ? Code.CodeEnum.Exception.GetDesc() : (mallCardModel != null ? mallCardModel.Mobile : ""));
                    request.CardTitle = mallCardModel != null ? mallCardModel.CardTitle : "";
                    request.CardTypeID = mallCardModel != null ? (mallCardModel.CardTypeID ?? 0) : 0;
                    request.CardCode = mallCardModel != null ? mallCardModel.CardCode : "";
                }
                #endregion

                #region 优惠核销

                Task<DeductRightsModel>[] tasks = new Task<DeductRightsModel>[discountSettingList.Count];
                StringBuilder memo = new StringBuilder();
                for (int i = 0; i < discountSettingList.Count; i++)
                {
                    int j = i;
                    RightsModel item = request.rightsList.Find(x => x.OrderRecord == discountSettingList[j].OrderRecord);
                    DeductStandardRightsRequest requestTemp = new DeductStandardRightsRequest();
                    requestTemp.MallID = request.MallID;
                    requestTemp.BusiID = request.BusiID;
                    requestTemp.ParkID = request.ParkId;
                    requestTemp.UID = request.UID;
                    requestTemp.isNoSec = request.isNoSec;
                    requestTemp.RuleShowType = item.RuleShowType;
                    requestTemp.BusinessID = request.BusinessID;
                    requestTemp.ExtendFields = request.ExtendFields;
                    requestTemp.OrderId = request.OrderId;
                    requestTemp.RefID = request.RefID;
                    requestTemp.CardNo = request.CardNo;
                    requestTemp.Mobile = request.Mobile;
                    requestTemp.CardTitle = request.CardTitle;
                    requestTemp.CardTypeID = request.CardTypeID;
                    requestTemp.CardCode = request.CardCode;
                    requestTemp.OrderRecord = discountSettingList[j].OrderRecord;
                    requestTemp.DiscountName = discountSettingList[j].DiscountName;
                    requestTemp.RightsName = item.RightsName;
                    requestTemp.RightID = item.RightsID;
                    requestTemp.Amount = item.Amount;
                    requestTemp.Minutes = item.Minutes;
                    requestTemp.AllowanceAmount = item.AllowanceAmount;
                    string deductUrl = discountSettingList[j].DeductUrl;
#if DEBUG
                    deductUrl = deductUrl.Replace("http://park.discount-t.mallcoo.cn/", "http://parkdiscount.m-t.mallcoo.cn/");
#endif
                    if (Util.WebConfig.EnvironmentType == "1")//预发布
                    {
                        deductUrl = deductUrl.Replace("http://park.discount.mallcoo.cn/", "http://park.discount-p.mallcoo.cn/");
                    }
                    if (deductUrl.Contains("/Third/"))
                    {
                        requestTemp._ServiceName = deductUrl.Split('=')[1];
                    }
                    tasks[j] = Task.Run(() => DedutDiscountItem(deductUrl, requestTemp));
                }

                #endregion

                //foreach (var task in tasks)
                //{
                //    var item = task.Result;
                //    result.Data.DeductResultList.Add(new DeductRightsModel()
                //    {
                //        IsSuc = item.IsSuc,
                //        Msg = item.Msg,
                //        RightsID = item.RightsID
                //    });
                //}
                Task.WaitAll(tasks);
                string rightsName = string.Empty;
                for (int i = 0; i < discountSettingList.Count; i++)
                {
                    var item = tasks[i].Result;
                    var itemD = discountSettingList.FirstOrDefault(x => x.OrderRecord == item.OrderRecord);
                    if (itemD != null)
                    {
                        rightsName = itemD.DiscountName;
                    }
                    else
                    {
                        rightsName = string.IsNullOrWhiteSpace(item.RightsName) ? request.rightsList.Find(x => x.OrderRecord == discountSettingList[i].OrderRecord).RightsName : item.RightsName;
                    }
                    result.Data.DeductResultList.Add(new DeductRightsModel()
                    {
                        OrderRecord = item.OrderRecord,
                        IsSuc = item.IsSuc,
                        DeductStates = item.DeductStates,
                        Msg = item.Msg,
                        RightsID = item.RightsID == null ? request.rightsList.Find(x => x.OrderRecord == discountSettingList[i].OrderRecord).RightsID : item.RightsID,
                        RightsName = rightsName,
                        ExtendFields = item.ExtendFields
                    });
                }
                result.Data.IsSuc = result.Data.DeductResultList.Count > 0 && !result.Data.DeductResultList.Exists(x => !x.IsSuc);

                #region 整体优惠金额和时长返回
                var rTotalFreeAmount = 0;
                var rTotalFreeMinutes = 0;
                var rTotalChargeAmount = 0;
                request.rightsList.ForEach(item =>
                {
                    if (item.RuleShowType == 2)
                    {
                        if (item.RightsType == 0)
                        {
                            rTotalChargeAmount += item.Amount;
                        }
                    }
                    else
                    {
                        if (item.RightsID.Split(',').Length > 1)
                        {
                            rTotalFreeAmount += item.Amount;
                            rTotalFreeMinutes += item.Minutes;
                        }
                        else
                        {
                            if (item.RightsType == 0)
                            {
                                rTotalFreeAmount += item.Amount;
                            }
                            else if (item.RightsType == 1)
                            {
                                rTotalFreeMinutes += item.Minutes;
                            }
                        }
                    }
                });
                result.Data.TotalChargeAmount = rTotalChargeAmount;
                result.Data.TotalFreeAmount = rTotalFreeAmount;
                result.Data.TotalFreeMinutes = rTotalFreeMinutes;
                #endregion

                //建表存核销明细信息，用于回滚。
                #region 添加核销信息记录
                DiscountUseInfo deductInfo = new DiscountUseInfo
                {
                    MallID = request.MallID,
                    BusiType = request.BusiType,
                    BusiID = request.BusiID,
                    BusinessID = request.BusinessID,
                    UID = request.UID,
                    RefID = request.RefID,
                    CardNo = request.CardNo,
                    Mobile = request.Mobile,
                    CardTitle = request.CardTitle,
                    CardTypeID = request.CardTypeID,
                    CardCode = request.CardCode
                };
                for (var i = 0; i < result.Data.DeductResultList.Count; i++)
                {
                    deductInfo.DeductDetailList.Add(new DeductDetail
                    {
                        RightsID = result.Data.DeductResultList[i].RightsID,
                        OrderRecord = discountSettingList[i].OrderRecord,
                        IsSuccess = result.Data.DeductResultList[i].IsSuc,
                        DeductStates = result.Data.DeductResultList[i].DeductStates,
                        Message = result.Data.DeductResultList[i].Msg
                    });
                }
                await discountDeductInfoRepo.InsertAsync(deductInfo);
                #endregion
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 核销某一种优惠
        /// </summary>
        /// <param name="url"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductRightsModel> DedutDiscountItem(string url, DeductStandardRightsRequest request)
        {
            DeductRightsModel result = null;
            try
            {
                bool useInner = false;
                if (url.Contains("http://park.discount-t.mallcoo.cn/") || url.Contains("http://park.discount-p.mallcoo.cn/")
                    || url.Contains("http://park.discount.mallcoo.cn/") || url.Contains("http://parkdiscount.m-t.mallcoo.cn/"))
                {
                    var tempData = await HandleInnerFuction(Newtonsoft.Json.JsonConvert.SerializeObject(request), url, request.MallID);
                    useInner = tempData.Item2;
                    if (tempData.Item2)
                    {
                        DeductStandardRightsResponse temp = Newtonsoft.Json.JsonConvert.DeserializeObject<DeductStandardRightsResponse>(tempData.Item1);
                        result = temp.Data != null ? temp.Data : new DeductRightsModel();
                        result.Msg = string.IsNullOrWhiteSpace(temp.Message) ? "" : temp.Message;
                        result.IsSuc = temp.Code == 1;
                        //规则内部超时会返回对应code
                        var IsTimeout = (temp.Code == Code.CodeEnum.Exception.GetValue() && result.Msg == "远程调用超时");
                        result.DeductStates = IsTimeout ? 2 : (result.IsSuc ? 1 : 0);
                    }
                }
                if (!useInner)
                {
                    DiscountService.ContractModel.ResponseModel<ParkExternCall> call = await DoPost(Newtonsoft.Json.JsonConvert.SerializeObject(request), url, request.MallID);

                    if (call.Code == 1)
                    {
                        if (!string.IsNullOrWhiteSpace(call.Data.Response))
                        {
                            var temp = Newtonsoft.Json.JsonConvert.DeserializeObject<DeductStandardRightsResponse>(call.Data.Response);
                            result = temp.Data != null ? temp.Data : new DeductRightsModel();
                            result.Msg = string.IsNullOrWhiteSpace(temp.Message) ? "" : temp.Message;
                            result.IsSuc = temp.Code == 1;
                            //规则内部超时会返回对应code
                            call.Data.IsTimeout = (temp.Code == Code.CodeEnum.Exception.GetValue() && result.Msg == "远程调用超时");
                        }
                        else
                        {
                            result = new DeductRightsModel();
                            result.Msg = string.IsNullOrWhiteSpace(call.Message) ? (call.Data.IsTimeout ? "操作超时" : "") : call.Message;
                        }
                        result.DeductStates = call.Data.IsTimeout ? 2 : (result.IsSuc ? 1 : 0);
                    }
                }
            }
            catch (Exception ex)
            {
                result = new DeductRightsModel();
                result.Msg = ex.Message;
                //result.Code = Mall.Code.CodeEnum.Error.GetValue();
                //result.Message = ex.Message;
            }
            if (result == null)
            {
                result = new DeductRightsModel();
            }
            result.OrderRecord = request.OrderRecord;
            return result;
        }

        /// <summary>
        /// 获取核销信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductDiscountResponse> GetDeductInfo(DeductDiscountRequest request)
        {
            DeductDiscountResponse result = new DeductDiscountResponse() { Data = new DeductDiscountModel() };
            var discountDeductInfo = await discountDeductInfoRepo.Get(request.MallID, request.BusiType, request.BusiID, request.BusinessID);
            if (discountDeductInfo != null)
            {
                result.Data.IsSuc = !discountDeductInfo.DeductDetailList.Exists(x => !x.IsSuccess);
                foreach (var item in discountDeductInfo.DeductDetailList)
                {
                    result.Data.DeductResultList.Add(new DeductRightsModel
                    {
                        OrderRecord = item.OrderRecord,
                        IsSuc = item.IsSuccess,
                        Msg = item.Message,
                        RightsID = item.RightsID,
                    });
                }

            }
            return result;
        }

        public async Task<RollBackDiscountResponse> RollBack(RollBackDiscountRequest request)
        {
            RollBackDiscountResponse result = new RollBackDiscountResponse() { Data = new RollBackDiscountModel() };
            try
            {
                //优惠项列表
                List<DiscountSetting> discountSettingList = new List<DiscountSetting>();

                #region 优惠项获取
                if (request.MallID <= 0)
                {
                    result.Code = 1;
                    result.Message = "无可用配置优惠项";
                    return result;
                }
                discountSettingList = await GetDiscountSettingList(request.MallID, request.BusiID, request.BusiType, request.BindUID);
                if (discountSettingList.Count == 0)
                {
                    result.Code = 1;
                    result.Message = "无可用配置优惠项";
                    return result;
                }
                //var discountMallRights = await discountMallRightsRepo.GetItem(request.MallID, request.BusiType);
                //if (discountMallRights != null && discountMallRights.Standard != null && discountMallRights?.Standard.Count > 0)
                //{
                //    List<string> orderRecords = discountMallRights.Standard.Where(x => x.IsOpen).Select(x => x.OrderRecord).ToList();
                //    discountSettingList = await discountSettingRepo.GetList(request.MallID, request.BusiType, request.BusiID, true, orderRecords);
                //    discountSettingList = discountSettingList.Where(x => x.RollbackUrl != "" && x.RollbackUrl != null).ToList();
                //    if (discountSettingList == null || discountSettingList.Count == 0)
                //    {
                //        result.Code = 1;
                //        result.Message = "无可回滚优惠项";
                //        return result;
                //    }
                //}
                //else
                //{
                //    result.Code = 1;
                //    result.Message = "暂无回滚优惠项";
                //    return result;
                //}

                #endregion

                var discountDeductInfo = await discountDeductInfoRepo.Get(request.MallID, request.BusiType, request.BusiID, request.BusinessID);
                if (discountDeductInfo == null)
                {
                    result.Code = 0;
                    result.Message = "优惠使用记录不存在";
                    return result;
                }
                var deductDetailList = discountDeductInfo.DeductDetailList.Where(x => discountSettingList.Select(y => y.OrderRecord).ToList().Contains(x.OrderRecord) && (x.IsSuccess || x.DeductStates == 2)).ToList();
                if (deductDetailList == null || deductDetailList.Count == 0)
                {
                    result.Data.IsSuc = true;
                    return result;
                }
                //List<Task<RollbackRightsModel>> tasks = new List<Task<RollbackRightsModel>>();
                Task<RollbackRightsModel>[] tasks = new Task<RollbackRightsModel>[deductDetailList.Count];
                for (int i = 0; i < deductDetailList.Count; i++)
                {
                    int j = i;
                    //var deductItem = discountDeductInfo.DeductDetailList.FirstOrDefault(x => x.OrderRecord == discountSettingList[j].OrderRecord && x.IsSuccess);
                    //if (deductItem == null)
                    //    continue;
                    //多次回滚，已回滚成功的不再调用接口进行回滚
                    var rollItem = discountDeductInfo.RollBackDetailList.FirstOrDefault(x => x.OrderRecord == discountSettingList[j].OrderRecord && x.IsSuccess);
                    if (rollItem != null)
                    {
                        //result.Data.RollBackResultList.Add(new RollbackRightsModel()
                        //{
                        //    OrderRecord = rollItem.OrderRecord,
                        //    IsSuc = rollItem.IsSuccess,
                        //    Msg = rollItem.Message,
                        //    RightsID = rollItem.RightsID
                        //});
                        //discountDeductInfo.RollBackDetailList.Add(rollItem);
                        continue;
                    }
                    long ParkID = 0;
                    long.TryParse(discountDeductInfo.BusiID, out ParkID);
                    long OrderId = 0;
                    long.TryParse(discountDeductInfo.BusinessID, out OrderId);
                    RollbackStandardRightsRequest requestTemp = new RollbackStandardRightsRequest();
                    requestTemp.MallID = discountDeductInfo.MallID;
                    requestTemp.BusiID = discountDeductInfo.BusiID;
                    requestTemp.BusinessID = discountDeductInfo.BusinessID;
                    requestTemp.ParkID = ParkID;
                    requestTemp.OrderId = OrderId;
                    requestTemp.UID = discountDeductInfo.UID;
                    requestTemp.RefID = discountDeductInfo.RefID;
                    requestTemp.CardNo = discountDeductInfo.CardNo;
                    requestTemp.CardCode = discountDeductInfo.CardCode;
                    requestTemp.Mobile = discountDeductInfo.Mobile;
                    requestTemp.CardTitle = discountDeductInfo.CardTitle;
                    requestTemp.RightsID = deductDetailList[j].RightsID;
                    requestTemp.OrderRecord = deductDetailList[j].OrderRecord;
                    requestTemp.DeductStates = deductDetailList[j].DeductStates;
                    string rollbackUrl = discountSettingList.Find(x => x.OrderRecord == deductDetailList[j].OrderRecord).RollbackUrl;
#if DEBUG
                    rollbackUrl = rollbackUrl.Replace("http://park.discount-t.mallcoo.cn/", "http://parkdiscount.m-t.mallcoo.cn/");
#endif
                    if (Util.WebConfig.EnvironmentType == "1")//预发布
                    {
                        rollbackUrl = rollbackUrl.Replace("http://park.discount.mallcoo.cn/", "http://park.discount-p.mallcoo.cn/");
                    }
                    if (rollbackUrl.Contains("/Third/"))
                    {
                        requestTemp._ServiceName = rollbackUrl.Split('=')[1];
                    }
                    tasks[j] = Task.Run(() => RollbackDiscountItem(rollbackUrl, requestTemp));
                    //tasks.Add(Task.Run(() => RollbackDiscountItem(rollbackUrl, requestTemp)));
                }

                Task.WaitAll(tasks);
                for (int i = 0; i < deductDetailList.Count; i++)
                {
                    var item = tasks[i].Result;
                    result.Data.RollBackResultList.Add(new RollbackRightsModel()
                    {
                        OrderRecord = item.OrderRecord,
                        IsSuc = item.IsSuc,
                        Msg = item.Msg,
                        RightsID = item.RightsID
                    });
                    discountDeductInfo.RollBackDetailList.Add(new RollBackDetail
                    {
                        OrderRecord = item.OrderRecord,
                        IsSuccess = item.IsSuc,
                        Message = item.Msg,
                        RightsID = item.RightsID
                    });
                }

                result.Data.IsSuc = result.Data.RollBackResultList.Count > 0 && !result.Data.RollBackResultList.Exists(x => !x.IsSuc);
                discountDeductInfo.UpdateTime = DateTime.Now;
                await discountDeductInfoRepo.UpdateOneAsync(x => x.ID == discountDeductInfo.ID, discountDeductInfo);//更新回滚信息记录

            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 回滚某一种优惠
        /// </summary>
        /// <param name="url"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackRightsModel> RollbackDiscountItem(string url, RollbackStandardRightsRequest request)
        {
            RollbackRightsModel result = null;

            try
            {
                bool useInner = false;
                if (url.Contains("http://park.discount-t.mallcoo.cn/") || url.Contains("http://park.discount-p.mallcoo.cn/")
                    || url.Contains("http://park.discount.mallcoo.cn/") || url.Contains("http://parkdiscount.m-t.mallcoo.cn/"))
                {
                    var tempData = await HandleInnerFuction(Newtonsoft.Json.JsonConvert.SerializeObject(request), url, request.MallID);
                    useInner = tempData.Item2;
                    if (tempData.Item2)
                    {
                        RollbackStandardRightsResponse temp = Newtonsoft.Json.JsonConvert.DeserializeObject<RollbackStandardRightsResponse>(tempData.Item1);
                        result = temp.Data != null ? temp.Data : new RollbackRightsModel();
                        result.Msg = string.IsNullOrWhiteSpace(temp.Message) ? "" : temp.Message;
                        result.IsSuc = temp.Code == 1;
                    }
                }
                if (!useInner)
                {
                    DiscountService.ContractModel.ResponseModel<ParkExternCall> call = await DoPost(Newtonsoft.Json.JsonConvert.SerializeObject(request), url, request.MallID);

                    if (call.Code == 1)
                    {
                        if (!string.IsNullOrWhiteSpace(call.Data.Response))
                        {
                            var temp = Newtonsoft.Json.JsonConvert.DeserializeObject<RollbackStandardRightsResponse>(call.Data.Response);
                            result = temp.Data != null ? temp.Data : new RollbackRightsModel();
                            result.IsSuc = temp.Code == 1;
                            result.Msg = string.IsNullOrWhiteSpace(temp.Message) ? "" : temp.Message;
                            //规则内部超时会返回对应code
                            call.Data.IsTimeout = (temp.Code == Code.CodeEnum.Exception.GetValue() && result.Msg == "远程调用超时");
                        }
                        else
                        {
                            result = new RollbackRightsModel();
                            result.Msg = string.IsNullOrWhiteSpace(call.Message) ? (call.Data.IsTimeout ? "操作超时" : "") : call.Message;
                        }
                    }
                    else
                    {
                        result = new RollbackRightsModel();
                        result.Msg = call.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                result = new RollbackRightsModel();
                result.Msg = ex.Message;
                //result.Code = Mall.Code.CodeEnum.Error.GetValue();
                //result.Message = ex.Message;
            }
            if (result == null)
            {
                result = new RollbackRightsModel();
            }
            result.OrderRecord = request.OrderRecord;
            return result;
        }

        /// <summary>
        /// 获取核销回滚信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DiscountUseResponse> GetDiscountUseInfo(DeductDiscountRequest request)
        {
            DiscountUseResponse result = new DiscountUseResponse() { Data = new DiscountUseModel() };
            var discountDeductInfo = await discountDeductInfoRepo.Get(request.MallID, request.BusiType, request.BusiID, request.BusinessID);
            if (discountDeductInfo != null)
            {
                result.Data.IsSuc = !discountDeductInfo.DeductDetailList.Exists(x => !x.IsSuccess);
                foreach (var item in discountDeductInfo.DeductDetailList)
                {
                    result.Data.DeductResultList.Add(new DeductRightsModel
                    {
                        OrderRecord = item.OrderRecord,
                        IsSuc = item.IsSuccess,
                        Msg = item.Message,
                        RightsID = item.RightsID,
                    });
                }
                foreach (var item in discountDeductInfo.RollBackDetailList)
                {
                    result.Data.RollbackResultList.Add(new RollbackRightsModel
                    {
                        OrderRecord = item.OrderRecord,
                        IsSuc = item.IsSuccess,
                        Msg = item.Message,
                        RightsID = item.RightsID,
                    });
                }
            }
            return result;
        }

        #region 请求封装
        /// <summary>
        /// 执行HTTP POST请求。
        /// </summary>
        /// <returns>HTTP响应</returns>
        public async Task<DiscountService.ContractModel.ResponseModel<ParkExternCall>> DoPost(string data, string url, long mallID, int timeOut = 4000)
        {
            DiscountService.ContractModel.ResponseModel<ParkExternCall> res = new DiscountService.ContractModel.ResponseModel<ParkExternCall>();

            try
            {
                //if (url.Contains("http://park.discount-t.mallcoo.cn/") || url.Contains("http://park.discount-p.mallcoo.cn/")
                //    || url.Contains("http://park.discount.mallcoo.cn/") || url.Contains("http://parkdiscount.m-t.mallcoo.cn/"))
                //{
                //    res.Data = await HandleInnerFuction(data, url, mallID);
                //}
                //else
                {
                    var method = url;
                    if (url.Contains("localhost") || url.Contains("http"))
                    {
                        var strs = url.Split('/');
                        method = string.Concat(strs[strs.Length - 2], "/" + strs[strs.Length - 1]);
                    }
                    //else if (url.Contains("http://park.discount-t.mallcoo.cn/"))
                    //    method = url.Replace("http://park.discount-t.mallcoo.cn/", "");
                    //else if (url.Contains("http://park.discount.mallcoo.cn/"))
                    //    method = url.Replace("http://park.discount.mallcoo.cn/", "");
                    res.Data = await ThirdParty.Util.ParkServiceProxy.Request(mallID, method, url, data, "application/json;charset=utf-8", "POST", "优惠查询", null, "", timeOut);
                }
            }
            catch (Exception e)
            {
                res.Message = e.Message;
                res.Data = new ParkExternCall();
                res.Data.Exceptions = Newtonsoft.Json.JsonConvert.SerializeObject(e);
                res.Data.ExCode = Code.CodeEnum.HttpExcuteError.GetValue();
                res.Data.ExMessage = e.Message;
                res.Data.IsSuccess = false;
            }
            finally
            {
                res.Code = res.Data.ExCode == 0 ? 1 : res.Data.ExCode;
            }

            return res;
        }

        #endregion


        #region

        protected static ThirdHanldeService thirdHanldeService = RepositoryContainer.Resolve<ThirdHanldeService>();

        public static async Task<Tuple<string, bool>> HandleInnerFuction(string data, string url, long mallID)
        {
            var result = new ParkExternCall();
            result.MallID = mallID;
            result.StartTime = DateTime.Now.ToString();
            string resStr = string.Empty;
            bool needLog = true;
            try
            {
                var method = url;
                if (url.Contains("localhost") || url.Contains("http"))
                {
                    var strs = url.Split('/');
                    method = string.Concat(strs[strs.Length - 2], "/" + strs[strs.Length - 1]);
                }

                result.Method = method;

                string serviceNamePrefix = method.Split('/')[0];
                string serviceName = method.Split('/').Length > 1 ? method.Split('/')[1] : method.Split('/')[0];

                Stopwatch sw = new Stopwatch();
                sw.Start();
                #region 处理逻辑
                if (serviceNamePrefix.ToLower() == "StandardQuery".ToLower())
                {
                    #region

                    GetStandardRightsResponse res = new GetStandardRightsResponse();
                    bool isRight = true;

                    var request = Newtonsoft.Json.JsonConvert.DeserializeObject<GetStandardRightsRequest>(data);
                    var service = ServiceFactory.CreateInnerService<IFactoryService, GetStandardRightsRequest>(method, mallID, request, out isRight);
                    if (isRight && service != null)
                    {
                        res = await service.GetDiscounts(request);
                    }
                    else if (!isRight || service == null)
                    {
                        needLog = isRight;
                        return new Tuple<string, bool>("", false);
                    }
                    resStr = Newtonsoft.Json.JsonConvert.SerializeObject(res);
                    #endregion
                }
                else if (serviceNamePrefix.ToLower() == "StandardDeduction".ToLower())
                {
                    #region
                    DeductStandardRightsResponse res = new DeductStandardRightsResponse();
                    bool isRight = true;

                    var request = Newtonsoft.Json.JsonConvert.DeserializeObject<DeductStandardRightsRequest>(data);
                    var service = ServiceFactory.CreateInnerService<IFactoryService, DeductStandardRightsRequest>(method, mallID, request, out isRight);
                    if (isRight && service != null)
                    {
                        res = await service.UseDiscounts(request);
                    }
                    else if (!isRight || service == null)
                    {
                        return new Tuple<string, bool>("", false);
                    }
                    resStr = Newtonsoft.Json.JsonConvert.SerializeObject(res);
                    #endregion
                }
                else if (serviceNamePrefix.ToLower() == "StandardRollBack".ToLower())
                {
                    #region
                    RollbackStandardRightsResponse res = new RollbackStandardRightsResponse();
                    bool isRight = true;

                    var request = Newtonsoft.Json.JsonConvert.DeserializeObject<RollbackStandardRightsRequest>(data);
                    var service = ServiceFactory.CreateInnerService<IFactoryService, RollbackStandardRightsRequest>(method, mallID, request, out isRight);
                    if (isRight && service != null)
                    {
                        res = await service.RollbackDiscounts(request);
                    }
                    else if (!isRight || service == null)
                    {
                        return new Tuple<string, bool>("", false);
                    }
                    resStr = Newtonsoft.Json.JsonConvert.SerializeObject(res);
                    #endregion
                }
                else if (serviceNamePrefix.ToLower() == "Third".ToLower())
                {
                    resStr = await ThirdHandle(serviceName, data);
                }
                #endregion
                sw.Stop();
                // 构建返回对象
                result.Url = url;
                result.RequestType = "";
                result.InterfaceType = "优惠";
                result.Request = data;
                result.Response = resStr;
                result.IsTimeout = false;
                result.IsSuccess = true;
                result.Mills = sw.ElapsedMilliseconds;
            }
            catch (Exception ex)
            {
                result.Exceptions = Newtonsoft.Json.JsonConvert.SerializeObject(ex);
                result.ExCode = Code.CodeEnum.Exception.GetValue();
                result.ExMessage = ex.Message;
                result.IsSuccess = false;
            }
            finally
            {
                // 记下日志
                result.EndTime = DateTime.Now.ToString();
                result.CreateTime = DateTime.Now;
                //if (result.Mills > 0)
                if (needLog)
                {
                    await parkExternCallRepo.InsertAsync(result);

                    //此处再增加一个写入kafka队列中的数据，以后就不用存数据库，直接走kafka到ES，直接查ES的数据
                   ParkServiceProxy.WriteKafka(result, Util.WebConfig.EnvironmentType == "2");
                }
                try
                {
                    // 处理tracing记录
                    var rpcContent = Util.TracingUtil.BeforeReqeust(data);
                    Util.TracingUtil.RecordTracingLog(result, resStr, rpcContent);
                }
                catch {}
            }
            return new Tuple<string, bool>(resStr, true);
        }

        public static ParkExternCallRepo parkExternCallRepo = RepositoryContainer.Resolve<ParkExternCallRepo>();

        private static async Task<string> ThirdHandle(string serviceName, string data)
        {
            StringBuilder result = new StringBuilder();
            var MethodName = serviceName.Split('?').First();
            #region 第三方优惠
            if (MethodName.ToLower() == "Query".ToLower())
            {
                var tempRes = await thirdHanldeService.Query(Newtonsoft.Json.JsonConvert.DeserializeObject<GetStandardRightsRequest>(data));
                return Newtonsoft.Json.JsonConvert.SerializeObject(tempRes);
            }
            else if (MethodName.ToLower() == "Query1".ToLower())
            {
                var tempRes = await thirdHanldeService.Query1(Newtonsoft.Json.JsonConvert.DeserializeObject<GetStandardRightsRequest>(data));
                return Newtonsoft.Json.JsonConvert.SerializeObject(tempRes);
            }
            else if (MethodName.ToLower() == "Deduction".ToLower())
            {
                var tempRes = await thirdHanldeService.Deduction(Newtonsoft.Json.JsonConvert.DeserializeObject<DeductStandardRightsRequest>(data));
                return Newtonsoft.Json.JsonConvert.SerializeObject(tempRes);
            }
            else if (MethodName.ToLower() == "Deduction1".ToLower())
            {
                var tempRes = await thirdHanldeService.Deduction1(Newtonsoft.Json.JsonConvert.DeserializeObject<DeductStandardRightsRequest>(data));
                return Newtonsoft.Json.JsonConvert.SerializeObject(tempRes);
            }
            else if (MethodName.ToLower() == "Rollback".ToLower())
            {
                var tempRes = await thirdHanldeService.Rollback(Newtonsoft.Json.JsonConvert.DeserializeObject<RollbackStandardRightsRequest>(data));
                return Newtonsoft.Json.JsonConvert.SerializeObject(tempRes);
            }
            else if (MethodName.ToLower() == "Rollback1".ToLower())
            {
                var tempRes = await thirdHanldeService.Rollback1(Newtonsoft.Json.JsonConvert.DeserializeObject<RollbackStandardRightsRequest>(data));
                return Newtonsoft.Json.JsonConvert.SerializeObject(tempRes);
            }
            #endregion
            return result.ToString();
        }

        #endregion

    }
}

using Mc.Park.DiscountService.ContractModel.DiscountCore;
using Mc.Park.DiscountService.HostCore.StandardService;
using Mc.Park.Entity.QualificationDiscount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Mall.Code;
using Newtonsoft.Json.Linq;
using MongoDB.Driver;
using Mc.Park.DiscountService.CacheUtil;
using Mc.Park.Enum.QualificationDiscount;

namespace Mc.Park.DiscountService.HostCore.DiscountCore
{
    public class QualificationDicountFactory: QualificationBasicParkService
    {

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<QueryResponse> Query(QueryRequest request)
        {
            QueryResponse result = new QueryResponse();
            
            var discountSettingList = await LocalCache<List<QDSetting>>.Instance().GetCache($"{request.MallID}_{request.BusiType}_{request.SceneID}_qdset", async () =>
            {
                return await getQDSettingList(request.MallID, request.BusiType, request.SceneID);
            });
            if (discountSettingList?.Count > 0)
            {
                // 获取其中第一个开启的规则
                var model = discountSettingList.First();
                // 准备请求参数
                GetStandardRightsRequest requestTemp = new GetStandardRightsRequest();
                requestTemp.MallID = request.MallID;
                requestTemp.BusiType = (int)request.BusiType;
                requestTemp.BusiID = request.BusinessID;
                requestTemp.UID = request.UID;
                
                // 扩展参数拼接
                if (string.IsNullOrWhiteSpace(request.ExtendFields))
                {
                    request.ExtendFields = JsonConvert.SerializeObject(new
                    {
                        SceneType = (int)request.SceneID,
                        UUID = request.UUID
                    });
                }
                else
                {
                    try
                    {
                        var tempO = JObject.Parse(request.ExtendFields);
                        tempO["SceneType"] = ((int)request.SceneID).ToString();
                        tempO["UUID"] = request.UUID;
                        request.ExtendFields = JsonConvert.SerializeObject(tempO);
                    }
                    catch{}
                }
                requestTemp.ExtendFields = request.ExtendFields;
                requestTemp.RefID = request.RefID;
                requestTemp.CardNo = request.CardNo;
                requestTemp.Mobile = request.Mobile;
                requestTemp.CardTitle = request.CardTitle;
                // 业务确认是否无CardTypeID
                requestTemp.CardTypeID = (request.CardTypeID.HasValue ? request.CardTypeID.Value : -1);
                requestTemp.DiscountName = model.DiscountName;
                string queryUrl = model.QueryUrl;
                if (queryUrl.Contains("/Third/"))
                {
                    requestTemp._ServiceName = queryUrl.Split('=')[1];
                }
#if DEBUG
                queryUrl = queryUrl.Replace("http://park.discount-t.mallcoo.cn/", "http://parkdiscount.m-t.mallcoo.cn/");
                queryUrl = queryUrl.Replace("http://discount.service-t.mallcoo.cn/", "http://parkdiscount.m-t.mallcoo.cn/");
#endif
                //if (Util.Config.EnvironmentType == "1")
                //{
                //    queryUrl = queryUrl.Replace("http://park.discount.mallcoo.cn/", "http://park.discount-p.mallcoo.cn/");
                //}
                var tempRes = await GetDiscountItem(queryUrl, requestTemp);
                if (tempRes != null)
                {
                    result.Data = new QueryModel();
                    result.Data.IsEnabled = !tempRes.IsIntellegent;
                    result.Data.CanUse = tempRes.IsShow;
                    if (tempRes.Status)
                    {
                        result.Data.Count = tempRes.SelectedMaxCount;
                        result.Data.CanUseCount = tempRes.ZgCanUseCount;
                        result.Data.HasUsedCount = tempRes.ZgHasUsedCount;
                    }
                }
            }
            else
            {
                result.Code = -1;
                result.Message = "优惠核心配置不存在";
            }

            return result;
        }

        #region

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
                DiscountService.ContractModel.ResponseModel<ParkExternCall> call = await DoPost(Newtonsoft.Json.JsonConvert.SerializeObject(request), url, request.MallID);

                if (call.Code == 1)
                {
                    GetStandardRightsResponse response = Newtonsoft.Json.JsonConvert.DeserializeObject<GetStandardRightsResponse>(call.Data.Response);
                    result = response.Data;
                }
            }
            catch (Exception ex)
            {

            }
            if (result == null)
            {
                result = new RightsRuleModel();
                result.RuleName = request.DiscountName;
            }
            return result;
        }

        #endregion


        public async Task<DeductResponse> Deduct(DeductRequest request)
        {
            DeductResponse result = new DeductResponse();

            var discountSettingList = await LocalCache<List<QDSetting>>.Instance().GetCache($"{request.MallID}_{request.BusiType}_{request.SceneID}_qdset", async () =>
            {
                return await getQDSettingList(request.MallID, request.BusiType, request.SceneID);
            }); 
            if (discountSettingList?.Count > 0)
            {
                // 获取其中第一个开启的规则
                var model = discountSettingList.First();
                // 准备请求参数
                DeductStandardRightsRequest requestTemp = new DeductStandardRightsRequest();
                requestTemp.MallID = request.MallID;
                requestTemp.BusinessID = request.BusinessID;
                requestTemp.UID = request.UID;
                
                // 扩展参数拼接
                if (string.IsNullOrWhiteSpace(request.ExtendFields))
                {
                    request.ExtendFields = JsonConvert.SerializeObject(new
                    {
                        BusiType = (int)request.BusiType,
                        SceneType = (int)request.SceneID,
                        UUID = request.UUID,
                        SerialNo = request.SerialNo
                    });
                }
                else
                {
                    try
                    {
                        var tempO = JObject.Parse(request.ExtendFields);
                        tempO["BusiType"] = ((int)request.BusiType).ToString();
                        tempO["SceneType"] = ((int)request.SceneID).ToString();
                        tempO["UUID"] = request.UUID;
                        tempO["SerialNo"] = request.SerialNo;
                        request.ExtendFields = JsonConvert.SerializeObject(tempO);
                    }
                    catch { }
                }
                requestTemp.ExtendFields = request.ExtendFields;
                requestTemp.RefID = request.RefID;
                requestTemp.CardNo = request.CardNo;
                requestTemp.Mobile = request.Mobile;
                requestTemp.CardTitle = request.CardTitle;
                requestTemp.CardTypeID = request.CardTypeID;
                
                string queryUrl = model.DeductUrl;
                if (queryUrl.Contains("/Third/"))
                {
                    requestTemp._ServiceName = queryUrl.Split('=')[1];
                }
#if DEBUG
                queryUrl = queryUrl.Replace("http://park.discount-t.mallcoo.cn/", "http://parkdiscount.m-t.mallcoo.cn/");
                queryUrl = queryUrl.Replace("http://discount.service-t.mallcoo.cn/", "http://parkdiscount.m-t.mallcoo.cn/");
#endif
                //if (Util.Config.EnvironmentType == "1")
                //{
                //    queryUrl = queryUrl.Replace("http://park.discount.mallcoo.cn/", "http://park.discount-p.mallcoo.cn/");
                //}
                var tempRes = await DedutDiscountItem(queryUrl, requestTemp);
                if (tempRes != null)
                {
                    result.Data = new DeductModel();
                    result.Data.IsSuc = tempRes.IsSuc;
                    result.Data.RightsID = tempRes.RightsID;
                    result.Data.DeductStates = tempRes.DeductStates;
                }
            }

            return result;
        }


        #region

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
            catch (Exception ex)
            {
                result = new DeductRightsModel();
                result.Msg = ex.Message;
            }
            if (result == null)
            {
                result = new DeductRightsModel();
            }
            result.OrderRecord = request.OrderRecord;
            return result;
        }

        #endregion

        public async Task<RollbackResponse> RollBack(RollbackRequest request)
        {
            RollbackResponse result = new RollbackResponse() { Data = new RollbackModel() };
            var discountSettingList = await LocalCache<List<QDSetting>>.Instance().GetCache($"{request.MallID}_{request.BusiType}_{request.SceneID}_qdset", async () =>
            {
                return await getQDSettingList(request.MallID, request.BusiType, request.SceneID);
            });
            if (discountSettingList?.Count > 0)
            {
                // 获取其中第一个开启的规则
                var model = discountSettingList.First();
                // 准备请求参数
                RollbackStandardRightsRequest requestTemp = new RollbackStandardRightsRequest();
                requestTemp.RightsID = request.RightsID;
                requestTemp.MallID = request.MallID;
                
                requestTemp.BusiID = request.BusinessID;
                requestTemp.BusinessID = request.BusinessID;
                requestTemp.UID = request.UID;
                // 扩展字段
                requestTemp.OrderRecord = $"{((int)request.BusiType).ToString()}_{((int)request.SceneID).ToString()}_{request.SerialNo}_{request.UUID}";

                requestTemp.RefID = request.RefID;
                requestTemp.CardNo = request.CardNo;
                requestTemp.Mobile = request.Mobile;
                requestTemp.CardTitle = request.CardTitle;
                string queryUrl = model.RollbackUrl;
                if (queryUrl.Contains("/Third/"))
                {
                    requestTemp._ServiceName = queryUrl.Split('=')[1];
                }
#if DEBUG
                queryUrl = queryUrl.Replace("http://park.discount-t.mallcoo.cn/", "http://parkdiscount.m-t.mallcoo.cn/");
                queryUrl = queryUrl.Replace("http://discount.service-t.mallcoo.cn/", "http://parkdiscount.m-t.mallcoo.cn/");
#endif
                //if (Util.Config.EnvironmentType == "1")
                //{
                //    queryUrl = queryUrl.Replace("http://park.discount.mallcoo.cn/", "http://park.discount-p.mallcoo.cn/");
                //}
                var tempRes = await RollbackDiscountItem(queryUrl, requestTemp);
                if (tempRes != null)
                {
                    result.Data.IsSuc = tempRes.IsSuc;
                }
            }
            return result;
        }

        #region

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
            catch (Exception ex)
            {
                result = new RollbackRightsModel();
                result.Msg = ex.Message;
            }
            if (result == null)
            {
                result = new RollbackRightsModel();
            }
            result.OrderRecord = request.OrderRecord;
            return result;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseConfigInfoResponse> SetDiscountInfo(BaseConfigInfoRequest request)
        {
            BaseConfigInfoResponse result = new BaseConfigInfoResponse() { };

            var modelDraft = await baseConfigInfoDraftRepo.GetAsync(x => x.ID == request.BaseConfigInfoID, readPreference: ReadPreference.Primary);
            if (modelDraft == null)
            {
                result.Code = 0;
                result.Message = "草稿ID有误";
                return result;
            }
            // 更新草稿的BusinessID，检查是否BusinessID已存在
            if (!string.IsNullOrWhiteSpace(modelDraft.BusinessID) && request.BusinessID != modelDraft.BusinessID)
            {
                result.Code = 0;
                result.Message = "BusinessID有误";
                return result;
            }
            modelDraft = await baseConfigInfoDraftRepo.FindOneAndUpdateAsync(x => x.ID == request.BaseConfigInfoID
            , x => x.Set(m => m.BusinessID, request.BusinessID).Set(m => m.UpdateTime, DateTime.Now));
            var strModel = JsonConvert.SerializeObject(modelDraft);
            var model = JsonConvert.DeserializeObject<BaseConfigInfo>(strModel);
            var oldModel = await baseConfigInfoRepo.GetAsync(x => x.MallID == request.MallID && x.BusinessID == request.BusinessID
            && x.BusiType == modelDraft.BusiType && x.SceneID == modelDraft.SceneID);
            if (oldModel != null)
            {
                var oldModelEnabled = oldModel.Enabled;
                model.ID = oldModel.ID;
                model.UpdateTime = DateTime.Now;
                await baseConfigInfoRepo.FindOneAndUpdateAsync(x => x.ID == model.ID, model);
                //检查是否更新开启按钮
                if (oldModelEnabled != model.Enabled)
                {
                    await zgDiscountUseInfoRepo.UpdateManyAsync(x => x.MallID == request.MallID && x.BusinessID == request.BusinessID
                    && x.BusiType == modelDraft.BusiType && x.SceneID == modelDraft.SceneID, x => x.Set(m => m.Status, Mall.Enum.Status.Deleted));
                }
            }
            else
            {
                model.BusinessID = request.BusinessID;
                model.ID = "";
                model.CreateTime = DateTime.Now;
                await baseConfigInfoRepo.InsertAsync(model);
                // 如果是新增，将标准优惠规则进行保存设置
                await SetDiscountDic(new QueryRequest()
                {
                    MallID = request.MallID,
                    BusiType = modelDraft.BusiType,
                    SceneID = modelDraft.SceneID
                });
            }
            result.Data = model.ID;
            return result;
        }


        /// <summary>
        ///  标准优惠规则设置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<QueryResponse> SetDiscountDic(QueryRequest request)
        {
            QueryResponse result = new QueryResponse() { };
            var discountSettingDic = await qdSettingDicRepo.GetQDSettingDicList(request.BusiType);
            var discountSettingList = await qdSettingRepo.GetQDSettingList(request.MallID, request.BusiType, request.SceneID);
            List<QDSetting> needAdd = new List<QDSetting>();
            if (discountSettingDic?.Count > 0)
            {
                discountSettingDic.ForEach(item =>
                {
                    if (!discountSettingList.Exists(x => x.DiscountName == item.DiscountName))
                    {
                        var itemDS = (new QDSetting()
                        {
                            MallID = request.MallID,
                            IsStandard = true,
                            DiscountName = item.DiscountName,
                            QueryUrl = item.QueryUrl,
                            DeductUrl = item.DeductUrl,
                            RollbackUrl = item.RollbackUrl,
                            IsOpen = true,
                            OrderRecord = item.OrderRecord,
                            SortWeight = item.SortWeight,
                            BackUrl = "",
                            BusiType = item.BusiType,
                            SceneType = request.SceneID
                        });
                        needAdd.Add(itemDS);
                    }
                });
                if (needAdd.Count > 0)
                {
                    await qdSettingRepo.InsertBatchAsync(needAdd);
                }
            }
            else
            {
                result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
                return result;
            }
            result.Code = 1;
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
                var method = url;
                if (url.Contains("localhost") || url.Contains("http"))
                {
                    var strs = url.Split('/');
                    method = string.Concat(strs[strs.Length - 2], "/" + strs[strs.Length - 1]);
                }
#if DEBUG
                timeOut = 40000;
#endif
                res.Data = await ThirdParty.Util.ParkServiceProxy.Request(mallID, method, url, data, "application/json;charset=utf-8", "POST", "优惠查询", null, "", timeOut);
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

        private async Task<List<QDSetting>> getQDSettingList(long mallID, BusiType busiType, SceneType sceneType)
        {
            return await qdSettingRepo.GetQDSettingList(mallID, busiType, sceneType);
        }

        #endregion
    }
}

//using Mc.ClientUser.Service.ContractModel;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ClientApp.Repository;
using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel.ClientApp;
using Mc.MemberPro.Entity;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.MemberPro.Enum;
using Mc.MemberPro.Business;
using Mc.Mall.Enum;
using Mc.Park.DiscountCore.ContractModel.DiscountCore;
using Mc.QualificationDiscountCore.Enum;

namespace Mc.MemberPro.ClientApp.Service
{
    /// <summary>
    /// 付费会员权益
    /// </summary>
    public class PrivilegeService
    {

        /// <summary>
        /// 付费会员配置
        /// </summary>
        private readonly MemberPlusConfigRepositoryAsync MemberPlusConfigRepo;

        /// <summary>
        /// 卡等级
        /// </summary>
        private readonly CardLevelRepositoryAsync CardLevelRepo;

        /// <summary>
        /// 会员权益
        /// </summary>
        private readonly MemberPlusPrivilegeRepositoryAsync MemberPlusPrivilegeRepo;

        /// <summary>
        /// 付费会员
        /// </summary>
        private readonly MemberPlusRepositoryAsync MemberPlusRepo;

        /// <summary>
        /// 订单
        /// </summary>
        private readonly OrderRepositoryAsync OrderRepo;

        /// <summary>
        /// 付费会员权益发放记录
        /// </summary>
        private readonly PrivilegeRecordRepositoryAsync PrivilegeRecordRepo;

        public PrivilegeService(MemberPlusConfigRepositoryAsync memberPlusConfigRepositoryAsync, CardLevelRepositoryAsync cardLevelRepositoryAsync
            , MemberPlusPrivilegeRepositoryAsync memberPlusPrivilegeRepositoryAsync, MemberPlusRepositoryAsync memberPlusRepositoryAsync
            , OrderRepositoryAsync orderRepositoryAsync, PrivilegeRecordRepositoryAsync privilegeRecordRepositoryAsync)
        {
            this.MemberPlusConfigRepo = memberPlusConfigRepositoryAsync;
            this.CardLevelRepo = cardLevelRepositoryAsync;
            this.MemberPlusPrivilegeRepo = memberPlusPrivilegeRepositoryAsync;
            this.MemberPlusRepo = memberPlusRepositoryAsync;
            this.OrderRepo = orderRepositoryAsync;
            this.PrivilegeRecordRepo = privilegeRecordRepositoryAsync;
        }

        /// <summary>
        /// 获取所有权益列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PrivilegeListResponse> GetAll(PrivilegeListRequest request)
        {
            PrivilegeListResponse result = new PrivilegeListResponse()
            {
                Data = new PrivilegeListModel()
            };
            try
            {
                //基础配置
                var mpConfig = await MemberPlusConfigRepo.GetByMid(request.MallID);
                result.Data.Title = mpConfig != null ? mpConfig.Title : "";
                result.Data.SubTitle = mpConfig != null ? mpConfig.SubTitle : "";



                //会员权益
                var resPrivilege = await GetMemberPlusPrivilegeListByMid(request.MallID);
                if (resPrivilege.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resPrivilege.Code;
                    result.Message = resPrivilege.Message;
                    return result;
                }
                result.Data.PrivilegeList = ModelConverter.ConvertObject<List<MemberPlusPrivilege>, List<PrivilegeOneModel>>(resPrivilege.Data);
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return result;
        }


        /// <summary>
        /// 权益列表 - 获取特定的权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PrivilegeListResponse> GetByCardLevelID(PrivilegeListRequest request)
        {
            PrivilegeListResponse result = new PrivilegeListResponse()
            {
                Data = new PrivilegeListModel()
            };

            //基础配置
            var mpConfig = await MemberPlusConfigRepo.GetByMid(request.MallID);
            result.Data.Title = mpConfig != null ? mpConfig.Title : "";
            result.Data.SubTitle = mpConfig != null ? mpConfig.SubTitle : "";

            long cardLevelId = 0;
            if (request.UserID > 0)
            {
                var memberPlus = await MemberPlusRepo.GetUseByUID(request.MallID, request.UserID);
                //1. 用于已开通、过期、非冻结中的付费会员，返回对应卡级所享的会员权益
                if (memberPlus != null && memberPlus.Status != 0)
                {
                    cardLevelId = memberPlus.CardLevelID;
                }
                //2. 指定了卡级，返回指定卡级所享的会员权益
                else if (request.CardLevelID.HasValue && request.CardLevelID.Value > 0)
                {
                    cardLevelId = request.CardLevelID.Value;
                }
                //3.默认返回某个卡级的所有权益
                else
                {
                    var defaultCardLevel = await CardLevelRepo.GetOneDefault(request.MallID);
                    cardLevelId = defaultCardLevel != null ? defaultCardLevel.ID : 0;
                }
            }
            else
            {
                //未登录状态，默认返回某个卡级的所有权益
                var defaultCardLevel = await CardLevelRepo.GetOneDefault(request.MallID);
                cardLevelId = defaultCardLevel != null ? defaultCardLevel.ID : 0;
            }

            var allMemberPlusPrivilege = await MemberPlusPrivilegeRepo.GetIncludePrivilgeList(request.MallID, cardLevelId);
            result.Data.PrivilegeList = ModelConverter.ConvertObject<List<MemberPlusPrivilege>, List<PrivilegeOneModel>>(allMemberPlusPrivilege);
            return result;

        }

        /// <summary>
        /// 会员权益详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PrivilegeDetailResponse> Get(PrivilegeDetailRequest request)
        {
            PrivilegeDetailResponse result = new PrivilegeDetailResponse();
            if (request == null || request.MallID == 0 || request.UserID == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //会员权益
            ResponseModel<MemberPlusPrivilege> resMemberPlusPrivilege = new ResponseModel<MemberPlusPrivilege>
            {
                Data = await MemberPlusPrivilegeRepo.GetByID(request.MallID, request.PrivilegeID)
            };
            if (resMemberPlusPrivilege.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMemberPlusPrivilege.Code;
                result.Message = resMemberPlusPrivilege.Message;
                return result;
            }

            result.Data =
                ModelConverter.ConvertObject<MemberPlusPrivilege, PrivilegeDetailModel>(resMemberPlusPrivilege.Data);
            if (result.Data == null)
            {
                return result;
            }
            //付费会员配置
            ResponseModel<MemberPlusConfig> resMemberPlusConfig = new ResponseModel<MemberPlusConfig>
            {
                Data = await MemberPlusConfigRepo.GetByMid(request.MallID)
            };
            if (resMemberPlusConfig.Code == CodeEnum.Success.GetValue())
            {
                result.Data.IsShowCardLevelOnPrivilege = resMemberPlusConfig.Data.IsShowCardLevelOnPrivilege;
            }

            //卡等级名称 CardLevelRepo
            if (resMemberPlusPrivilege.Data.IncludeAllCardConfig)
            {
                ResponseModel<List<CardLevel>> resCardLevelList = new ResponseModel<List<CardLevel>>
                {
                    Data = await CardLevelRepo.GetUsableByMall(request.MallID)
                };
                if (resCardLevelList.Code == CodeEnum.Success.GetValue())
                {
                    result.Data.SupportCardList = String.Join(",", resCardLevelList.Data.Select(A => A.CardLevelName).ToList());
                }
            }
            else if (!string.IsNullOrEmpty(result.Data.SupportCardList))
            {
                List<long> cardLevelIDs = result.Data.SupportCardList.Split(',').ToList().Select(x => Convert.ToInt64(x)).ToList();
                ResponseModel<List<CardLevel>> resCardLevelList = new ResponseModel<List<CardLevel>>
                {
                    Data = await CardLevelRepo.GetListByIDs(cardLevelIDs)
                };
                if (resCardLevelList.Code == CodeEnum.Success.GetValue())
                {
                    result.Data.SupportCardList = String.Join(",", resCardLevelList.Data.Select(A => A.CardLevelName).ToList());
                }
            }

            //付费会员
            ResponseModel<MemberPlus> resMemberPlus = new ResponseModel<MemberPlus>
            {
                Data = await MemberPlusRepo.GetUseByUID(request.MallID, request.UserID)
            };
            if (resMemberPlus.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMemberPlus.Code;
                result.Message = resMemberPlus.Message;
                return result;
            }

            // [当前付费会员周期]的定义为，[用户最近一次购买/激活时间   到   用户付费会员到期时间]
            // 可以理解为付费会员表的ExpireTime-EnableTime的月份
            int memberPlusMonths = 0;
            long receiveCount = 0;

            if (resMemberPlusPrivilege.Data.PrivilegeType == PrivilegeType.JoinRight)
            {
                //只有真实配置了要展示进度，才可能会展示
                if (result.Data.ProgressBarVisible)
                {
                    #region 参与资格类的权益触发不会推送事件，所以我们只能通过discount.service接口来获取
                    result.Data.ProgressBarVisible = false;//默认不展示
                    if (resMemberPlusPrivilege.Data.AutoMarketingRules != null && resMemberPlusPrivilege.Data.AutoMarketingRules.Count > 0)
                    {
                        var rule = resMemberPlusPrivilege.Data.AutoMarketingRules.First();
                        var discountQueryRes = await DiscountQuery(request.MallID, request.UserID, rule);
                        if (discountQueryRes.Code == 1 && discountQueryRes.Data != null && discountQueryRes.Data.IsEnabled && discountQueryRes.Data.CanUseCount.HasValue)
                        {
                            long hasUsedCount = discountQueryRes.Data.HasUsedCount.HasValue ? discountQueryRes.Data.HasUsedCount.Value : 0;
                            // 分母为“权益可领取次数” X 用户当前付费会员周期总月数
                            result.Data.ProgressBarCount = (int)(discountQueryRes.Data.CanUseCount.Value + hasUsedCount);
                            // 分子为用户[当前付费会员周期]内该权益发放的次数。
                            result.Data.ReceiveCount = hasUsedCount;
                            //只有实际有值，我们才会展示
                            result.Data.ProgressBarVisible = true;
                        }
                    }
                    #endregion
                }
            }
            else
            {
                #region 主动领取类的权益触发会推送事件，通过task订阅该事件保存下来权益领取记录，直接count即可

                if (resMemberPlus.Data != null)
                {
                    memberPlusMonths = (resMemberPlus.Data.ExpireTime.AddHours(-8).Year - resMemberPlus.Data.EnableTime.AddHours(-8).Year) * 12
                                       + ((resMemberPlus.Data.ExpireTime.AddHours(-8).Month - resMemberPlus.Data.EnableTime.AddHours(-8).Month));
                    if (memberPlusMonths == 0)
                    {
                        memberPlusMonths = 1; //当价格体系中选择的是“天”时，很有可能月份为0
                    }

                    //1、先根据mid和uid,付费会员的EnableTime来获取该用户的当前付费会员周期的所有订单
                    //2、再根据mid、orderids、uid、MemberPlusPrivilegeID 获取会员权益发放记录的条数
                    ResponseModel<List<Order>> resOrders = new ResponseModel<List<Order>>
                    {
                        Data = await OrderRepo.GetListByUIDAndOrderTime(request.MallID, request.UserID,
                            resMemberPlus.Data.EnableTime)
                    };
                    if (resOrders.Code == CodeEnum.Success.GetValue() && resOrders.Data != null && resOrders.Data.Count > 0)
                    {
                        List<long> orderList = new List<long>();

                        if (resOrders.Data.OrderByDescending(x => x.CreateTime).FirstOrDefault().OperateType == MemberPlusOperateType.ExchangeCardLevel)
                        {
                            orderList.Add(resOrders.Data.Last().ID);
                        }
                        else
                        {
                            orderList.AddRange(resOrders.Data.Select(A => A.ID).ToList());
                        }

                        ResponseModel<long> resLegalRightRecord = new ResponseModel<long>
                        {
                            Data = await PrivilegeRecordRepo.GetCountByUIDandOrderNoandPrivilegeID(request.MallID,
                                request.UserID, orderList, request.PrivilegeID)
                        };
                        if (resLegalRightRecord.Code == CodeEnum.Success.GetValue())
                        {
                            receiveCount = resLegalRightRecord.Data;
                        }
                    }
                }

                // 分母为“权益可领取次数” X 用户当前付费会员周期总月数
                result.Data.ProgressBarCount = result.Data.ProgressBarCount * memberPlusMonths;
                // 分子为用户[当前付费会员周期]内该权益发放的次数。
                result.Data.ReceiveCount = receiveCount;

                #endregion
            }

            //付费会员状态
            //根据UID获取付费会员信息
            ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest reqInfo = new ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest
            {
                UserID = request.UserID,
                MallID = request.MallID,
            };
            ResponseModel<ContractModel.Service.V1.MemberPlus.GetInfoByUIDModel> resInfo = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(reqInfo);
            if (resInfo.Code == CodeEnum.Success.GetValue())
            {
                result.Data.MemberPlusStatus = resInfo.Data.MemberPlusStatus;
                result.Data.EnableTime = resInfo.Data.EnableTime;
                result.Data.CardLevelName = resInfo.Data.CardLevelName;
            }

            return result;
        }

        /// <summary>
        /// 优惠核心查询
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="rule"></param>
        /// <returns></returns>
        private async Task<QueryResponse> DiscountQuery(long mallId, long userId, AutoMarketingRule rule)
        {
            BusiType busiType = BusiType.Activity;
            switch (rule.Type)
            {
                case JoinRightType.Promotion:
                    busiType = BusiType.Discount;
                    break;
                case JoinRightType.Tuan:
                    busiType = BusiType.Tuan;
                    break;
                case JoinRightType.Activity:
                    busiType = BusiType.Activity;
                    break;
                default:
                    break;
            }

            SceneType sceneType = SceneType.NULL;
            switch (busiType)
            {
                case BusiType.Activity:
                case BusiType.Discount:
                    sceneType = SceneType.Preferential;
                    break;
                case BusiType.Tuan:
                    sceneType = SceneType.TuanBuyScene;
                    break;
            }

            QueryRequest queryR = new QueryRequest()
            {
                MallID = mallId,
                BusiType = busiType,
                SceneID = sceneType,
                BusinessID = rule.RuleID,
                UID = userId,

            };

            return await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.DiscountQuery(queryR);
        }

        /// <summary>
        /// 获取付费会员权益发放记录
        /// </summary>
        /// <param name="requst"></param>
        /// <returns></returns>
        public async Task<PrivilegeRecordResponse> GetPrivilegeRecordList(PrivilegeRecordRequest requst)
        {
            PrivilegeRecordResponse result = new PrivilegeRecordResponse();
            if (requst == null || requst.MallID == 0 || requst.UserID == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            List<PrivilegeRecord> privilegeRecordList = await PrivilegeRecordRepo.GetListByUID(requst.MallID, requst.UserID, requst.PageIndex, requst.PageSize);
            if (privilegeRecordList != null && privilegeRecordList.Count > 0)
            {
                //result.Data = ModelConverter.ConvertObject<List<PrivilegeRecord>, List<PrivilegeRecordModel>>(privilegeRecordList);
                List<PrivilegeRecordModel> prModelList = new List<PrivilegeRecordModel>();

                foreach (var item in privilegeRecordList)
                {
                    PrivilegeRecordModel prModel = new PrivilegeRecordModel();
                    prModel.PrivilegeName = item.PrivilegeName;
                    prModel.Cost = item.Cost;
                    prModel.GrandTime = item.GrandTime;
                    Tuple<string, string> grantTuple = PrivilegeRecordBusiness.GetInstance.GetGrantContent(item);
                    prModel.GrantContent = grantTuple.Item1;
                    prModel.GrantContentExt = grantTuple.Item2;

                    //prModel.GrantContent = item.GrantContent;
                    //if (item.Type == Enum.PrivilegeType.Third_Party && string.IsNullOrWhiteSpace(item.GrantContent))
                    //{
                    //    prModel.GrantContent = item.GrantType.GetDesc();
                    //}
                    //if (item.Type == Enum.PrivilegeType.Marketing_Automation)
                    //{
                    //    if (item.ResourceContentList != null && item.ResourceContentList.Count > 0)
                    //    {
                    //        var prName = item.ResourceContentList[0].Name;
                    //        prModel.GrantContent = (!string.IsNullOrWhiteSpace(prName) && prName.Length > 10 ? prName.Substring(0, 10) + "..." : prName);
                    //        if(item.ResourceContentList[0].Type == PrivilegeResourceType.Coupon)
                    //        {
                    //            prModel.GrantContent += " X" + item.ResourceContentList[0].Quantity;
                    //        }
                    //        prModel.GrantContentExt = item.ResourceContentList.Count > 1 ? "等" : "";
                    //    }
                    //}
                    prModelList.Add(prModel);
                }
                result.Data = prModelList;
            }

            return result;
        }

        #region methods
        #region 根据mid获取其拥有的所有付费会员权益
        /// <summary>
        /// 根据mid获取其拥有的所有付费会员权益
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        private async Task<ResponseModel<List<MemberPlusPrivilege>>> GetMemberPlusPrivilegeListByMid(long mallID)
        {
            ResponseModel<List<MemberPlusPrivilege>> result = new ResponseModel<List<MemberPlusPrivilege>>
            {
                Data = await MemberPlusPrivilegeRepo.GetListByMid(mallID, pageSize: 200)
            };
            if (result.Data == null)
            {
                result.Code = CodeEnum.DataIsError.GetValue();
                result.Message = CodeEnum.DataIsError.GetDesc();
                return result;
            }
            return result;
        }
        #endregion
        #endregion
    }
}

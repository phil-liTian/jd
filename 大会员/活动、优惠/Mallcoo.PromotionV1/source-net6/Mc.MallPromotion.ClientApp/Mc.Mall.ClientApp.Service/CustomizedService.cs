using Mc.ClientUser.Enum;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.CacheUtil;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
//using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Promotion = Mc.Mall.ClientApp.ActivityEntity.Promotion;
using PromotionCategory = Mc.Mall.ClientApp.ActivityEntity.PromotionCategory;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 定制
    /// </summary>
    public class CustomizedService
    {
        #region 仓储
        /// <summary>
        /// 场次信息
        /// </summary>
        private readonly PromotionSessionRepo sessionRepo;
        /// <summary>
        /// 活动、优惠
        /// </summary>
        private readonly PromotionRepo promotionRepo;
        /// <summary>
        /// 订单
        /// </summary>
        private readonly PromotionOrderRepo orderRepo;
        /// <summary>
        /// 报名信息
        /// </summary>
        private readonly PromotionSignRepo signRepo;
        /// <summary>
        /// 分类
        /// </summary>
        private readonly PromotionCategoryRepo ptRepo;
        /// <summary>
        /// 订单日志
        /// </summary>
        private readonly PromotionOrderLogRepo promotionOrderLogRepo;
        /// <summary>
        /// 标签
        /// </summary>
        private readonly ActivityInfoRepo activityInfoRepo;
        public CustomizedService()
        {
            sessionRepo = new PromotionSessionRepo();
            promotionRepo = new PromotionRepo();
            orderRepo = new PromotionOrderRepo();
            signRepo = new PromotionSignRepo();
            promotionOrderLogRepo = new PromotionOrderLogRepo();
            ptRepo = new PromotionCategoryRepo();
            activityInfoRepo = new ActivityInfoRepo();
        }
        #endregion

        #region 获取可选择的场次列表
        /// <summary>
        /// 获取可选择的场次列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetSessionListResponse> GetSessionList(GetSessionListRequest request)
        {
            var result = new GetSessionListResponse();
            result.Data = new List<GetSessionListModel>();
            var list = new List<GetSessionListModel>();
            var activityEn = await promotionRepo.GetActivity(request.ActivityID);
            if (activityEn == null || activityEn.ID < 1 || activityEn.MallID != request.MallID)
            {
                result.Code = Code.CodeEnum.ParamsError.GetValue();
                result.Message = "参数错误";
            }
            var sessionList = await sessionRepo.GetSessionListByActivityID(request.MallID, request.ActivityID);
            if (sessionList == null || sessionList.Count < 1)
            {
                result.Code = Code.CodeEnum.ParamsError.GetValue();
                result.Message = "没有有效的场次可以更改";
            }
            foreach (var item in sessionList)
            {
                var model = new GetSessionListModel();
                model.ActivityID = item.PromotionID;
                model.SessionID = item.ID;
                model.SessionStartTime = item.SessionStartTime;
                model.SessionEndTime = item.SessionEndTime;
                list.Add(model);
            }
            result.Data = list;
            return result;
        }

        #endregion

        #region 获取实名信息
        /// <summary>
        /// 获取实名信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetOrderRealNameResponse> GetOrderRealName(GetOrderRealNameRequest request)
        {
            var result = new GetOrderRealNameResponse();
            
            var activityEn = await promotionRepo.GetActivity(request.ActivityID);
            if (activityEn == null || activityEn.ID < 1 || activityEn.MallID != request.MallID)
            {
                result.Code = Code.CodeEnum.ParamsError.GetValue();
                result.Message = "参数错误";
            }
            var order = await orderRepo.GetOrderByID(request.OrderID);
            if (order == null || order.ID < 1 || order.MallID != request.MallID)
            {
                result.Code = Code.CodeEnum.ParamsError.GetValue();
                result.Message = "订单相关参数错误";
            }
            var model = new GetOrderRealNameModel
            {
                RealName = order.RealName,
                IDCard = order.IDCard
            };
            result.Data = model;
            return result;
        }
        #endregion

        #region 修改报名活动
        /// <summary>
        /// 更改状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ChangeSignInformation(ChangeSignInfoRequest request, long userID)
        {
            var result = new ResponseModel();

            #region 查询相关参数
            var activityEn = await promotionRepo.GetActivity(request.ActivityID);
            if (activityEn == null || activityEn.ID < 1 || activityEn.MallID != request.MallID)
            {
                result.Code = Code.CodeEnum.ParamsError.GetValue();
                result.Message = "活动相关参数错误";
                return result;
            }
            var order = await orderRepo.GetOrderByID(request.OrderID);
            if (order == null || order.ID < 1 || request.SessionID < 1 || order.MallID != request.MallID)
            {
                result.Code = Code.CodeEnum.ParamsError.GetValue();
                result.Message = "订单相关参数错误";
                return result;
            }
            if (order.CancelQuantity >= request.Quantity)
            {
                result.Code = Code.CodeEnum.Toast.GetValue();
                result.Message = "已达到可取消次数限制";
                return result;
            }
            if (order.UserID != userID)
            {
                result.Code = Code.CodeEnum.ParamsError.GetValue();
                result.Message = "不是您的订单请勿随意操作";
                return result;
            }
            // 如果身份信息没填写，就使用之前的
            if (string.IsNullOrEmpty(request.RealName))
            {
                result.Code = Code.CodeEnum.ParamsError.GetValue();
                result.Message = "真实姓名未填写";
                return result;
            }
            if (string.IsNullOrEmpty(request.IDCard))
            {
                result.Code = Code.CodeEnum.ParamsError.GetValue();
                result.Message = "身份证号未填写";
                return result;
            }
            var signEn = await signRepo.GetAsync(order.SignID);
            if (signEn == null)
            {
                result.Code = Code.CodeEnum.ParamsError.GetValue();
                result.Message = "报名信息不存在";
                return result;
            }
            var oldSessionEn = await sessionRepo.GetAsync(order.SessionID);
            if (oldSessionEn == null || oldSessionEn.ID < 1 || oldSessionEn.MallID != request.MallID)
            {
                result.Code = Code.CodeEnum.ParamsError.GetValue();
                result.Message = "活动场次参数错误";
                return result;
            }
            if(oldSessionEn.EnterStartTime <= DateTime.Now.AddSeconds(20))
            {
                result.Code = Code.CodeEnum.Toast.GetValue();
                result.Message = "当前场次活动已经开始";
                return result;
            }
            var sessionEn = await sessionRepo.GetAsync(request.SessionID);
            if (sessionEn == null || sessionEn.ID < 1 || sessionEn.MallID != request.MallID)
            {
                result.Code = Code.CodeEnum.ParamsError.GetValue();
                result.Message = "活动场次参数错误";
                return result;
            }
            if(sessionEn.EnterStartTime <= DateTime.Now.AddSeconds(20))
            {
                result.Code = Code.CodeEnum.Toast.GetValue();
                result.Message = "活动场次已经开始了,无法更改";
                return result;
            }
            #endregion

            #region 判断券是否可以取消
            var couponStatusRequest = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam()
            {
                MallID = request.MallID,
                CouponID = signEn.CouponID
            };
            var couponStatusResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(couponStatusRequest);
            if (couponStatusResult.Code != Coupon.API.ClientCode.APIClientCode.Success || couponStatusResult.Data == null)
            {
                result.Code = CodeEnum.Toast.GetValue();
                result.Message = couponStatusResult.Message;
                return result;
            }
            if (couponStatusResult.Data.UseState != CouponCenter.Enum.UseCouponState.Normal && couponStatusResult.Data.UseState != CouponCenter.Enum.UseCouponState.Expire)
            {
                result.Code = CodeEnum.Toast.GetValue();
                result.Message = "当前券为非未使用状态,无法更改场次";
                return result;
            }
            #endregion

            #region 减少场次库存
            sessionEn = await sessionRepo.ModifyRemaindCountInc(request.SessionID, 1);
            if (sessionEn == null)
            {
                result.Code = Code.CodeEnum.NoValidSessions.GetValue();
                result.Message = "选择的场次库存不足";
                return result;
            }
            #endregion

            #region 冻结券
            var freezeRequest = new FreezeAndThawParam()
            {
                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity,
                ChangePeopleID = userID,
                ChangePeople = "主动更改场次或者修改身份信息",
                ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.MiniWeixin,
                CouponID = signEn.CouponID,
                IsFreeze = true,
                MallID = request.MallID,
                UserID = userID
            };
            var freezeResult = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThaw(freezeRequest);
            if (freezeResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
            {
                await sessionRepo.ModifyRemaindCountInc(request.SessionID, -1);
                result.Code = CodeEnum.Toast.GetValue();
                result.Message = freezeResult.Message;
                return result;
            }
            #endregion

            #region 修改订单信息
            var reason = "";
            if (!string.IsNullOrEmpty(request.RealName) && !string.IsNullOrEmpty(request.IDCard))
            {
                // 修改身份信息
                await orderRepo.ModifyRealName(id: order.ID, sessionID: request.SessionID,
                                               realName: request.RealName,idCard: request.IDCard);
                reason = $"场次更改为【{order.SessionID}-->({request.SessionID}){sessionEn.SessionStartTime.ToString("yyyy-MM-dd HH:mm:ss")}~{sessionEn.SessionEndTime.ToString("yyyy-MM-dd HH:mm:ss")}】;真实姓名【{GetNameChart(order.RealName)}-->{GetNameChart(request.RealName)}】;卡号【{GetCardChart(order.IDCard)}-->{GetCardChart(request.IDCard)}】";                
            }
            else
            {
                await orderRepo.ModifySessionID(id: order.ID, sessionID: request.SessionID);               
                reason = $"场次更改为【{order.SessionID}-->({request.SessionID}){sessionEn.SessionStartTime.ToString("yyyy-MM-dd HH:mm:ss")}~{sessionEn.SessionEndTime.ToString("yyyy-MM-dd HH:mm:ss")}】";                
            }
            #endregion

            #region 发券

            #region 拼接发券参数
            var coupReq = new SendCouponParam();
            coupReq.IsAllSuccess = true;
            coupReq.MallID = request.MallID;
            coupReq.ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity;
            coupReq.ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web;
            coupReq.ReceiveState = CouponCenter.Enum.ReceiveState.Receive;
            coupReq.UserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
            var userCouponRequest = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo()
            {
                BussinessID = $"{order.OrderNo}-{order.CancelQuantity + 1}",
                //NickName = order.,
                UserName = order.UserName,
                //CardNo = order.c,
                Mobile = order.Mobile,
                PICMID = activityEn.RewardPlanList[0].RefID,
                TraceID = $"{order.OrderNo}-{order.CancelQuantity + 1}",
                UserID = userID,
                EnableTimeC = sessionEn.EnterStartTime,
                OverdueTimeC = sessionEn.SessionEndTime,
                EntranceVoucherInfo = string.Format("{0}-{1}", sessionEn.SessionStartTime, sessionEn.SessionEndTime),
            };
            if (GetNameChart(request.RealName) != "")
            {
                userCouponRequest.RemarkNodeList = new List<RemarkNode>
                                {
                                    new RemarkNode
                                    {
                                        DescName = "姓名",
                                        DescValue =GetNameChart(request.RealName)
                                    },
                                    new RemarkNode
                                    {
                                        DescName = "身份证号",
                                        DescValue =GetCardChart(request.IDCard)
                                    }
                                };
            }
            coupReq.UserList.Add(userCouponRequest);
            #endregion

            #region 调用发券
            var sendResult = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(coupReq);
            if ((sendResult.Code != Coupon.API.ClientCode.APIClientCode.Success && sendResult.Code != Coupon.API.ClientCode.APIClientCode.CouponReceive)
                || sendResult.Data == null || sendResult.Data.Count < 1 || 
                (sendResult.Data[0].Code != Coupon.API.ClientCode.APIClientCode.Success && sendResult.Code != Coupon.API.ClientCode.APIClientCode.CouponReceive))
            {
                sendResult = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(coupReq);
                if ((sendResult.Code != Coupon.API.ClientCode.APIClientCode.Success && sendResult.Code != Coupon.API.ClientCode.APIClientCode.CouponReceive)
               || sendResult.Data == null || sendResult.Data.Count < 1 ||
               (sendResult.Data[0].Code != Coupon.API.ClientCode.APIClientCode.Success && sendResult.Code != Coupon.API.ClientCode.APIClientCode.CouponReceive))
                {
                    result.Message = "更新券失败";

                    #region 发券失败回滚修改数据 并解冻券
                    await sessionRepo.ModifyRemaindCountInc(request.SessionID, -1);
                    await orderRepo.ModifyRealName(id: order.ID, sessionID: order.SessionID,realName: order.RealName, idCard: order.IDCard);
                    freezeRequest.IsFreeze = false;
                    Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThaw(freezeRequest);
                    #endregion
                    return result;
                }
            }
            #endregion

            #region 发券成功
            //目前是单个用户单张券的
            var sendItem = sendResult.Data[0];
            #endregion

            #region 增加订单日志
            order.SessionID = request.SessionID;
            await addLog(order, request.SessionID, userID, reason);
            #endregion

            #region 修改报名数据
            await signRepo.ModifySignInfo(order.SignID, sessionID: request.SessionID, sendItem.CVIID);
            reason = $"订单的报名记录【场次数据({order.SessionID})-->({request.SessionID}){sessionEn.SessionStartTime.ToString("yyyy-MM-dd HH:mm:ss")}~{sessionEn.SessionEndTime.ToString("yyyy-MM-dd HH:mm:ss")})】,券【({signEn.CouponID})->({sendItem.CVIID})】";
            await addLog(order, request.SessionID, userID, reason);
            #endregion

            #endregion

            #region 取消之前的券
            var cancelCoupon = new CancelByBusinessIDParam()
            {
                MallID = request.MallID,
                UID = userID,
                BussinessID = order.CancelQuantity > 0 ? $"{order.OrderNo}-{order.CancelQuantity}" : order.OrderNo,
                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity,
                ChangePeople = "",
                ChangePeopleID = userID,
                ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.WiXin,
                IsAllSuccess = true
            };
            await Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByBusinessID(request: cancelCoupon);
            #endregion

            await orderRepo.CancelCoupon(id: order.ID);

            return result;
        }
        #endregion

        #region 增加订单日志
        private async Task addLog(PromotionOrder orderEn,long sessionID, long userID, string reason)
        {

            #region 订单日志记录
            var orderLog = new PromotionOrderLog()
            {
                OrderNo = orderEn.OrderNo,
                PayCenterOrderID = orderEn.PayCenterOrderID,
                PromotionID = orderEn.PromotionID,
                PromotionName = orderEn.PromotionName,
                SessionID = sessionID,
                UserID = orderEn.UserID,
                OperateDesc = $"用户[{userID}]操作-->定制更改报名信息【{reason}】"
            };
            await promotionOrderLogRepo.InsertAsync(orderLog);
            #endregion
        }
        #endregion

        #region 打*号

        #region 姓名
        private string GetNameChart(string userName)
        {
            if (string.IsNullOrEmpty(userName))
            {
                return "";
            }
            else
            {
                try
                {
                    var uName = "";
                    var subUserName = userName.Split(';');
                    for (var i = 0; i < subUserName.Length; i++)
                    {
                        uName += $";{subUserName[i].Substring(0, 1)}**";
                    }
                    if (uName.IndexOf(';') == 0)
                    {
                        uName = uName.Substring(1);
                    }
                    return uName;
                }
                catch
                {
                    return userName;
                }
            }
        }
        #endregion

        #region 身份证
        private string GetCardChart(string idCard)
        {
            if (string.IsNullOrEmpty(idCard))
            {
                return "";
            }
            else
            {
                try
                {
                    var idCardArr = idCard.Split(';');
                    if (idCardArr.Length == 1 && idCard.Length == 18)
                    {
                        return $"{idCard.Substring(0, 4)}****{idCard.Substring(idCard.Length - 4)}";
                    }
                    else
                    {
                        return GetDZCardHideChart(idCardArr);
                    }
                }
                catch
                {
                    return idCard;
                }
            }
        }
        /// <summary>
        /// 定制以分号隔开
        /// </summary>
        /// <param name="idCardArr"></param>
        /// <returns></returns>
        private string GetDZCardHideChart(string[] idCardArr)
        {
            var idCardStr = string.Empty;
            for (var i = 0; i < idCardArr.Length; i++)
            {
                int chartLength = idCardArr[i].Length / 3;
                if (string.IsNullOrEmpty(idCardStr))
                {
                    idCardStr = chartLength > 0 ? $"{idCardArr[i].Substring(0, chartLength)}****{idCardArr[i].Substring(idCardArr[i].Length - chartLength)}" : idCardArr[i];
                }
                else
                {
                    idCardStr += chartLength > 0 ? $";{idCardArr[i].Substring(0, chartLength)}****{idCardArr[i].Substring(idCardArr[i].Length - chartLength)}" : $";{idCardArr[i]}";
                }
            }
            return idCardStr;
        }
        #endregion

        #endregion

        #region 查询优惠列表
        /// <summary>
        /// 查询星河集团定制当前用户可领取的优惠列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<XHPromotionListResponse> GetXHPromotionList(XHGetPromotionListRequest request,long userID)
        {
            var result = new XHPromotionListResponse();

            if (request.MallID <= 0 || userID < 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result.Data = new List<XHPomtionModel>();

            var getUserMemberCardID = await HuiLocalCache<long>.Instance().GetCache($"{request.MallID}_{userID}_getusermembercardtypeid", async () =>
            {
                return await GetUserMemberCard(mallID: request.MallID, userID: userID);
            }, seconds: 120);
            if(getUserMemberCardID == -1 || getUserMemberCardID == 0)
            {
                var cardTypeID= await GetUserMemberCard(mallID: request.MallID, userID: userID);
                if(cardTypeID > -1)
                {
                    getUserMemberCardID = cardTypeID;
                    HuiLocalCache<long>.Instance().Set($"{request.MallID}_{userID}_getusermembercardtypeid", cardTypeID);
                }
                else
                {
                    getUserMemberCardID = 0;
                }
            }
            #region 获取分类
            // 获取有效分类的缓存，一次数据库查询
            var tupItem = await HuiLocalCache<Tuple<List<long>, List<long>>>.Instance().GetCache($"{request.MallID}_2_GetCategoryList", async () =>
            {
                return await GetCategoryList(mallId: request.MallID, type: PromotionUsedForType.Promotion);
            }, seconds: 120);
            var categoryIdList = tupItem.Item1;
            var subCategoryIdList = tupItem.Item2;

            #endregion

            var promotionList = await HuiLocalCache<List<Mc.Mall.ClientApp.ActivityEntity.Promotion>>.Instance().GetCache($"{request.MallID}_{getUserMemberCardID}_{categoryIdList}_{subCategoryIdList}_{request.OrderField}_{request.PageIndex}_{request.PageSize}", async () =>
            {
                return await promotionRepo.GetUserCardTypePromotionList(mallID: request.MallID, cardTypeID: getUserMemberCardID,categoryIdList:categoryIdList,subCategoryIdList:subCategoryIdList, orderField: request.OrderField, pageIndex: request.PageIndex, pageSize: request.PageSize);
            }, seconds: 120);

            if(promotionList != null && promotionList.Count > 0)
            {
                var actInfoList = await HuiLocalCache<List<ActivityInfo>>.Instance().GetCache($"{request.MallID}_{string.Join("_", promotionList.Select(o => o.ID).ToList())}_LahelList", async () =>
                {
                    return await activityInfoRepo.GetListByActList(actIdList: promotionList.Select(o => o.ID).ToList());
                }, seconds: 60);

                foreach (var item in promotionList)
                {
                    var labelList = new List<string>();
                    if (actInfoList != null && actInfoList.Count > 0)
                    {
                        var actInfoItem = actInfoList.Find(x => x.ActID == item.ID);
                        if (actInfoItem != null && actInfoItem.ID > 0 && actInfoItem.ActLabelList != null && actInfoItem.ActLabelList.Count > 0)
                        {
                            labelList = actInfoItem.ActLabelList.OrderByDescending(x => x.Sort).ToList().Select(o => o.Title).ToList();
                        }
                    }
                    var itemModel = GetModel(item);
                    itemModel.ActLabels = labelList;

                    result.Data.Add(itemModel);
                }
            }

            return result;
        }

        #endregion

        #region 查询会员信息
        /// <summary>
        /// 查询会员信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        private async Task<long> GetUserMemberCard(long mallID,long userID)
        {
            var cardTypeID = 0L;
            try
            {
                #region 获取会员信息
                var reqMCard = new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = mallID,
                    UserID = userID,
                    ISRealBonus = false
                };
                var resMCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(reqMCard);
                if (resMCard.Code == CodeEnum.Success.GetValue())
                {
                    cardTypeID = resMCard.Data.CardTypeID == null ? 0 : resMCard.Data.CardTypeID.Value;
                }
                #endregion
            }
            catch
            {
                return -1;
            }
            return cardTypeID;
        }

        #endregion

        #region 拼接星河集团优惠返回数据
        private XHPomtionModel GetModel(Promotion promotion)
        {
            var currentDate = DateTime.Now;
            return new XHPomtionModel()
            {
                MallID = promotion.MallID,
                PromotionID = promotion.ID,
                Name = promotion.Name,
                SubTitle = promotion.SubTitle,
                StartTime = promotion.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                EndTime = promotion.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                Img = string.IsNullOrWhiteSpace(promotion.PhotoForList) ? promotion.Photo : promotion.PhotoForList,
                Status = promotion.StartTime > currentDate ? 2 : (promotion.EndTime < currentDate ? 3 : 1)
            };
        }
        #endregion

        #region 获取展示的活动优惠分类
        /// <summary>
        /// 获取展示的活动优惠分类
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="type">类型【活动 | 优惠】</param>
        /// <returns></returns>
        private async Task<Tuple<List<long>, List<long>>> GetCategoryList(long mallId, PromotionUsedForType type)
        {
            var categoryList = await ptRepo.GetCategoryList(mallId: mallId, type: type);
            var categoryIdList = new List<long>();
            var subCategoryIdList = new List<long>();
            if (categoryList != null && categoryList.Count > 0)
            {
                categoryIdList = categoryList.FindAll(x => x.Level == 1).Select(o => o.ID).ToList();
                var subList = categoryList.FindAll(x => x.Level == 2);
                if (subList != null && subList.Count > 0)
                {
                    subCategoryIdList = subList.Select(o => o.ID).ToList();
                }
            }
            categoryIdList.Add(0); // 未选择时
            subCategoryIdList.Add(0); // 未选择时
            return new Tuple<List<long>, List<long>>(categoryIdList, subCategoryIdList);
        }

        #endregion


        #region 上海西岸金融城定制优惠接口
        /// <summary>
        /// 上海西岸金融城定制优惠接口
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<JRCGetPromotionListResponse> GetJRCPromotionList(JRCGetPromotionListReqeust request)
        {
            var result = new JRCGetPromotionListResponse();
            result.Data = new JRCGetPromotionListModel();
            if (request == null || request.MallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            // 获取有效分类的缓存，一次数据库查询
            var tupItem = await HuiLocalCache<Tuple<List<long>, List<long>>>.Instance().GetCache($"{request.MallID}_2_GetCategoryList", async () =>
            {
                return await GetCategoryList(mallId: request.MallID, type: PromotionUsedForType.Promotion);
            }, seconds: 60);
            var categoryIdList = tupItem.Item1;
            var subCategoryIdList = tupItem.Item2;

            var promotionList = await HuiLocalCache<List<Mc.Mall.ClientApp.ActivityEntity.Promotion>>.Instance().GetCache($"{request.MallID}_2_{request.SearchType}_{request.CategoryID}_{request.ShowType}_{request.OrderField}_{request.PageIndex}_{request.PageSize}_{request.StarDate}_{request.EndDate}", async () =>
            {
                return await promotionRepo.GetJRCPromotionList(mallID: request.MallID, categoryID: request.CategoryID,searchType:request.SearchType, showType: request.ShowType, orderField: request.OrderField,
                                                               categoryIdList:categoryIdList,subCategoryIdList:subCategoryIdList,startDate:request.StarDate,endDate:request.EndDate, pageIndex: request.PageIndex, pageSize: request.PageSize);
            }, seconds: 60);
            if(promotionList == null || promotionList.Count < 1 )
            {
                return result;
            }
            var categoryList = await HuiLocalCache<List<PromotionCategory>>.Instance().GetCache($"getpromotioncategory{request.MallID}:2", async () =>
            {
                return await ptRepo.GetCategoryList(mallId: request.MallID, type:  PromotionUsedForType.Promotion,isSearchShowInList:false);
            }, seconds: 60);

            var actInfoList = await HuiLocalCache<List<ActivityInfo>>.Instance().GetCache($"{request.MallID}_{string.Join("_", promotionList.Select(o => o.ID).ToList())}_LahelList", async () =>
            {
                return await activityInfoRepo.GetListByActList(actIdList: promotionList.Select(o => o.ID).ToList());
            }, seconds: 60);

            result.Data.PromotionItemList = GetJRCItems(promotions: promotionList, categories: categoryList, actInfoList: actInfoList);
            return result;
        }

        #region 拼接返回值
        private List<JRCGetPromotionListItem> GetJRCItems(List<Mc.Mall.ClientApp.ActivityEntity.Promotion> promotions,List<PromotionCategory> categories, List<ActivityInfo> actInfoList)
        {
            var list = new List<JRCGetPromotionListItem>();
            foreach(var item in promotions)
            {
                var labelList = new List<string>();
                if (actInfoList != null && actInfoList.Count > 0)
                {
                    var actInfoItem = actInfoList.Find(x => x.ActID == item.ID);
                    if (actInfoItem != null && actInfoItem.ID > 0 && actInfoItem.ActLabelList != null && actInfoItem.ActLabelList.Count > 0)
                    {
                        labelList = actInfoItem.ActLabelList.OrderByDescending(x => x.Sort).ToList().Select(o => o.Title).ToList();
                    }
                }

                var model = new JRCGetPromotionListItem()
                {
                    ID = item.ID,
                    Name = item.Name,
                    Photo = item.Photo,
                    SubTitle = item.SubTitle,
                    StartTime = item.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    EndTime = item.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    PrmotionStatus = item.StartTime > DateTime.Now ? 1 : (item.EndTime < DateTime.Now ? 3 : 2),
                    Img = "",
                    ActLabels = labelList,
                };
                if(categories!= null && categories.Count > 0)
                {
                    var categoryEn = categories.Find(x => item.CategoryID.HasValue && x.ID == item.CategoryID.Value);
                    if(categoryEn != null)
                    {
                        if (categoryEn.PromotionDisplayStyle.HasValue)
                        {
                            switch(categoryEn.PromotionDisplayStyle.Value)
                            {
                                case PromotionDisplayStyle.BigGraphicVerlay:
                                case PromotionDisplayStyle.BigImage:
                                case PromotionDisplayStyle.BigGraphicSeparate:
                                case PromotionDisplayStyle.BigGraphicSeparateWithCenterTitle:
                                    model.Img = item.Photo;
                                    break;
                                case PromotionDisplayStyle.SmallGraphic:
                                    model.Img = item.PhotoForList;
                                    break;
                                case PromotionDisplayStyle.TwoGraphic:
                                    model.Img = item.MidPhotoForList;
                                    break;
                            }
                        }
                    }
                }
                list.Add(model);
            }
            return list;
        }
        #endregion

        #endregion


    }
}

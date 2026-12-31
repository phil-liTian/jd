using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.ClientApp.API.HostCore.Filters;
using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Protocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Mobile.API.Util.Filters;


namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 优惠活动
    /// </summary>
    public class PromotionController : BaseApiController
    {

        private static PromotionCategoryService proCateService = new PromotionCategoryService();
        private static PromotionService proService = new PromotionService();
        private static PromotionSignService proSignService = new PromotionSignService();
        private static CouponService couponService = new CouponService();

        /// <summary>
        ///  获取活动与优惠分类数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<CategoryListResponse> GetCategoryTypeList(GetCategoryRequest request)
        {
            return proCateService.GetCategoryList(request);
        }

        #region 列表
        /// <summary>
        /// 首页头(图片与一级分类)
        /// </summary>
        /// <param name="request"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<PromotionIndexResponse> GetListIndex(GetPromotionRequest request)
        {
            return proCateService.GetList(request);
        }

        /// <summary>
        /// 首页列表(活动优惠列表)
        /// </summary>
        /// <param name="request"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<PromotionIndexListResponse> GetProIndexList(GetPromotionRequest request)
        {
            return proService.GetProIndexListV2(request);
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<PromotionListResponse> GetList(GetPromotionRequest request)
        {
            return proService.GetList(request);
        }


        ///// <summary>
        ///// 获取商户相关优惠列表（用于商户详情页）
        ///// 关联关系：优惠带有商户相关的券
        ///// </summary>
        //[HttpPost]
        //public Task<PromotionIndexListResponse> GetShPromotionList(GetShPromotionListRequest request)
        //{
        //    return proService.GetShPromotionList(request);
        //}

        /// <summary>
        /// 获取分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<Service.ContractModel.ResponseModel<List<PromotionCategoryModel>>> GetCategoryList(GetPromotionRequest request)
        {
            return proCateService.GetCategoryList(request);
        }

        /// <summary>
        /// 获取分类
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="type">用途：1：活动 2：优惠</param>
        /// <returns></returns>
        [HttpPost]
        public Task<Service.ContractModel.ResponseModel<List<PromotionCategoryModel>>> GetCategoryListAll(long mallID, PromotionUsedForType type)
        {
            return proCateService.GetCategoryList(mallID, type);
        }

        #endregion

        #region 优惠活动 详情 券列表

        #region 详情
        /// <summary>
        /// 详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PromotionResponse> Get(PromotionRequest request)
        {
            long uid = 0;
            PromotionResponse result = new PromotionResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            ResponseModel<long, int> res = new ResponseModel<long, int>();
            if (!string.IsNullOrWhiteSpace(request.UserToken))
            {
                request.UserToken = Mc.Web.Util.XSSHelper.XSSFilter(request.UserToken);
                res = await ClientUser.Auth.CacheClient.UserAuthClient.GetUIDByTokenAsync(request.UserToken.Split(',')[0]);
                if (res.Data > 0)
                {
                    uid = res.Data;
                }
            }

            return await proService.GetPromotionDetail(request, uid);
        }

        #endregion

        #region 券列表
        /// <summary>
        /// 优惠券列表 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>        
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<List<DiscountModel>>> GetNoLoginDiscountList(PromotionRequest request)
        {
            //return proService.GetDiscountList(request, UID);
            request.UserToken = Mc.Web.Util.XSSHelper.XSSFilter(request.UserToken);
            var result = new Service.ContractModel.ResponseModel<List<DiscountModel>>();
            var promotionEntity = await proService.GetPromotionByID(request.PromotionID);
            #region 获取优惠券列表 
            if (promotionEntity != null && promotionEntity.UsedForType == Enum.PromotionUsedForType.Promotion)
            {
                if (promotionEntity.RewardPlanList != null && promotionEntity.RewardPlanList.Count > 0)
                {
                    var refidList = promotionEntity.RewardPlanList.Select(x => x.RefID).ToList();
                    //奖励计划(后台选择的奖励)
                    var selRewardPlanList = promotionEntity.RewardPlanList;

                    var config = await GetCouponConfig(promotionEntity.MallID);
                    if (promotionEntity.CouponSysType == 2 && config.CouponSysType == 2) // 集团券查询
                    {
                        var parm = new Mc.CouponThird.API.ContractModel.DTO.ThirdRuleListParam();
                        parm.mallID = promotionEntity.MallID;
                        parm.putInIdList = refidList;
                        parm.ThirdType = Mc.CouponThird.Enum.ThirdType.YinLi;
                        parm.userID = 0;
                        var res = await Mc.CouponThird.API.Client.CouponThirdAPIClient.GetInstance.GetThirdRuleListAsync(parm);
                        if (res.Code == CouponThird.ClientCode.APIClientCode.Success)
                        {
                            //获取显示的优惠券列表
                            var infoList = res.Data;
                            if (infoList != null && infoList.Count > 0)
                            {
                                result.Data = GetDModel_List2(infoList);
                            }
                        }
                    }
                    else
                    {
                        //查询券 GetCouponRuleListSync_Lapp
                      //  var cruleList2 = Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCouponRuleListSync_Lapp(request.MallID, 0, refidList);
                        var cruleList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleList_LappAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_LappParam
                        {
                             MallID=request.MallID, UserID=0, PICMIDList=refidList
                        });


                        if (cruleList.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            //获取显示的优惠券列表
                            var infoList = cruleList.Data.GetCouponRuleList_LappOutList;
                            if (infoList != null && infoList.Count > 0)
                            {
                                result.Data = GetDModel_List(cruleList);
                            }
                        }
                    }

                 
                }
                else
                {
                    result.Code = CodeEnum.Success.GetValue();
                    result.Message = CodeEnum.Success.Description();
                    return result;
                }
            }
            else
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = CodeEnum.Error.GetDesc();
                return result;
            }
            #endregion
            return result;
        }

        #region 券列表已登录
        /// <summary>
        /// 优惠券列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<List<DiscountModel>>> GetDiscountList(PromotionRequest request)
        {
            //return proService.GetDiscountList(request, UID);
            request.UserToken = Mc.Web.Util.XSSHelper.XSSFilter(request.UserToken);
            var result = new Service.ContractModel.ResponseModel<List<DiscountModel>>();
            var promotionEntity = await proService.GetPromotionByID(request.PromotionID);
            #region 获取优惠券列表 
            if (promotionEntity != null && promotionEntity.UsedForType == Enum.PromotionUsedForType.Promotion)
            {
                if (promotionEntity.RewardPlanList != null && promotionEntity.RewardPlanList.Count > 0)
                {
                    //奖励计划(后台选择的奖励)
                    var refidList = promotionEntity.RewardPlanList.Select(x => x.RefID).ToList();
                    var config = await GetCouponConfig(promotionEntity.MallID);
                    if (promotionEntity.CouponSysType == 2 && config.CouponSysType == 2) // 集团券查询
                    {
                        var parm = new Mc.CouponThird.API.ContractModel.DTO.ThirdRuleListParam();
                        parm.mallID = promotionEntity.MallID;
                        parm.putInIdList = refidList;
                        parm.ThirdType = Mc.CouponThird.Enum.ThirdType.YinLi;
                        parm.userID = UID;
                        var res = await Mc.CouponThird.API.Client.CouponThirdAPIClient.GetInstance.GetThirdRuleListAsync(parm);
                        if (res.Code == CouponThird.ClientCode.APIClientCode.Success)
                        {
                            //获取显示的优惠券列表
                            var infoList = res.Data;
                            if (infoList != null && infoList.Count > 0)
                            {
                                result.Data = GetDModel_List2(infoList);
                            }
                        }
                    }
                    else
                    {
                        //查询券 GetCouponRuleListSync_Lapp
                        //  var cruleList = Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCouponRuleListSync_Lapp(request.MallID, UID, refidList);
                        var cruleList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleList_LappAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_LappParam() {
                             MallID=request.MallID, PICMIDList= refidList, UserID=UID
                        });

                        if (cruleList.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            //获取显示的优惠券列表
                            if (cruleList.Data != null && cruleList.Data.GetCouponRuleList_LappOutList.Count > 0)
                            {
                                result.Data = GetDModel_List(cruleList);
                            }
                        }
                    }
                }
                else
                {
                    result.Code = CodeEnum.Success.GetValue();
                    result.Message = CodeEnum.Success.Description();
                    return result;
                }
            }
            else
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = CodeEnum.Error.GetDesc();
                return result;
            }
            #endregion
            return result;
        }
        #endregion

        /// <summary>
        /// 券列表的实体拼接   废弃了
        /// </summary>
        /// <param name="discountModel"></param>
        /// <returns></returns>
        private List<DiscountModel> GetDModel_Listv0(Mc.CardVoucher.ContractModel.Response<List<Mc.CardVoucher.ContractModel.DTO.Lapp.CouponRuleInfoModel>> cruleList)
        {
            var disCountList = new List<DiscountModel>();
            foreach (var item in cruleList.Data)
            {
                var discountModel = new DiscountModel();
                disCountList.Add(discountModel);

                discountModel.CID = item.CVIID;
                discountModel.Type = (int)item.Type;
                discountModel.ID = item.PICMID;
                discountModel.Name = item.Name;
                discountModel.Url = item.CoverImage;
                discountModel.SubTitle = item.Subtitle;
                discountModel.UserGetCount = item.UserGetCount;
                discountModel.IsLessSurplus = false;
                discountModel.CouponSysType = 1;
                #region 有效期
                if (item.IsFixedDate)
                {
                    discountModel.TimeBeginAEnd = item.FixedDateBegin.ToString("yyyy.MM.dd") + "-" + item.FixedDateEnd.ToString("yyyy.MM.dd");
                }
                else
                {
                    discountModel.TimeBeginAEnd = string.Format("领取后{0}有效,有效天数{1}天", item.DelayEffectiveDays == 0 ? "当天" : item.DelayEffectiveDays + "天后", item.EffectiveDays);
                }
                #endregion

                #region 领取状态判断
                if (item.IsExpire)
                {
                    discountModel.StatusDesc = "已过期";
                    discountModel.Status = -1;
                    continue;
                }
                if (item.StoreOverGount == 0)
                {
                    discountModel.StatusDesc = "已领完";
                    discountModel.Status = 0;
                    continue;
                }
                //计算是否为少量剩余
                int storCount = (item.StoreCount / 10);
                if (item.StoreOverGount <= storCount)
                {
                    discountModel.IsLessSurplus = true;
                }
                //是否已达到每日领取上限
                if (item.TodayIssuedQuantity >= item.EDMaxGet && !item.IsEDMaxGetInfinite)
                {
                    discountModel.StatusDesc = "已达到每日领取上限";
                    discountModel.Status = 4;
                    continue;
                }
                //处于可领取状态
                if (item.ReceiveState == CardVoucher.Enum.ReceiveState.NotReceive)
                {
                    discountModel.StatusDesc = "未领取";
                    discountModel.Status = 2;
                    continue;
                }
                //是否已达到每人领取上限
                if (item.UserGetCount >= item.EPMaxGetCount && !item.IsEPMaxGetInfinite)
                {
                    discountModel.StatusDesc = "已达到每人领取上限";
                    discountModel.Status = 1;
                    continue;
                }
                else
                {
                    //当前用户已领取过至少一次，但还未领完
                    discountModel.StatusDesc = "未领完";
                    discountModel.Status = 3;
                    continue;
                }

                #region 老版写法，废弃
                //if (item.IsExpire)
                //{
                //    discountModel.StatusDesc = "已过期";
                //    discountModel.Status = -1;
                //}
                //else
                //{
                //    if (item.StoreOverGount == 0)
                //    {
                //        discountModel.StatusDesc = "已领完";
                //        discountModel.Status = 0;
                //    }
                //    else
                //    {
                //        int storCount = (item.StoreCount / 10);
                //        if (item.StoreOverGount <= storCount)
                //        {
                //            discountModel.IsLessSurplus = true;
                //        }

                //        if (item.ReceiveState == CardVoucher.Enum.ReceiveState.NotReceive)
                //        {
                //            discountModel.StatusDesc = "未领取";
                //            discountModel.Status = 2;
                //        }
                //        else
                //        {
                //            if (item.UserGetCount >= item.EPMaxGetCount && !item.IsEPMaxGetInfinite)
                //            {
                //                discountModel.StatusDesc = "已经达到领取上限";
                //                discountModel.Status = 1;
                //            }
                //            else
                //            {
                //                discountModel.StatusDesc = "未领完";
                //                discountModel.Status = 3;
                //            }
                //        }
                //    }
                //}
                #endregion

                #endregion
            }
            return disCountList;
        }


        /// <summary>
        /// 券列表的实体拼接     APIResponse<GetCouponRuleList_LappModel>
        /// </summary>
        /// <param name="discountModel"></param>
        /// <returns></returns>  
        private List<DiscountModel> GetDModel_List(Mc.Coupon.API.ContractModel.APIResponse<Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_LappModel>  cruleList)
        {
            var disCountList = new List<DiscountModel>();
            foreach (var item in cruleList.Data.GetCouponRuleList_LappOutList)
            {
                var discountModel = new DiscountModel();
                disCountList.Add(discountModel);

                discountModel.CID = item.CVIID;
                discountModel.Type = (int)item.Type;
                discountModel.ID = item.PICMID;
                discountModel.Name = item.Name;
                discountModel.Url = item.CoverImage;
                discountModel.SubTitle = item.Subtitle;
                discountModel.UserGetCount = item.UserGetCount;
                discountModel.IsLessSurplus = false;
                discountModel.CouponSysType = 1;
                #region 有效期

                discountModel.TimeBeginAEnd = item.ValidityDateDesc;


                //if (item.IsFixedDate)
                //{
                //    discountModel.TimeBeginAEnd = item.FixedDateBegin.ToString("yyyy.MM.dd") + "-" + item.FixedDateEnd.ToString("yyyy.MM.dd");
                //}
                //else
                //{
                //    discountModel.TimeBeginAEnd = string.Format("领取后{0}有效,有效天数{1}天", item.DelayEffectiveDays == 0 ? "当天" : item.DelayEffectiveDays + "天后", item.EffectiveDays);
                //}
                #endregion

                #region 领取状态判断
                if (item.IsExpire)
                {
                    discountModel.StatusDesc = "已过期";
                    discountModel.Status = -1;
                    continue;
                }
                if (item.StoreOverGount == 0)
                {
                    discountModel.StatusDesc = "已领完";
                    discountModel.Status = 0;
                    continue;
                }
                //计算是否为少量剩余
                int storCount = (item.StoreCount / 10);
                if (item.StoreOverGount <= storCount)
                {
                    discountModel.IsLessSurplus = true;
                }
                //是否已达到每日领取上限
                if (item.TodayIssuedQuantity >= item.EDMaxGet && !item.IsEDMaxGetInfinite)
                {
                    discountModel.StatusDesc = "已达到每日领取上限";
                    discountModel.Status = 4;
                    continue;
                }
                //处于可领取状态
                if (item.ReceiveState == CardVoucher.Enum.ReceiveState.NotReceive)
                {
                    discountModel.StatusDesc = "未领取";
                    discountModel.Status = 2;
                    continue;
                }
                //是否已达到每人领取上限
                if (item.UserGetCount >= item.EPMaxGetCount && !item.IsEPMaxGetInfinite)
                {
                    discountModel.StatusDesc = "已达到每人领取上限";
                    discountModel.Status = 1;
                    continue;
                }
                else
                {
                    //当前用户已领取过至少一次，但还未领完
                    discountModel.StatusDesc = "未领完";
                    discountModel.Status = 3;
                    continue;
                }

                #region 老版写法，废弃
                //if (item.IsExpire)
                //{
                //    discountModel.StatusDesc = "已过期";
                //    discountModel.Status = -1;
                //}
                //else
                //{
                //    if (item.StoreOverGount == 0)
                //    {
                //        discountModel.StatusDesc = "已领完";
                //        discountModel.Status = 0;
                //    }
                //    else
                //    {
                //        int storCount = (item.StoreCount / 10);
                //        if (item.StoreOverGount <= storCount)
                //        {
                //            discountModel.IsLessSurplus = true;
                //        }

                //        if (item.ReceiveState == CardVoucher.Enum.ReceiveState.NotReceive)
                //        {
                //            discountModel.StatusDesc = "未领取";
                //            discountModel.Status = 2;
                //        }
                //        else
                //        {
                //            if (item.UserGetCount >= item.EPMaxGetCount && !item.IsEPMaxGetInfinite)
                //            {
                //                discountModel.StatusDesc = "已经达到领取上限";
                //                discountModel.Status = 1;
                //            }
                //            else
                //            {
                //                discountModel.StatusDesc = "未领完";
                //                discountModel.Status = 3;
                //            }
                //        }
                //    }
                //}
                #endregion

                #endregion
            }
            return disCountList;
        }



        /// <summary>
        /// 集团券列表的实体拼接
        /// </summary>
        /// <param name="discountModel"></param>
        /// <returns></returns>
        private List<DiscountModel> GetDModel_List2(List<CouponThird.API.ContractModel.DTO.ThirdCouponRuleModel> cruleList)
        {
            Func<int, string> DayHM = x =>
            {

                TimeSpan ts = new TimeSpan(0, 0, Convert.ToInt32(x));
             
                string day = "";
                string hh = "";
                string mm = "";
                if (ts.Days > 0)
                {
                    day = ts.Days+"天";
                }
              
                if (ts.Hours > 0)
                {
                   hh= ts.Hours + "小时 ";
                }
                if (ts.Minutes > 0)
                {
                    mm = ts.Minutes + "分";
                }
                return day+hh+mm;
            };


            var disCountList = new List<DiscountModel>();
            foreach (var item in cruleList)
            {
                var discountModel = new DiscountModel();
                disCountList.Add(discountModel);

                discountModel.CID = Convert.ToInt64(item.CVRID);
                discountModel.Type = (int)item.Type;
                discountModel.ID = item.PICMID;
                discountModel.Name = item.Name;
                discountModel.Url = Convert.ToInt32(item.Type).ToString();
                discountModel.SubTitle = "";//   item.Subtitle;
                discountModel.UserGetCount = item.UserGetCount;
                discountModel.IsLessSurplus = false;
                
                discountModel.CouponSysType = 2;
                #region 有效期
                if (item.IsFixedDate)
                {
                    discountModel.TimeBeginAEnd = item.FixedDateBegin + "-" + item.FixedDateEnd;   // item.FixedDateBegin.ToString("yyyy.MM.dd") + "-" + item.FixedDateEnd.ToString("yyyy.MM.dd");
                }
                else
                {
                    // discountModel.TimeBeginAEnd = string.Format("领取后{0}有效,有效天数{1}天", Day(item.EffectiveDays) == 0 ? "当天" : Day(item.EffectiveDays) + "天后",Day(item.EffectiveDays));

                    discountModel.TimeBeginAEnd = "领券后"+ DayHM(item.EffectiveDays);
                }
             
                #endregion

                #region 领取状态判断



                if (item.IsExpire)
                {
                    discountModel.StatusDesc = "已过期";
                    discountModel.Status = -1;
                    continue;
                }
                if (item.StoreOverCount == 0)
                {
                    discountModel.StatusDesc = "已领完";
                    discountModel.Status = 0;
                    continue;
                }
                //计算是否为少量剩余
                int storCount = (Convert.ToInt32(item.StoreCount) / 10);
                if (item.StoreOverCount <= storCount)
                {
                    discountModel.IsLessSurplus = true;
                }
                //是否已达到每日领取上限
                if (item.TodayIssuedQuantity >= item.EDMaxGet && !item.IsEDMaxGetInfinite)
                {
                    discountModel.StatusDesc = "已达到每日领取上限";
                    discountModel.Status = 4;
                    continue;
                }
                //处于可领取状态
                if (item.ReceiveState == Mc.CouponThird.Enum.ThirdReceiveState.NotReceive)
                {
                    discountModel.StatusDesc = "未领取";
                    discountModel.Status = 2;
                    continue;
                }
                //是否已达到每人领取上限
                if (item.UserGetCount >= item.EPMaxGetCount && !item.IsEPMaxGetInfinite)
                {
                    discountModel.StatusDesc = "已达到每人领取上限";
                    discountModel.Status = 1;
                    continue;
                }
                else
                {
                    //当前用户已领取过至少一次，但还未领完
                    discountModel.StatusDesc = "未领完";
                    discountModel.Status = 3;
                    continue;
                }

                

                #endregion
            }
            return disCountList;
        }




        #endregion

        #endregion

        #region 报名
        //[CheckUserToken]
        //[HttpPost]
        //public async Task<Mc.Mall.Service.ContractModel.ResponseModel<bool>> SignUp(PromotionSignRequest request)
        //{
        //    var result = new Mc.Mall.Service.ContractModel.ResponseModel<bool>();
        //    if (request == null)
        //    {
        //        result.Code = CodeEnum.ParamsError.GetValue();
        //        result.Message = CodeEnum.ParamsError.GetDesc();
        //        return result;
        //    }
        //    request.PromotionName = Mc.Web.Util.XSSHelper.XSSFilter(request.PromotionName);
        //    //获取会员信息
        //    var reqMCard = new MallCardGetRequest()
        //    {
        //        MallID = request.MallID,
        //        UserID = UID
        //    };
        //    var resMCard = ClientUser.Service.Client.APIClient.GetInstance.GetMallCard(reqMCard);
        //    if (resMCard.Code != CodeEnum.Success.GetValue())
        //    {
        //        request.UID = UID;
        //    }
        //    else
        //    {
        //        request.CardNo = resMCard.Data.CardNo;
        //        request.CardTypeID = resMCard.Data.CardTypeID.Value;
        //        request.UID = UID;
        //        request.Mobile = resMCard.Data.Mobile;
        //    }

        //    var param = new Mall.Service.ContractModel.PromotionSignRequest();
        //    param.CardNo = request.CardNo;
        //    param.CardTypeID = request.CardTypeID;
        //    param.MallID = request.MallID;
        //    param.Mobile = request.Mobile;
        //    param.PromotionID = request.PromotionID;
        //    param.PromotionName = request.PromotionName;
        //    param.UID = UID;
        //    var signUp = Mc.Mall.Client.APIClient.GetInstance.SignUp(param);
        //    if (signUp.Code == CodeEnum.Success.GetValue())
        //    {
        //        //消息推送参数
        //        Dictionary<string, string> parameters = new Dictionary<string, string>();
        //        parameters.Add("activityTime", string.Format("{0:F}", request.PromotionStartTime));
        //        parameters.Add("activityId", request.PromotionID.ToString());
        //        parameters.Add("activityName", request.PromotionName);
        //        TemplateMessage templateMessage = new TemplateMessage()
        //        {
        //            BusinessId = request.PromotionID.ToString(),
        //            BusinessModuleId = "activity",
        //            BusinessNodeId = "activitysignsuccess",
        //            MallId = (int)request.MallID,
        //            Parameters = parameters,
        //            UserId = request.UID
        //        };
        //        //推送消息
        //        TemplateMessageService.Instance.SendAsync(templateMessage);
        //    }
        //    else
        //    {
        //        result.Code = signUp.Code;
        //        result.Message = signUp.Message;
        //        return result;
        //    }

        //    return signUp;
        //    //return Mc.Mall.Client.APIClient.GetInstance.SignUp(param);            
        //    //return await proSignService.SignUp(request);
        //}
        #endregion

        #region 活动报名 相关
        /// <summary>
        /// 获取报名填写信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public  async Task<PromotionSignInfoResponse> GetSignUpInfo(PromotionSignInfoRequest request)
        {
            var result = new PromotionSignInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await proService.GetSignUpInfo(request.MallID, request.PromotionID, UID);
            return result;
        }

        /// <summary>
        /// 活动报名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<Mc.Mall.Service.ContractModel.ResponseModel<bool>> SignUp(PromotionSignRequest request)
        {
            var result = new Mc.Mall.Service.ContractModel.ResponseModel<bool>();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.PromotionName = Mc.Web.Util.XSSHelper.XSSFilter(request.PromotionName);
            request.UID = UID;

            var resSignUp = await proService.SignUp(request);
            result.Code = resSignUp.Code;
            result.Message = resSignUp.Message;
            result.Data = resSignUp.Data != null ? resSignUp.Data.SignResult : false;

            return result;
        }

        /// <summary>
        /// 活动报名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<SubmitSignInfoResponse> SignUpWithSignInfo(PromotionSignRequest request)
        {
            var result = new SubmitSignInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.UID = UID;
            return await proService.SignUp(request);
        }





        /// <summary>
        /// 活动报名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<MyPromotionListResponse> MyPromotionList(MyPromotionRequest request)
        {
            var result = new MyPromotionListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            return await proService.MyPromotionList(request.MallID, UID, request.PageIndex, request.PageSize);
        }
        #endregion

        #region 领券

        /// <summary>
        /// 领券2.0 接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<CouponResponseModel>> CouponInsert(CouponRequest request)
        {
            #region 信息校验
            Service.ContractModel.ResponseModel<CouponResponseModel> result = new Service.ContractModel.ResponseModel<CouponResponseModel>();
            CouponResponseModel returnModel = new CouponResponseModel();
            returnModel.IsAllSuccess = true;
            result.Data = returnModel;

            if (request == null || request.MallID == 0 || request.PromotionID == 0 || request.RefIDList == "" || UID == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.UserToken = Mc.Web.Util.XSSHelper.XSSFilter(request.UserToken);
            request.RefIDList = Mc.Web.Util.XSSHelper.XSSFilter(request.RefIDList);
            request.PromotionName = Mc.Web.Util.XSSHelper.XSSFilter(request.PromotionName); 
            #endregion

            #region 获取 优惠信息-用户信息-开卡信息-礼包信息
            //查询优惠信息
            var promotion = await proService.GetPromotionByID(request.PromotionID);
            if (promotion == null || promotion.MallID != request.MallID)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //获取用户信息
            var resUser = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { UID = UID, MallID = request.MallID });
            //获取用户开卡信息
            var resCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { UserID = UID, MallID = request.MallID });
            string uName = null, nickName = null, cardNo = null, mobile = null;
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }
            else
            {
                uName = resUser.Data.UserName;
                nickName = resUser.Data.NickName;
                cardNo = resCard.Code == CodeEnum.Success.GetValue() ? resCard.Data.CardNo : null;
                mobile = resUser.Data.Mobile;
            }

            //是否是用户大礼包
            if (promotion.IsGiftPackage)
            {
                var userGiftPackage = await proService.GetUserGiftPackage(request.MallID, resUser.Data.ID, promotion.ID,request.GiftPackageID);
                if (userGiftPackage == null)
                {
                    result.Data.IsAllSuccess = false;
                    result.Data.ErrName = "此优惠为专享礼包，您不符合领取条件哦！";
                    return result;
                }
            } 
            #endregion

            #region 有领取限制
            if (promotion.MemberLimit.IsGetLimit)
            {
                //是否需要有手机号
                if (promotion.IsBindMobile && string.IsNullOrWhiteSpace(resUser.Data.Mobile))
                {
                    result.Code = CodeEnum.UserMobileNotExist.GetValue();
                    result.Message = CodeEnum.UserMobileNotExist.GetDesc();
                    return result;
                }

                if (promotion.IsNeedCardType)
                {
                    //没有会员信息时，返回给前端并引导去开通会员卡
                    if(resCard.Code != CodeEnum.Success.GetValue())
                    {
                        result.Code = resCard.Code;
                        result.Data.IsAllSuccess = false;
                        return result;
                    }

                    //不符合会员等级要求时，则返回错误提示
                    if (!promotion.MemberLimit.MallCardTypeIDList.Contains(resCard.Data.CardTypeID.Value))
                    {
                        result.Data.IsAllSuccess = false;
                        result.Data.ErrName = string.Format("您不符合领取条件哦！（领取的会员等级限制为：{0}）", promotion.MemberLimit.MallCardTypeName.TrimStart(',').TrimEnd(','));
                        return result;
                    }
                }
            } 
            #endregion

            #region  投放IDList
            List<long> _refIDList = new List<long>();
            var strList = request.RefIDList.Split(',');
            var strNameList = request.PromotionName.Split(',');
            for (int i = 0; i < strList.Length; i++)
            {
                long longResult = 0;
                bool isInt = long.TryParse(strList[i], out longResult);
                if (isInt)
                    _refIDList.Add(longResult);
                else
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }
            }

            //取得此优惠的所有投放ID
            var picmIDList = promotion.RewardPlanList.Select(x => x.RefID.ToString()).ToList();
            //客户端传来的投放ID
            var picmIDList_client = strList.ToList();
            var differList = picmIDList_client.Except(picmIDList).ToList();
            //判断客户端传入的投放ID是否有问题
            if (differList.Count > 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            #endregion

            if (_refIDList.Count <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

        //    var config = await GetCouponConfig(request.MallID);
            if (promotion.CouponSysType == 2) // 集团
            {
                #region 集团券
                var traceId = Guid.NewGuid().ToString();//可以发多张的
                var parmes = new Mc.CouponThird.API.ContractModel.DTO.SendThirdCouponParam();
                parmes.ChangeChannel = Mc.CouponThird.Enum.CouponPutInChannel.Activity;
                //  parmes.ChangePeople = Identity.CMSUser.Name;
                //  parmes.ChangePeopleID = Identity.CMSUser.ID;
                // IsAllSuccess=true,
                parmes.MallID = request.MallID;
                parmes.ThirdType = Mc.CouponThird.Enum.ThirdType.YinLi;
                parmes.TraceID = traceId;
                parmes.UserList = new List<Mc.CouponThird.API.ContractModel.DTO.SendThirdCoupon_UserInfo>();

                foreach (var item in _refIDList)
                {
                    parmes.UserList.Add(new Mc.CouponThird.API.ContractModel.DTO.SendThirdCoupon_UserInfo()
                    {
                        BussinessID = null,
                        NickName = nickName,
                        UserName = uName,
                        CardNo = cardNo,
                        Mobile = mobile,
                        PICMID = item,
                        TraceID = traceId,
                        UserID = resUser.Data.ID
                    });
                }
                if (_refIDList.Count == 1)
                {
                    try
                    {
                        #region 单发
                        //parmes.IsAllSuccess = true;
                        var seedRes1 = await Mc.CouponThird.API.Client.CouponThirdAPIClient.GetInstance.BatchSendCouponAsync(parmes);
                        if (seedRes1.Code != Mc.CouponThird.ClientCode.APIClientCode.Success)
                        {
                            result.Code = CodeEnum.Fail.GetValue();
                            result.Message = seedRes1.Message;// "发券失败!";
                            return result;
                        }
                        var resModel1 = seedRes1.Data.FirstOrDefault();
                        if (resModel1.Code == Mc.CouponThird.ClientCode.APIClientCode.Success)
                        {
                            result.Data.IsAllSuccess = true;
                            //判断是否是用户大礼包
                            //if (promotion.IsGiftPackage)
                            //{
                            await proService.UpdateUserGiftPackage(request.MallID, resUser.Data.ID, promotion.ID, request.GiftPackageID);
                            //}
                        }
                        else
                        {
                            result.Data.IsAllSuccess = false;
                            result.Data.IsPartSuccess = false;
                            result.Code =(int) resModel1.Code;
                            result.Data.ErrName = resModel1.CodeMsg;
                            //if (resModel1.Code == Mc.CouponThird.ClientCode.APIClientCode.StockNotEnough)
                            //{
                            //    result.Data.ErrName = "您来晚啦！券被领光啦！";
                            //}
                            //else if (resModel1.Code == Mc.CouponThird.ClientCode.APIClientCode.ReachApieceLimit || resModel1.Code == Mc.CouponThird.ClientCode.APIClientCode.ReachDailyLimit)
                            //{
                            //    result.Data.ErrName = "您已经领过啦！不能太贪心哦！";
                            //}
                            //else
                            //{
                            //    result.Data.ErrName = "当前遇到一点小问题，领取失败啦！";
                            //}
                            return result;
                        }

                        #endregion
                    }
                    catch (Exception ex)
                    {
                        result.Data.IsAllSuccess = false;
                        result.Data.ErrName = request.PromotionName + "  " + ex.ToString();
                        return result; 
                        throw;
                    }

                }
                else
                {
                    var errName = "";
                    var successName = "";
                    try
                    {
                        #region 多发
                        var seedRes2 = await Mc.CouponThird.API.Client.CouponThirdAPIClient.GetInstance.BatchSendCouponAsync(parmes);
                        if (seedRes2.Code != Mc.CouponThird.ClientCode.APIClientCode.Success)
                        {
                            result.Code = CodeEnum.Fail.GetValue();
                            result.Message = "发券失败!";
                            return result;
                        }
                        var returnResult = seedRes2.Data;

                        bool editUserGBBool = true;
                        foreach (var item in returnResult)
                        {
                            if (item.Code != Mc.CouponThird.ClientCode.APIClientCode.Success)
                            {
                                result.Data.IsAllSuccess = false;
                                long _picmid = Convert.ToInt64(item.PICMID);
                                int index = _refIDList.IndexOf(_picmid);
                                if (!string.IsNullOrEmpty(errName))
                                {
                                    errName += "、";
                                }
                                errName += strNameList[index];
                            }
                            else
                            {
                                long _picmid = Convert.ToInt64(item.PICMID);
                                int index = _refIDList.IndexOf(_picmid);
                                if (!string.IsNullOrEmpty(successName))
                                {
                                    successName += "、";
                                }
                                successName += strNameList[index];
                                //判断是否是用户大礼包
                                if (editUserGBBool)
                                {
                                    await proService.UpdateUserGiftPackage(request.MallID, resUser.Data.ID, promotion.ID, request.GiftPackageID);
                                    editUserGBBool = false;
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(errName) && !string.IsNullOrEmpty(successName))
                        {
                            result.Data.IsPartSuccess = true;
                            result.Data.ErrName = successName + "领取成功；" + errName + "领取失败";
                        }
                        else if (!string.IsNullOrEmpty(errName) && string.IsNullOrEmpty(successName))
                        {
                            result.Data.IsPartSuccess = false;
                            result.Data.ErrName = "全部领取失败！";
                        }
                        return result; 
                        #endregion

                    }
                    catch (Exception)
                    {
                        if (!string.IsNullOrEmpty(errName) && !string.IsNullOrEmpty(successName))
                        {
                            result.Data.IsPartSuccess = true;
                            result.Data.ErrName = successName + "领取成功；" + errName + "领取失败";
                        }
                        else if (!string.IsNullOrEmpty(errName) && string.IsNullOrEmpty(successName))
                        {
                            result.Data.IsPartSuccess = false;
                            result.Data.ErrName = "全部领取失败！";
                        }
                        return result;
                        throw;
                    }


                }
                #endregion
            }
            else
            {
                #region 开始发券2.0
             
                var coupReq = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
                coupReq.IsAllSuccess = false;
                coupReq.MallID = request.MallID;
                coupReq.ChangeChannel = CardVoucher.Enum.CouponChangeChannelV2.Promotion;
                coupReq.ChangePlatform = CardVoucher.Enum.CouponChangePlatformV2.Web;  // Mc.CardVoucher.Enum.OPType.Web;
                coupReq.ReceiveState = CardVoucher.Enum.ReceiveState.Receive;
                coupReq.UserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                foreach (var item in _refIDList)
                {
                    coupReq.UserList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo()
                    {
                        BussinessID = null,
                        NickName = nickName,
                        UserName = uName,
                        CardNo = cardNo,
                        Mobile = mobile,
                        PICMID = item,
                        TraceID = Guid.NewGuid().ToString(),  //可以发多张的
                        UserID = resUser.Data.ID,
                    });
                }
                if (_refIDList.Count == 1)
                {
                    try
                    {
                        #region 发单个券
                        coupReq.IsAllSuccess = true;
                        Coupon.API.ContractModel.APIResponse<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>> seedRes1 = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(coupReq);
                        if (seedRes1.Code != Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            result.Code = CodeEnum.Fail.GetValue();
                            result.Message = "发券失败!";
                            return result;
                        }
                        var resModel1 = seedRes1.Data.FirstOrDefault();
                        if (resModel1.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            result.Data.IsAllSuccess = true;
                            //判断是否是用户大礼包
                            //if (promotion.IsGiftPackage)
                            //{
                            await proService.UpdateUserGiftPackage(request.MallID, resUser.Data.ID, promotion.ID, request.GiftPackageID);
                            //}
                        }
                        else
                        {
                            result.Data.IsAllSuccess = false;
                            result.Data.IsPartSuccess = false;
                            if (resModel1.Code == Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage)
                            {
                                result.Data.ErrName = "您来晚啦！券被领光啦！";
                            }
                            else if (resModel1.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive)
                            {
                                result.Data.ErrName = "您已经领过啦！不能太贪心哦！";
                            }
                            else
                            {
                                result.Data.ErrName = "当前遇到一点小问题，领取失败啦！";
                            }
                            return result;
                        }
                       
                        #endregion
                    }
                    catch (Exception ex)
                    {

                        result.Data.IsAllSuccess = false;
                        result.Data.ErrName = request.PromotionName + "  " + ex.ToString();
                        return result;
                    }
                }
                else
                {
                    #region 多张券
                    var errName = "";
                    var successName = "";
                    try
                    {
                        Coupon.API.ContractModel.APIResponse<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>> seedRes2 = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(coupReq);
                        if (seedRes2.Code != Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            result.Code = CodeEnum.Fail.GetValue();
                            result.Message = "发券失败!";
                            return result;
                        }
                        var returnResult = seedRes2.Data;

                        bool editUserGBBool = true;
                        foreach (var item in returnResult)
                        {
                            if (item.Code != Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                result.Data.IsAllSuccess = false;
                                long _picmid = Convert.ToInt64(item.PICMID);
                                int index = _refIDList.IndexOf(_picmid);
                                if (!string.IsNullOrEmpty(errName))
                                {
                                    errName += "、";
                                }
                                errName += strNameList[index];
                            }
                            else
                            {
                                long _picmid = Convert.ToInt64(item.PICMID);
                                int index = _refIDList.IndexOf(_picmid);
                                if (!string.IsNullOrEmpty(successName))
                                {
                                    successName += "、";
                                }
                                successName += strNameList[index];
                                //判断是否是用户大礼包
                                if (editUserGBBool)
                                {
                                    await proService.UpdateUserGiftPackage(request.MallID, resUser.Data.ID, promotion.ID, request.GiftPackageID);
                                    editUserGBBool = false;
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(errName) && !string.IsNullOrEmpty(successName))
                        {
                            result.Data.IsPartSuccess = true;
                            result.Data.ErrName = successName + "领取成功；" + errName + "领取失败";
                        }
                        else if (!string.IsNullOrEmpty(errName) && string.IsNullOrEmpty(successName))
                        {
                            result.Data.IsPartSuccess = false;
                            result.Data.ErrName = "全部领取失败！";
                        }
                        return result;
                    }
                    catch (Exception)
                    {
                        if (!string.IsNullOrEmpty(errName) && !string.IsNullOrEmpty(successName))
                        {
                            result.Data.IsPartSuccess = true;
                            result.Data.ErrName = successName + "领取成功；" + errName + "领取失败";
                        }
                        else if (!string.IsNullOrEmpty(errName) && string.IsNullOrEmpty(successName))
                        {
                            result.Data.IsPartSuccess = false;
                            result.Data.ErrName = "全部领取失败！";
                        }
                        return result;
                        throw;
                    }
                    #endregion
                }
                #endregion
            }
            return result;
        }

        [CheckUserToken]
        [HttpPost]
        public async Task<Mc.Mall.Service.ContractModel.ResponseModel<int>> GetConfig(PromotionConfigRequest req)
        {
            var config = await GetCouponConfig(req.MallID);
            var result = new Mc.Mall.Service.ContractModel.ResponseModel<int>();
            result.Data = config.CouponSysType;
            return result;
        }


        private async Task<Coupon.API.ContractModel.DTO.V1.CouponConfigModel> GetCouponConfig(long mallId)
        {
            var parm = new Mc.Coupon.API.ContractModel.DTO.V1.GetCouponConfigParam();
            parm.mallID = mallId;

            var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponConfigAsync(parm);
            if (result.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                return result.Data;
            }
            else
            {
                return null;
            }
        }



        /// <summary>
        /// 领券  老的了
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<CouponResponseModel>> CouponInsert1_1(CouponRequest request)
        {
            Service.ContractModel.ResponseModel<CouponResponseModel> result = new Service.ContractModel.ResponseModel<CouponResponseModel>();
            CouponResponseModel returnModel = new CouponResponseModel();
            returnModel.IsAllSuccess = true;
            result.Data = returnModel;

            if (request == null || request.MallID == 0 || request.PromotionID == 0 || request.RefIDList == "" || UID == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.UserToken = Mc.Web.Util.XSSHelper.XSSFilter(request.UserToken);
            request.RefIDList = Mc.Web.Util.XSSHelper.XSSFilter(request.RefIDList);
            request.PromotionName = Mc.Web.Util.XSSHelper.XSSFilter(request.PromotionName);
            //查询优惠信息
            var promotion = await proService.GetPromotionByID(request.PromotionID);
            if (promotion == null || promotion.MallID != request.MallID)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //获取用户信息
            var resUser = ClientUser.Service.Client.APIClient.GetInstance.GetUser(new UserGetRequest() { UID = UID, MallID = request.MallID });
            //获取用户开卡信息
            var resCard = ClientUser.Service.Client.APIClient.GetInstance.GetMallCard(new MallCardGetRequest() { UserID = UID, MallID = request.MallID });
            string uName = null, nickName = null, cardNo = null, mobile = null;
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }
            else
            {
                uName = resUser.Data.UserName;
                nickName = resUser.Data.NickName;
                cardNo = resCard.Code == CodeEnum.Success.GetValue() ? resCard.Data.CardNo : null;
                mobile = resUser.Data.Mobile;
            }

            //是否是用户大礼包
            if (promotion.IsGiftPackage)
            {
                var userGiftPackage = await proService.GetUserGiftPackage(request.MallID, resUser.Data.ID, promotion.ID,request.GiftPackageID);
                if (userGiftPackage == null)
                {
                    result.Data.IsAllSuccess = false;
                    result.Data.ErrName = "此优惠为专享礼包，您不符合领取条件哦！";
                    return result;
                }
            }

            //有领取限制
            if (promotion.MemberLimit.IsGetLimit)
            {
                //是否需要有手机号
                if (promotion.IsBindMobile && string.IsNullOrWhiteSpace(resUser.Data.Mobile))
                {
                    result.Code = CodeEnum.UserMobileNotExist.GetValue();
                    result.Message = CodeEnum.UserMobileNotExist.GetDesc();
                    return result;
                }

                if (promotion.IsNeedCardType)
                {
                    //没有会员信息或不符合会员等级要求，则返回错误提示
                    if (resCard.Code != CodeEnum.Success.GetValue() || !promotion.MemberLimit.MallCardTypeIDList.Contains(resCard.Data.CardTypeID.Value))
                    {
                        result.Data.IsAllSuccess = false;
                        result.Data.ErrName = string.Format("您不符合领取条件哦！（领取的会员等级限制为：{0}）", promotion.MemberLimit.MallCardTypeName.TrimStart(',').TrimEnd(','));
                        return result;
                    }
                }
            }

            List<long> _refIDList = new List<long>();

            #region  投放IDList

            var strList = request.RefIDList.Split(',');
            var strNameList = request.PromotionName.Split(',');
            for (int i = 0; i < strList.Length; i++)
            {
                long longResult = 0;
                bool isInt = long.TryParse(strList[i], out longResult);
                if (isInt)
                    _refIDList.Add(longResult);
                else
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }
            }

            //取得此优惠的所有投放ID
            var picmIDList = promotion.RewardPlanList.Select(x => x.RefID.ToString()).ToList();
            //客户端传来的投放ID
            var picmIDList_client = strList.ToList();
            var differList = picmIDList_client.Except(picmIDList).ToList();
            //判断客户端传入的投放ID是否有问题
            if (differList.Count > 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            #endregion

            if (_refIDList.Count == 1)
            {
                try
                {
                    var param = new Mc.CardVoucher.ContractModel.GetCouponParam();
                    param.mallID = request.MallID;
                    param.picmID = _refIDList[0];
                    param.userID = UID;
                    param.userName = uName;
                    param.nickName = nickName;
                    param.cardNo = cardNo;
                    param.mobile = mobile;
                    param.getType = Mc.CardVoucher.Enum.OPType.Web;
                    param.receiveState = CardVoucher.Enum.ReceiveState.Receive;
                    param.traceID = Guid.NewGuid().ToString();

                    //领取单张券
                    var couponSyncOne = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCoupon_Lapp(param);
                    if (couponSyncOne.Code == CardVoucher.Enum.Code.Success)
                    {
                        if (couponSyncOne.Data != null)
                        {
                            result.Data.WXCardID = couponSyncOne.Data.WXCardID;
                            result.Data.VCode = couponSyncOne.Data.VCode;
                        }
                        result.Data.IsAllSuccess = true;

                        //判断是否是用户大礼包
                        //if (promotion.IsGiftPackage)
                        //{
                            await proService.UpdateUserGiftPackage(request.MallID, resUser.Data.ID, promotion.ID,request.GiftPackageID);
                        //}
                    }
                    else
                    {
                        result.Data.IsAllSuccess = false;
                        result.Data.IsPartSuccess = false;
                        if (couponSyncOne.Code == CardVoucher.Enum.Code.EDGetInventoryShortage)
                        {
                            result.Data.ErrName = "您来晚啦！券被领光啦！";
                        }
                        else if (couponSyncOne.Code == CardVoucher.Enum.Code.CouponReceive)
                        {
                            result.Data.ErrName = "您已经领过啦！不能太贪心哦！";
                        }
                        else
                        {
                            result.Data.ErrName = "当前遇到一点小问题，领取失败啦！";
                        }
                    }


                    return result;
                }
                catch (Exception ex)
                {
                    result.Data.IsAllSuccess = false;
                    result.Data.ErrName = request.PromotionName + "  " + ex.ToString();
                    return result;
                }
            }

            //领多张券
            //失败
            var errName = "";
            //成功
            var successName = "";
            var couponSync = Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetMultiCouponSync_Lapp(request.MallID, _refIDList, UID, uName, nickName, cardNo, mobile, Mc.CardVoucher.Enum.OPType.Web, CardVoucher.Enum.ReceiveState.Receive);
            var returnResult = couponSync.Data;
            bool editUserGBBool = true;
            foreach (var item in returnResult)
            {
                if (item.Code != CardVoucher.Enum.Code.Success)
                {
                    result.Data.IsAllSuccess = false;

                    long _picmid = item.Data.PICMID;
                    int index = _refIDList.IndexOf(_picmid);

                    if (!string.IsNullOrEmpty(errName))
                    {
                        errName += "、";
                    }

                    errName += strNameList[index];
                    //if (item.Code == CardVoucher.Enum.Code.EDGetInventoryShortage)
                    //{
                    //    errName += strNameList[index] + "今天的券被领光啦！";
                    //    continue;
                    //}

                    //if (string.IsNullOrEmpty(errName))
                    //{
                    //    errName = strNameList[index];
                    //}
                    //else
                    //{
                    //    errName = errName + "," + strNameList[index];
                    //}
                }
                else
                {
                    long _picmid = item.Data.PICMID;
                    int index = _refIDList.IndexOf(_picmid);
                    if (!string.IsNullOrEmpty(successName))
                    {
                        successName += "、";
                    }
                    successName += strNameList[index];
                    //判断是否是用户大礼包
                    if (editUserGBBool)
                    {
                        await proService.UpdateUserGiftPackage(request.MallID, resUser.Data.ID, promotion.ID,request.GiftPackageID);
                        editUserGBBool = false;
                    }
                }
            }

            if (!string.IsNullOrEmpty(errName) && !string.IsNullOrEmpty(successName))
            {
                result.Data.IsPartSuccess = true;
                result.Data.ErrName = successName + "领取成功；" + errName + "领取失败";
            }
            else if (!string.IsNullOrEmpty(errName) && string.IsNullOrEmpty(successName))
            {
                result.Data.IsPartSuccess = false;
                result.Data.ErrName = "全部领取失败！";
            }

            return result;
        }
        #endregion
    }
}

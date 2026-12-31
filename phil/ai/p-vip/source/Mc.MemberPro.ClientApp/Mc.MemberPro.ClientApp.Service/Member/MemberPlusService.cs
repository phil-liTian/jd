using Mc.Mall.Enum;
using Mc.MemberPro.ClientApp.Repository;
using Mc.MemberPro.Code;
using Mc.MemberPro.Code.Common;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.ClientApp;
using Mc.MemberPro.Entity;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserService = Mc.ClientUser.Service.ContractModel;

namespace Mc.MemberPro.ClientApp.Service
{
    /// <summary>
    /// 付费会员
    /// </summary>
    public class MemberPlusService
    {
        #region Init
        /// <summary>
        /// 付费会员配置
        /// </summary>
        private readonly MemberPlusConfigRepositoryAsync MemberPlusConfigRepo;

        /// <summary>
        /// 付费会员
        /// </summary>
        private readonly MemberPlusRepositoryAsync MemberPlusRepoAsync;

        /// <summary>
        /// 付费会员权益
        /// </summary>
        private readonly MemberPlusPrivilegeRepositoryAsync MemberPlusPrivilegeRepoAsync;

        /// <summary>
        /// 付费会员权益发放记录
        /// </summary>
        private readonly PrivilegeRecordRepositoryAsync PrivilegeRecordRepoAsync;

        /// <summary>
        /// 付费会员高级配置
        /// </summary>
        private readonly IdCardAppConfigRepositoryAsync IdCardAppConfigRepoAsync;
        /// <summary>
        /// 付费会员卡级
        /// </summary>
        private readonly CardLevelRepositoryAsync cardLevelRep0Async;

        /// <summary>
        /// 付费会员价格规格 - 异步仓储
        /// </summary>
        private readonly PriceSpecRepositoryAsync priceSpecRepositoryAsync;

        /// <summary>
        /// 退单表仓储
        /// </summary>
        private readonly OrderRefundRepository orderRefundRep;

        private readonly OrderSubmitService orderSubmitService;

        public MemberPlusService(MemberPlusConfigRepositoryAsync memberPlusConfigRepositoryAsync, MemberPlusRepositoryAsync memberPlusRepositoryAsync
            , MemberPlusPrivilegeRepositoryAsync memberPlusPrivilegeRepoAsync, PrivilegeRecordRepositoryAsync privilegeRecordRepositoryAsync
            , IdCardAppConfigRepositoryAsync idCardAppConfigRepositoryAsync, CardLevelRepositoryAsync cardLevelRepositoryAsync
            , PriceSpecRepositoryAsync priceSpecRepositoryAsync, OrderRefundRepository orderRefundRepository, OrderSubmitService orderSubmitService)
        {
            this.MemberPlusConfigRepo = memberPlusConfigRepositoryAsync;
            this.MemberPlusRepoAsync = memberPlusRepositoryAsync;
            this.MemberPlusPrivilegeRepoAsync = memberPlusPrivilegeRepoAsync;
            this.PrivilegeRecordRepoAsync = privilegeRecordRepositoryAsync;
            this.IdCardAppConfigRepoAsync = idCardAppConfigRepositoryAsync;
            this.cardLevelRep0Async = cardLevelRepositoryAsync;
            this.priceSpecRepositoryAsync = priceSpecRepositoryAsync;
            this.orderRefundRep = orderRefundRepository;
            this.orderSubmitService = orderSubmitService;
        }
        #endregion

        #region 获取付费会员主页数据
        /// <summary>
        /// 获取付费会员主页数据
        /// </summary>
        /// <param name="request"></param>
        /// <param name="VIP_HomePage">付费会员首页 模板</param>
        /// <returns></returns>
        public async Task<MemberPlusResponse> Get(MemberPlusRequest request, string VIP_HomePage)
        {
            MemberPlusResponse result = new MemberPlusResponse();

            //付费会员配置
            var resMP = await GetMemberPlusConfigByMid(request.MallID);
            if (resMP.Code != CodeEnum.Success.GetValue())
            {
                //result.Code = resMP.Code;
                //result.Message = resMP.Message;
                return result;
            }
            result.Data = ModelConverter.ConvertObject<MemberPlusConfig, MemberPlusModel>(resMP.Data);

            #region 个人中心组件
            if (result.Data.DescType == Enum.Member.ConfigDescType.HomePage || result.Data.DescType == Enum.Member.ConfigDescType.None)
            {
                //付费会员首页
                result.Data.DescUrl = VIP_HomePage.Replace("{MallID}", request.MallID.ToString());
            }
            #endregion

            //轮播图获取及数据拼接
            SlideShowJoin(result.Data);

            //首页菜单获取和数据拼接
            PageMenuJoin(result.Data);

            //付费会员高级配置
            var resICAC = await IdCardAppConfigRepoAsync.GetCheckCard(request.MallID);
            if (resICAC != null)
            {
                result.Data.IncomeVisible = resICAC.IncomeVisible;
            }

            // 根据UID查找User
            var resUser = await GetUserByUID(request.MallID, request.UserID);
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }

            result.Data.NickName = resUser.Data.NickName;
            result.Data.Avatar = resUser.Data.Avatar;

            //会员权益
            var resPrivilege = await GetMemberPlusPrivilegeListByMid(request.MallID);
            if (resPrivilege.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resPrivilege.Code;
                result.Message = resPrivilege.Message;
                return result;
            }
            result.Data.MemberPlusPrivilegeList = ModelConverter.ConvertObject<List<MemberPlusPrivilege>, List<MemberPlusPrivilegeModel>>(resPrivilege.Data);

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
                result.Data.EnableTime = resInfo.Data.EnableTime.ToString("yyyy-MM-dd");
                result.Data.ExpiryTime = resInfo.Data.ExpireTime.ToString("yyyy-MM-dd");
                result.Data.CardLevelID = resInfo.Data.CardLevelID;
                result.Data.CardLevelName = resInfo.Data.CardLevelName;
                result.Data.EstSavedMoney = resInfo.Data.EstSavedMoney;
                result.Data.CardLevelPhoto = resInfo.Data.Photo;
            }
            //付费会员图标（分 |生效中；|未购买、过期、已冻结）
            result.Data.Icon = resMP.Data.DisabledPhoto;
            if (result.Data.MemberPlusStatus == MemberPlusStatusC.Take_Effect)
            {
                result.Data.Icon = resMP.Data.EnabledPhoto;
            }
            //付费会员冻结时，获取冻结时间
            if (result.Data.MemberPlusStatus == MemberPlusStatusC.Freeze)
            {
                var freezedMemPlus = await MemberPlusRepoAsync.GetAsync(A => A.UserID == request.UserID && A.MallID == request.MallID, A => new { A.UpdateTime });
                result.Data.ExpiryTime = freezedMemPlus.UpdateTime.ToString("yyyy-MM-dd");
            }

            double costTotal = 0;
            //获取该用户 所有权益价值
            var resCost = await PrivilegeRecordRepoAsync.GetCostTotal(request.MallID, request.UserID);
            if (resCost > 0)
            {
                costTotal = Convert.ToDouble(resCost);
            }
            result.Data.TotalCost = costTotal;

            //如果用户未开通，返回所有当前有效的卡等级信息
            if (result.Data.MemberPlusStatus == MemberPlusStatusC.Never || result.Data.MemberPlusStatus == MemberPlusStatusC.Freeze)
            {
                var allCardLevelList = await orderSubmitService.GetValidCardLevel(request.MallID, false, 0);

                if (allCardLevelList != null && allCardLevelList.Count > 0)
                {
                    result.Data.CardLevelShortList = ModelConverter.ConvertObject<List<ContractModel.ClientApp.Public.CardLevel>, List<ContractModel.ClientApp.Public.CardLevelShort>>(allCardLevelList);
                }
            }

            //该用户当前是否处于退款中（如果是，则不能购买）
            result.Data.CanBuy = await orderSubmitService.CanBuy(request.MallID, request.UserID);

            return result;
        }

        

        public async Task<ResponseModel<MemberPlusFoolterModel>> GetFoolter(long mallId, long uid, long? cardLevelId)
        {
            ResponseModel<MemberPlusFoolterModel> result = new ResponseModel<MemberPlusFoolterModel>()
            {
                Data = new MemberPlusFoolterModel()
                {
                    MallID = mallId,
                    MemberPlusStatus = MemberPlusStatusC.Never,
                    ShowPrice = 0,
                    CardLevelID = 0
                }
            };

            #region 参数校验
            if (mallId <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                return result;
            }
            #endregion

            //获取付费会员配置, 分享入口开关、兑换码入口开关
            var memberPlusConfig = await MemberPlusConfigRepo.GetByMid(mallId);
            if (memberPlusConfig != null)
            {
                result.Data.IsShare = memberPlusConfig.IsShare;
                result.Data.IsShowRedeem = memberPlusConfig.IsShowRedeem ? memberPlusConfig.IsShowRedeemIndex : false;
            }

            cardLevelId = cardLevelId.HasValue ? cardLevelId.Value : 0;
            //付费会员状态
            //根据UID获取付费会员信息
            ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest reqInfo = new ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest
            {
                UserID = uid,
                MallID = mallId,
            };
            ResponseModel<ContractModel.Service.V1.MemberPlus.GetInfoByUIDModel> resInfo = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(reqInfo);
            if (resInfo.Code == CodeEnum.Success.GetValue() && resInfo.Data != null)
            {
                result.Data.MemberPlusStatus = resInfo.Data.MemberPlusStatus;

                if (resInfo.Data.MemberPlusStatus != MemberPlusStatusC.Never)
                {
                    cardLevelId = resInfo.Data.CardLevelID;
                }
            }

            //指定的卡级，或者当前会员的卡级已被禁用时，展示其他正常卡级+价格
            if (cardLevelId > 0)
            {
                var cardLevel = await cardLevelRep0Async.GetByID(cardLevelId.Value);
                if (cardLevel == null || cardLevel.Status != (int)Status.Normal || cardLevel.Del == true)
                {
                    cardLevelId = 0;
                }
            }

            var defaultPriceSpec = await priceSpecRepositoryAsync.GetDefaultPriceSpec(mallId, cardLevelId);

            if (defaultPriceSpec != null)
            {
                ContractModel.ClientApp.Public.ValidDate validDate = Mc.Util.ModelConverter.ConvertObject<ValidDate, ContractModel.ClientApp.Public.ValidDate>(defaultPriceSpec.ValidDate);

                if ((defaultPriceSpec.Event_StartTime != null && defaultPriceSpec.Event_StartTime < DateTime.Now)
                    && (defaultPriceSpec.Event_EndTime != null && defaultPriceSpec.Event_EndTime > DateTime.Now)
                    && defaultPriceSpec.CashPrice > 0)
                {
                    result.Data.ShowPrice = defaultPriceSpec.CashPrice;
                }
                else
                {
                    result.Data.ShowPrice = defaultPriceSpec.OriginalPrice;
                }

                result.Data.IndateType = defaultPriceSpec.IndateType;
                result.Data.ValidDate = validDate;
                result.Data.FixedDateBegin = defaultPriceSpec.FixedDateBegin;
                result.Data.FixedDateEnd = defaultPriceSpec.FixedDateEnd;

                result.Data.CardLevelID = defaultPriceSpec.CardLevelID;
            }

            return result;
        }



        #region 付费会员配置
        /// <summary>
        /// 付费会员配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<ResponseModel<MemberPlusConfig>> GetMemberPlusConfigByMid(long mallID)
        {
            ResponseModel<MemberPlusConfig> result = new ResponseModel<MemberPlusConfig>
            {
                Data = await MemberPlusConfigRepo.GetByMid(mallID)
            };
            //付费会员配置是否存在验证
            if (result.Data == null)
            {
                result.Code = CodeEnum.DataIsError.GetValue();
                result.Message = CodeEnum.DataIsError.GetDesc();
                return result;
            }
            return result;
        }
        #endregion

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
                Data = await MemberPlusPrivilegeRepoAsync.GetListByMid(mallID, pageSize: 200)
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

        #region 轮播图数据获取及拼接
        /// <summary>
        /// 轮播图数据获取及拼接
        /// </summary>
        /// <param name="configModel">付费会员相关配置</param>
        private void SlideShowJoin(MemberPlusModel configModel)
        {
            if (configModel.SlideShowList != null && configModel.SlideShowList.Count > 0)
            {
                #region 调用 打开内容接口 对应信息
                var resIDList = configModel.SlideShowList.Select(x => x.SysfunctionResID).ToList();
                var getSysResponse = Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(new Mall.Service.ContractModel.GetSysfunctionUrlListRequest()
                {
                    MallID = configModel.MallID,
                    SysfunctionResIDList = resIDList
                });
                if (getSysResponse.Code != Code.CodeEnum.Success.GetValue() || getSysResponse.Data == null || getSysResponse.Data.Count == 0)
                {
                    return;
                }
                foreach (var slideShow in configModel.SlideShowList)
                {
                    var getSys = getSysResponse.Data.FirstOrDefault(x => slideShow.SysfunctionResID == x.SysfunctionResID);
                    slideShow.Url = getSys.Url;
                }
                #endregion
            }
            else if (!string.IsNullOrWhiteSpace(configModel.PageDetailPhoto))
            {
                #region 兼容老数据单张图片
                configModel.SlideShowList = new List<SlideShowModel>();
                configModel.SlideShowList.Add(new SlideShowModel()
                {
                    PhotoUrl = configModel.PageDetailPhoto,
                    Url = configModel.PageDetailUrl
                });
                #endregion
            }

        }
        #endregion

        #region 轮播图数据获取及拼接
        /// <summary>
        /// 轮播图数据获取及拼接
        /// </summary>
        /// <param name="configModel">付费会员相关配置</param>
        private void PageMenuJoin(MemberPlusModel configModel)
        {
            if (configModel.PageMenuList != null && configModel.PageMenuList.Count > 0)
            {
                #region 调用 打开内容接口 对应信息
                var resIDList = configModel.PageMenuList.Select(x => x.SysfunctionResID).ToList();
                var getSysResponse = Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(new Mall.Service.ContractModel.GetSysfunctionUrlListRequest()
                {
                    MallID = configModel.MallID,
                    SysfunctionResIDList = resIDList
                });
                if (getSysResponse.Code != Code.CodeEnum.Success.GetValue() || getSysResponse.Data == null || getSysResponse.Data.Count == 0)
                {
                    return;
                }
                foreach (var slideShow in configModel.PageMenuList)
                {
                    var getSys = getSysResponse.Data.FirstOrDefault(x => slideShow.SysfunctionResID == x.SysfunctionResID);
                    slideShow.Url = getSys.Url;
                }
                #endregion
            }

        }
        #endregion

        #endregion

        /// <summary>
        /// 根据UID查找User
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public async Task<UserGetResponse> GetUserByUID(long mallID = 0, long uID = 0)
        {
            UserGetResponse result = new UserGetResponse();
            UserService.UserGetRequest reqUser = new UserService.UserGetRequest()
            {
                MallID = mallID,
                UID = uID
            };
            UserService.UserGetResponse resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(reqUser);
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }
            result.Data = ModelConverter.ConvertObject<UserService.UserCModel, UserCModel>(resUser.Data);

            return result;
        }
    }
}

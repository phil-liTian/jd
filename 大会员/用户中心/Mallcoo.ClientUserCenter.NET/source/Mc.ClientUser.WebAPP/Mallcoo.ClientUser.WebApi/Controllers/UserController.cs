using System.Configuration;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using Mallcoo.ClientUser.WebApi.TDIdentify;
using Mallcoo.Liteapp.Intercept.Filter;
using Mallcoo.Liteapp.Intercept.Filter.Model;
using Mc.ClientUser.API.Business;
using Mc.ClientUser.API.HostCore.Lib;
using Mc.ClientUser.API.HostCore.Util;
//using CardCModel = Mc.CardVoucher.ContractModel;
//using Mc.CacheEntity;
using Mc.ClientUser.API.Repository;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.ContractModel.Areas.UserAuth;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Newtonsoft.Json;
using ApiCModel = Mc.ClientUser.API.ContractModel;
using ConfigurationManager = System.Configuration.ConfigurationManager;
using OpenServiceModel = Mc.OPService.ContractModel;

namespace Mc.ClientUser.API.HostCore.Controllers
{
    public partial class UserController : BaseApiController
    {
        #region 仓储
        private static CheckinActivityRepo checkinActivityRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinActivityRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }

        private static PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }
        private ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        private static UserCenterSettingRepo ucsRepo = new UserCenterSettingRepo();
        private static MallConfigRepo mcRepo = new MallConfigRepo();

        private IList<ApiCModel.ReturnFieldCModel> FieldList; //必填选填字段
        private StringBuilder MultipleSelect = new StringBuilder();
        private StringBuilder SingleSelect = new StringBuilder();

        private UserBusiness userBusiness = new UserBusiness();
        private MallCardSettingBusiness mcsBusiness = new MallCardSettingBusiness();
        private GraphicVcodeBusiness gvBusiness = new GraphicVcodeBusiness();
        private static RVMallRuleConfigRepo rVMallRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallRuleConfigRepo>();
            }
        }
        private static MallDiscernStatisticRepo mallDiscernStatisticRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallDiscernStatisticRepo>();
            }
        }
        private static UserDiscernStatisticRepo userDiscernStatisticRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserDiscernStatisticRepo>();
            }
        }
        private static ShippingAddressRepo shippingAddressRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShippingAddressRepo>();
            }
        }
        private static UserReceiptDiscernRepo userReceiptDiscernRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserReceiptDiscernRepo>();
            }
        }
        private static RVMallQuickReplyRepo rVMallQuickReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallQuickReplyRepo>();
            }
        }
        private static UserAgreementConfigRepo userAgreementConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserAgreementConfigRepo>();
            }
        }
        private static UserAgreementRepo userAgreementRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserAgreementRepo>();
            }
        }
        private static UserAgreementConfirmationRepo userAgreementConfirmationRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserAgreementConfirmationRepo>();
            }
        }
        private static GroupUserAgreementConfigRepo groupUserAgreementConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupUserAgreementConfigRepo>();
            }
        }
        private static GroupUserAgreementRepo groupUserAgreementRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupUserAgreementRepo>();
            }
        }
        private static GroupUserAgreementConfirmationRepo groupUserAgreementConfirmationRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupUserAgreementConfirmationRepo>();
            }
        }
        private static MallReceiptSubmitStatisticRepo mallReceiptSubmitStatisticRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallReceiptSubmitStatisticRepo>();
            }
        }
        private static UserReceiptSubmitStatisticRepo userReceiptSubmitStatisticRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserReceiptSubmitStatisticRepo>();
            }
        }
        private static RVShopRuleConfigRepo rvShopRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVShopRuleConfigRepo>();
            }
        }

        private static AIReceiptVerifyBusiness _aiReceiptVerifyBusiness
        {
            get
            {
                return RepositoryContainer.Resolve<AIReceiptVerifyBusiness>();
            }
        }

        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private static AdvanceConfigRepo advanceConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AdvanceConfigRepo>();
            }
        }

        private static string DefaultAvatar = System.Configuration.ConfigurationManager.AppSettings["DefaultAvatar"];
        #endregion
        private string imgFolder = ConfigurationManager.AppSettings["DynamicImgFolder"];
        #region 获取商场会员卡相关配置
        #region 微信中，是否需要创建user
        /// <summary>
        /// 微信中，是否需要创建user
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ApiCModel.IsWXCreatUserResponse> IsWXCreatUser(MallCardSettingGetRequest request)
        {
            ApiCModel.IsWXCreatUserResponse result = new ApiCModel.IsWXCreatUserResponse();

            MallCardSettingResponse resMC = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(request);
            //判断是否有会员卡配置项
            if (resMC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMC.Code;
                result.Message = resMC.Message;
                return result;
            }
            result.Data = resMC.Data.IsWXCreatUser;
            return result;
        }
        #endregion

        #region 获取商场会员卡相关配置 GetMallCardSettingV2
        ///// <summary>
        ///// 获取商场会员卡相关配置
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<ApiCModel.MallCardSettingResponse> GetMallCardSettingV2(MallCardSettingGetRequest request)
        //{
        //    return await _GetMallCardSettingV2(request.MallID);
        //}


        //#region 获取商场会员卡相关配置（开卡） GetMallCardSettingForOpenCard
        ///// <summary>
        ///// 获取商场会员卡相关配置（开卡）
        ///// </summary>
        ///// <param name="MallID"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<ApiCModel.MallCardSettingResponse> GetMallCardSettingForOpenCard(MallCardSettingGetRequest request)
        //{
        //    ApiCModel.MallCardSettingResponse result = new ApiCModel.MallCardSettingResponse();
        //    result.Data = new ContractModel.MallCardSettingCModel();

        //    MallCardSettingResponse response = await Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(request);

        //    //判断是否有会员卡配置项
        //    if (response.Code != CodeEnum.Success.GetValue())
        //    {
        //        result.Code = response.Code;
        //        result.Message = response.Message;
        //        return result;
        //    }
        //    var resMCS = ModelConverter.ConvertObject<MallCardSettingCModel, ApiCModel.MallCardSettingCModel>(response.Data);
        //    if (resMCS == null)
        //    {
        //        return result;
        //    }
        //    resMCS.IsBindCard = response.Data.IsBingCard;
        //    var cardList = resMCS.RequiredFieldsList;
        //    if (cardList != null && cardList.Count > 0)
        //    {
        //        for (int i = cardList.Count - 1; i >= 0; i--)
        //        {
        //            if (!cardList[i].IsCard)
        //            {
        //                cardList.RemoveAt(i);
        //                continue;
        //            }
        //        }
        //        for (int i = 0; i < cardList.Count; i++)
        //        {
        //            //显示是否必填
        //            if (cardList[i].IsMust)
        //            {
        //                cardList[i].PlaceHolder = (string.IsNullOrWhiteSpace(cardList[i].PlaceHolder) ? cardList[i].Desc : cardList[i].PlaceHolder) + "(必填)";
        //                // (cardList[i].PlaceHolder ?? cardList[i].Desc) + "(必填)";
        //            }
        //            else
        //            {
        //                cardList[i].PlaceHolder = (string.IsNullOrWhiteSpace(cardList[i].PlaceHolder) ? cardList[i].Desc : cardList[i].PlaceHolder);
        //                //(cardList[i].PlaceHolder ?? cardList[i].Desc);
        //            }

        //            if (resMCS.MallCardOptionsList[i].OptionsRelations != null)
        //            {
        //                var optionList = new List<ApiCModel.OptionsRelationsCModel>();

        //                var opres = resMCS.MallCardOptionsList.FirstOrDefault(t => t.Name == cardList[i].Name);
        //                if (opres != null && opres.OptionsRelations != null && opres.OptionsRelations.Count > 0)
        //                {
        //                    foreach (var item in opres.OptionsRelations)
        //                    {
        //                        ApiCModel.OptionsRelationsCModel model = new ContractModel.OptionsRelationsCModel()
        //                        {
        //                            ID = item.Key,
        //                            Name = item.Value
        //                        };
        //                        optionList.Add(model);
        //                    }
        //                }

        //                cardList[i].OptionsRelationsCModel = optionList;
        //            }
        //        }
        //    }
        //    resMCS.RequiredFieldsList = cardList;
        //    //resMCS.RequiredFieldsList
        //    result.Data = resMCS;

        //    //是否需要图形验证码
        //    MallServiceModel.GetMallConfigRequest reqMallConfig = new MallServiceModel.GetMallConfigRequest()
        //    {
        //        MallID = request.MallID
        //    };
        //    var resMallConfig = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(reqMallConfig);
        //    //if(resMallConfig.Code != CodeEnum.Success.GetValue())
        //    //{
        //    //    result.Code = resMallConfig.Code;
        //    //    result.Message = resMallConfig.Message;
        //    //    return result;
        //    //}
        //    if (resMallConfig.Code == CodeEnum.Success.GetValue())
        //    {
        //        result.Data.IsRegVerifiCode = resMallConfig.Data.IsRegVerifiCode;
        //    }

        //    return result;
        //    //return await _GetMallCardSettingV2(request.MallID);
        //}
        //#endregion

        //#region 获取商场会员卡相关配置（完善会员资料）GetMallCardSettingForMemberCard
        ///// <summary>
        ///// 获取商场会员卡相关配置（完善会员资料）
        ///// </summary>
        ///// <param name="MallID"></param>
        ///// <returns></returns>
        //[CheckUserToken]
        //[HttpPost]
        //public async Task<ApiCModel.MallCardSettingResponse> GetMallCardSettingForMemberCard(MallCardSettingGetRequest request)
        //{
        //    ApiCModel.MallCardSettingResponse result = new ApiCModel.MallCardSettingResponse();
        //    result.Data = new ApiCModel.MallCardSettingCModel();

        //    MallCardSettingResponse response = await Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(request);

        //    //获取会员卡信息
        //    UserGetRequest reqUI = new UserGetRequest()
        //    {
        //        MallID = request.MallID,
        //        UID = UID
        //    };
        //    var resUI = Service.Client.APIClient.GetInstance.GetUser(reqUI);
        //    var userInfo = resUI.Data;

        //    //判断是否有会员卡配置项
        //    if (response.Code != CodeEnum.Success.GetValue())
        //    {
        //        result.Code = response.Code;
        //        result.Message = response.Message;
        //        return result;
        //    }
        //    //会员卡状态
        //    var reqMCSt = new GetMallCardStatusRequest()
        //    {
        //        MallID = request.MallID,
        //        UserID = UID
        //    };
        //    var resMCSt = await Service.Client.APIClient.GetInstance.GetMallCardStatusAsync(reqMCSt);
        //    //if (resMCSt.Code != CodeEnum.Success.GetValue())
        //    //{
        //    //    result.Code = resMCSt.Code;
        //    //    result.Message = resMCSt.Message;
        //    //    return result;
        //    //}
        //    var resMCS = ModelConverter.ConvertObject<MallCardSettingCModel, ApiCModel.MallCardSettingCModel>(response.Data);
        //    if (resMCS == null)
        //    {
        //        return result;
        //    }
        //    resMCS.IsBindCard = response.Data.IsBingCard;
        //    var cardList = new List<ApiCModel.MallCardFieldsSettingCModel>();
        //    if (resMCSt.Code == CodeEnum.Success.GetValue())//如果是会员，则显示会员和用户信息；如果是用户，则只显示用户信息
        //    {
        //        cardList = resMCS.RequiredFieldsList;
        //    }

        //    //var cardList = resMCS.RequiredFieldsList;
        //    //if (cardList == null)
        //    //{
        //    //    cardList = new List<ApiCModel.MallCardFieldsSettingCModel>();
        //    //}
        //    var memberList = resMCS.ProfileFieldsList;

        //    if (memberList != null && memberList.Count > 0)
        //    {
        //        foreach (var member in memberList)
        //        {
        //            cardList.Add(member);
        //        }
        //    }
        //    if (cardList != null && cardList.Count > 0)
        //    {
        //        for (int i = 0; i < cardList.Count; i++)
        //        {
        //            //显示是否必填
        //            if (cardList[i].IsMust)
        //            {
        //                cardList[i].PlaceHolder = (string.IsNullOrWhiteSpace(cardList[i].PlaceHolder) ? cardList[i].Desc : cardList[i].PlaceHolder) + "(必填)";
        //                // (cardList[i].PlaceHolder ?? cardList[i].Desc) + "(必填)";
        //            }
        //            else
        //            {
        //                cardList[i].PlaceHolder = (string.IsNullOrWhiteSpace(cardList[i].PlaceHolder) ? cardList[i].Desc : cardList[i].PlaceHolder);
        //                //(cardList[i].PlaceHolder ?? cardList[i].Desc);
        //            }

        //            if (resMCS.MallCardOptionsList[i].OptionsRelations != null)
        //            {
        //                Dictionary<string, string> ptionsRelations = new Dictionary<string, string>();
        //                var optionList = new List<ApiCModel.OptionsRelationsCModel>();
        //                var ff = resMCS.MallCardOptionsList.FirstOrDefault(t => t.Name == cardList[i].Name);
        //                if (ff != null && ff.OptionsRelations != null)
        //                {
        //                    ptionsRelations = ff.OptionsRelations;
        //                }

        //                foreach (var item in ptionsRelations)
        //                {
        //                    ApiCModel.OptionsRelationsCModel model = new ContractModel.OptionsRelationsCModel()
        //                    {
        //                        ID = item.Key,
        //                        Name = item.Value
        //                    };
        //                    optionList.Add(model);
        //                }
        //                cardList[i].OptionsRelationsCModel = optionList;
        //            }
        //            cardList[i].Value = GetMemberInfoForUpdate(request.MallID, cardList[i], userInfo);
        //            //resMCS.MallCardOptionsList[i].OptionsRelations;//ModelConverter.ConvertObject<List<MallCardOptionsCModel>, List<ApiCModel.MallCardOptionsCModel>>(resMCS.MallCardOptionsList);
        //        }
        //    }
        //    resMCS.RequiredFieldsList = cardList;
        //    //resMCS.RequiredFieldsList
        //    result.Data = resMCS;
        //    return result;
        //    //return await _GetMallCardSettingV2(request.MallID);
        //}
        //#endregion

        ///// <summary>
        ///// 获取该商场的会员卡配置
        ///// </summary>
        ///// <param name="MallID"></param>
        ///// <returns></returns>
        //private async Task<ApiCModel.MallCardSettingResponse> _GetMallCardSettingV2(long MallID)
        //{
        //    ApiCModel.MallCardSettingResponse result = new ApiCModel.MallCardSettingResponse();
        //    result.Data = new ApiCModel.MallCardSettingCModel();

        //    MallCardSettingGetRequest reqMCS = new MallCardSettingGetRequest()
        //    {
        //        MallID = MallID,
        //    };
        //    MallCardSettingResponse response = await Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMCS);

        //    //判断是否有会员卡配置项
        //    if (response.Code != CodeEnum.Success.GetValue())
        //    {
        //        result.Code = response.Code;
        //        result.Message = response.Message;
        //        return result;
        //    }
        //    var resMCS = ModelConverter.ConvertObject<MallCardSettingCModel, ApiCModel.MallCardSettingCModel>(response.Data);
        //    resMCS.IsBindCard = response.Data.IsBingCard;

        //    //判断是否是集团商场，如果是集团商场，则IsWXCreateUser必须为false
        //    var resMC = await mcRepo.GetAsync(x => x.MallID == MallID);
        //    if (resMC != null && resMC.IsGroup)
        //    {
        //        resMCS.IsWXCreatUser = false;
        //    }

        //    result.Data = resMCS;

        //    //是否需要图形验证码
        //    MallServiceModel.GetMallConfigRequest reqMallConfig = new MallServiceModel.GetMallConfigRequest()
        //    {
        //        MallID = MallID
        //    };
        //    var resMallConfig = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(reqMallConfig);
        //    if (resMallConfig.Code == CodeEnum.Success.GetValue())
        //    {
        //        result.Data.IsRegVerifiCode = resMallConfig.Data.IsRegVerifiCode;
        //    }

        //    return result;
        //}

        /// <summary>
        /// 获取该商场的会员卡配置
        /// </summary>
        /// <param name="MallID"></param>
        /// <returns></returns>
        //private async Task<ApiCModel.MallCardSettingResponse> _GetMallCardSettingForMember(long MallID)
        //{
        //    ApiCModel.MallCardSettingResponse result = new ApiCModel.MallCardSettingResponse();
        //    result.Data = new ApiCModel.MallCardSettingCModel();

        //    MallCardSettingGetRequest reqMCS = new MallCardSettingGetRequest()
        //    {
        //        MallID = MallID,
        //    };
        //    MallCardSettingResponse response = await Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMCS);

        //    //判断是否有会员卡配置项
        //    if (response.Code != CodeEnum.Success.GetValue())
        //    {
        //        result.Code = response.Code;
        //        result.Message = response.Message;
        //        return result;
        //    }
        //    var resMCS = ModelConverter.ConvertObject<MallCardSettingCModel, ApiCModel.MallCardSettingCModel>(response.Data);

        //    if (resMCS == null)
        //    {
        //        return result;
        //    }
        //    resMCS.IsBindCard = response.Data.IsBingCard;
        //    var cardList = resMCS.RequiredFieldsList;
        //    if (cardList == null)
        //    {
        //        cardList = new List<ApiCModel.MallCardFieldsSettingCModel>();
        //    }
        //    var memberList = resMCS.ProfileFieldsList;
        //    if (memberList != null && memberList.Count > 0)
        //    {
        //        foreach (var member in memberList)
        //        {
        //            cardList.Add(member);
        //        }
        //    }
        //    if (cardList != null && cardList.Count > 0)
        //    {
        //        for (int i = cardList.Count - 1; i >= 0; i--)
        //        {
        //            if (!cardList[i].IsCard)
        //            {
        //                cardList.RemoveAt(i);
        //                continue;
        //            }
        //        }

        //        for (int i = 0; i < cardList.Count; i++)
        //        {
        //            //显示是否必填
        //            if (cardList[i].IsMust)
        //            {
        //                cardList[i].PlaceHolder = (string.IsNullOrWhiteSpace(cardList[i].PlaceHolder) ? cardList[i].Desc : cardList[i].PlaceHolder) + "(必填)";
        //            }
        //            else
        //            {
        //                cardList[i].PlaceHolder = (string.IsNullOrWhiteSpace(cardList[i].PlaceHolder) ? cardList[i].Desc : cardList[i].PlaceHolder);
        //            }

        //            //cardList[i].PlaceHolder = cardList[i].PlaceHolder;
        //            if (resMCS.MallCardOptionsList[i].OptionsRelations != null)
        //            {
        //                var optionList = new List<ApiCModel.OptionsRelationsCModel>();
        //                foreach (var item in resMCS.MallCardOptionsList[i].OptionsRelations)
        //                {
        //                    ApiCModel.OptionsRelationsCModel model = new ContractModel.OptionsRelationsCModel()
        //                    {
        //                        ID = item.Key,
        //                        Name = item.Value
        //                    };
        //                    optionList.Add(model);
        //                }
        //                cardList[i].OptionsRelationsCModel = optionList;
        //            }
        //        }
        //    }
        //    resMCS.RequiredFieldsList = cardList;

        //    result.Data = resMCS;

        //    //是否需要图形验证码
        //    MallServiceModel.GetMallConfigRequest reqMallConfig = new MallServiceModel.GetMallConfigRequest()
        //    {
        //        MallID = MallID
        //    };
        //    var resMallConfig = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(reqMallConfig);
        //    if (resMallConfig.Code == CodeEnum.Success.GetValue())
        //    {
        //        result.Data.IsRegVerifiCode = resMallConfig.Data.IsRegVerifiCode;
        //    }

        //    return result;
        //}
        #endregion

        #region 获取商场会员卡相关配置 GetMallCardSetting
        /// <summary>
        /// 获取商场会员卡相关配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ApiCModel.MallCardSettingResponse> GetMallCardSetting(MallCardSettingGetRequest request)
        {
            return await mcsBusiness.Get(request.MallID);
        }

        ///// <summary>
        ///// 获取该商场的会员卡配置
        ///// </summary>
        ///// <param name="MallID"></param>
        ///// <returns></returns>
        //private async Task<ApiCModel.MallCardSettingResponse> _GetMallCardSetting(long MallID)
        //{
        //    ApiCModel.MallCardSettingResponse result = new ApiCModel.MallCardSettingResponse();
        //    result.Data = new ApiCModel.MallCardSettingCModel();

        //    FieldList = new List<ApiCModel.ReturnFieldCModel>();
        //    MallCardSettingGetRequest reqMCS = new MallCardSettingGetRequest()
        //    {
        //        MallID = MallID,
        //    };
        //    MallCardSettingResponse response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMCS);

        //    //判断是否有会员卡配置项
        //    if (response.Code != CodeEnum.Success.GetValue())
        //    {
        //        result.Code = response.Code;
        //        result.Message = response.Message;
        //        return result;
        //    }

        //    result.Data = ModelConverter.ConvertObject<MallCardSettingCModel, ApiCModel.MallCardSettingCModel>(response.Data);

        //    result.Data.IsBindCard = response.Data.IsBingCard;//必须存在，IsBindCard与service名称不一致

        //    //result.Data.ID = response.Data.ID;
        //    //result.Data.MallID = response.Data.MallID;
        //    //result.Data.UseRegDesc = response.Data.UseRegDesc;
        //    //result.Data.HaveAppPassword = response.Data.HaveAppPassword;
        //    //result.Data.RequiredFieldsList = MallCardFieldsSettingCMList(response.Data.RequiredFieldsList);
        //    //result.Data.MallCardOptionsList = MallCardOptionsCMList(response.Data.MallCardOptionsList);
        //    //result.Data.IsOpenCard = response.Data.IsOpenCard;
        //    //result.Data.IsAutoOpenCard = response.Data.IsWXOpenCard;
        //    //result.Data.IsChangeMallCard = response.Data.IsChangeMallCard;
        //    //result.Data.IsRegisterOpenCard = response.Data.IsRegisterOpenCard;
        //    //result.Data.UserAgreementContent = response.Data.UserAgreementContent;
        //    //result.Data.IsThirdCRM = response.Data.IsThirdCRM;
        //    //result.Data.IsWXCreatUser = response.Data.IsWXCreatUser;

        //    if (response.Code == CodeEnum.Success.GetValue())
        //    {
        //        try
        //        {
        //            string reqOpt = JointHtml_ReqOpt(result.Data, MultipleSelect, SingleSelect, FieldList);//注册即开卡必填和选填字段
        //            result.Data.Html = reqOpt;
        //        }
        //        catch (Exception ex)
        //        {
        //        }
        //    }
        //    return result;
        //}
        #endregion

        #region 开卡字段列表
        /// <summary>
        /// 开卡字段列表
        /// </summary>
        /// <param name="mcfServiceList"></param>
        /// <returns></returns>
        private List<ApiCModel.MallCardFieldsSettingCModel> MallCardFieldsSettingCMList(List<MallCardFieldsSettingCModel> mcfServiceList)
        {
            List<ApiCModel.MallCardFieldsSettingCModel> mcfAPIList = new List<ApiCModel.MallCardFieldsSettingCModel>();
            if (mcfServiceList != null)
            {
                foreach (var sf in mcfServiceList)
                {
                    ApiCModel.MallCardFieldsSettingCModel mcf = new ApiCModel.MallCardFieldsSettingCModel();
                    //mcf.Field = new ApiCModel.MallCardFieldsCModel
                    //{
                    //    Name = sf.Name,
                    //    Desc = sf.Desc,
                    //    Sort = sf.Sort
                    //};
                    mcf = ModelConverter.ConvertObject<MallCardFieldsSettingCModel, ApiCModel.MallCardFieldsSettingCModel>(sf);
                    mcf.Type = (int)sf.Type;
                    //if (sf.IsMust)
                    //{
                    //    sf.PlaceHolder = (sf.PlaceHolder ?? sf.Desc) + "(必填)";
                    //}
                    //mcf.PlaceHolder = sf.PlaceHolder;

                    if (mcf.IsMust)
                    {
                        mcf.PlaceHolder = (string.IsNullOrWhiteSpace(mcf.PlaceHolder) ? mcf.Desc : mcf.PlaceHolder) + "(必填)";
                        // (cardList[i].PlaceHolder ?? cardList[i].Desc) + "(必填)";
                    }
                    else
                    {
                        mcf.PlaceHolder = (string.IsNullOrWhiteSpace(mcf.PlaceHolder) ? mcf.Desc : mcf.PlaceHolder);
                        //(cardList[i].PlaceHolder ?? cardList[i].Desc);
                    }

                    mcfAPIList.Add(mcf);
                }
            }

            return mcfAPIList;
        }
        #endregion

        #region 生成完善会员字段
        /// <summary>
        /// 生成完善会员字段
        /// </summary>
        /// <param name="setting"></param>
        /// <returns></returns>
        private string JointHtml_Single_bak(ApiCModel.MallCardSettingCModel setting, StringBuilder multipleSelect, StringBuilder singleSelect, IList<ApiCModel.ReturnFieldCModel> fieldList)
        {
            StringBuilder sb = new StringBuilder();

            ////获取会员卡信息
            //MallCardGetRequest reqMC = new MallCardGetRequest()
            //{
            //    MallID = setting.MallID,
            //    UserID = UID //获取用户id
            //};


            //ApiCModel.MallCardSettingResponse resMC = GetCardInfoForUpdate(setting.MallID);
            //var values = resMC.Data.MallCardValuesList;

            //sb.Append("<div>");
            //sb.Append(Process2.FieldProcess(setting.RequiredFieldsList, setting, multipleSelect, singleSelect, fieldList, values));
            //sb.Append("</div>");
            return sb.ToString();
        }
        #endregion

        #region 开卡必填和选填字段
        /// <summary>
        /// 开卡必填和选填字段
        /// </summary>
        /// <param name="setting"></param>
        /// <returns></returns>
        private string JointHtml_ReqOpt(ApiCModel.MallCardSettingCModel setting, StringBuilder multipleSelect, StringBuilder singleSelect, IList<ApiCModel.ReturnFieldCModel> fieldList)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<div>");
            sb.Append(Process1.FieldProcess(setting.RequiredFieldsList, setting, multipleSelect, singleSelect, fieldList, 1));
            sb.Append("</div>");
            return sb.ToString();
        }
        #endregion

        #region 完善会员资料 GetMallCardSettingSingle[废弃]
        /// <summary>
        /// 完善会员资料
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.MallCardSettingResponse> GetMallCardSettingSingle_bak(MallCardSettingGetRequest request)
        {
            ApiCModel.MallCardSettingResponse result = new ApiCModel.MallCardSettingResponse();
            result.Data = new ApiCModel.MallCardSettingCModel();

            FieldList = new List<ApiCModel.ReturnFieldCModel>();
            MallCardSettingGetRequest reqMCS = new MallCardSettingGetRequest()
            {
                MallID = request.MallID,
            };
            MallCardSettingResponse response = await Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMCS);

            //判断是否有会员卡配置项
            if (response.Code == CodeEnum.Success.GetValue())
            {
                result.Data.HaveAppPassword = response.Data.HaveAppPassword;
            }
            else
            {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            }

            result.Data.HaveAppPassword = response.Data.HaveAppPassword;

            ApiCModel.MallCardSettingCModel setting = new ApiCModel.MallCardSettingCModel
            {
                ID = response.Data.ID,
                MallID = response.Data.MallID,
                HaveAppPassword = response.Data.HaveAppPassword,
                RequiredFieldsList = MallCardFieldsSettingCMList(response.Data.RequiredFieldsList),
                MallCardOptionsList = MallCardOptionsCMList(response.Data.MallCardOptionsList)
            };

            if (response.Code == CodeEnum.Success.GetValue())
            {
                try
                {
                    //string singOpt = JointHtml_Single(setting, MultipleSelect, SingleSelect, FieldList);//完善个人信息
                    //result.Data.HtmlSingle = singOpt;
                    //result.Data.RequiredFieldsList = setting.RequiredFieldsList;
                    ////MallCardFieldsSettingCMList(response.Data.RequiredFieldsList);
                    //result.Data.MallCardOptionsList = setting.MallCardOptionsList;
                    ////MallCardOptionsCMList(response.Data.MallCardOptionsList);
                }
                catch (Exception ex)
                {
                }
            }

            //获取会员卡信息
            MallCardGetRequest reqMC = new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = UID
            };
            MallCardGetResponse resMC = await Service.Client.APIClient.GetInstance.GetMallCardAsync(reqMC);
            if (resMC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMC.Code;
                result.Message = resMC.Message;
                return result;
            }
            result.Data.MallCardID = resMC.Data.ID;
            return result;
        }
        #endregion

        //#region 获取完善会员信息 GetMemberInfoForUpdate
        ///// <summary>
        ///// 获取完善会员信息
        ///// </summary>
        ///// <param name="MallID"></param>
        ///// <param name="rfList"></param>
        ///// <returns></returns>
        //private string GetMemberInfoForUpdate(long MallID, ApiCModel.MallCardFieldsSettingCModel rfList, UserCModel mallCard)
        //{
        //    //会员选项值（exp：完善个人信息显示的值）
        //    ApiCModel.MallCardSettingCModel mcSetting = new ApiCModel.MallCardSettingCModel();
        //    mcSetting.MallCardValuesList = new List<API.ContractModel.MallCardValuesCModel>();
        //    string val = null;
        //    if (rfList != null)
        //    {
        //        var item = rfList;
        //        if (item.OpenMallCardField == OpenMallCardField.Province)
        //        {
        //            List<string> pcd = new List<string>();
        //            pcd.Add("ProvinceID");
        //            pcd.Add("CityID");
        //            pcd.Add("DistrictsID");
        //            for (int i = 0; i < pcd.Count; i++)
        //            {
        //                val += GetMemberInfo(mallCard, pcd[i]) + "|";
        //            }
        //        }
        //        else if (item.Type == 5)
        //        {
        //            val = GetMemberInfo(mallCard, item.Name + "List");
        //        }
        //        else
        //        {
        //            val = GetMemberInfo(mallCard, item.Name);
        //        }
        //        //ApiCModel.MallCardValuesCModel mcvCM = new ApiCModel.MallCardValuesCModel();
        //        //mcvCM.Name = item.Name;
        //    }
        //    return val;
        //}

        //private string GetMemberInfo(UserCModel mallCard, string name)
        //{
        //    string val = null;
        //    foreach (System.Reflection.PropertyInfo pi in mallCard.GetType().GetProperties())
        //    {
        //        object obj = pi.GetValue(mallCard, null);

        //        if (pi.Name.Equals(name))
        //        {
        //            Type type = pi.PropertyType;
        //            if (type.FullName.Contains("System.Collections.Generic.List"))
        //            {
        //                string thisVal = "";
        //                if (obj != null)
        //                {
        //                    IEnumerable list = obj as IEnumerable;
        //                    foreach (var item in list)
        //                    {
        //                        thisVal += Convert.ToInt32(item).ToString() + ",";
        //                    }
        //                }
        //                val = thisVal;
        //            }
        //            else if (type.FullName.Contains("Mc.Mall.Enum") || type.FullName.Contains("Mc.ClientUser.Enum"))
        //            {
        //                val = obj != null ? Convert.ToInt32(obj).ToString() : "";
        //            }
        //            else if (type.FullName.Contains("System.DateTime"))
        //            {
        //                val = obj != null ? Convert.ToDateTime(obj).ToLocalTime().ToString("yyyy-MM-dd") : "";
        //            }
        //            else if (type.FullName.Contains("System.Boolean"))
        //            {
        //                val = obj != null ? Convert.ToInt32(obj).ToString() : "0";
        //            }
        //            else
        //            {
        //                val = obj != null ? obj.ToString() : "";
        //            }
        //            break;
        //        }
        //    }
        //    return val;
        //}
        //#endregion

        #region 获取完善会员信息 GetCardInfoForUpdate[废弃]
        /// <summary>
        /// 获取完善会员信息
        /// </summary>
        /// <param name="MallID"></param>
        /// <returns></returns>
        private ApiCModel.MallCardSettingResponse GetCardInfoForUpdate_bak(long MallID)
        {
            ApiCModel.MallCardSettingResponse result = new ApiCModel.MallCardSettingResponse();

            //会员卡配置
            MallCardSettingGetRequest reqMCS = new MallCardSettingGetRequest()
            {
                MallID = MallID
            };
            MallCardSettingResponse resMCS = Service.Client.APIClient.GetInstance.GetMallCardSetting(reqMCS);
            if (resMCS.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMCS.Code;
                result.Message = resMCS.Message;
                return result;
            }

            //会员卡完善信息配置为空
            var rfList = resMCS.Data.RequiredFieldsList;
            if (rfList == null && rfList.Count == 0)
            {
                result.Code = CodeEnum.MallCardSettingSingleIsNull.GetValue();
                result.Message = CodeEnum.MallCardSettingSingleIsNull.GetDesc();
                return result;
            }

            //获取会员卡信息
            MallCardGetRequest reqMC = new MallCardGetRequest()
            {
                MallID = MallID,
                UserID = UID
            };
            var resMC = Service.Client.APIClient.GetInstance.GetMallCard(reqMC);
            if (resMC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMC.Code;
                result.Message = resMC.Message;
                return result;
            }
            var mallCard = resMC.Data;

            //会员选项值（exp：完善个人信息显示的值）
            ApiCModel.MallCardSettingCModel mcSetting = new ApiCModel.MallCardSettingCModel();
            mcSetting.MallCardValuesList = new List<API.ContractModel.MallCardValuesCModel>();
            foreach (var item in rfList)
            {
                ApiCModel.MallCardValuesCModel mcvCM = new ApiCModel.MallCardValuesCModel();
                mcvCM.Name = item.Field.Name;
                string val = null;
                foreach (System.Reflection.PropertyInfo pi in mallCard.GetType().GetProperties())
                {
                    object obj = pi.GetValue(mallCard, null);

                    if (pi.Name.Equals(mcvCM.Name))
                    {
                        Type type = pi.PropertyType;
                        if (type.FullName.Contains("Mc.Mall.Enum"))
                        {
                            val = Convert.ToInt32(obj).ToString();
                        }
                        else if (type.FullName.Contains("System.DateTime"))
                        {
                            val = obj != null ? Convert.ToDateTime(obj).ToLocalTime().ToString("yyyy-MM-dd") : "";
                        }
                        else
                        {
                            val = obj != null ? obj.ToString() : "";
                        }
                        break;
                    }

                }
                mcvCM.Value = val;
                mcSetting.MallCardValuesList.Add(mcvCM);
            }
            result.Data = mcSetting;

            return result;
        }
        #endregion

        #region MallCardOptionsCModel
        private List<ApiCModel.MallCardOptionsCModel> MallCardOptionsCMList(List<MallCardOptionsCModel> mcoServiceList)
        {
            List<ApiCModel.MallCardOptionsCModel> mcoAPIList = new List<API.ContractModel.MallCardOptionsCModel>();
            if (mcoServiceList != null)
            {
                foreach (var sm in mcoServiceList)
                {
                    ApiCModel.MallCardOptionsCModel mco = new ApiCModel.MallCardOptionsCModel();
                    mco.Name = sm.Name;
                    mco.OptionsRelations = GetOptionsRelations(sm.OptionsRelations);
                    mcoAPIList.Add(mco);
                }
            }
            return mcoAPIList;
        }

        private Dictionary<string, string> GetOptionsRelations(Dictionary<string, string> orServiceDic)
        {
            Dictionary<string, string> orAPIDic = null;
            if (orServiceDic != null)
            {
                orAPIDic = new Dictionary<string, string>();
                foreach (var o in orServiceDic)
                {
                    orAPIDic.Add(o.Key.ToString(), o.Value);
                }
            }
            return orAPIDic;
        }
        #endregion
        #endregion

        #region 用户中心验证 短信 及 Mobile
        #region 根据手机号判断该用户是否存在
        /// <summary>
        /// 发送短信验证码时，检查该手机号所在用户是否存在，存在跳登陆页，不存在next
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ApiCModel.SendSMSCodeResponse> CheckUserByMobileForSendCode(ApiCModel.SendSMSCodeRequest request)
        {
            ApiCModel.SendSMSCodeResponse result = new ApiCModel.SendSMSCodeResponse();
            result.Data = new ContractModel.SendSMSCode();

            if (request == null || request.Mobile == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //是否需要图形验证码
            var resVC = await gvBusiness.CheckClient(request.MallID, request.Keyword, request.Scene, request.GraphicVCode, request.GraphicType);
            if (resVC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resVC.Code;
                result.Message = resVC.Message;
                return result;
            }

            //验证手机号
            CheckUserByMobileCModelRequest reqMobile = new CheckUserByMobileCModelRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                OauthID = request.OauthID,
                SNSType = request.SNSType
            };
            var resMobile = await _CheckUserByMobile(reqMobile);
            if (resMobile.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMobile.Code;
                result.Message = resMobile.Message;
                return result;
            }
            result.Data.IsMobileHas = resMobile.Data.IsMobileHas;
            result.Data.IsBindISV = resMobile.Data.IsBindISV;

            //如果有手机号代表在我们库里已经存在用户，则不需要走注册流程，直接登录
            if (result.Data.IsMobileHas)
            {
                return result;
            }

            //如果手机号不存在
            if (!result.Data.IsMobileHas)
            {
                //获取短信验证码
                SendSMSCodeRequest reqCode = new SendSMSCodeRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    SMSType = request.SMSType
                };
                var resCode = await _GetCode(reqCode);
                if (resCode.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resCode.Code;
                    result.Message = resCode.Message;
                    return result;
                }
                else
                {
                    result.Data.IsSendCode = true;
                }
            }

            return result;
        }

        [HttpPost]
        public async Task<ApiCModel.CheckSMSCodeResponse> CheckUserByMobileForCheckCode(VerSMSCodeRequest request)
        {
            ApiCModel.CheckSMSCodeResponse result = new ApiCModel.CheckSMSCodeResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result.Data = new ContractModel.CheckSMSCodeCModel();

            if (request.Mobile == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            ////是否需要图形验证码
            //var resVC = await gvBusiness.CheckClient(request.MallID, request.Keyword, request.Scene, request.GraphicVCode, request.GraphicType);
            //if (resVC.Code != CodeEnum.Success.GetValue())
            //{
            //    result.Code = resVC.Code;
            //    result.Message = resVC.Message;
            //    return result;
            //}

            //验证手机号 是否已存在、是否已绑定过第三方平台（微信、支付宝等）
            CheckUserByMobileCModelRequest reqMobile = new CheckUserByMobileCModelRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                OauthID = request.OauthID,
                SNSType = request.SNSType
            };
            var resMobile = await _CheckUserByMobile(reqMobile);
            if (resMobile.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMobile.Code;
                result.Message = resMobile.Message;
                return result;
            }
            result.Data.IsMobileHas = resMobile.Data.IsMobileHas;
            result.Data.IsBindISV = resMobile.Data.IsBindISV;

            //如果有手机号代表在我们库里已经存在用户，则不需要走注册流程，直接登录
            if (result.Data.IsMobileHas)
            {
                return result;
            }

            //是否有绑卡字段
            MallCardSettingGetRequest reqMallCardSetting = new MallCardSettingGetRequest();
            reqMallCardSetting.MallID = request.MallID;
            MallCardSettingResponse resMallCardSetting = await Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMallCardSetting);
            if (resMallCardSetting.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMallCardSetting.Code;
                result.Message = resMallCardSetting.Message;
                return result;
            }
            //var haveBindCardFieldsList = resMallCardSetting.Data.MustFieldsList != null && resMallCardSetting.Data.MustFieldsList.Count > 0 ? true : false;
            //if (!(resMallCardSetting.Data.IsBingCard && (resMallCardSetting.Data.BindSearchType == BindSearchType.BindCard || resMallCardSetting.Data.BindSearchType == BindSearchType.ChangAndBindCard)))
            //{
            //    haveBindCardFieldsList = false;
            //}
            var bindCardList = resMallCardSetting.Data.MustFieldsList;
            var haveBindCardFieldsList = false;
            if (bindCardList != null && bindCardList.Count > 0)
            {
                if ((resMallCardSetting.Data.IsBingCard) && resMallCardSetting.Data.BindSearchType != BindSearchType.ChangBindCard)
                //当绑卡字段有值，开卡按钮与绑卡按钮同时打开，且绑卡查询类型是“绑卡”或“绑卡或开卡”时，则显示绑卡字段
                //if (resMallCardSetting.Data.IsOpenCard && resMallCardSetting.Data.IsBingCard && (resMallCardSetting.Data.BindSearchType == BindSearchType.BindCard || resMallCardSetting.Data.BindSearchType == BindSearchType.ChangAndBindCard))
                {
                    haveBindCardFieldsList = true;
                }
                //当绑卡字段有值，且绑卡查询类型是“换绑”或“绑卡或开卡”时，则显示绑卡字段
                //else if (resMallCardSetting.Data.IsChangeMallCard && (resMallCardSetting.Data.BindSearchType == BindSearchType.ChangBindCard || resMallCardSetting.Data.BindSearchType == BindSearchType.ChangAndBindCard))
                //{
                //    haveBindCardFieldsList = true;
                //}
                else
                {
                    haveBindCardFieldsList = false;
                }
            }
            else
            {
                haveBindCardFieldsList = false;
            }

            result.Data.HaveBindCardFieldsList = haveBindCardFieldsList;

            if (!haveBindCardFieldsList)//如果没有绑卡字段则直接展示选卡（列表）页
            {
                //判断是否是第三方会员卡
                var resMCS = await mcsBusiness.Get(request.MallID);
                if (resMCS.Data.IsThirdCRM)//如果是第三方会员卡但绑卡开关关闭
                {
                    MallCardThirdGetRequest reqThi = new MallCardThirdGetRequest()
                    {
                        MallID = request.MallID,
                        Mobile = request.Mobile
                    };
                    var resThi = await userBusiness.GetUserCardThirdList(reqThi);
                    if (resThi.Code == CodeEnum.Success.GetValue() && resThi.Data.ThirdCardList != null)
                    {
                        if (!resMCS.Data.IsBingCard)
                        {
                            result.Code = CodeEnum.MallCardBindIsNull.GetValue();
                            result.Message = CodeEnum.MallCardBindIsNull.GetDesc();
                            return result;
                        }
                        result.Data.IsRegisterAndOpenCard = resMCS.Data.IsRegisterOpenCard;
                        result.Data.IsChooseCard = true;
                        //if (resMCS.Data.IsBingCard)
                        //{
                        //    result.Data.IsRegisterAndOpenCard = resMCS.Data.IsRegisterOpenCard;
                        //    result.Data.IsChooseCard = true;
                        //}
                    }
                }
            }

            //如果手机号不存在
            if (!result.Data.IsMobileHas)
            {
                //验证短信验证码
                VerSMSCodeRequest reqCode = new VerSMSCodeRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    SMSType = request.SMSType,
                    VCode = request.VCode
                };
                var resCode = await _CheckCode(reqCode);
                if (resCode.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resCode.Code;
                    result.Message = resCode.Message;
                    return result;
                }
                else
                {
                    result.Data.IsCodeSuccess = true;
                }
            }
            return result;
        }

        /// <summary>
        /// 根据手机号该用户是否存在
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<CheckUserByMobileCModelResponse> _CheckUserByMobile(CheckUserByMobileCModelRequest request)
        {
            CheckUserByMobileCModelResponse result = new CheckUserByMobileCModelResponse();
            //验证参数
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await Service.Client.APIClient.GetInstance.CheckUserByMobileForRegisterAsync(request);
            return result;
        }
        #endregion

        #region 获取短信验证码 并记录此次发送记录
        /// <summary>
        /// 获取短信验证码 并记录此次发送记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Intercept]
        public async Task<SendSMSCodeResponse> GetCode(ApiCModel.SendSMSCodeRequest request)
        {
            SendSMSCodeResponse result = new SendSMSCodeResponse();
            if (request==null || request.Mobile == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            //是否需要图形验证码
            var resVC = await gvBusiness.CheckClient(request.MallID, request.Keyword, request.Scene, request.GraphicVCode, request.GraphicType);
            if (resVC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resVC.Code;
                result.Message = resVC.Message;
                return result;
            }

            SendSMSCodeRequest vRequest = ModelConverter.ConvertObject<ApiCModel.SendSMSCodeRequest, SendSMSCodeRequest>(request);

            return await _GetCode(vRequest);
        }

        [HttpPost]
        [Intercept]
        public async Task<SendSMSCodeResponse> GetCode_Encrypt(ApiCModel.SendSMSCodeRequest request)
        {
            SendSMSCodeResponse result = new SendSMSCodeResponse();
            if (request == null || request.Mobile == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = RSAUtraUtil.Decrypt_AES(request.Mobile);
            }
            var res = await GetCode(request);
            return res;
        }

        [HttpPost]
        [Intercept]
        public async Task<SendSMSCodeResponse> GetCode_Encrypt_Slide(ApiCModel.SendSMSCodeRequest request)
        {
            SendSMSCodeResponse result = new SendSMSCodeResponse();
            if (request == null || request.Mobile == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = RSAUtraUtil.Decrypt_AES(request.Mobile);
            }

            //是否需要图形验证码
            if (request.VerifySlideTokenCRequest != null)
            {
                //尝试获取IP
                request.VerifySlideTokenCRequest.IP = GetIPUtil.GetUserIPByDefault(request.VerifySlideTokenCRequest.IP);
            }
            var resVC = await gvBusiness.CheckClient_Slide(request.MallID, request.Keyword, request.Scene, request.GraphicVCode, request.GraphicType, request.VerifySlideTokenCRequest);
            if (resVC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resVC.Code;
                result.Message = resVC.Message;
                return result;
            }

            SendSMSCodeRequest vRequest = ModelConverter.ConvertObject<ApiCModel.SendSMSCodeRequest, SendSMSCodeRequest>(request);

            return await _GetCode(vRequest);
        }

        /// <summary>
        /// 获取短信验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<SendSMSCodeResponse> _GetCode(SendSMSCodeRequest request)
        {
            SendSMSCodeResponse res = new SendSMSCodeResponse();
            //验证参数
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.Mobile))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            //if (!MatchData.IsMobile(request.Mobile))
            //{
            //    res.Code = CodeEnum.UserPhoneIsError.GetValue();
            //    res.Message = CodeEnum.UserPhoneIsError.GetDesc();
            //    return res;
            //}
            res = await ClientUser.Service.Client.APIClient.GetInstance.SendSMSCodeAsync(request);
            return res;
        }
        #endregion

        #region 验证短信验证码
        [HttpPost]
        public async Task<VerSMSCodeResponse> CheckCode(VerSMSCodeRequest request)
        {
            return await _CheckCode(request);
        }

        /// <summary>
        /// 验证短信验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<VerSMSCodeResponse> _CheckCode(VerSMSCodeRequest request)
        {
            VerSMSCodeResponse result = new VerSMSCodeResponse();

            //验证参数
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.Mobile) || string.IsNullOrWhiteSpace(request.VCode) || request.SMSType <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            //if (!MatchData.IsMobile(request.Mobile))
            //{
            //    result.Code = CodeEnum.UserPhoneIsError.GetValue();
            //    result.Message = CodeEnum.UserPhoneIsError.GetDesc();
            //    return result;
            //}

            //验证短信验证码
            //10008压测专用
            if (request.MallID == 10008 && request.VCode == "123456")
            {
                return result;
            }

            var resCode = await ClientUser.Service.Client.APIClient.GetInstance.VerSMSCodeAsync(request);
            if (resCode.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resCode.Code;
                result.Message = resCode.Message;
                return result;
            }

            return result;
        }

        #endregion
        #endregion

        #region 注册 及 注册即开卡
        #region 注册
        [HttpPost]
        [UserRiskControl(1)]
        public async Task<ApiCModel.UserLoginCModelResponse> Register(ApiCModel.UserPostRequest request)
        {
            var businessSourceID = 0;
            int.TryParse(request.BusinessSourceID.ToString(), out businessSourceID);
            request.BusinessSourceID = businessSourceID;

            #region XSS处理
            request.BusinessSourceData = Mc.Web.Util.XSSHelper.XSSFilter(request.BusinessSourceData);
            #endregion

            ApiCModel.UserLoginCModelResponse result = new ApiCModel.UserLoginCModelResponse();
            result.Data = new ContractModel.UserLoginCModel();
            //参数验证
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.Mobile) || string.IsNullOrWhiteSpace(request.VCode) || (request.IsHavePwd && string.IsNullOrWhiteSpace(request.NewPwd)))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            ////是否需要图形验证码
            //var resVC = await gvBusiness.CheckService(request.MallID, request.Keyword, request.Scene, request.GraphicType, request.GraphicVCode);
            //if (resVC.Code != CodeEnum.Success.GetValue())
            //{
            //    result.Code = resVC.Code;
            //    result.Message = resVC.Message;
            //    return result;
            //}

            //验证短信验证码
            VerSMSCodeRequest reqSMSCode = new VerSMSCodeRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                SMSType = SMSType.Register,
                VCode = request.VCode
            };
            var resCC = await _CheckCode(reqSMSCode);
            if (resCC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resCC.Code;
                result.Message = resCC.Message;
                return result;
            }

            UserPostRequestV2 reqRe = new UserPostRequestV2();
            reqRe.UserPostCModel = new UserPostCModel();
            reqRe.UserPostCModel.MallID = request.MallID;
            reqRe.UserPostCModel.Mobile = request.Mobile;
            reqRe.UserPostCModel.NewPwd = request.NewPwd;
            reqRe.UserPostCModel.OpenID = request.OpenID;
            reqRe.UserPostCModel.AppID = request.AppID;
            reqRe.UserPostCModel.DataSource = request.DataSource;
            reqRe.UserPostCModel.SNSType = request.SNSType;
            reqRe.UserPostCModel.IP = base.IP;
            reqRe.UserPostCModel.BusinessSourceID = request.BusinessSourceID;
            reqRe.UserPostCModel.BusinessSourceData = request.BusinessSourceData;


            var resRe = await ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(reqRe);
            if (resRe.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resRe.Code;
                result.Message = resRe.Message;
                return result;
            }

            //获取用户信息
            UserLoginCModelRequest reqLo = new UserLoginCModelRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                Pwd = request.NewPwd,
                OauthID = request.OpenID,
                AppID=request.AppID,
                LoginType = LoginType.Other,
                SNSType = request.SNSType
            };
            var resUser = await _Login(reqLo);
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }
            result.Data.ProjectType = resUser.Data.ProjectType;
            result.Data.Token = resUser.Data.Token;
            result.Data.UID = resUser.Data.UID;
            return result;
        }
        #endregion

        #region 注册即开卡验证
        /// <summary>
        /// 注册即开卡验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> CheckMallCard(ApiCModel.MallCardPostRequest request)
        {
            //return new ResponseModel();
            if (request == null)
            {
                ResponseModel result = new ResponseModel();
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            return await _CheckMallCardData(request.mcSetting, request.MallID, request.HaveBindCardFieldsList);
        }


        [HttpPost]
        public async Task<ResponseModel> CheckMallCard_Encrypt(ApiCModel.MallCardPostRequest request)
        {
            //return new ResponseModel();
            if (request == null)
            {
                ResponseModel result = new ResponseModel();
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = RSAUtraUtil.Decrypt_AES(request.Mobile);
            }
            if (!string.IsNullOrEmpty(request.mcSetting))
            {
                request.mcSetting = RSAUtraUtil.Decrypt_AES(request.mcSetting);
            }

            return await _CheckMallCardData(request.mcSetting, request.MallID, request.HaveBindCardFieldsList);
        }


        private async Task<ResponseModel> _CheckMallCardData(string mcSetting, long mallID, bool haveBindCardFieldsList = false)
        {
            ResponseModel result = new ResponseModel();
            ApiCModel.MallCardCModelV2 mcCM = null;
            try
            {
                if (!string.IsNullOrWhiteSpace(mcSetting))
                {
                    mcCM = JsonConvert.DeserializeObject<ApiCModel.MallCardCModelV2>(mcSetting);
                    if (!string.IsNullOrWhiteSpace(mcCM.RefID))
                    {
                        return result;
                    }
                    if (mcCM == null)
                    {
                        //return result;
                    }
                }
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            MallCardSettingGetRequest mcsgRequest = new MallCardSettingGetRequest()
            {
                MallID = mallID
            };
            MallCardSettingResponse mcsRes = null;
            try
            {
                mcsRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(mcsgRequest);
                if (mcsRes.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = mcsRes.Code;
                    result.Message = mcsRes.Message;
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Message = ex.ToString();
            }
            MallCardSettingCModel mc = mcsRes.Data;
            List<MallCardFieldsSettingCModel> fieldsList = null;
            if (mcsRes.Data == null)
            {
                result.Code = CodeEnum.MallCardSettingIsNull.GetValue();
                result.Message = CodeEnum.MallCardSettingIsNull.GetDesc();
                return result;
            }
            //开卡字段
            if (mc.RequiredFieldsList != null && mc.RequiredFieldsList.Count > 0)
            {
                fieldsList = mc.RequiredFieldsList.Where(x => x.IsMust == true && x.IsCard == true).ToList();
            }
            //绑卡字段
            if (haveBindCardFieldsList)
            {
                fieldsList = mc.MustFieldsList.Where(x => x.IsMust == true).ToList();
            }

            if (fieldsList != null && fieldsList.Count > 0)
            {
                if (mcCM == null)
                {
                    result.Code = CodeEnum.MallCardIsNotFull.GetValue();
                    result.Message = CodeEnum.MallCardIsNotFull.GetDesc();
                    return result;
                }

                foreach (var rf in fieldsList)
                {
                    foreach (System.Reflection.PropertyInfo pi in mcCM.GetType().GetProperties())
                    {
                        object obj = pi.GetValue(mcCM, null);

                        if (pi.Name.Equals(rf.Name))
                        {
                            if (obj == null || string.IsNullOrEmpty(obj.ToString()))
                            {
                                result.Code = CodeEnum.MessageIsNotFull.GetValue();
                                result.Message = CodeEnum.MessageIsNotFull.GetDesc();
                                return result;
                            }
                            else
                            {
                                if (rf.Name == OpenMallCardField.Mobile.ToString() && !MatchData.IsMobile(mcCM.Mobile))
                                {
                                    result.Code = CodeEnum.UserPhoneIsError.GetValue();
                                    result.Message = CodeEnum.UserPhoneIsError.GetDesc();
                                    return result;
                                }
                                else if (rf.Name == OpenMallCardField.IDNum.ToString() && !MatchData.IsValidIDNum(mcCM.IDNum))
                                {
                                    result.Code = CodeEnum.UserIDNumIsError.GetValue();
                                    result.Message = "请输入正确的身份证";
                                    return result;
                                }
                                else if (rf.Name == OpenMallCardField.Credentials.ToString() && mcCM.CredentialsType == CredentialsType.IDCard && !MatchData.IsValidIDNum(mcCM.Credentials))
                                {
                                    result.Code = CodeEnum.UserIDNumIsError.GetValue();
                                    result.Message = "请输入正确的身份证";
                                    return result;
                                }
                            }
                        }
                    }
                }

                #region 验证身份证
                if (fieldsList.Exists(c => c.Name == OpenMallCardField.IDNum.ToString()))
                {
                    if (!MatchData.IsValidIDNum(mcCM.IDNum))
                    {
                        result.Code = CodeEnum.UserIDNumIsError.GetValue();
                        result.Message = CodeEnum.UserIDNumIsError.GetDesc();
                        return result;
                    }
                }
                if (mc.RequiredFieldsList != null && mc.RequiredFieldsList.Exists(c => c.Name == OpenMallCardField.IDNum.ToString()) && !string.IsNullOrEmpty(mcCM.IDNum) && !MatchData.IsValidIDNum(mcCM.IDNum))
                {
                    result.Code = CodeEnum.UserIDNumIsError.GetValue();
                    result.Message = CodeEnum.UserIDNumIsError.GetDesc();
                    return result;
                }
                if (fieldsList.Exists(c => c.Name == OpenMallCardField.Credentials.ToString()))
                {
                    if (mcCM.CredentialsType == CredentialsType.IDCard && !MatchData.IsValidIDNum(mcCM.Credentials))
                    {
                        result.Code = CodeEnum.UserIDNumIsError.GetValue();
                        result.Message = CodeEnum.UserIDNumIsError.GetDesc();
                        return result;
                    }
                }
                if (mc.RequiredFieldsList != null && mc.RequiredFieldsList.Exists(c => c.Name == OpenMallCardField.Credentials.ToString()) && mcCM.CredentialsType == CredentialsType.IDCard && !string.IsNullOrEmpty(mcCM.Credentials) && !MatchData.IsValidIDNum(mcCM.Credentials))
                {
                    result.Code = CodeEnum.UserIDNumIsError.GetValue();
                    result.Message = CodeEnum.UserIDNumIsError.GetDesc();
                    return result;
                }
                #endregion
            }

            #region 验证身份证 (字段非必填&&字段有赋值)
            if (mcCM != null)
            {
                if (mc.RequiredFieldsList != null && mc.RequiredFieldsList.Exists(c => c.Name == OpenMallCardField.IDNum.ToString()) && !string.IsNullOrEmpty(mcCM.IDNum) && !MatchData.IsValidIDNum(mcCM.IDNum))
                {
                    result.Code = CodeEnum.UserIDNumIsError.GetValue();
                    result.Message = CodeEnum.UserIDNumIsError.GetDesc();
                    return result;
                }
                if (mc.RequiredFieldsList != null && mc.RequiredFieldsList.Exists(c => c.Name == OpenMallCardField.Credentials.ToString()) && mcCM.CredentialsType == CredentialsType.IDCard && !string.IsNullOrEmpty(mcCM.Credentials) && !MatchData.IsValidIDNum(mcCM.Credentials))
                {
                    result.Code = CodeEnum.UserIDNumIsError.GetValue();
                    result.Message = CodeEnum.UserIDNumIsError.GetDesc();
                    return result;
                }
            }
            #endregion

            return result;
        }

        /// <summary>
        /// 完善会员资料验证
        /// </summary>
        /// <param name="mcSetting"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private async Task<ResponseModel> _CheckMallCardDataForMemberCard(string mcSetting, long mallID, UserCModel userCModel)
        {
            ResponseModel result = new ResponseModel();
            ApiCModel.MallCardCModelV2 mcCM = null;
            try
            {
                mcSetting = Mc.Web.Util.XSSHelper.XSSFilter(mcSetting);
                mcCM = JsonConvert.DeserializeObject<ApiCModel.MallCardCModelV2>(mcSetting);

                if (mcCM == null)
                {
                    return result;
                }
            }
            catch
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            MallCardSettingGetRequest mcsgRequest = new MallCardSettingGetRequest()
            {
                MallID = mallID
            };
            MallCardSettingResponse mcsRes = null;
            try
            {
                mcsRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(mcsgRequest);
                if (mcsRes.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = mcsRes.Code;
                    result.Message = mcsRes.Message;
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Message = ex.ToString();
            }

            if (mcsRes.Data == null)
            {
                result.Code = CodeEnum.MallCardSettingIsNull.GetValue();
                result.Message = CodeEnum.MallCardSettingIsNull.GetDesc();
                return result;
            }

            #region 完善会员资料验证
            MallCardSettingCModel mc = mcsRes.Data;
            List<MallCardFieldsSettingCModel> fieldsList = new List<MallCardFieldsSettingCModel>();
            if (mc.RequiredFieldsList?.Count > 0)
            {
                fieldsList.AddRange(mc.RequiredFieldsList);
            }
            if (mc.ProfileFieldsList?.Count > 0)
            {
                fieldsList.AddRange(mc.ProfileFieldsList);
            }

            //开卡字段与个人资料字段集合
            if (fieldsList == null || fieldsList.Count == 0)
            {
                return result;
            }

            //填写字段的公共属性集合
            var mcPropertyInfoList = mcCM.GetType().GetProperties().ToList();
            foreach (var rf in fieldsList)
            {
                var pi = mcPropertyInfoList.FirstOrDefault(t => t.Name.Equals(rf.Name));
                if (pi == null)
                {
                    continue;
                }

                object obj = pi.GetValue(mcCM, null);
                //必填字段&&未填写
                if (rf.IsMust && (obj == null || string.IsNullOrEmpty(obj.ToString())))
                {
                    result.Code = CodeEnum.MessageIsNotFull.GetValue();
                    result.Message = CodeEnum.MessageIsNotFull.GetDesc();
                    return result;
                }

                #region 是否可修改字段的判断，目前仅支持出生日期的限制
                if (rf.IsModify == false)
                {

                    //当数据库中出生日期有值时，才会限制；如果没有值，理论上是允许填写的
                    if (rf.Name == OpenMallCardField.Birthday.ToString() && userCModel.Birthday != null)
                    {
                        try
                        {
                            //不能将出生日期修改为空
                            if (obj == null || string.IsNullOrEmpty(obj.ToString()))
                            {
                                result.Code = CodeEnum.Error.GetValue();
                                result.Message = "出生日期不可变更";
                                return result;
                            }

                            //如果传入的出生日期，和保存的出生日期不一致时，不允许修改
                            var birthDay_requst = Convert.ToDateTime(obj.ToString());
                            //if (birthDay_requst.Equals(userCModel.Birthday) == false) 这样判断有问题，有些小程序传入的生日带时间，但是实际不会用到，但是会影响这里判断
                            if (userCModel.Birthday.Value.Year != birthDay_requst.Year
                                || userCModel.Birthday.Value.Month != birthDay_requst.Month
                                || userCModel.Birthday.Value.Day != birthDay_requst.Day)
                            { 
                                result.Code = CodeEnum.Error.GetValue();
                                result.Message = "出生日期不可变更";
                                return result;
                            }
                        }
                        catch (Exception ex)
                        {
                            result.Code = CodeEnum.Error.GetValue();
                            result.Message = "生日校验异常，请输入有效的日期格式";
                            return result;
                        }

                    }

                }

                #endregion

                //非必填字段&&未填写
                if (obj == null || string.IsNullOrEmpty(obj.ToString()))
                {
                    continue;
                }

                #region 已填写的指定字段格式正确性判断
                //已填写的指定字段格式正确性判断
                if (rf.Name == OpenMallCardField.Mobile.ToString() && !MatchData.IsMobile(mcCM.Mobile))
                {
                    result.Code = CodeEnum.UserPhoneIsError.GetValue();
                    result.Message = CodeEnum.UserPhoneIsError.GetDesc();
                    return result;
                }
                else if (rf.Name == OpenMallCardField.IDNum.ToString() && !MatchData.IsValidIDNum(mcCM.IDNum))
                {
                    result.Code = CodeEnum.UserIDNumIsError.GetValue();
                    result.Message = "请输入正确的身份证";
                    return result;
                }
                else if (rf.Name == OpenMallCardField.Credentials.ToString() && mcCM.CredentialsType == CredentialsType.IDCard && !MatchData.IsValidIDNum(mcCM.Credentials))
                {
                    result.Code = CodeEnum.UserIDNumIsError.GetValue();
                    result.Message = "请输入正确的身份证";
                    return result;
                }
                #endregion

            }
            #endregion

            return result;
        }
        #endregion

        #region 注册 即 开卡
        /// <summary>
        /// 注册 即 开卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [UserRiskControl(1)]
        public async Task<ApiCModel.UserLoginCModelResponse> RegisterAndOpenCard(ApiCModel.MallCardPostRequest request)
        {
            ApiCModel.UserLoginCModelResponse result = new ContractModel.UserLoginCModelResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var businessSourceID = 0;
            int.TryParse(request.BusinessSourceID.ToString(), out businessSourceID);
            request.BusinessSourceID = businessSourceID;

            #region XSS处理
            request.OauthID = Mc.Web.Util.XSSHelper.XSSFilter(request.OauthID);
            request.BusinessSourceData = Mc.Web.Util.XSSHelper.XSSFilter(request.BusinessSourceData);
            #endregion

            result.Data = new ContractModel.UserLoginCModel();

            if (string.IsNullOrWhiteSpace(request.RefID))//如果是绑卡，则不需要验证会员卡字段
            {
                //验证会员卡字段
                ResponseModel resCheckCard = await _CheckMallCardData(request.mcSetting, request.MallID);
                if (resCheckCard.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resCheckCard.Code;
                    result.Message = resCheckCard.Message;
                    return result;
                }
            }

            //如果密码必填，则判断密码是否为空
            if (request.IsHavePwd)
            {
                if (string.IsNullOrEmpty(request.Pwd))
                {
                    result.Code = CodeEnum.UserPwdIsNull.GetValue();
                    result.Message = CodeEnum.UserPwdIsNull.GetDesc();
                    return result;
                }
                if (request.Pwd.Length < 6 || request.Pwd.Length > 20)
                {
                    result.Code = CodeEnum.UserPwdExceedLength.GetValue();
                    result.Message = CodeEnum.UserPwdExceedLength.GetDesc();
                    return result;

                }
            }

            ////是否需要图形验证码
            //var resVC = await gvBusiness.CheckService(request.MallID, request.Keyword, request.Scene, request.GraphicType, request.GraphicVCode);
            //if (resVC.Code != CodeEnum.Success.GetValue())
            //{
            //    result.Code = resVC.Code;
            //    result.Message = resVC.Message;
            //    return result;
            //}

            //验证短信验证码
            VerSMSCodeRequest reqSMSCode = new VerSMSCodeRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                SMSType = SMSType.Register,
                VCode = request.VCode
            };
            var resCC = await _CheckCode(reqSMSCode);
            if (resCC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resCC.Code;
                result.Message = resCC.Message;
                return result;
            }

            result = await _ModifyMallCard(request);

            ////注册成功后返回的积分
            //GetGainByBonusActionRquest reqBonus = new GetGainByBonusActionRquest()
            //{
            //    MallID = request.MallID,
            //    BonusAction = BonusAction.NewUser
            //};
            //var resBonus = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetGainByBonusActionAsync(reqBonus);
            //if (resBonus.Code != CodeEnum.Success.GetValue() && resBonus.Code != 1002)
            //{
            //    result.Code = resBonus.Code;
            //    result.Message = resBonus.Message;
            //    return result;
            //}
            //result.Data.Bonus = resBonus.Data;

            return result;
        }
        #endregion

        #region 编辑会员卡
        /// <summary>
        /// 编辑会员卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<ApiCModel.UserLoginCModelResponse> _ModifyMallCard(ApiCModel.MallCardPostRequest request,bool isLoginIntercept=true,bool isTd=false)
        {
            ApiCModel.UserLoginCModelResponse result = new ContractModel.UserLoginCModelResponse();
            result.Data = new ApiCModel.UserLoginCModel();
            //验证用户是否已经存在会员
            var getUserRequest = new UserGetRequest();
            getUserRequest.MallID = request.MallID;
            if (request.UID != 0)
            {
                getUserRequest.UID = request.UID;
            }
            else if (string.IsNullOrEmpty(request.Mobile))
            {
                getUserRequest.Mobile = request.Mobile;
            }
            var getUser = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(getUserRequest);
            if (getUser != null && getUser.Code == 1 && getUser.Data != null)
            {
                if (getUser.Data.Status == Status.Normal && !string.IsNullOrEmpty(getUser.Data.Mobile) && !string.IsNullOrEmpty(request.Mobile) && getUser.Data.Mobile != request.Mobile)
                {
                    result.Code = -1;
                    result.Message = "参数不合法";
                    return result;
                }
            } 
            else if (request.UID > 0)
            {
                //如果当UID大于0，但是MallID+UID却没有查到用户时，抛出异常（可能是黑产刷接口）
                result.Code = -1;
                result.Message = "用户不合法";
                return result;
            }

            MallCardPostRequestV2 reqPMC = new MallCardPostRequestV2()
            {
                //UserInfo = request.mcSetting,
                UserInfo = Mc.Web.Util.XSSHelper.XSSFilter(request.mcSetting),
                MallCardPostCModel = new MallCardPostCModel()
                {
                    ID = request.MallCardID,
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    OauthID = Mc.Web.Util.XSSHelper.XSSFilter(request.OauthID),
                    MiniOpenID = request.MiniOpenID,
                    UnionID = request.UnionID,
                    Access_Token = request.Access_Token,
                    SNSType = request.SNSType,
                    Pwd = request.Pwd,
                    RefID = request.RefID,
                    DataSource = request.DataSource,
                    UID = request.UID,
                    IsChangeCard = request.IsChangeCard,
                    InvitedUID = request.InvitedUID,
                    IP = base.IP,
                    BusinessSourceID = request.BusinessSourceID,
                    BusinessSourceData = request.BusinessSourceData,
                    AppID = request.AppID,
                    MiniAppID = request.MiniAppID,
                }
            };

            var resUser = await ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(reqPMC);

            if (isLoginIntercept)
            {
                UserRiskControlUtil.InterceptLogin(request.MallID, request.Mobile, (int)request.SNSType);
            }

            //铜盾风险验证
            if (isTd)
            {
                var registerTime = getUser != null && getUser.Data != null ? getUser.Data.CreateTime : DateTime.Now;
                var nickName = getUser != null && getUser.Data != null ? getUser.Data.NickName : "";
                var birthDay = getUser != null && getUser.Data != null ? getUser.Data.Birthday : null;
                //更好的办法应该在这里调用一次getuser方法，但是考虑到性能影响，暂不调用
                TDIdentifyUtil.Intercept(request.MallID, request.Mobile, 2, registerTime,nickName: nickName,birthDay:birthDay);
            }

            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }
            result.Data.Token = resUser.Data.Token;
            result.Data.ProjectType = resUser.Data.ProjectType;
            result.Data.UID = resUser.Data.UID;
            result.Data.MallID = resUser.Data.MallID;

            //注册成功后返回的积分
            GetGainByBonusActionRquest reqBonus = new GetGainByBonusActionRquest()
            {
                MallID = request.MallID,
                BonusAction = BonusAction.NewUser
            };
            var resBonus = await ClientUser.Service.Client.APIClient.GetInstance.GetGainByBonusActionAsync(reqBonus);
            if (resBonus.Code != CodeEnum.Success.GetValue() && resBonus.Code != 1002)
            {
                result.Code = resBonus.Code;
                result.Message = resBonus.Message;
                return result;
            }
            result.Data.Bonus = resBonus.Data;

            return result;
        }
        #endregion
        #endregion

        #region 会员卡
        #region 开卡、绑卡、修改会员信息
        [HttpPost]
        [CheckUserToken]
        //[UserRiskControl(1)]
        [Intercept]
        public async Task<ApiCModel.OpenOrBindPostResponse> OpenOrBindCard(ApiCModel.MallCardPostRequest request)
        {
            ApiCModel.OpenOrBindPostResponse result = new ApiCModel.OpenOrBindPostResponse();
            result.Data = new ContractModel.OpenOrBindCardCModel();

            var businessSourceID = 0;
            int.TryParse(request.BusinessSourceID.ToString(), out businessSourceID);
            request.BusinessSourceID = businessSourceID;

            #region XSS处理
            request.OauthID = Mc.Web.Util.XSSHelper.XSSFilter(request.OauthID);
            request.BusinessSourceData = Mc.Web.Util.XSSHelper.XSSFilter(request.BusinessSourceData);

            try
            {
                request.mcSetting = Mc.Web.Util.XSSHelper.XSSFilter(request.mcSetting);

                //获取会员卡信息
                UserGetRequest reqUser = new UserGetRequest()
                {
                    MallID = request.MallID,
                    UID = UID
                };
                //var resUser = Service.Client.APIClient.GetInstance.GetUser(reqUser);
                var mcCM = JsonConvert.DeserializeObject<ApiCModel.MallCardCModelV2>(request.mcSetting);
                //if (resUser != null && resUser.Code == CodeEnum.Success.GetValue() && resUser.Data != null && mcCM != null)
                //{

                //    var user = resUser.Data;
                //    mcCM.UserName = user.UserName;
                //    mcCM.Gender = user.Gender_New;
                //    mcCM.Age = user.Age_New;
                //    mcCM.Birthday = user.Birthday;
                //    mcCM.IDNum = user.IDNum;
                //    mcCM.Email = user.Email;
                //    mcCM.Education = user.Education;
                //    mcCM.Marital = user.Marital;
                //    mcCM.HasChildren = user.HasChildren;
                //    mcCM.ChildrenCount = user.ChildrenCount_New;
                //    mcCM.
                //}

                //if (mcCM == null)
                //{
                //    return result;
                //}
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion


            ////是否需要图形验证码
            //if (!string.IsNullOrWhiteSpace(request.GraphicVCode))
            //{
            //    var resVC = await gvBusiness.CheckService(request.MallID, request.Keyword, request.Scene, request.GraphicType, request.GraphicVCode);
            //    if (resVC.Code != CodeEnum.Success.GetValue())
            //    {
            //        result.Code = resVC.Code;
            //        result.Message = resVC.Message;
            //        return result;
            //    }
            //}

            //验证短信验证码
            if (!string.IsNullOrWhiteSpace(request.VCode))
            {
                VerSMSCodeRequest reqSMSCode = new VerSMSCodeRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    SMSType = SMSType.Register,
                    VCode = request.VCode
                };
                var resCC = await _CheckCode(reqSMSCode);
                if (resCC.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resCC.Code;
                    result.Message = resCC.Message;
                    return result;
                }
            }

            ////验证会员卡字段
            //if (string.IsNullOrWhiteSpace(request.RefID))
            //{
            //    ResponseModel resCheckCard = await _CheckMallCardData(request.mcSetting, request.MallID);
            //    if (resCheckCard.Code != CodeEnum.Success.GetValue())
            //    {
            //        result.Code = resCheckCard.Code;
            //        result.Message = resCheckCard.Message;
            //        return result;
            //    }
            //}

            //if (request.mcSetting != null)
            //{
            //    var resCMC = await _CheckMallCardData(request.mcSetting, request.MallID);
            //    if (resCMC.Code != CodeEnum.Success.GetValue())
            //    {
            //        result.Code = resCMC.Code;
            //        result.Message = resCMC.Message;
            //        return result;
            //    }
            //}

            //var resMC = await _PostMallCard(request);

            request.UID = UID;
            var resMC = await _ModifyMallCard(request,true);
            if (resMC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMC.Code;
                result.Message = resMC.Message;
                return result;
            }
            result.Data.UID = resMC.Data.UID;
            result.Data.Token = resMC.Data.Token;
            result.Data.ProjectType = resMC.Data.ProjectType;

            //注册成功后返回的积分
            GetGainByBonusActionRquest reqBonus = new GetGainByBonusActionRquest()
            {
                MallID = request.MallID,
                BonusAction = BonusAction.NewUser
            };
            var resBonus = await ClientUser.Service.Client.APIClient.GetInstance.GetGainByBonusActionAsync(reqBonus);
            if (resBonus.Code != CodeEnum.Success.GetValue() && resBonus.Code != 1002)
            {
                result.Code = resBonus.Code;
                result.Message = resBonus.Message;
                return result;
            }
            result.Data.Bonus = resBonus.Data;

            return result;
        }

        [HttpPost]
        [CheckUserToken]
        //[UserRiskControl(1)]
        [Intercept]
        public async Task<ApiCModel.OpenOrBindPostResponse> OpenOrBindCard_Encrypt(ApiCModel.MallCardPostRequest request)
        {
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = RSAUtraUtil.Decrypt_AES(request.Mobile);
            }
            if (!string.IsNullOrEmpty(request.mcSetting))
            {
                request.mcSetting = RSAUtraUtil.Decrypt_AES(request.mcSetting);
            }

            return await OpenOrBindCard(request);
        }

        [HttpPost]
        [UserRiskControl(1)]
        public async Task<UserLoginCModelResponse> PostMallCard(ApiCModel.MallCardPostRequest request)
        {
            #region XSS处理
            request.OauthID = Mc.Web.Util.XSSHelper.XSSFilter(request.OauthID);
            #endregion

            return await _PostMallCard(request);
        }

        /// <summary>
        /// 修改会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        private async Task<UserLoginCModelResponse> _PostMallCard(ApiCModel.MallCardPostRequest request)
        {
            #region XSS处理
            request.OauthID = Mc.Web.Util.XSSHelper.XSSFilter(request.OauthID);
            #endregion

            UserLoginCModelResponse result = new UserLoginCModelResponse();

            //验证会员卡字段
            ResponseModel resCheckCard = await _CheckMallCardData(request.mcSetting, request.MallID);
            if (resCheckCard.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resCheckCard.Code;
                result.Message = resCheckCard.Message;
                return result;
            }
            MallCardPostRequestV2 reqMCP = new MallCardPostRequestV2()
            {

            };
            result = await ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(reqMCP);
            UserRiskControlUtil.InterceptLogin(request.MallID, request.Mobile, (int)request.SNSType);

            return result;
        }
        #endregion

        #region 会员第三方CRM开卡列表
        /// <summary>
        /// 会员第三方CRM开卡列表（废弃：用MallCard/GetThirdList）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ApiCModel.MallCardThirdGetResponse> GetUserCardThirdListAsync(MallCardThirdGetRequest request)
        {
            return await userBusiness.GetUserCardThirdList(request);
        }

        /// <summary>
        /// 根据UID 查询 会员第三方CRM开卡列表（废弃：用MallCard/GetThirdList）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ApiCModel.MallCardThirdGetResponse> GetUserCardThirdListByUID(MallCardThirdGetRequest request)
        {
            ApiCModel.MallCardThirdGetResponse result = new ApiCModel.MallCardThirdGetResponse();
            //第三方会员卡信息
            request.UserID = UID;
            result = await userBusiness.GetUserCardThirdList(request);

            //根据uid查询mallcard
            //Task<ApiCModel.MallCardGetResponse> (ApiCModel.MallCardGetRequest request)
            ApiCModel.MallCardGetRequest reqMC = new ApiCModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = UID
            };
            var resMC = await _GetMallCard(reqMC);
            if (resMC.Code == CodeEnum.Success.GetValue())
            {
                result.Data.CardNo = resMC.Data.CardNo;
                result.Data.RefID = resMC.Data.RefID;
            }
            return result;
        }


        //public async Task<ApiCModel.MallCardThirdGetResponse> _GetUserCardThirdListAsync(MallCardThirdGetRequest request)
        //{
        //    ApiCModel.MallCardThirdGetResponse result = new ApiCModel.MallCardThirdGetResponse();
        //    result.Data = new ApiCModel.MallCardThirdCModel();
        //    MallCardThirdGetResponse res = await ClientUser.Service.Client.APIClient.GetInstance.GetUserCardThirdListAsync(request);

        //    //StringBuilder sb = new StringBuilder();
        //    //sb.Append("<div class='r_content padlr30'><h3 class='font16 taC'>您有多张卡片，请选择一张与您的会员账户进行关联</h3><div class='carditems'>");

        //    //var firstBegin = "<div class='item cur'><div class='inner'><img src='{0}'/><i class='Sicon-nocheck'></i></div>";
        //    //var firstEnd = "</div>";

        //    //var cardStr = "<p class='cardtype'>{0}<em>{1}</em></p>";

        //    //var otherBegin = "<div class='item'><div class='inner'><img src='{0}'/><i class='Sicon-nocheck'></i></div>";
        //    //var otherEnd = "</div>";

        //    if (res.Code == CodeEnum.Success.GetValue())
        //    {
        //        if (res.Data != null && res.Data.Count > 0)
        //        {
        //            var list = res.Data;
        //            List<Dictionary<string, string>> ovList = new List<Dictionary<string, string>>();
        //            List<ApiCModel.ThirdCardInfo> cardList = new List<ApiCModel.ThirdCardInfo>();
        //            for (int i = 0; i < res.Data.Count; i++)
        //            {
        //                var ov = new Dictionary<string, string>();
        //                var cardNo = list[i].CardNO;
        //                var cardTitle = list[i].CardTitle;
        //                var cardPhoto = list[i].CardPhoto;
        //                var userName = list[i].UserName;
        //                var mobi = list[i].Mobile;

        //                cardList.Add(ModelConverter.ConvertObject<MallCardThirdCModel, ApiCModel.ThirdCardInfo>(list[i]));

        //                //if (!string.IsNullOrWhiteSpace(cardPhoto))
        //                //{
        //                //    cardPhoto = ImageUtility.GetPhotoByUrl(cardPhoto, 750, 0, PhotoResizeTypeEnum.WidthBase);
        //                //}
        //                ov.Add("RefID", list[i].RefID);
        //                ov.Add("CardNo", cardNo);
        //                ov.Add("UserName", userName);
        //                ov.Add("Mobile", mobi);
        //                ovList.Add(ov);

        //                //if (i == 0)
        //                //{
        //                //    if (!string.IsNullOrWhiteSpace(cardPhoto))
        //                //    {
        //                //        cardPhoto = cardPhoto.Substring(5);
        //                //    }
        //                //    sb.Append(string.Format(firstBegin, cardPhoto));
        //                //    //sb.Append(firstBegin);
        //                //    if (!string.IsNullOrWhiteSpace(cardNo))
        //                //    {
        //                //        sb.Append(string.Format(cardStr, cardTitle, cardNo));
        //                //    }
        //                //    sb.Append(firstEnd);
        //                //}
        //                //else
        //                //{
        //                //    sb.Append(string.Format(otherBegin, cardPhoto));
        //                //    if (!string.IsNullOrWhiteSpace(cardNo))
        //                //    {
        //                //        sb.Append(string.Format(cardStr, cardTitle, cardNo));
        //                //    }
        //                //    sb.Append(otherEnd);
        //                //}
        //            }
        //            //sb.Append("</div></div>");
        //            //result.Data.CardHtml = sb.ToString();
        //            result.Data.ThirdCardList = cardList;
        //            result.Data.OVList = JsonConvert.SerializeObject(ovList);
        //        }
        //    }
        //    else
        //    {
        //        result.Code = res.Code;
        //        result.Message = res.Message;
        //    }
        //    return result;
        //}
        #endregion

        #region 换卡
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.UserLoginCModelResponse> ChangeCard(ApiCModel.MallCardPostRequest request)
        {
            var businessSourceID = 0;
            int.TryParse(request.BusinessSourceID.ToString(), out businessSourceID);
            request.BusinessSourceID = businessSourceID;

            #region XSS处理
            request.OauthID = Mc.Web.Util.XSSHelper.XSSFilter(request.OauthID);
            request.BusinessSourceData = Mc.Web.Util.XSSHelper.XSSFilter(request.BusinessSourceData);
            #endregion

            ApiCModel.UserLoginCModelResponse result = new ApiCModel.UserLoginCModelResponse();

            //根据uid获取mobile
            var reqUser = new UserGetRequest()
            {
                MallID = request.MallID,
                UID = UID
            };
            var resUser = await Service.Client.APIClient.GetInstance.GetUserAsync(reqUser);
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }
            request.Mobile = resUser.Data.Mobile;

            if (string.IsNullOrEmpty(request.RefID))
            {
                result.Code = -1;
                result.Message = "请选择需要绑定的卡";
                return result;
            }
            var mallcard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = request.MallID, UserID = UID });
            if (mallcard != null && mallcard.Data != null)
            {
                if (mallcard.Data.RefID == request.RefID)
                {
                    result.Code = -1;
                    result.Message = "会员卡已存在";
                    return result;
                }
            }
            UnBindMallCardRequest req = new UnBindMallCardRequest()
            {
                MallID = request.MallID,
                UserID = UID,
            };

            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UnBindMallCardAsync(req);
            if (res.Code == CodeEnum.Success.GetValue() || res.Code == CodeEnum.MallCardIsNull.GetValue())
            {
                request.IsChangeCard = true;
                result = await _ModifyMallCard(request);
            }
            else
            {
                result.Code = res.Code;
                result.Message = res.Message;
            }

            return result;
        }
        #endregion

        #region 解绑会员卡
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.ResponseModel> UnBindMallCardAsync([FromBody] ApiCModel.UnBindMallCardRequest request)
        {
            ApiCModel.ResponseModel result = new ApiCModel.ResponseModel();
            UnBindMallCardRequest req = new UnBindMallCardRequest()
            {
                MallID = request.MallID,
                UserID = UID,
            };
            var res = await Service.Client.APIClient.GetInstance.UnBindMallCardAsync(req);
            if (res.Code == CodeEnum.Success.GetValue())
            {
                result = ModelConverter.ConvertObject<ResponseModel, ApiCModel.ResponseModel>(res);
            }
            else
            {
                result.Code = res.Code;
                res.Message = res.Message;
            }
            return result;
        }

        #endregion
        #endregion

        #region 登陆
        #region 登陆
        /// <summary>
        /// 登陆
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>  
        [HttpPost]
        [Intercept]
        public async Task<UserLoginCModelResponse> Login(UserLoginCModelRequest request)
        {
            return await _Login(request);
        }

        /// <summary>
        /// 登陆
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns> 
        private async Task<UserLoginCModelResponse> _Login(UserLoginCModelRequest request)
        {
            UserRiskControlUtil.InterceptLogin(request.MallID, request.Mobile, (int)request.SNSType);

            UserLoginCModelResponse response = new UserLoginCModelResponse();
            if (!string.IsNullOrWhiteSpace(request.Mobile))
            {
                request.Mobile = request.Mobile.Trim();
                //if (!MatchData.IsMobile(request.Mobile))
                //{
                //    response.Code = CodeEnum.UserPhoneIsError.GetValue();
                //    response.Message = CodeEnum.UserPhoneIsError.GetDesc();
                //    return response;
                //}
            }
            //如果登陆方式为密码登陆，，则判断密码的长度
            if (request.LoginType == LoginType.Password)
            {
                if (string.IsNullOrEmpty(request.Pwd))
                {
                    response.Code = CodeEnum.UserPwdIsNull.GetValue();
                    response.Message = CodeEnum.UserPwdIsNull.GetDesc();
                    return response;
                }
                if (request.Pwd.Length < 6 || request.Pwd.Length > 20)
                {
                    response.Code = CodeEnum.UserPwdExceedLength.GetValue();
                    response.Message = CodeEnum.UserPwdExceedLength.GetDesc();
                    return response;
                }
                response = await ClientUser.Service.Client.APIClient.GetInstance.LoginAsync(request);
                return response;
            }
            else if (request.LoginType == LoginType.VCode)
            {
                if (string.IsNullOrEmpty(request.VCode))
                {
                    response.Code = CodeEnum.UserCodeIsNull.GetValue();
                    response.Message = CodeEnum.UserCodeIsNull.GetDesc();
                    return response;
                }
                response = await ClientUser.Service.Client.APIClient.GetInstance.LoginAsync(request);
                return response;
                ////是否需要图形验证码
                //var resVC = await gvBusiness.CheckClient(request.MallID, request.Keyword, request.Scene, request.GraphicVCode, request.GraphicType);
                //if (resVC.Code != CodeEnum.Success.GetValue())
                //{
                //    response.Code = resVC.Code;
                //    response.Message = resVC.Message;
                //    return response;
                //}
            }
            else
            {
                #region { 2021-10-18 修复Login接口Mobile和OpenID同时登录会纠正Mobile对应的用户OpenID信息的漏洞 }

                // 2021-10-18 修复Login接口Mobile和OpenID同时登录会纠正Mobile对应的用户OpenID信息的漏洞：
                // 如果 SNSType是微信或者支付宝则根据OpenID登录，否则将OpenID置空单独使用手机号登录
                var loginResponse = await LoginBySnsTypeAsync(request);
                if (loginResponse != null && loginResponse.Code == CodeEnum.Success.GetValue())
                {
                    response.Code = loginResponse.Code;
                    response.Message = loginResponse.Message;
                    response.Data = loginResponse.Data;
                    return response;
                }
                else
                {
                    response.Code = CodeEnum.UserIsNullForLogin.GetValue();
                    response.Message = CodeEnum.UserIsNullForLogin.GetDesc();
                    return response;

                }
               /* if (string.IsNullOrWhiteSpace(request.Mobile))
                {
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = CodeEnum.ParamsError.GetDesc();
                    return response;
                }*/

                //request.OauthID = string.Empty;

                #endregion
            }
        }

        private static async Task<UserLoginCModelResponse> LoginBySnsTypeAsync(UserLoginCModelRequest request)
        {
            UserRiskControlUtil.InterceptLogin(request.MallID, request.Mobile, (int)request.SNSType);

            var response = new UserLoginCModelResponse();
            response.Code = CodeEnum.Fail.GetValue();
            if (string.IsNullOrWhiteSpace(request.OauthID))
            {
                return response;
            }

            if (request.SNSType == SNSType.AliPay)
            {
                var alipayRequest = new LoginAliPayMiniRequest()
                {
                    AccessToken = request.AuthToken,
                    LightUID = request.LightUID,
                    MallID = request.MallID,
                    MiniOpenID = request.OauthID
                };
                var alipayResponse = await ClientUser.Service.Client.APIClient.GetInstance.LoginAliPayMiniAsync(alipayRequest);
                if (alipayResponse.Code != CodeEnum.Success.GetValue())
                {
                    return response;
                }
                response.Code = alipayResponse.Code;
                response.Message = alipayResponse.Message;
                response.Data = new UserLoginCModel()
                {
                    MallID = alipayResponse.Data.MallID,
                    Mobile = alipayResponse.Data.Mobile,
                    ProjectType = alipayResponse.Data.ProjectType,
                    Token = alipayResponse.Data.Token,
                    UID = alipayResponse.Data.UserID
                };
                return response;
            }

            if (request.SNSType == SNSType.WeiXin)
            {
                var wxRequest = new WXLoginRequest()
                {
                    LightUID = request.LightUID,
                    MallID = request.MallID,
                    OauthID = request.OauthID,
                };
                var wxResponse = await ClientUser.Service.Client.APIClient.GetInstance.LoginWXAsync(wxRequest);
                if (wxResponse.Code != CodeEnum.Success.GetValue())
                {
                    return response;
                }
                response.Code = wxResponse.Code;
                response.Message = wxResponse.Message;
                response.Data = wxResponse.Data;
                return response;
            }

            return response;
        }

        #endregion

        #region 第三方登录
        /// <summary>
        /// 通过手机号或者UserID获取User
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Intercept]
        [UserRiskControl(2)]
        public async Task<UserLoginCModelResponse> LoginForThird(LoginForThirdRequest request)
        {
            //UserLoginCModelResponse result = new UserLoginCModelResponse();
            //result = await ClientUser.Service.Client.APIClient.GetInstance.LoginForThirdAsync(request);
            return await ClientUser.Service.Client.APIClient.GetInstance.LoginForThirdAsync(request);
        }
        #endregion

        #region 更换账号
        [HttpPost]
        //[CheckUserToken]
        public async Task<UserLoginCModelResponse> ChangeAcount(UserLoginCModelRequest request)
        {
            UserLoginCModelResponse result = new UserLoginCModelResponse();

            //是否支持切换账号
            var resMC = await mcRepo.GetAsync(x => x.MallID == request.MallID);
            if (resMC != null)
            {
                if (!resMC.IsChangeAccount)
                {
                    result.Code = CodeEnum.NotChangeAccount.GetValue();
                    result.Message = CodeEnum.NotChangeAccount.GetDesc();
                    return result;
                }
            }

            result = await _Login(request);
            return result;
        }
        #endregion

        #region 微信登录
        [HttpPost]
        public UserLoginCModelResponse LoginWX(long MallID = 0, string OpenID = null, string UnionID = null)
        {
            var checkRisk = InterceptUtil.Check(Request, MallID).Result;
            if (!checkRisk)
            {
                return new UserLoginCModelResponse()
                {
                    Code = -1,
                    Message= "接口已下线"
                };
            }

            UserLoginCModelResponse result = new UserLoginCModelResponse();
            WXLoginRequest request = new WXLoginRequest()
            {
                MallID = MallID,
                OauthID = OpenID
            };
            ////判断是否默认开卡
            //var resMCS = await _GetMallCardSetting(MallID);
            //if (resMCS.Code != CodeEnum.Success.GetValue())
            //{
            //    result.Code = resMCS.Code;
            //    result.Message = resMCS.Message;
            //    return result;
            //}
            //if (resMCS.Data.IsAutoOpenCard)//如果默认开卡，则注册并开卡
            //{
            //    var resUser = Service.Client.APIClient.GetInstance.LoginWX(request);
            //    if (resUser.Code != CodeEnum.Success.GetValue())
            //    {
            //        result.Code = resUser.Code;
            //        result.Message = resUser.Message;
            //        return result;
            //    }

            //    ApiCModel.MallCardPostRequest reqMC = new ContractModel.MallCardPostRequest()
            //    {
            //        MallID = MallID,
            //        OauthID = OpenID
            //    };
            //    var resMC = await _PostMallCard(reqMC);
            //    if (resMC.Code != CodeEnum.Success.GetValue())
            //    {
            //        result.Code = resMC.Code;
            //        result.Message = resMC.Message;
            //        return result;
            //    }
            //}
            ////否则，只注册user
            result = Service.Client.APIClient.GetInstance.LoginWX(request);

            //因为入参没有手机号，且执行过程也没有手机号，所以拦截登录只能后置，不是很完美，因为会实际产生登录记录
            if (result != null && result.Code == 1 && result.Data != null)
            {
                UserRiskControlUtil.InterceptLogin(result.Data.MallID, result.Data.Mobile, (int)SNSType.WeiXin);
            }
            

            return result;
        }
        #endregion

        /// <summary>
        /// 集团商场微信登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Intercept]
        public ResponseModel GroupLoginWX(GroupLoginWXRequest request)
        {
            return Service.Client.APIClient.GetInstance.GroupLoginWX(request);
        }

        #region 登陆时 检查手机号及验证码 CheckMobileAndGetCodeLogin
        /// <summary>
        /// 登陆时 检查手机号及验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<SendSMSCodeResponse> CheckMobileAndGetCodeLogin([FromBody] SendSMSCodeRequest request)
        {
            SendSMSCodeResponse result = new SendSMSCodeResponse();

            if (request.Mobile == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = CodeEnum.UserPhoneIsNull.GetValue();
                result.Message = CodeEnum.UserPhoneIsNull.GetDesc();
                return result;
            }

            //if (!MatchData.IsMobile(request.Mobile))
            //{
            //    result.Code = CodeEnum.UserPhoneIsError.GetValue();
            //    result.Message = CodeEnum.UserPhoneIsError.GetDesc();
            //    return result;
            //}


            //是否需要图形验证码
            var resVC = await gvBusiness.CheckClient(request.MallID, request.Keyword, request.Scene, request.GraphicVCode, request.GraphicType);
            if (resVC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resVC.Code;
                result.Message = resVC.Message;
                return result;
            }

            //var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            //if (mallconfig != null)
            //{
            //    if (mallconfig.IsRegVerifiCode)
            //    {
            //        //验证图形验证码
            //        Common.Service.ContractModel.CheckVCodeRequest checkvcoderequest = new Common.Service.ContractModel.CheckVCodeRequest()
            //        {
            //            Keyword = request.Keyword,
            //            MallID = request.MallID,
            //            Scene = request.Scene,
            //            Type = request.Type,
            //            VCode = request.VCode
            //        };
            //        var resVC = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.CheckVCodeCSAsync(checkvcoderequest);

            //        if (resVC.Code != 1)
            //        {
            //            result.Code = -1;
            //            result.Message = "图形验证码错误";
            //            return result;
            //        }
            //    }
            //}

            //验证手机号
            UserGetRequest reqMobile = new UserGetRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile
            };
            var resMobile = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(reqMobile);
            if (resMobile.Code != CodeEnum.Success.GetValue())
            {
                //如果登陆时，发现该用户不存在，则提示
                if (resMobile.Code == 311)
                {
                    result.Code = CodeEnum.UserMobileNotExist.GetValue();
                    result.Message = "请输入已绑定的手机号";
                    return result;
                }
                result.Code = resMobile.Code;
                result.Message = resMobile.Message;
                return result;
            }

            //验证短信验证码
            var resCode = await Service.Client.APIClient.GetInstance.SendSMSCodeAsync(request);
            if (resCode.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resCode.Code;
                result.Message = resCode.Message;
                return result;
            }
            return result;
        }
        #endregion
        #endregion

        #region 设置密码
        /// <summary>
        /// 设置密码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.ClientUser.Service.ContractModel.ChangeUserPwdResponse> ResetPassword([FromBody] ChangeUserPwdRequest request)
        {
            ChangeUserPwdResponse response = new ChangeUserPwdResponse();
            #region XSS处理
            request.VCode = Mc.Web.Util.XSSHelper.XSSFilter(request.VCode);
            #endregion

            response = await ClientUser.Service.Client.APIClient.GetInstance.UpdateUserPwdAsync(request);
            return response;

        }
        #endregion

        #region 绑定手机号
        /// <summary>
        /// 绑定手机号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Intercept]
        public async Task<ApiCModel.BindMobileResponse> CheckAndBindMobile(ApiCModel.BindMobileRequest request)
        {
            #region XSS处理
            request.OauthID = Mc.Web.Util.XSSHelper.XSSFilter(request.OauthID);
            #endregion

            ApiCModel.BindMobileResponse result = new ApiCModel.BindMobileResponse();
            result.Data = new ApiCModel.BindMobileCModel();
            //验证参数|| !MatchData.IsMobile(request.Mobile)
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.Mobile) || string.IsNullOrWhiteSpace(request.OauthID))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            ////是否需要图形验证码
            //var resVC = await gvBusiness.CheckService(request.MallID, request.Keyword, request.Scene, request.GraphicType, request.GraphicVCode);
            //if (resVC.Code != CodeEnum.Success.GetValue())
            //{
            //    result.Code = resVC.Code;
            //    result.Message = resVC.Message;
            //    return result;
            //}

            //验证 手机验证码
            VerSMSCodeRequest reqCode = new VerSMSCodeRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                VCode = request.VCode,
                OauthID = request.OauthID,
                SMSType = SMSType.BindMobile
            };
            var resCode = await _CheckCode(reqCode);
            if (resCode.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resCode.Code;
                result.Message = resCode.Message;
                return result;
            }

            //验证手机号是否存在
            CheckUserByMobileCModelRequest reqUser = new CheckUserByMobileCModelRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                SNSType = request.SNSType
            };
            var resUser = await _CheckUserByMobile(reqUser);
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }
            result.Data.IsBindISV = resUser.Data.IsBindISV;
            result.Data.IsMobileHas = resUser.Data.IsMobileHas;

            if (result.Data.IsMobileHas)//如果手机号存在，判断手机号是否绑定微信
            {
                if (result.Data.IsBindISV)//如果已经绑定微信
                {
                    result.Code = CodeEnum.UserMobileIsBindWX.GetValue();
                    result.Message = CodeEnum.UserMobileIsBindWX.GetDesc();
                    return result;
                }
                else//如果未绑定微信
                {
                    result.Code = CodeEnum.UserMobileIsBindUser.GetValue();
                    result.Message = CodeEnum.UserMobileIsBindUser.GetDesc();
                    return result;
                }
            }
            else//如果手机号不存在，则绑定手机号
            {
                var resBind = await _BindMobile(request.MallID, request.Mobile, request.OauthID, request.SNSType);
                if (resBind.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resBind.Code;
                    result.Message = resBind.Message;
                    return result;
                }
                result.Data.IsBindSucess = true;
            }

            return result;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<ApiCModel.BindMobileResponse> CheckAndBindMobileV2(ApiCModel.BindMobileRequestV2 request)
        {
            ApiCModel.BindMobileResponse result = new ApiCModel.BindMobileResponse();
            result.Data = new ApiCModel.BindMobileCModel();
            //验证参数|| !MatchData.IsMobile(request.Mobile)
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //验证 手机验证码
            VerSMSCodeRequest reqCode = new VerSMSCodeRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                VCode = request.VCode,
                SMSType = SMSType.BindMobile
            };
            var resCode = await _CheckCode(reqCode);
            if (resCode.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resCode.Code;
                result.Message = resCode.Message;
                return result;
            }

            //验证手机号是否存在
            CheckUserByMobileCModelRequest reqUser = new CheckUserByMobileCModelRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                SNSType = request.SNSType
            };
            var resUser = await _CheckUserByMobile(reqUser);
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }
            result.Data.IsBindISV = resUser.Data.IsBindISV;
            result.Data.IsMobileHas = resUser.Data.IsMobileHas;
            result.Data.Mobile = request.Mobile;

            if (result.Data.IsMobileHas)//如果手机号存在，判断手机号是否绑定微信
            {
                //直接返回314
                result.Code = CodeEnum.UserPhoneIsRegistered.GetValue();
                result.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                return result;
                /*if (result.Data.IsBindISV)//如果已经绑定微信
                {
                    result.Code = CodeEnum.UserMobileIsBindWX.GetValue();
                    result.Message = CodeEnum.UserMobileIsBindWX.GetDesc();
                    return result;
                }
                else//如果未绑定微信
                {
                    result.Code = CodeEnum.UserMobileIsBindUser.GetValue();
                    result.Message = CodeEnum.UserMobileIsBindUser.GetDesc();
                    return result;
                }*/
            }
            else//如果手机号不存在，则绑定手机号
            {
                var resBind = await _BindMobileV2(request.MallID, request.Mobile, UID);
                if (resBind.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resBind.Code;
                    result.Message = resBind.Message;
                    return result;
                }
                result.Data.IsBindSucess = true;

                #region 获取用户昵称
                UserGetRequest reqGetUser = new UserGetRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile
                };
                UserGetResponse resGetUser = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUser(reqGetUser);
                if (resGetUser.Code == CodeEnum.Success.GetValue())
                {
                    result.Data.NickName = resGetUser.Data.NickName;
                }
                #endregion
            }

            return result;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<ApiCModel.BindMobileResponse> CheckAndBindMobileV2_Encrypt(ApiCModel.BindMobileRequestV2 request)
        {
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = RSAUtraUtil.Decrypt_AES(request.Mobile);
            }

            var res = await CheckAndBindMobileV2(request);
            if (res != null && res.Data != null)
            {
                if (!string.IsNullOrEmpty(res.Data.Mobile))
                {
                    res.Data.Mobile = RSAUtraUtil.Encrypt_AES(res.Data.Mobile);
                }
            }

            return res;
        }

        [HttpPost]
        [Intercept]
        public async Task<ResponseModel> BindMobile(UserBindMobileRequest request)
        {
            #region XSS处理
            request.OauthID = Mc.Web.Util.XSSHelper.XSSFilter(request.OauthID);
            #endregion
            return await _BindMobile(request.MallID, request.Mobile, request.OauthID, request.SNSType);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<ApiCModel.BindMobileResponse> BindMobileV2(ApiCModel.UserBindMobileRequestV2 request)
        {
            ApiCModel.BindMobileResponse result = new ApiCModel.BindMobileResponse();
            result.Data = new ApiCModel.BindMobileCModel();

            //验证参数|| !MatchData.IsMobile(mobile) 
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.EncryptedData) || string.IsNullOrWhiteSpace(request.Iv) || string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.MiniAppID))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            OPService.Enum.PlatForm platForm = 0;
            if (request.SNSType == SNSType.WeiXin || request.SNSType == SNSType.WeChatMiniProgram)
            {
                platForm = OPService.Enum.PlatForm.WeiXin;
            }
            else if (request.SNSType == SNSType.AliPay)
            {
                platForm = OPService.Enum.PlatForm.Ali;
            }
            else if (request.SNSType == SNSType.Yunshanfu)
            {
                platForm = OPService.Enum.PlatForm.YunShanFu;
            }

            #region 获取手机号

            var phoneNunberAuthorRequest = new OpenServiceModel.WxMini.PhoneNunberAuthorRequest()
            {
                Code = request.Code,
                AppID = request.MiniAppID,
                EncryptedData = request.EncryptedData,
                Iv = request.Iv,
                MallID=request.MallID,
                PlatForm=platForm
            };

            var getPhoneNumberRes=await Mc.OPService.Client.APIClient.GetInstance.GetPhoneNumberExtAsync(phoneNunberAuthorRequest);
            if(getPhoneNumberRes.Code != Mc.OPService.Code.CodeEnum.Success)
            {
                result.Code = getPhoneNumberRes.Code.GetValue();
                result.Message = getPhoneNumberRes.Message;
                return result;
            }
            if (getPhoneNumberRes.Data == null)
            {
                result.Code = CodeEnum.DataIsNull.GetValue();
                result.Message = "手机号获取失败，请重试";
                return result;
            }
            var needWithCode = !getPhoneNumberRes.Data.CountryCode.Equals("86");
            var mobileWithoutCode = getPhoneNumberRes.Data.PurePhoneNumber;
            var mobile = mobileWithoutCode;
            if (needWithCode)
            {
                mobile = getPhoneNumberRes.Data.CountryCode + "-" + mobileWithoutCode;
            }
            #endregion
            result.Data.Mobile = mobile;

            var resBind= await _BindMobileV2(request.MallID, mobile, UID);
            if (resBind.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resBind.Code;
                result.Message = resBind.Message;
                return result;
            }
            result.Data.IsBindSucess = true;

            #region 获取用户昵称
            UserGetRequest reqGetUser = new UserGetRequest()
            {
                MallID = request.MallID,
                Mobile = mobile
            };
            UserGetResponse resGetUser = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUser(reqGetUser);
            if (resGetUser.Code == CodeEnum.Success.GetValue())
            {
                result.Data.NickName = resGetUser.Data.NickName;
            }
            #endregion

            return result;

        }

        [HttpPost]
        [CheckUserToken]
        public async Task<ApiCModel.BindMobileResponse> BindMobileV2_Encrypt(ApiCModel.UserBindMobileRequestV2 request) {
            var res = await BindMobileV2(request);
            if (res != null && res.Data != null)
            {
                if (!string.IsNullOrEmpty(res.Data.Mobile))
                {
                    res.Data.Mobile = RSAUtraUtil.Encrypt_AES(res.Data.Mobile);
                }
            }

            return res;
        }

        /// <summary>
        /// 绑定手机号
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <param name="oauthID"></param>
        /// <returns></returns>
        private async Task<ResponseModel> _BindMobile(long mallID, string mobile, string oauthID, SNSType snsType)
        {
            ResponseModel result = new ResponseModel();
            //验证参数|| !MatchData.IsMobile(mobile) 
            if (mallID <= 0 || string.IsNullOrWhiteSpace(mobile) || string.IsNullOrWhiteSpace(oauthID))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            //用户绑定手机号
            UserBindMobileRequest reqBind = new UserBindMobileRequest()
            {
                MallID = mallID,
                Mobile = mobile,
                OauthID = oauthID,
                SNSType = snsType
            };
            var resBind = await Service.Client.APIClient.GetInstance.UserBindMobileAsync(reqBind);
            if (resBind.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resBind.Code;
                result.Message = resBind.Message;
                return result;
            }
            return result;
        }


        private async Task<ResponseModel> _BindMobileV2(long mallID, string mobile, long userId)
        {
            ResponseModel result = new ResponseModel();
            //验证参数|| !MatchData.IsMobile(mobile) 
            if (mallID <= 0 || string.IsNullOrWhiteSpace(mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            //用户绑定手机号
            UserBindMobileRequest reqBind = new UserBindMobileRequest()
            {
                MallID = mallID,
                Mobile = mobile,
                UID= userId
            };
            var resBind = await Service.Client.APIClient.GetInstance.UserBindMobileAsync(reqBind);
            if (resBind.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resBind.Code;
                result.Message = resBind.Message;
                return result;
            }
            return result;
        }
        #endregion

        #region 合并用户
        [HttpPost]
        [Intercept]
        public async Task<ApiCModel.UserMergeWXResponse> MergeWX(UserMergeRequest request)
        {
            #region XSS处理
            request.OauthID = Mc.Web.Util.XSSHelper.XSSFilter(request.OauthID);
            #endregion

            ApiCModel.UserMergeWXResponse result = new ApiCModel.UserMergeWXResponse();
            result.Data = new ContractModel.UserMergeWXCModel();
            //验证参数 || !MatchData.IsMobile(request.Mobile)
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            //合并用户
            /*var resMerge = await Service.Client.APIClient.GetInstance.UserMergeAsync(request);
            if (resMerge.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMerge.Code;
                result.Message = resMerge.Message;
                return result;
            }
            result.Data.MergeUserHasMallCard = resMerge.Data.MergeUserHasMallCard;*/

            //获取用户token
            var resLogin = LoginWX(request.MallID, request.OauthID);
            if (resLogin.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resLogin.Code;
                result.Message = resLogin.Message;
                return result;
            }
            result.Data.UID = resLogin.Data.UID;
            result.Data.Token = resLogin.Data.Token;
            result.Data.ProjectType = resLogin.Data.ProjectType;

            return result;
        }
        #endregion

        #region 会员
        #region 获取会员
        /// <summary>
        /// 获取会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ApiCModel.UserGetResponse> GetUser([FromBody] UserGetRequest request)
        {
            return await userBusiness.Get(request.MallID, request.Mobile, UID);
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<ApiCModel.UserGetResponse> GetUser_Encrypt([FromBody] UserGetRequest request)
        {
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = RSAUtraUtil.Decrypt_AES(request.Mobile);
            }

            var res = await userBusiness.Get(request.MallID, request.Mobile, UID);
            if (res != null && res.Data != null)
            {
                if (!string.IsNullOrEmpty(res.Data.Mobile))
                {
                    res.Data.Mobile = RSAUtraUtil.Encrypt_AES(res.Data.Mobile);
                }
            }

            return res;

        }

        /// <summary>
        /// 根据手机号 获取会员
        /// </summary>
        /// <param name="request">Mobile</param>
        /// <returns></returns>
        [HttpPost]
        [Intercept]
        public async Task<ApiCModel.UserGetResponse> GetUserByMobile(UserGetRequest request)
        {
            return await userBusiness.Get(request.MallID, request.Mobile);
        }

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<UserGetResponse> GetUserInfo(UserGetRequest request)
        {
            var result = new UserGetResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.UID = UID;

            result = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(request);
            return result;
        }

        #endregion

        #region 账户设置展示 GetUserAndMallcardSetting
        /// <summary>
        /// 账户设置展示
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ApiCModel.InfoGetResponse> GetUserAndMallcardSetting(UserGetRequest request)
        {
            ApiCModel.InfoGetResponse result = new ApiCModel.InfoGetResponse();
            result.Data = new ApiCModel.InfoCModel();
            request.UID = UID;
            //验证参数
            if (request.MallID <= 0 || request.UID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            //获取用户信息
            var resUser = await userBusiness.Get(mallID: request.MallID, uID: UID);
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }
            result.Data.Avatar = resUser.Data.Avatar;
            result.Data.NickName = resUser.Data.NickName;
            result.Data.Mobile = string.IsNullOrEmpty(resUser.Data.Mobile) ? "" : (resUser.Data.Mobile.Length > 8 ? resUser.Data.Mobile.Substring(0, 3) + "***"
+ resUser.Data.Mobile.Substring(resUser.Data.Mobile.Length - 4) : resUser.Data.Mobile);//resUser.Data.Mobile;

            //获取 会员卡配置信息
            var resMCS = await mcsBusiness.Get(request.MallID);
            if (resMCS.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMCS.Code;
                result.Message = resMCS.Message;
                return result;
            }
            result.Data.IsThirdCRM = resMCS.Data.IsThirdCRM;
            result.Data.IsHasPwd = resMCS.Data.HaveAppPassword;
            result.Data.IsWXCreatUser = resMCS.Data.IsWXCreatUser;

            //获取商场配置信息
            var resMC = await mcRepo.GetAsync(x => x.MallID == request.MallID);
            if (resMC != null)
            {
                result.Data.IsAllowChangeMobile = resMC.IsAllowChangeMobile;
                result.Data.IsChangeAccount = resMC.IsChangeAccount;
            }

            return result;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<ApiCModel.InfoGetResponse> GetUserAndMallcardSetting_Encrypt(UserGetRequest request)
        {
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = RSAUtraUtil.Decrypt_AES(request.Mobile);
            }

            var res = await GetUserAndMallcardSetting(request);
            if (res != null && res.Data != null)
            {
                if (!string.IsNullOrEmpty(res.Data.Mobile))
                {
                    res.Data.Mobile = RSAUtraUtil.Encrypt_AES(res.Data.Mobile);
                }
            }

            return res;

        }
        #endregion

        /// <summary>
        /// 添加会员信息 并且登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// long mallID, string mobile, string openid, SNSType snsType = SNSType.AliPay, DataSource ds = DataSource.Web
        [HttpPost]
        public async Task<UserLoginCModelResponse> AddUserAndLogin(UserPostRequestV2 request)
        {
            var checkRisk =await InterceptUtil.Check(Request, request.UserPostCModel.MallID);
            if (!checkRisk)
            {
                return new UserLoginCModelResponse()
                {
                    Code = -1,
                    Message = "接口已下线"
                };
            }

            //注册拦截
            UserRiskControlUtil.InterceptLogin(request.UserPostCModel.MallID, request.UserPostCModel.Mobile, (int)request.UserPostCModel.SNSType);

            UserLoginCModelResponse result = new UserLoginCModelResponse();

            //UserPostRequestV2 reqPUser = new UserPostRequestV2()
            //{
            //    UserPostCModel = new UserPostCModel()
            //    {
            //        MallID = mallID,
            //        Mobile = mobile,
            //        OpenID = Mc.Web.Util.XSSHelper.XSSFilter(openid),
            //        SNSType = snsType,
            //        DataSource = ds
            //    }
            //};
            request.UserPostCModel.IP = base.IP;
            var resPUser = await Service.Client.APIClient.GetInstance.PostUserAsync(request);
            if (resPUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resPUser.Code;
                result.Message = resPUser.Message;
                return result;
            }

            UserLoginCModelRequest reqUserLogin = new UserLoginCModelRequest()
            {
                MallID = request.UserPostCModel.MallID,
                Mobile = request.UserPostCModel.Mobile,
                LoginType = LoginType.Other,
                SNSType = request.UserPostCModel.SNSType
            };
            result = await _Login(reqUserLogin);
            return result;
        }

        /// <summary>
        /// 添加会员信息 并且登录(仅支持AuthCode)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserLoginCModelResponse> AddUserAndLoginV2(UserPostRequestAuthCode request)
        {
            UserLoginCModelResponse result = new UserLoginCModelResponse();
            if (request==null || request.UserPostCModel==null || string.IsNullOrEmpty(request.UserPostCModel.AuthCode))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #region 根据authCode获取openid

            OPService.Enum.PlatForm platForm= 0;
            if(request.UserPostCModel.SNSType==SNSType.WeiXin|| request.UserPostCModel.SNSType == SNSType.WeChatMiniProgram)
            {
                platForm = OPService.Enum.PlatForm.WeiXin;
            }
            else if (request.UserPostCModel.SNSType == SNSType.AliPay)
            {
                platForm = OPService.Enum.PlatForm.Ali;
            }
            else if (request.UserPostCModel.SNSType == SNSType.Yunshanfu)
            {
                platForm = OPService.Enum.PlatForm.YunShanFu;
            }
           
            OpenServiceModel.UserTokenPostRequest reqToken = new OpenServiceModel.UserTokenPostRequest()
            {
                MallID = request.UserPostCModel.MallID,
                PlatForm = platForm,
                code = request.UserPostCModel.AuthCode,
            };
            var resToken = Mc.OPService.Client.APIClient.GetInstance.GetUserToken(reqToken);

            //根据access_token 获取用户信息
            if (resToken.Code != Mc.OPService.Code.CodeEnum.Success)
            {
                result.Code = resToken.Code.GetValue();
                result.Message = resToken.Message;
                return result;
            }
            if (resToken.Data == null)
            {
                result.Code = CodeEnum.DataIsNull.GetValue();
                result.Message = "用户信息异常，请重试";
                return result;
            }

            #endregion 

            UserPostRequestV2 _request = ModelConverter.ConvertObject<UserPostRequestAuthCode, UserPostRequestV2>(request);

            //注册拦截
            UserRiskControlUtil.InterceptLogin(_request.UserPostCModel.MallID, _request.UserPostCModel.Mobile, (int)_request.UserPostCModel.SNSType);

            _request.UserPostCModel.OpenID = resToken.Data.openid;
            _request.UserPostCModel.IP = base.IP;
            var resPUser = await Service.Client.APIClient.GetInstance.PostUserAsync(_request);
            if (resPUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resPUser.Code;
                result.Message = resPUser.Message;
                return result;
            }

            UserLoginCModelRequest reqUserLogin = new UserLoginCModelRequest()
            {
                MallID = _request.UserPostCModel.MallID,
                Mobile = _request.UserPostCModel.Mobile,
                LoginType = LoginType.Other,
                SNSType = _request.UserPostCModel.SNSType
            };
            result = await _Login(reqUserLogin);
            return result;
        }

        #region 修改会员信息
        /// <summary>
        /// 修改会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        [UserRiskControl(1)]
        public async Task<ResponseModel> PostUser(ApiCModel.UserInfoPostRequest request)
        {
            ResponseModel result = new ResponseModel();

            var reqUser = new UserGetRequest()
            {
                MallID = request.MallID,
                UID = UID
            };
            var resUser = await Service.Client.APIClient.GetInstance.GetUserAsync(reqUser);
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }

            //验证数据的真实性。
            result = await _CheckMallCardDataForMemberCard(request.mcSetting, request.MallID, resUser.Data);
            if (result.Code != CodeEnum.Success.GetValue())
            {
                return result;
            }

            UserPostRequestV2 reqPUser = new UserPostRequestV2()
            {
                UserPostCModel = new UserPostCModel()
                {
                    ID = UID,
                    MallID = request.MallID,
                    Mobile = resUser.Data.Mobile,
                    NickName = Mc.Web.Util.XSSHelper.XSSFilter(request.NickName),
                    Avatar = Mc.Web.Util.XSSHelper.XSSFilter(request.Avatar),
                    OpenID = Mc.Web.Util.XSSHelper.XSSFilter(request.OauthID),
                    NewPwd = request.NewPwd,
                    OldPwd = request.OldPwd,
                    IP = IP,
                    SNSType = request.SNSType
                },
                UserInfo = request.mcSetting
            };
            return await Service.Client.APIClient.GetInstance.PostUserAsync(reqPUser);

            //
            //完善资料
            //UserPostRequest userCM = new UserPostRequest();
            //if (!string.IsNullOrWhiteSpace(reqUser.UserInfo))
            //{
            //    try
            //    {
            //        userCM = JsonConvert.DeserializeObject<UserPostRequest>(reqUser.UserInfo);
            //    }
            //    catch
            //    {
            //        result.Code = CodeEnum.ParamsError.GetValue();
            //        result.Message = CodeEnum.ParamsError.GetDesc();
            //        return result;
            //    }
            //}
            ////业务爱好
            //List<Hobby> hobbyList = new List<Hobby>();
            //if (!string.IsNullOrWhiteSpace(userCM.HobbyList))
            //{
            //    string[] arrHobby = userCM.HobbyList.Split(',');
            //    for (int i = 0; i < arrHobby.Length; i++)
            //    {
            //        hobbyList.Add((Hobby)Convert.ToInt32(arrHobby[i].ToString()));
            //    }
            //}
            ////关注信息
            //List<FocusInfo> focusList = new List<FocusInfo>();
            //if (!string.IsNullOrWhiteSpace(userCM.FocusInfoList))
            //{
            //    string[] arrFocus = userCM.FocusInfoList.Split(',');
            //    for (int i = 0; i < arrFocus.Length; i++)
            //    {
            //        focusList.Add((FocusInfo)Convert.ToInt32(arrFocus[i].ToString()));
            //    }
            //}
            ////接收信息方式
            //List<AcceptInfoType> aitList = new List<AcceptInfoType>();
            //if (!string.IsNullOrWhiteSpace(userCM.AcceptInfoTypeList))
            //{
            //    string[] arrAIT = userCM.AcceptInfoTypeList.Split(',');
            //    for (int i = 0; i < arrAIT.Length; i++)
            //    {
            //        aitList.Add((AcceptInfoType)Convert.ToInt32(arrAIT[i]));
            //    }
            //}
            ////购物喜好
            //List<ShoppingInterest> shoppingList = new List<ShoppingInterest>();
            //if (!string.IsNullOrWhiteSpace(userCM.ShoppingInterestList))
            //{
            //    string[] arrShopping = userCM.ShoppingInterestList.Split(',');
            //    for (int i = 0; i < arrShopping.Length; i++)
            //    {
            //        shoppingList.Add((ShoppingInterest)Convert.ToInt32(arrShopping[i]));
            //    }
            //}
            ////活动喜好
            //List<ActiveInterest> activeList = new List<ActiveInterest>();
            //if (!string.IsNullOrWhiteSpace(userCM.ActiveInterestList))
            //{
            //    string[] arrActive = userCM.ActiveInterestList.Split(',');
            //    for (int i = 0; i < arrActive.Length; i++)
            //    {
            //        activeList.Add((ActiveInterest)Convert.ToInt32(arrActive[i]));
            //    }
            //}

            //UserGetRequest reqUser = new UserGetRequest()
            //{
            //    MallID = request.MallID,
            //    UID = UID,
            //};
            //var resUser = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(reqUser);
            //UserCModel user = null;
            //if (resUser.Code != CodeEnum.Success.GetValue() || resUser.Data == null)
            //{
            //    result.Code = CodeEnum.DataIsNull.GetValue();
            //    result.Message = CodeEnum.DataIsNull.GetDesc();
            //    return result;
            //}
            //user = resUser.Data;

            //UserPostRequest req = new UserPostRequest()
            //{
            //    UserCModel = new UserCModel()
            //    {
            //        MallID = request.MallID,
            //        Mobile = request.Mobile ?? user.Mobile,
            //        Province = Mc.Web.Util.XSSHelper.XSSFilter(userCM.Province) ?? user.Province,
            //        City = Mc.Web.Util.XSSHelper.XSSFilter(userCM.City) ?? user.City,
            //        Districts = Mc.Web.Util.XSSHelper.XSSFilter(userCM.Districts) ?? user.Districts,
            //        ProvinceID = userCM.ProvinceID >= 0 ? userCM.ProvinceID : user.ProvinceID,
            //        CityID = userCM.CityID >= 0 ? userCM.CityID : user.CityID,
            //        DistrictsID = userCM.DistrictsID >= 0 ? userCM.DistrictsID : user.DistrictsID,
            //        Address = Mc.Web.Util.XSSHelper.XSSFilter(userCM.Address) ?? user.Address,
            //        AcceptInfoTypeList = aitList ?? user.AcceptInfoTypeList,
            //        ActiveInterestList = activeList ?? user.ActiveInterestList,
            //        Age = userCM.Age ?? user.Age,
            //        Avatar = request.Avatar ?? user.Avatar,
            //        ChildrenCount = userCM.ChildrenCount >= 0 ? userCM.ChildrenCount : user.ChildrenCount,
            //        Conveyance = userCM.Conveyance >= 0 ? userCM.Conveyance : user.Conveyance,
            //        Education = userCM.Education >= 0 ? userCM.Education : user.Education,
            //        Email = Mc.Web.Util.XSSHelper.XSSFilter(userCM.Email) ?? user.Email,
            //        FocusInfoList = focusList ?? user.FocusInfoList,
            //        HasChildren = userCM.HasChildren >= 0 ? userCM.HasChildren : user.HasChildren,
            //        HobbyList = hobbyList ?? user.HobbyList,
            //        Income = userCM.Income >= 0 ? userCM.Income : user.Income,
            //        InviteCode = userCM.InviteCode ?? user.InviteCode,
            //        ShoppingInterestList = shoppingList ?? user.ShoppingInterestList,
            //        Reference = userCM.Reference ?? user.Reference,
            //        Marital = userCM.Marital >= 0 ? userCM.Marital : user.Marital,
            //        ThirdCardNo = userCM.ThirdCardNo ?? user.ThirdCardNo,
            //        Wechat = Mc.Web.Util.XSSHelper.XSSFilter(userCM.Wechat) ?? user.Wechat,
            //        Remark1 = Mc.Web.Util.XSSHelper.XSSFilter(userCM.Remark1) ?? user.Remark1,
            //        Remark2 = Mc.Web.Util.XSSHelper.XSSFilter(userCM.Remark2) ?? user.Remark2,
            //        Remark3 = Mc.Web.Util.XSSHelper.XSSFilter(userCM.Remark3) ?? user.Remark3,
            //        Birthday = userCM.Birthday ?? user.Birthday,
            //        Gender = userCM.Gender >= 0 ? userCM.Gender : user.Gender,
            //        IDNum = Mc.Web.Util.XSSHelper.XSSFilter(userCM.IDNum) ?? user.IDNum,
            //        Business = Mc.Web.Util.XSSHelper.XSSFilter(userCM.Business) ?? user.Business,
            //        UserName = Mc.Web.Util.XSSHelper.XSSFilter(userCM.UserName) ?? user.UserName,
            //        NickName = user.NickName,
            //        CarNO = Mc.Web.Util.XSSHelper.XSSFilter(userCM.CarNO) ?? user.CarNO,
            //        IsPostal = Mc.Web.Util.XSSHelper.XSSFilter(userCM.IsPostal) == "1",
            //        ID = UID,
            //    }
            //};

            //return await Service.Client.APIClient.GetInstance.PostUserAsync(req);
        }

        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel> PostUser_Encrypt(ApiCModel.UserInfoPostRequest request)
        {
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = RSAUtraUtil.Decrypt_AES(request.Mobile);
            }
            if (!string.IsNullOrEmpty(request.mcSetting))
            {
                request.mcSetting = RSAUtraUtil.Decrypt_AES(request.mcSetting);
            }

            UserRiskControlUtil.InterceptRegister(request.MallID, request.Mobile, request.SNSType.GetValue());//注册黑名单拦截

            return await PostUser(request);
        }

        #region 修改会员信息
        [CheckUserToken]
        [HttpPost]
        [UserRiskControl(1)]
        public async Task<ResponseModel> UpdateUser([FromBody] ApiCModel.UserPostRequest request)
        {
            #region XSS处理
            // NickName 由 [SanitizeHtml] + SanitizeHtmlFilter 拒收非法内容，不再静默 Filter
            request.Address = Mc.Web.Util.XSSHelper.XSSFilter(request.Address);
            request.Avatar = Mc.Web.Util.XSSHelper.XSSFilter(request.Avatar);
            request.IDNum = Mc.Web.Util.XSSHelper.XSSFilter(request.IDNum);
            request.Name = Mc.Web.Util.XSSHelper.XSSFilter(request.Name);
            request.OpenID = Mc.Web.Util.XSSHelper.XSSFilter(request.OpenID);
            #endregion

            ResponseModel result = new ResponseModel();

            //获取用户信息
            UserGetRequest reqUser = new UserGetRequest()
            {
                MallID = request.MallID,
                UID = UID
            };
            UserGetResponse resUser = await Service.Client.APIClient.GetInstance.GetUserAsync(reqUser);
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }

            if (!string.IsNullOrWhiteSpace(request.Avatar))
            {
                resUser.Data.Avatar = request.Avatar;
            }
            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                resUser.Data.Name = request.Name;
            }
            if (!string.IsNullOrWhiteSpace(request.NickName))
            {
                resUser.Data.NickName = request.NickName;
            }
            //if (request.Gender > 0)
            //{
            //    resUser.Data.Gender = (GenderType)request.Gender;
            //}
            if (!string.IsNullOrWhiteSpace(request.OldPwd))
            {
                resUser.Data.OldPwd = request.OldPwd;
            }
            if (!string.IsNullOrWhiteSpace(request.NewPwd))
            {
                resUser.Data.NewPwd = request.NewPwd;
            }

            //修改用户信息
            UserPostRequestV2 requestUser = new UserPostRequestV2();
            requestUser.UserPostCModel = ModelConverter.ConvertObject<UserCModel, UserPostCModel>(resUser.Data);
            requestUser.UserPostCModel.IP = IP;
            result = await Service.Client.APIClient.GetInstance.PostUserAsync(requestUser);
            return result;
        }
        #endregion

        #region 修改密码
        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ChangeUserPwdResponse> UpdateUserPwd(ChangeUserPwdRequest request)
        {
            ChangeUserPwdResponse result = new ChangeUserPwdResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.UserID = UID;

            //if (!request.NotGraphicVCode)//是否不需要图形验证码
            //{
            //    //是否需要图形验证码
            //    var resVC = await gvBusiness.CheckService(request.MallID, request.Keyword, request.Scene, request.GraphicType, request.GraphicVCode);
            //    if (resVC.Code != CodeEnum.Success.GetValue())
            //    {
            //        result.Code = resVC.Code;
            //        result.Message = resVC.Message;
            //        return result;
            //    }
            //}

            result = await Service.Client.APIClient.GetInstance.UpdateUserPwdAsync(request);
            return result;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<ChangeUserPwdResponse> UpdateUserPwd_Encrypt(ChangeUserPwdRequest request)
        {
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = RSAUtraUtil.Decrypt_AES(request.Mobile);
            }
            var res = await UpdateUserPwd(request);
            return res;
        }

        /// <summary>
        /// 忘记密码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ChangeUserPwdResponse> UpdateUserPwdForForget(ChangeUserPwdRequest request)
        {
            ChangeUserPwdResponse result = new ChangeUserPwdResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            ////是否需要图形验证码
            //var resVC = await gvBusiness.CheckService(request.MallID, request.Keyword, request.Scene, request.GraphicType, request.GraphicVCode);
            //if (resVC.Code != CodeEnum.Success.GetValue())
            //{
            //    result.Code = resVC.Code;
            //    result.Message = resVC.Message;
            //    return result;
            //}

            //验证短信验证码
            VerSMSCodeRequest reqSMSCode = new VerSMSCodeRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                SMSType = SMSType.ChangePwd,
                VCode = request.VCode
            };
            var resCC = await _CheckCode(reqSMSCode);
            if (resCC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resCC.Code;
                result.Message = resCC.Message;
                return result;
            }

            result = await Service.Client.APIClient.GetInstance.UpdateUserPwdAsync(request);
            return result;
        }
        #endregion

        #endregion
        #endregion

        #region 获取会员卡
        [CheckUserToken]
        [HttpPost]
        public async Task<MallCardGetResponse> GetMallCard([FromBody] MallCardGetRequest request)
        {
            request.UserID = UID;
            return await Service.Client.APIClient.GetInstance.GetMallCardAsync(request);
        }
        [CheckUserToken]
        [HttpPost]
        public async Task<MallCardGetResponse> GetMallCard_Encrypt([FromBody] MallCardGetRequest request)
        {
            request.UserID = UID;
            var res = await Service.Client.APIClient.GetInstance.GetMallCardAsync(request);

            if (res != null && res.Data != null)
            {
                if (!string.IsNullOrEmpty(res.Data.Mobile))
                {
                    res.Data.Mobile = RSAUtraUtil.Encrypt_AES(res.Data.Mobile);
                }
                if (!string.IsNullOrEmpty(res.Data.UserName))
                {
                    res.Data.UserName = RSAUtraUtil.Encrypt_AES(res.Data.UserName);
                }
            }

            return res;
        }

        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.MallCardGetResponse> GetMallCardForMember(MallCardGetRequest request)
        {
            ApiCModel.MallCardGetResponse result = new ApiCModel.MallCardGetResponse();
            request.UserID = UID;

            //根据uid获取会员卡信息
            ApiCModel.MallCardGetRequest reqMC = new ApiCModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = UID,
            };
            var resMC = await _GetMallCard(reqMC);
            if (resMC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMC.Code;
                result.Message = resMC.Message;
                return result;
            }
            result = ModelConverter.ConvertObject<ApiCModel.MallCardGetResponse, ApiCModel.MallCardGetResponse>(resMC);

            return result;
        }

        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.MallCardGetResponse> GetMallCardForMember_Encrypt(MallCardGetRequest request)
        {
            var res = await GetMallCardForMember(request);
            if (res != null && res.Data != null)
            {
                if (!string.IsNullOrEmpty(res.Data.Mobile))
                {
                    res.Data.Mobile = RSAUtraUtil.Encrypt_AES(res.Data.Mobile);
                }
                if (!string.IsNullOrEmpty(res.Data.UserName))
                {
                    res.Data.UserName = RSAUtraUtil.Encrypt_AES(res.Data.UserName);
                }
            }
            return res;
        }

        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.MallCardGetResponse> __GetUserAndMallCard(ApiCModel.MallCardGetRequest request)
        {
            ApiCModel.MallCardGetResponse result = new ApiCModel.MallCardGetResponse();
            result.Data = new ApiCModel.MallCardCModel();
            //获取会员卡信息
            MallCardGetRequest reqMallCard = new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = UID,
            };
            MallCardGetResponse resMallCard = await Service.Client.APIClient.GetInstance.GetMallCardAsync(reqMallCard);
            if (resMallCard.Code == CodeEnum.Success.GetValue())
            {
                result = ModelConverter.ConvertObject<MallCardGetResponse, ApiCModel.MallCardGetResponse>(resMallCard);
            }
            //如果code为403（不是本商场会员），则将code改为1。
            else if (resMallCard.Code == 403)
            {
                result.Code = 1;
                result.Data.SyncState = (int)resMallCard.Data.SyncState;
                //result.Data.IsBindMallCard = resMallCard.Data.IsBindMallCard;
                //result.Data.IsUnbindMallCard = resMallCard.Data.IsUnbindMallCard;
            }
            else
            {
                result.Code = resMallCard.Code;
                result.Message = resMallCard.Message;
                return result;
            }

            try
            {
                //获取用户信息
                UserGetRequest reqUser = new UserGetRequest()
                {
                    MallID = request.MallID,
                    UID = UID,
                };
                UserGetResponse resUser = await Service.Client.APIClient.GetInstance.GetUserAsync(reqUser);

                if (resUser.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resUser.Code;
                    result.Message = resUser.Message;
                    return result;
                }
                result.Data.NickName = resUser.Data.NickName;
                result.Data.Mobile = resUser.Data.Mobile;
                result.Data.Avatar = resUser.Data.Avatar;
                //result.Data.IsCardAutoUpgrade = resMallCard.Data.IsCardAutoUpgrade;
            }
            catch (Exception e)
            {

            }

            return result;
        }

        /// <summary>
        /// 获取会员卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<ApiCModel.MallCardGetResponse> _GetMallCard(ApiCModel.MallCardGetRequest request)
        {
            ApiCModel.MallCardGetResponse result = new ApiCModel.MallCardGetResponse();
            result.Data = new ApiCModel.MallCardCModel();
            //获取会员卡信息
            MallCardGetRequest reqMallCard = new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = UID,
                IsCardDegree = true
            };
            MallCardGetResponse resMallCard = await Service.Client.APIClient.GetInstance.GetMallCardAsync(reqMallCard);
            if (resMallCard.Code == CodeEnum.Success.GetValue())
            {
                result = ModelConverter.ConvertObject<MallCardGetResponse, ApiCModel.MallCardGetResponse>(resMallCard);
                result.Data.IsNotFillFieldForReCreateMallCard = resMallCard.Data.IsBindCard;
            }
            //如果code为403（不是本商场会员），则将code改为1。
            else if (resMallCard.Code == 403)
            {
                result.Code = 1;
                result.Data.SyncState = (int)resMallCard.Data.SyncState;
                result.Data.SyncMsg = resMallCard.Data.SyncMsg;
                result.Data.SyncErrCode = (int)resMallCard.Data.SyncErrCode;
                //result.Data.IsBindMallCard = resMallCard.Data.IsBindMallCard;
                //result.Data.IsUnbindMallCard = resMallCard.Data.IsUnbindMallCard;
            }
            else
            {
                result.Code = resMallCard.Code;
                result.Message = resMallCard.Message;
                return result;
            }


            //try
            //{
            //    //获取用户信息
            //    UserGetRequest reqUser = new UserGetRequest()
            //    {
            //        MallID = request.MallID,
            //        UID = UID,
            //    };
            //    UserGetResponse resUser = await Service.Client.APIClient.GetInstance.GetUserAsync(reqUser);

            //    if (resUser.Code != CodeEnum.Success.GetValue())
            //    {
            //        result.Code = resUser.Code;
            //        result.Message = resUser.Message;
            //        return result;
            //    }
            //    result.Data.NickName = resUser.Data.NickName;
            //    result.Data.Mobile = resUser.Data.Mobile;
            //    result.Data.Avatar = resUser.Data.Avatar;
            //    //result.Data.IsCardAutoUpgrade = resMallCard.Data.IsCardAutoUpgrade;
            //}
            //catch (Exception e)
            //{

            //}

            return result;
        }
        #endregion

        #region 我的
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.UserCenterGetResponse> GetUserAndMallCard(ApiCModel.UserCenterGetRequest request)
        {
            ApiCModel.UserCenterGetResponse result = new ContractModel.UserCenterGetResponse();
            result.Data = new ApiCModel.UserCenterCModel();
            request.UserID = UID;
            //验证参数
            if (request==null || request.MallID <= 0 || request.UserID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //根据uid获取会员卡信息
            ApiCModel.MallCardGetRequest reqMC = new ApiCModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = UID,
            };
            var resMC = await _GetMallCard(reqMC);
            if (resMC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMC.Code;
                result.Message = resMC.Message;
                return result;
            }
            result = ModelConverter.ConvertObject<ApiCModel.MallCardGetResponse, ApiCModel.UserCenterGetResponse>(resMC);

            //获取用户信息
            var resUser = await userBusiness.Get(mallID: request.MallID, uID: UID);
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }
            result.Data.Avatar = resUser.Data.Avatar;
            var advanceConfig = await advanceConfigRepo.GetAsync(t => t.MallID == request.MallID);
            if (!string.IsNullOrWhiteSpace(advanceConfig?.DefaultAvatar)
                && (string.IsNullOrWhiteSpace(result.Data.Avatar) || result.Data.Avatar == DefaultAvatar))
            {
                result.Data.Avatar = advanceConfig.DefaultAvatar;
            }
            result.Data.NickName = resUser.Data.NickName;
            result.Data.Mobile = string.IsNullOrEmpty(resUser.Data.Mobile) ? "" : (resUser.Data.Mobile.Length > 8 ? resUser.Data.Mobile.Substring(0, 3) + "***"
+ resUser.Data.Mobile.Substring(resUser.Data.Mobile.Length - 4) : resUser.Data.Mobile);
            //result.Data.IsCardAutoUpgrade = resMC.Data.IsCardAutoUpgrade;
            //result.Data.Bonus = resMC.Data.Bonus;
            //result.Data.CardDegreedeBonus = resMC.Data.CardDegreedeBonus;
            //result.Data.CardNo = resMC.Data.CardNo;
            //result.Data.CardPhoto = resMC.Data.CardPhoto;
            //result.Data.CardTitle = resMC.Data.CardTitle;
            //result.Data.CardTitleUP = resMC.Data.CardTitleUP;
            //result.Data.CardUseDesc = resMC.Data.CardUseDesc;
            //result.Data.SyncState = resMC.Data.SyncState;
            //result.Data.UpdateBonus =;
            //result.Data.TotalBonus =;
            //result.Data.UpdateBonus;
            //result.Data.IsCardAutoUpgrade;

            //获取开卡、选卡、换卡等开关
            var resMCS = await mcsBusiness.Get(request.MallID);
            if (resMCS.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMCS.Code;
                result.Message = resMCS.Message;
                return result;
            }
            result.Data.IsBindCard = resMCS.Data.IsBindCard;
            result.Data.IsThirdCRM = resMCS.Data.IsThirdCRM;
            if (resMCS.Data.IsOpenCard && resMCS.Data.IsThirdCRM)
            {
                result.Data.IsOpenCard = true;
            }
            //result.Data.IsOpenCard = resMCS.Data.IsOpenCard;
            //result.Data.IsChangeMallCard = resMCS.Data.IsChangeMallCard;
            if (resMCS.Data.IsChangeMallCard && resMCS.Data.IsThirdCRM)
            {
                result.Data.IsChangeMallCard = true;
            }
            result.Data.IsHasPwd = resMCS.Data.HaveAppPassword;

            return result;
        }

        /// <summary>
        /// 会员中心配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckUserToken]
        public async Task<ApiCModel.UserCenterSettingGetResponse> GetUserCenterSetting(ApiCModel.UserCenterSettingGetRequest request)
        {
            ApiCModel.UserCenterSettingGetResponse result = new ApiCModel.UserCenterSettingGetResponse();
            result.Data = new ApiCModel.UserCenterSettingCModel();
            //request.UserID = UID;

            //cache
            //var cache = Mc.Mall.Cache.UserCenterSettingCache.Instance.Get(request.MallID);
            //if (cache != null)
            //if (false)
            //{
            //    result.Data.MallID = cache.MallID;
            //    var fList = new List<ApiCModel.FunctionModuleCModel>();
            //    foreach (var item in cache.FunctionList)
            //    {
            //        fList.Add(ModelConverter.ConvertObject<CacheEntity.FunctionModule, ApiCModel.FunctionModuleCModel>(item));
            //    }
            //    result.Data.FunctionList = fList;
            //    SetUcSettingUrl(result.Data);
            //    //for (int i = 0; i < fList.Count; i++)
            //    //{
            //    //    for (int j = 0; j < fList[i].FuncItemList.Count; j++)
            //    //    {
            //    //        fList[i].FuncItemList[j].FuntionURL = 
            //    //    }
            //    //}
            //    //result.Data.FunctionList = fList;
            //}
            //else//从库里读取
            //{
            var resUCS = new ApiCModel.UserCenterSettingGetResponse();
            resUCS.Data = new ApiCModel.UserCenterSettingCModel();
            Mall.Entity.UserCenterSetting entityUCS = await ucsRepo.GetAsync(x => x.MallID == request.MallID);
            if (entityUCS != null)
            {
                var eList = entityUCS.FunctionList;
                var resList = new List<ApiCModel.FunctionModuleCModel>();
                if (eList != null && eList.Count > 0)
                {
                    foreach (var item in eList)
                    {
                        resList.Add(ModelConverter.ConvertObject<Mall.Entity.FunctionModule, ApiCModel.FunctionModuleCModel>(item));
                    }

                    resUCS.Code = 1;
                    resUCS.Data.FunctionList = resList;
                }
            }
            else
            {
                resUCS.Code = CodeEnum.Fail.GetValue();
                resUCS.Message = CodeEnum.Fail.GetDesc();
                return resUCS;
            }
            if (resUCS.Code == 1 && resUCS.Data != null && resUCS.Data.FunctionList != null)
            {
                //取值
                var list = resUCS.Data.FunctionList;
                var eList = new List<Mc.CacheEntity.FunctionModule>();
                foreach (var item in list)
                {
                    eList.Add(ModelConverter.ConvertObject<ApiCModel.FunctionModuleCModel, Mc.CacheEntity.FunctionModule>(item));
                }
                ////并且将值存入cache中
                //Mc.Mall.Cache.UserCenterSettingCache.Instance.Set(new Mc.CacheEntity.UserCenterSetting_CE
                //{
                //    MallID = request.MallID,
                //    FunctionList = eList
                //});
                //}
            }
            return result;
        }

        /// <summary>
        /// 根据系统功能设置个人中心url
        /// </summary>
        /// <param name="ucSetting"></param>
        private string SetUcSettingUrl(ApiCModel.UserCenterSettingCModel ucSetting)
        {
            string err = "";
            string url = "";
            if (ucSetting.FunctionList != null)
            {
                //获取系统功能url
                foreach (var t in ucSetting.FunctionList)
                {
                    if (t.FunctionStyle == FunctionStyle.TwoLevel_LeftRight || t.FunctionStyle == FunctionStyle.TwoLevel_UpDown)
                    {
                        if (t.CmsType == "sysfunc")
                        {
                            url = t.FuntionURL = SysfuncBusiness.GetSysFuncURL(ucSetting.MallID, (ActivityType)t.ActivityType.Value);
                            if (string.IsNullOrWhiteSpace(t.FuntionURL))
                            {
                                err = "获取系统功能url失败！";
                            }
                        }
                    }

                    //列表项
                    foreach (var subt in t.FuncItemList)
                    {
                        if (subt.CmsType == "sysfunc")
                        {
                            url = subt.FuntionURL = SysfuncBusiness.GetSysFuncURL(ucSetting.MallID, (ActivityType)subt.ActivityType.Value);
                            if (string.IsNullOrWhiteSpace(subt.FuntionURL))
                            {
                                err = "获取系统功能url失败！";
                            }
                        }
                    }
                }
            }
            return url;
        }

        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.GetMemberGradeSettingResponse> GetMemberGradeSetting(ApiCModel.GetMemberGradeSettingRequest request)
        {
            ApiCModel.GetMemberGradeSettingResponse result = new ContractModel.GetMemberGradeSettingResponse();
            result.Data = new ApiCModel.MemberGradeSettingCModel();
            //验证参数
            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var mcSettingResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(new MallCardSettingGetRequest()
            {
                MallID = request.MallID
            });

            if (mcSettingResult.Code == CodeEnum.Success.GetValue() && mcSettingResult.Data != null)
            {
                //result.Data.IsCardAutoUpgrade = mcSettingResult.Data.IsCardAutoDegrade || mcSettingResult.Data.IsCardAutoUpgrade ? true : false;
                result.Data.IsCardAutoUpgrade = mcSettingResult.Data.IsCardAutoUpgrade;
                result.Data.StrategyType = mcSettingResult.Data.StrategyType;
                result.Data.StrategyURL = mcSettingResult.Data.StrategyURL;
            }

            return result;
        }

        #endregion

        #region 获取未读消息数、关注品牌数、签到次数
        /// <summary>
        /// 获取未读消息数、关注品牌数、签到次数
        /// </summary>
        /// <param name="requeset"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<GetNoticeFavoriteAndCheckinCountResponse> GetNoticeFavoriteAndCheckinCount([FromBody] GetNoticeFavoriteAndCheckinCountRequest request)
        {
            request.UserID = UID;
            var res = await Service.Client.APIClient.GetInstance.GetNoticeFavoriteAndCheckinCountAsync(request);

            return res;
        }
        #endregion

        //#region 开卡 or 绑卡
        //[CheckUserToken]
        //[HttpPost]
        //public async Task<ApiCModel.OBCGetResponse> CheckOBC(ApiCModel.OBCGetRequest request)
        //{
        //    string mobile = "";
        //    ApiCModel.OBCGetResponse result = new ApiCModel.OBCGetResponse();
        //    result.Data = new ContractModel.OBCCModel();
        //    //获取开关
        //    var resMCS = await _GetMallCardSettingForMember(request.MallID);
        //    if (resMCS.Code != CodeEnum.Success.GetValue())
        //    {
        //        result.Code = resMCS.Code;
        //        result.Message = resMCS.Message;
        //        return result;
        //    }
        //    result.Data.Html = resMCS.Data.Html;
        //    result.Data.RequiredFieldsList = resMCS.Data.RequiredFieldsList;
        //    result.Data.IsHasPwd = resMCS.Data.HaveAppPassword;
        //    result.Data.IsDefaultUserAgreementContent = resMCS.Data.IsDefaultUserAgreementContent;
        //    result.Data.UserAgreementContent = resMCS.Data.UserAgreementContent;
        //    result.Data.IsThirdCRM = resMCS.Data.IsThirdCRM;
        //    result.Data.IsBindCard = resMCS.Data.IsBindCard;
        //    result.Data.IsRegVerifiCode = resMCS.Data.IsRegVerifiCode;
        //    result.Data.UseRegDesc = resMCS.Data.UseRegDesc;
        //    result.Data.RegisterSuccessTip = resMCS.Data.RegisterSuccessTip;
        //    result.Data.OpenSuccsessTip = resMCS.Data.OpenSuccsessTip;
        //    if (string.IsNullOrWhiteSpace(request.Mobile))
        //    {
        //        //根据UID获取用户
        //        var resUserM = await _GetUser(mallID: request.MallID, uID: UID);
        //        if (resUserM.Code != CodeEnum.Success.GetValue())
        //        {
        //            result.Code = resUserM.Code;
        //            result.Message = resUserM.Message;
        //            return result;
        //        }
        //        result.Data.IsSetPwd = resUserM.Data.IsHasPwdUser;
        //        if (!string.IsNullOrWhiteSpace(resUserM.Data.Mobile))
        //        {
        //            mobile = resUserM.Data.Mobile;
        //            request.Mobile = mobile;
        //            return await _CheckOBC_OpenOrBind(resMCS.Data, result, request);
        //            //result.Code = CodeEnum.UserMobileIsBindUser.GetValue();
        //            //result.Message = CodeEnum.UserMobileIsBindUser.GetDesc();
        //            //return result;
        //        }
        //        else//如果手机号不存在，填写手机号
        //        {
        //            result.Code = CodeEnum.UserPhoneIsNull.GetValue();
        //            result.Message = CodeEnum.UserPhoneIsNull.GetDesc();
        //            return result;
        //        }
        //    }

        //    return await _CheckOBC_OpenOrBind(resMCS.Data, result, request);
        //}

        ////private async Task<ApiCModel.OBCGetResponse> _checkOBC(ApiCModel.OBCGetResponse result, ApiCModel.OBCGetRequest request)
        ////{
        ////    //判断是否在微信中
        ////    if (!string.IsNullOrWhiteSpace(request.OauthID))//在微信中，是否绑定过微信
        ////    {
        ////        //根据手机号获取用户，判断是否有手机号
        ////        CheckUserByMobileCModelRequest reqUser = new CheckUserByMobileCModelRequest()
        ////        {
        ////            MallID = request.MallID,
        ////            Mobile = request.Mobile,
        ////            OauthID = request.OauthID
        ////        };
        ////        var resUser = await _CheckUserByMobile(reqUser);
        ////        if (resUser.Code != CodeEnum.Success.GetValue())
        ////        {
        ////            result.Code = resUser.Code;
        ////            result.Message = resUser.Message;
        ////            return result;
        ////        }
        ////        if (resUser.Data.IsMobileHas)//如果手机号存在，判断是否在微信中
        ////        {
        ////            if (resUser.Data.IsBindISV)//如果已经绑定微信
        ////            {
        ////                result.Code = CodeEnum.UserMobileIsBindWX.GetValue();
        ////                result.Message = CodeEnum.UserMobileIsBindWX.GetDesc();
        ////                return result;
        ////            }
        ////            else
        ////            {
        ////                result.Code = CodeEnum.UserMerge.GetValue();
        ////                result.Message = CodeEnum.UserMerge.GetDesc();
        ////                return result;
        ////            }
        ////        }
        ////        //如果手机号不存在，走开卡或绑卡流程
        ////        else
        ////        {
        ////            return await _CheckOBC_OpenOrBind(result, request);
        ////        }
        ////    }
        ////    else//不在微信中，开卡
        ////    {
        ////        return await _CheckOBC_OpenOrBind(result, request);
        ////    }
        ////}

        //private async Task<ApiCModel.OBCGetResponse> _CheckOBC_OpenOrBind(ApiCModel.MallCardSettingCModel mcData, ApiCModel.OBCGetResponse result, ApiCModel.OBCGetRequest request)
        //{
        //    //ApiCModel.OBCGetResponse result = new ApiCModel.OBCGetResponse();
        //    //result.Data = new ContractModel.OBCCModel();
        //    //result.Data = new ApiCModel.OBCCModel();
        //    result.Data.Mobile = request.Mobile;

        //    //如果是第三方CRM，则绑卡（选卡）
        //    if (mcData.IsThirdCRM)
        //    {
        //        //if (mcData.IsBindCard)//如果支持绑卡，则查询是否有第三方卡
        //        //{
        //        //选卡
        //        MallCardThirdGetRequest reqMCT = new MallCardThirdGetRequest()
        //        {
        //            MallID = request.MallID,
        //            Mobile = request.Mobile
        //        };
        //        var resMCT = await _GetUserCardThirdListAsync(reqMCT);
        //        if (resMCT.Code == CodeEnum.Success.GetValue() && resMCT.Data.ThirdCardList != null)
        //        {
        //            if (mcData.IsBindCard)//支持绑卡
        //            {
        //                result.Code = CodeEnum.UserBindCard.GetValue();
        //                result.Data.ThirdCardList = resMCT.Data.ThirdCardList;
        //                result.Data.OVList = resMCT.Data.OVList;
        //                return result;
        //            }
        //            if (mcData.IsOpenCard)
        //            {
        //                result.Code = CodeEnum.UserOpenCard.GetValue();
        //                result.Message = CodeEnum.UserOpenCard.GetDesc();
        //                return result;
        //            }
        //            else//不支持绑卡
        //            {
        //                result.Code = CodeEnum.MallCardBindIsNull.GetValue();
        //                result.Message = CodeEnum.MallCardBindIsNull.GetDesc();
        //                return result;
        //            }
        //            //result.Code = resMCT.Code;
        //            //result.Message = resMCT.Message;
        //            //return result;
        //        }
        //        else
        //        {
        //            if (mcData.IsOpenCard)
        //            {
        //                result.Code = CodeEnum.UserOpenCard.GetValue();
        //                result.Message = CodeEnum.UserOpenCard.GetDesc();
        //                return result;
        //            }
        //            else if (mcData.IsBindCard)
        //            {
        //                result.Code = CodeEnum.UserBindCard.GetValue();
        //                result.Message = CodeEnum.UserBindCard.GetDesc();
        //                return result;
        //            }
        //            else
        //            {
        //                result.Code = CodeEnum.ConfigIsError.GetValue();
        //                result.Message = CodeEnum.ConfigIsError.GetDesc();
        //                return result;
        //            }
        //        }
        //        //result.Data.CardHtml = resMCT.Data.CardHtml;
        //        //result.Data.OVList = resMCT.Data.OVList;
        //        //}
        //        //else//如果不支持绑卡，（是否有第三方卡，如果有第三方会员卡则没办法走下去），则开卡
        //        //{
        //        //    if (mcData.IsOpenCard)
        //        //    {
        //        //        result.Code = CodeEnum.UserOpenCard.GetValue();
        //        //        result.Message = CodeEnum.UserOpenCard.GetDesc();
        //        //        return result;
        //        //    }
        //        //    else
        //        //    {
        //        //        result.Code = CodeEnum.MallCardBindIsNull.GetValue();
        //        //        result.Message = CodeEnum.MallCardBindIsNull.GetDesc();
        //        //        return result;
        //        //    }
        //        //}
        //    }
        //    else//如果不是第三方CRM，则开卡
        //    {
        //        result.Code = CodeEnum.UserOpenCard.GetValue();
        //        result.Message = CodeEnum.UserOpenCard.GetDesc();
        //        return result;

        //        //if (mcData.IsOpenCard)
        //        //{}
        //        //else
        //        //{
        //        //    result.Code = CodeEnum.ConfigIsError.GetValue();
        //        //    result.Message = CodeEnum.ConfigIsError.GetDesc();
        //        //    return result;
        //        //}
        //    }

        //    return result;
        //}

        //#endregion

        #region 签到

        /// <summary>
        /// 签到前验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<CheckInBeforeResponse> CheckinBefore([FromBody] CheckInBeforeRequest request)
        {
            request.UID = UID;
            var res = await Service.Client.APIClient.GetInstance.CheckInBeforeAsync(request);
            if (res?.Data?.IsOpenCheckinForGroup ?? false)
            {
                // TODO: 增加Ensure扩展
                if (res.Data.GroupTips.IsFalsy())
                {
                    res.Data.GroupTips = "在任一集团商场签到后，无法在该集团下其他商场签到";
                }
            }
            if (res?.Data!= null && res.Data.IsOpenCheckinForWecom && res.Data.WecomConfigInfo != null)
            {
                if (res.Data.WecomConfigInfo.Title.IsFalsy())
                {
                    res.Data.WecomConfigInfo.Title = "关注企微签到领取好礼";
                }
                if (res.Data.WecomConfigInfo.SubTitle.IsFalsy())
                {
                    res.Data.WecomConfigInfo.SubTitle = "长按识别下方二维码，关注企微后即可签到";
                }
            }
            return res;
        }

        //签到登记
        [CheckUserToken]
        [HttpPost]
        [Intercept]
        public async Task<CheckInResponse> Checkin([FromBody] CheckInRequest request)
        {
            CheckInResponse res = new CheckInResponse();
            res.Data = new CheckInCModel();

            #region XSS处理
            request.City = Mc.Web.Util.XSSHelper.XSSFilter(request.City);
            request.Message = Mc.Web.Util.XSSHelper.XSSFilter(request.Message);
            #endregion

            request.UID = UID;
            res = Mc.ClientUser.Service.Client.APIClient.GetInstance.CheckIn(request);
            return res;
        }

        //签到登记
        [CheckUserToken]
        [HttpPost]
        [Intercept]
        public async Task<CheckInResponse> CheckinV2([FromBody] NewCheckInRequest request)
        {
            NewCheckinResponse res = new NewCheckinResponse();
            res.Data = new CheckInCModel();

            #region XSS处理
            request.City = Mc.Web.Util.XSSHelper.XSSFilter(request.City);
            request.Message = Mc.Web.Util.XSSHelper.XSSFilter(request.Message);
            #endregion

            request.UID = UID;
            var resOrigin = Mc.ClientUser.Service.Client.APIClient.GetInstance.CheckIn(request);
            try
            {
                res.Code = resOrigin.Code;
                res.Data = resOrigin.Data;
                res.Message = resOrigin.Message;
                res.Extension = resOrigin.Extension;

                // 签到成功后自动领券
                if (res.Code == 1 && res.Data != null && res.Data.IsCheckIn && res.Data.RewardType == RewardType.CardVoucher.GetValue())
                {
                    var getCouponRequest = new ApiCModel.GetCouponRequest
                    {
                        MallID = request.MallID,
                        TranID = res.Data.TranID,
                        PutOnID = res.Data.PutInID,
                        IsFromWX = request.IsFromWX
                    };
                    res.GetCouponResponse = await GetCoupon(getCouponRequest);
                }
            }
            catch
            {
            }
            return res;
        }

        //获取连续签到天数日期、签分
        [CheckUserToken]
        [HttpPost]
        public UserCheckinDetailResponse GetCheckinDetail([FromBody] UserCheckinDetailRequest request)
        {
            request.UserID = UID;
            return Mc.ClientUser.Service.Client.APIClient.GetInstance.UserCheckinDetail(request);
        }

        /// <summary>
        /// 获取签到奖品列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="idList"></param>
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.ChekinRewardListResponse> GetRewardList([FromBody] ApiCModel.ChekinRewardListRequest request)
        {
            var res = new ApiCModel.ChekinRewardListResponse();
            try
            {
                #region 调用用户中心获得用户签到奖励列表，(券：签到命中的券投放关系)
                List<UserRewardCModel> checkinRewardList = new List<UserRewardCModel>();
                var ccReq = new UserRewardCModelRequest()
                {
                    MallID = request.MallID,
                    UserID = UID,
                    RewardType = request.RewardType,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize
                };
                var ccRes = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetCheckinRewardList(ccReq);
                if (ccRes.Code != 1)
                {
                    res.Code = ccRes.Code;
                    res.Message = ccRes.Message;
                    return res;
                }
                else if (ccRes.Data == null)
                {
                    res.Code = 3;
                    res.Message = "获得用户签到奖励列表失败，返回data null";
                    return res;
                }
                else
                {
                    checkinRewardList = ccRes.Data;
                }

                if (checkinRewardList.Count == 0)
                {
                    //无奖励记录
                    res.Data = new List<ApiCModel.DiscountModel>();
                    return res;
                }

                //checkinCardList.Add(new UserCouponCModel()
                //{
                //    LaunchID = 105,
                //    CreateTime = DateTime.Now
                //});
                //checkinCardList.Add(new UserCouponCModel()
                //{
                //    LaunchID = 104,
                //    CreateTime = DateTime.Now.AddDays(-1)
                //});
                var disCountList = new List<ApiCModel.DiscountModel>();
                #region 券处理
                //券投放ID集合
                List<long> IDList = checkinRewardList.Where(t => t.RewardType == RewardType.CardVoucher).Select(t => t.LaunchID).ToList();

                if (IDList.Count > 0)
                {

                    #region 获取券规则列表并与签到记录进行关联
                    //Mc.CardVoucher.ContractModel.GetCouponRuleList_LappParam requestget = new CardCModel.GetCouponRuleList_LappParam()
                    //{
                    //    mallID = request.MallID,
                    //    userID = UID,
                    //    idList = IDList
                    //};
                    //var cruleList = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCouponRuleList_Lapp(requestget);

                    Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_LappParam requestget = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_LappParam()
                    {
                        MallID = request.MallID,
                        UserID = UID,
                        PICMIDList = IDList
                    };

                    var cruleList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleList_LappAsync(requestget);


                    if (cruleList.Code == Coupon.API.ClientCode.APIClientCode.Success && cruleList.Data != null && cruleList.Data.GetCouponRuleList_LappOutList != null)
                    {
                        //获取显示的优惠券列表
                        var infoList = cruleList.Data.GetCouponRuleList_LappOutList;
                        if (infoList != null && infoList.Count > 0)
                        {
                            #region 获取券详情
                            //根据券ID列表获取券详情列表
                            var couponInfoList = new List<Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetUserAppointCouponList_Lapp_Out>();
                            var couponIDList = checkinRewardList.Select(t => t.CouponID).ToList();// string.Join(",", checkinRewardList.Select(t => t.CouponID).ToList());

                            //Mc.CardVoucher.ContractModel.GetUserAppointCouponList_LappParam requestCardVoucher = new CardVoucher.ContractModel.GetUserAppointCouponList_LappParam()
                            //{
                            //    mallID = request.MallID,
                            //    uid = UID,
                            //    idList = couponIDList
                            //};

                            //var couponListRes = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetUserAppointCouponList_Lapp(requestCardVoucher);
                            Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetUserAppointCouponList_LappParam requestCardVoucher = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetUserAppointCouponList_LappParam()
                            {
                                MallID = request.MallID,
                                UserID = UID,
                                CVIIDList = couponIDList,
                            };
                            var couponListRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetUserAppointCouponList_LappAsync(requestCardVoucher);
                            if (couponListRes.Code == Coupon.API.ClientCode.APIClientCode.Success && couponListRes.Data != null && couponListRes.Data.GetUserAppointCoupon_LappOutList != null)
                            {
                                couponInfoList = couponListRes.Data.GetUserAppointCoupon_LappOutList;
                            }

                            #endregion

                            var dictCRule = infoList.ToDictionary(k => k.PICMID, v => v);//券规则字典
                            var dictCouponInfo = couponInfoList.ToDictionary(k => k.ID, v => v);//券字典

                            string fixDateFormat = "{0}-{1}";
                            string unFixDateFormat = "领取后{0}天有效，<br>有效天数{1}天";

                            foreach (var t in checkinRewardList)
                            {
                                if (dictCRule.Keys.Contains(t.LaunchID) == false)
                                {
                                    //没找到投放ID
                                    continue;
                                }
                                var item = dictCRule[t.LaunchID];
                                var discountModel = new ApiCModel.DiscountModel();
                                discountModel.TranID = t.TranID;
                                discountModel.CheckinDateString = t.CreateTime.ToString("yyyy.MM.dd");
                                discountModel.CheckinDate = t.CreateTime;
                                discountModel.CouponRuleID = t.CouponRuleID;
                                discountModel.PutOnID = t.LaunchID;

                                discountModel.Name = string.IsNullOrEmpty(item.Name) ? "" : item.Name;
                                discountModel.Url = item.CoverImage;
                                discountModel.SubTitle = string.IsNullOrEmpty(item.Subtitle) ? "" : item.Subtitle;
                                discountModel.RewardType = t.RewardType;

                                #region 状态、有效期
                                //领取后是券，未领取是券规则
                                if (t.CouponIsGet)
                                {//券
                                    if (dictCouponInfo.Keys.Contains(t.CouponID) == false)
                                    {
                                        //没找到券ID
                                        continue;
                                    }
                                    var couponInfo = dictCouponInfo[t.CouponID];
                                    discountModel.CouponID = t.CouponID;
                                    //状态
                                    if (item.IsExpire)//规则状态是否已过期
                                    {
                                        discountModel.StatusDesc = "查看券包";//"已过期";
                                        discountModel.Status = 1;
                                    }
                                    else
                                    {
                                        //券本身状态
                                        switch (couponInfo.State)
                                        {
                                            case CouponCenter.Enum.State.Normal:
                                                //使用状态
                                                switch (couponInfo.UseState)
                                                {
                                                    case CouponCenter.Enum.UseCouponState.Normal:
                                                        discountModel.StatusDesc = "查看券包";
                                                        discountModel.Status = 1;
                                                        break;
                                                    case CouponCenter.Enum.UseCouponState.Expire:
                                                        discountModel.StatusDesc = "查看券包";//"已过期";
                                                        discountModel.Status = 1;
                                                        break;
                                                    case CouponCenter.Enum.UseCouponState.Used:
                                                        discountModel.StatusDesc = "已使用";
                                                        discountModel.Status = 3;
                                                        break;
                                                    case CouponCenter.Enum.UseCouponState.Donation:
                                                        discountModel.StatusDesc = "已转赠";
                                                        discountModel.Status = 4;
                                                        break;
                                                    default:
                                                        break;
                                                }
                                                break;
                                            case CouponCenter.Enum.State.Deleted:
                                                continue;
                                            //break;
                                            //case CardVoucher.Enum.State.Donation:
                                            //    discountModel.StatusDesc = "已转赠";
                                            //    discountModel.Status = 4;
                                            //    break;
                                            case CouponCenter.Enum.State.Freezed:
                                                continue;
                                            //break;
                                            default:
                                                break;
                                        }
                                    }
                                    //有效期
                                    discountModel.TimeBeginAEnd = item.ValidityDateDesc;//string.Format(fixDateFormat, couponInfo.EnableTime.ToString("yyyy.MM.dd"), couponInfo.OverdueTime.ToString("yyyy.MM.dd"));
                                }
                                else
                                {//券规则
                                 //状态
                                 //if (item.IsExpire)
                                 //{
                                 //    discountModel.StatusDesc = "已过期";
                                 //    discountModel.Status = 0;
                                 //}
                                 //else
                                 //{
                                    discountModel.StatusDesc = "立即领取";//即未领取
                                    discountModel.Status = 2;
                                    //}
                                    ////有效期
                                    //if (item.IsFixedDate)
                                    //{
                                    //    discountModel.TimeBeginAEnd = item.ValidityDateDesc;// string.Format(fixDateFormat, item.FixedDateBegin.ToString("yyyy.MM.dd"), item.FixedDateEnd.ToString("yyyy.MM.dd"));
                                    //}
                                    //else
                                    //{
                                    //    discountModel.TimeBeginAEnd = item.ValidityDateDesc;// string.Format(unFixDateFormat, item.DelayEffectiveDays == 0 ? "当" : item.DelayEffectiveDays.ToString(), item.EffectiveDays.ToString());
                                    //}
                                    discountModel.TimeBeginAEnd = item.ValidityDateDesc;
                                }
                                #endregion

                                #region icon名
                                switch (item.Type)
                                {
                                    case CouponCenter.Enum.CardVoucherType.BuyCoupons:
                                        discountModel.IconTypeName = "团";
                                        break;
                                    case CouponCenter.Enum.CardVoucherType.Coupon:
                                        discountModel.IconTypeName = "惠";
                                        break;
                                    case CouponCenter.Enum.CardVoucherType.DiscountCoupon:
                                        discountModel.IconTypeName = "折";
                                        break;
                                    case CouponCenter.Enum.CardVoucherType.ExchangeVoucher:
                                        discountModel.IconTypeName = "兑";
                                        break;
                                    case CouponCenter.Enum.CardVoucherType.ParkingTicket:
                                        discountModel.IconTypeName = "停";
                                        break;
                                    case CouponCenter.Enum.CardVoucherType.Vouchers:
                                        discountModel.IconTypeName = "代";
                                        break;
                                    default:
                                        break;
                                }
                                #endregion

                                disCountList.Add(discountModel);
                            }

                        }
                    }
                    else
                    {
                        res.Code = (int)cruleList.Code;
                        res.Message = cruleList.Message;
                    }

                }
                #endregion

                #endregion

                #region 积分处理
                var bonusRewardList = checkinRewardList.Where(t => t.RewardType == RewardType.Bonus).ToList();
                if (bonusRewardList != null && bonusRewardList.Count() > 0)
                {
                    bonusRewardList.ForEach(t =>
                    {
                        var discountModel = new ApiCModel.DiscountModel();
                        discountModel.CheckinDateString = t.CreateTime.ToString("yyyy.MM.dd");
                        discountModel.CheckinDate = t.CreateTime;
                        discountModel.RewardType = t.RewardType;
                        discountModel.Points = "获得" + (t.Points.HasValue ? t.Points.Value : 0) + "积分";
                        disCountList.Add(discountModel);
                    });
                }
                #endregion

                #region 抽奖处理
                var lotteryRewardList = checkinRewardList.Where(t => t.RewardType == RewardType.Lottery).ToList();
                if (lotteryRewardList != null && lotteryRewardList.Count() > 0)
                {
                    lotteryRewardList.ForEach(t =>
                    {
                        var discountModel = new ApiCModel.DiscountModel();
                        discountModel.CheckinDateString = t.CreateTime.ToString("yyyy.MM.dd");
                        discountModel.CheckinDate = t.CreateTime;
                        discountModel.RewardType = t.RewardType;
                        discountModel.LotteryName = t.LotteryName;
                        discountModel.LotteryID = t.LotteryID;
                        discountModel.LotteryTimeBegin = t.LotteryTimeBegin;
                        discountModel.LotteryTimeEnd = t.LotteryTimeEnd;
                        discountModel.LotteryCount = t.LotteryCount + "次机会";
                        discountModel.LotteryUrl = t.LotteryUrl;
                        discountModel.LotteryVersion = t.LotteryVersion;
                        if (t.LotteryTimeBegin.HasValue && t.LotteryTimeEnd.HasValue)
                        {
                            discountModel.LotteryExpiration = "有效期:" + t.LotteryTimeBegin.Value.ToString("yyyy.MM.dd") + "-" + t.LotteryTimeEnd.Value.ToString("yyyy.MM.dd");
                        }

                        disCountList.Add(discountModel);
                    });
                }
                #endregion



                res.Data = disCountList.OrderByDescending(t => t.CheckinDate).ToList();

                #endregion
            }
            catch (Exception ex)
            {
                res.Code = 601;//卡券 ServiceError(服务器操作异常，请稍后再试)//(int)CardVoucher.Enum.Code.ServiceError;
                res.Message = ex.Message;
            }
            return res;
        }

        /// <summary>
        /// 领券
        /// 调酷券领券接口成功后>>告诉签到已领成功
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.GetCouponResponse> GetCoupon([FromBody] ApiCModel.GetCouponRequest request)
        {
            var res = new ApiCModel.GetCouponResponse();
            if (request.MallID == 0 || request.PutOnID == 0)
            {
                res.Code = 0;
                res.Message = "参数有误";
                return res;
            }
            try
            {
                int platType = request.IsFromWX == true ? 3 : 1;
                var requestGet = new GetCouponRequest()
                {
                    MallID = request.MallID,
                    OpType = (int)platType,
                    TranID = request.TranID,
                    UserID = UID
                };

                var resGet = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetCouponAsync(requestGet);
                if (resGet.Code == 1)
                {
                    res.Data = new ApiCModel.GetCouponModel()
                    {
                        WxCardID = resGet.Data.WxCardID,
                        VCode = resGet.Data.VCode,
                        IsRunWXAddCard = resGet.Data.IsRunWXAddCard
                    };
                }
                else
                {
                    res.Code = resGet.Code;
                    res.Message = resGet.Message;
                }
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = "异常，" + ex.Message;
            }

            return res;
        }

        /// <summary>
        /// 签到规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public CheckinRewardRuleResponse GetCheckinRuleList([FromBody] ApiCModel.GetCheckinRuleListRequest request)
        {
            var req = new CheckinRewardRuleRequest()
            {
                MallID = request.MallID
            };
            return Mc.ClientUser.Service.Client.APIClient.GetInstance.GetCheckinRewardRuleList(req);
        }

        /// <summary>
        /// 签到规则概要
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CheckinRewardRuleSummaryResponse> GetCheckinRuleSummary([FromBody] ApiCModel.GetCheckinRuleListRequest request)
        {
            if (request == null)
            {
                CheckinRewardRuleSummaryResponse response = new CheckinRewardRuleSummaryResponse();
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }

            var req = new CheckinRewardRuleRequest()
            {
                MallID = request.MallID
            };
            return await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetCheckinRewardRuleSummaryAsync(req);
        }

        //获取连续签到天数日期、签分
        [CheckUserToken]
        [HttpPost]
        public async Task<UserCheckInListResponse> GetUserCheckInList([FromBody] UserCheckInListRequest request)
        {
            request.UserID = UID;
            return await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserCheckInListAsync(request);
        }
        #endregion

        #region 会员权益

        /// <summary>
        /// 获取会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<MenberPrivilegeModeResponse> GetUserPrivilege([FromBody] GetMemberPrivilegeRequest request)
        {
            MenberPrivilegeModeResponse result = new MenberPrivilegeModeResponse();
            MenberPrivilegeModel model = new MenberPrivilegeModel();
            if (request == null || request.MallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result.Code = CodeEnum.Success.GetValue();
            result.Data = model;

            request.UserID = UID;

            //获取会员权益
            var refMemberPrivilege = await Service.Client.APIClient.GetInstance.GetMemberPrivilegeAsync(request: request);
            if (refMemberPrivilege.Code == 1)//判断
            {
                var cardModel = refMemberPrivilege.Data;
                if (cardModel != null)
                {
                    result.Data.MenberCardConfigID = cardModel.MemberCardConfigID;
                    result.Data.PrivilegeTemplate = (int)cardModel.PrivilegeTemplate;
                    //下一个等级ID
                    List<long> nextCardIDList = new List<long>();
                    //获取商场会员卡
                    var clientResult = Service.Client.APIClient.GetInstance.GetMemberCardConfig(new MemberCardConfigRequest() { MallID = request.MallID, Header = request.Header });
                    if (clientResult.Code == 1)
                    {
                        var cardConfig = clientResult.Data;
                        if (cardConfig != null)
                        {
                            cardConfig.OrderBy(x => x.CardLevel);
                            result.Data.MemberCardConfigList = cardConfig;

                            int cardIndex = cardConfig.FindIndex(x => x.ID == cardModel.MemberCardConfigID);
                            if (cardIndex >= 0 && cardIndex < (cardConfig.Count - 1))
                            {
                                for (int i = (cardIndex + 1); i < cardConfig.Count; i++)
                                {
                                    nextCardIDList.Add(cardConfig[i].ID);
                                }
                                //nextCardID = cardConfig[cardIndex].ID;
                            }
                        }
                    }
                    #region 获取列表显示
                    List<PrivilegeModel> privilegeList = new List<PrivilegeModel>(); //当前
                    List<PrivilegeModel> NextprivilegeList = new List<PrivilegeModel>();//下一等级
                    List<PrivilegeModel> allprivilegeList = new List<PrivilegeModel>(); //所有
                    if (cardModel.MemberPrivilegeItemList != null && cardModel.MemberPrivilegeItemList.Count > 0)
                    {
                        List<string> strList = new List<string>();
                        foreach (var item in cardModel.MemberPrivilegeItemList)
                        {
                            if (cardModel.PrivilegeTemplate == PrivilegeTemplate.ListView)
                            {
                                if (result.Data.MemberCardConfigList != null && result.Data.MemberCardConfigList.Count > 0)
                                {
                                    var str = "";
                                    foreach (var child in result.Data.MemberCardConfigList)
                                    {
                                        var findModel = item.CardTypePrivilegeList.Find(x => x.MemberCardConfigID == child.ID);
                                        if (findModel != null)
                                        {
                                            if (str == "") { str = "有"; } else { str = str + ",有"; }
                                        }
                                        else { if (str == "") { str = "--"; } else { str = str + ",--"; } }
                                    }
                                    strList.Add(str);
                                }
                                allprivilegeList.Add(ToData(item));//所有
                            }
                            else
                            {
                                if (item.CardTypePrivilegeList.Find(x => x.MemberCardConfigID == cardModel.MemberCardConfigID) != null)
                                {
                                    privilegeList.Add(ToData(item));//当前
                                }
                                if (nextCardIDList.Count > 0)
                                {
                                    if (item.CardTypePrivilegeList.Find(x => nextCardIDList.Contains(x.MemberCardConfigID)) != null)
                                    {
                                        //去重复 如果当前特权选择的会员里面包含了当前等级则不增加 
                                        if (!item.CardTypePrivilegeList.Exists(x => x.MemberCardConfigID == cardModel.MemberCardConfigID))
                                        {
                                            NextprivilegeList.Add(ToData(item));//下一等级
                                        }
                                    }
                                }
                            }
                        }
                        result.Data.DetailList = strList;
                        result.Code = 1;
                    }

                    result.Data.MenberPrivilegeList = privilegeList;
                    result.Data.NextMenberPrivilegeList = NextprivilegeList;
                    result.Data.AllNextMenberPrivilegeList = allprivilegeList;
                    #endregion

                }
            }
            return result;
        }

        /// <summary>
        /// 获取商场会员卡等级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MenberCardConfigResponse> GetMenberCardConfig(MemberCardConfigRequest request)
        {
            MenberCardConfigResponse result = new MenberCardConfigResponse();
            List<MenberCardConfig> list = new List<MenberCardConfig>();
            result.Data.MenberCardList = list;
            if (request == null || request.MallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var clientResult = Service.Client.APIClient.GetInstance.GetMemberCardConfig(request);
            if (clientResult.Code == 1)
            {
                if (clientResult.Data != null && clientResult.Data.Count > 0)
                {
                    list = MenberCardToData(clientResult.Data);
                }
            }
            result.Data.MenberCardList = list;

            return result;
        }


        /// <summary>
        /// 会员等级数据转换
        /// </summary>
        /// <param name="cardList"></param>
        /// <returns></returns>
        private List<MenberCardConfig> MenberCardToData(List<MemberCardConfigModel> cardList)
        {
            List<MenberCardConfig> returnList = new List<MenberCardConfig>();
            foreach (var item in cardList)
            {
                returnList.Add(new MenberCardConfig()
                {
                    ID = item.ID,
                    Title = item.Title,
                    CardLevel = (int)item.CardLevel
                });
            }
            return returnList;
        }


        /// <summary>
        /// 权限列表数据转换
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private PrivilegeModel ToData(Service.ContractModel.MemberPrivilegeItem item)
        {
            return new PrivilegeModel()
            {
                Title = item.MainTitle,
                SubTitle = item.SubTitle,
                Desc = item.Detail,
                CardTypePrivilegeList = item.CardTypePrivilegeList
            };
        }

        #region 升降规则

        [CheckUserToken]
        [HttpPost]
        public async Task<GradeChangeRuleModelResponse> GetLiftRule([FromBody] GradeChangeRuleCModelRequest request)
        {
            GradeChangeRuleModelResponse result = new GradeChangeRuleModelResponse();
            GradeChangeRuleModel gradechList = new GradeChangeRuleModel();
            if (request == null || request.MallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            MallCardSettingGetRequest reqMCS = new MallCardSettingGetRequest()
            {
                MallID = request.MallID,
            };

            MallCardSettingResponse response = await Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMCS);

            //判断是否有会员卡配置项
            if (response.Code != CodeEnum.Success.GetValue())
            {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            }

            result.Data = gradechList;

            if (response.Data.IsCardAutoUpgrade == false && response.Data.IsCardAutoDegrade == false)
            {
                result.Data.ShowType = 0;
                return result;
            }
            else if (response.Data.IsCardAutoUpgrade == true && response.Data.IsCardAutoDegrade == false)
            {
                result.Data.ShowType = 2;
            }
            else if (response.Data.IsCardAutoUpgrade == false && response.Data.IsCardAutoDegrade == true)
            {
                result.Data.ShowType = 3;
            }
            else
            {
                result.Data.ShowType = 1;
            }

            //result.Code = 0;
            request.UserID = UID;
            var gradeResult = Service.Client.APIClient.GetInstance.GetGradeChangeRuleList(request);
            if (gradeResult.Code == 1)
            {
                var list = gradeResult.Data;
                if (list != null && list.Count > 0)
                {
                    //升级
                    var upgradeList = list.FindAll(x => x.GradeType == GradeType.Upgrade);
                    //降级
                    var degradeList = list.FindAll(x => x.GradeType == GradeType.Degrade);
                    List<string> upList = new List<string>();//升级
                    List<string> deList = new List<string>();//降级
                    if (upgradeList != null && upgradeList.Count > 0)
                    {
                        var _upgradeList = upgradeList.OrderBy(x => x.PositionCardLevel);
                        foreach (var item in _upgradeList)
                        {
                            var str = "";
                            if (item.UpGradeTimeCondition == UpGradeTimeCondition.RecentlyOneYear)
                            {
                                str = item.CurrentMemberCardConfigTitle + "→" + item.PositionMemberCardConfigTitle + "：最近一年,在" + item.CurrentMemberCardConfigTitle + "等级时获得积分大于等于" + item.BonusCondition + ",可自动升级为" + item.PositionMemberCardConfigTitle;
                            }
                            else if (item.UpGradeTimeCondition == UpGradeTimeCondition.AllTime)
                            {
                                str = item.CurrentMemberCardConfigTitle + "→" + item.PositionMemberCardConfigTitle + "：在" + item.CurrentMemberCardConfigTitle + "等级时获得积分大于等于" + item.BonusCondition + ",可自动升级为" + item.PositionMemberCardConfigTitle;
                            }
                            //if(item.UpGradeTimeCondition== UpGradeTimeCondition.RecentlyOneYear)
                            //{
                            //    str = "升级到" + item.CurrentMemberCardConfigTitle + item.UpGradeTimeCondition.GetDesc() + ",积分" + item.UpGradeBonusCondition.GetDesc() + item.BonusCondition+"自动升级到"+ item.PositionMemberCardConfigTitle;
                            //}else if(item.UpGradeTimeCondition== UpGradeTimeCondition.AllTime)
                            //{
                            //    str = "积分" + item.UpGradeBonusCondition.GetDesc() + item.BonusCondition + "自动升级到" + item.PositionMemberCardConfigTitle;
                            //}
                            //str = "积分大于等于" + item.BonusCondition + ",自动升级为" + item.PositionMemberCardConfigTitle;
                            upList.Add(str);
                        }
                    }
                    if (degradeList != null && degradeList.Count > 0)
                    {
                        var _degradeList = degradeList.OrderBy(x => x.PositionCardLevel);
                        foreach (var item in _degradeList)
                        {
                            var str = "";
                            str = item.CurrentMemberCardConfigTitle + "→" + item.PositionMemberCardConfigTitle + "：最近一年,在" + item.CurrentMemberCardConfigTitle + "等级时获得积分小于等于" + item.BonusCondition + ",自动降级为" + item.PositionMemberCardConfigTitle;
                            //if (item.UpGradeTimeCondition == UpGradeTimeCondition.RecentlyOneYear)
                            //{
                            //    str = "升级到" + item.CurrentMemberCardConfigID + item.UpGradeTimeCondition.GetDesc() + ",积分" + item.UpGradeBonusCondition.GetDesc() + item.BonusCondition + "自动升级到" + item.PositionMemberCardConfigID;
                            //}
                            //else if (item.UpGradeTimeCondition == UpGradeTimeCondition.AllTime)
                            //{
                            //    str = "积分" + item.UpGradeBonusCondition.GetDesc() + item.BonusCondition + "自动升级到" + item.PositionMemberCardConfigID;
                            //}
                            //str = "积分小于等于" + item.BonusCondition + ",自动降级为" + item.PositionMemberCardConfigTitle;
                            deList.Add(str);
                        }
                    }

                    result.Code = 1;
                    result.Data.UpgradeList = upList;
                    result.Data.DownGradeList = deList;
                }
            }

            return result;
        }

        #endregion

        #region 会员升级攻略
        #region GetGradeChangeRuleListV2
        /// <summary>
        /// 会员攻略-获取升降级规则描述
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //[CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.MemberCardGradeChangeRuleModelResponseV2> GetGradeChangeRuleListV2([FromBody] ApiCModel.MemberCardGradeChangeRuleModelRequestV2 request)
        {
            ApiCModel.MemberCardGradeChangeRuleModelResponseV2 result = new ApiCModel.MemberCardGradeChangeRuleModelResponseV2();
            result.Data = new ApiCModel.MemberCardGradeChangeRuleModelV2();
            if (request == null || request.MallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            MallCardSettingGetRequest reqMCS = new MallCardSettingGetRequest()
            {
                MallID = request.MallID,
            };

            MallCardSettingResponse response = await Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMCS);

            //判断是否有会员卡配置项
            if (response.Code != CodeEnum.Success.GetValue())
            {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            }

            if (response.Data.IsCardAutoUpgrade == false && response.Data.IsCardAutoDegrade == false)
            {
                result.Data.ShowType = 0;
                return result;
            }
            else if (response.Data.IsCardAutoUpgrade == true && response.Data.IsCardAutoDegrade == false)
            {
                result.Data.ShowType = 2;
            }
            else if (response.Data.IsCardAutoUpgrade == false && response.Data.IsCardAutoDegrade == true)
            {
                result.Data.ShowType = 3;
            }
            else
            {
                result.Data.ShowType = 1;
            }

            NewGradeChangeRuleRequest gcrRequest = new NewGradeChangeRuleRequest()
            {
                MallID = request.MallID,
                UserID = UID
            };

            var gradeResult = await Service.Client.APIClient.GetInstance.GetNewGradeChangeRuleListAsync(gcrRequest);
            if (gradeResult.Code == 1)
            {
                var list = gradeResult.Data;
                if (list != null && list.Count > 0)
                {
                    #region 获取会员卡
                    var mccRequest = new MemberCardConfigRequest()
                    {
                        MallID = request.MallID
                    };
                    var memberCardList = new List<MemberCardConfigModel>();
                    var memberCardConfigResult = Service.Client.APIClient.GetInstance.GetMemberCardConfig(mccRequest);
                    if (memberCardConfigResult.Code == CodeEnum.Success.GetValue())
                    {
                        memberCardList = memberCardConfigResult.Data;
                    }

                    #endregion
                    var cardlist = list.Select(t => t.CurrentMemberCardConfigID).ToList();
                    cardlist.AddRange(list.Select(t => t.PositionMemberCardConfigID).ToList());
                    //var cardlist= list.Select(t =>t.PositionMemberCardConfigID).Distinct();
                    cardlist = cardlist.Distinct().ToList();
                    memberCardList = memberCardList.Where(t => cardlist.Contains(t.ID)).OrderBy(t => t.CardLevel).ToList();
                    if (memberCardList == null || memberCardList.Count <= 0)
                    {
                        return result;
                    }
                    result.Data.MCGradeChangeRuleList = new List<ApiCModel.MCGradeChangeRuleModel>();
                    foreach (var card in memberCardList)
                    {
                        ApiCModel.MCGradeChangeRuleModel mcGradeRule = new ApiCModel.MCGradeChangeRuleModel();
                        mcGradeRule.MemberCardName = card.Title;
                        mcGradeRule.MemberCardPhoto = card.Photo;

                        //升级
                        var upgradeList = list.FindAll(x => x.PositionMemberCardConfigID == card.ID && x.GradeType == GradeType.Upgrade);
                        //降级
                        var degradeList = list.FindAll(x => x.CurrentMemberCardConfigID == card.ID && x.GradeType == GradeType.Degrade);
                        List<string> upList = new List<string>();//升级
                        List<string> upListAnd = new List<string>();//升级(且)
                        List<string> upListOr = new List<string>();//升级(或)
                        List<string> deList = new List<string>();//降级
                        if (upgradeList != null && upgradeList.Count > 0 && response.Data.IsCardAutoUpgrade)
                        {
                            //var _upgradeList = upgradeList.OrderBy(x => x.PositionCardLevel);
                            foreach (var item in upgradeList)
                            {
                                if (item.GradeConditionList == null || item.GradeConditionList.Count == 0)
                                {
                                    continue;
                                }
                                var curCardTitle = string.Empty;
                                if (item.CurrentMemberCardConfigID != -1)
                                {
                                    curCardTitle = memberCardList.FirstOrDefault(t => t.ID == item.CurrentMemberCardConfigID)?.Title;
                                }

                                //var str = item.CurrentMemberCardConfigID == -1 ? item.PositionMemberCardConfigTitle + ": " : item.CurrentMemberCardConfigTitle + "升级为" + item.PositionMemberCardConfigTitle + ": ";
                                var subStr = curCardTitle;
                                List<string> subStrList = new List<string>();
                                foreach (var condition in item.GradeConditionList)
                                {
                                    //subStr += (string.IsNullOrEmpty(subStr) ? string.Empty : "或");
                                    switch (condition.UpGradeTimeCondition)
                                    {
                                        case UpGradeTimeCondition.AllTime:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                            {
                                                subStr += $"累计积分满{condition.ConditionValue}，";
                                                subStrList.Add($"累计积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                            {
                                                subStr += $"累计消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"累计消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                            {
                                                subStr += $"消费满{condition.ConditionValue}元，";
                                                subStrList.Add($"消费满{condition.ConditionValue}元");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                            {
                                                subStr += $"累计基础消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"累计基础消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                            {
                                                subStr += $"累计到访频次满{condition.ConditionValue}次，";
                                                subStrList.Add($"累计到访频次满{condition.ConditionValue}次");
                                            }

                                            break;
                                        case UpGradeTimeCondition.CurrentDay:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                            {
                                                subStr += $"当天累计积分满{condition.ConditionValue}，";
                                                subStrList.Add($"当天累计积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                            {
                                                subStr += $"当天累计消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"当天累计消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                            {
                                                subStr += $"当天消费满{condition.ConditionValue}元，";
                                                subStrList.Add($"当天消费满{condition.ConditionValue}元");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                            {
                                                subStr += $"当天累计基础消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"当天累计基础消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                            {
                                                subStr += $"当天累计到访频次满{condition.ConditionValue}次，";
                                                subStrList.Add($"当天累计到访频次满{condition.ConditionValue}次");
                                            }
                                            break;
                                        case UpGradeTimeCondition.CurrentMonth:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                            {
                                                subStr += $"当月累计积分满{condition.ConditionValue}，";
                                                subStrList.Add($"当月累计积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                            {
                                                subStr += $"当月累计消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"当月累计消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                            {
                                                subStr += $"当月消费满{condition.ConditionValue}元，";
                                                subStrList.Add($"当月消费满{condition.ConditionValue}元");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                            {
                                                subStr += $"当月累计基础消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"当月累计基础消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                            {
                                                subStr += $"当月累计到访频次满{condition.ConditionValue}次，";
                                                subStrList.Add($"当月累计到访频次满{condition.ConditionValue}次");
                                            }

                                            break;
                                        case UpGradeTimeCondition.CurrentTotalYear:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                            {
                                                subStr += $"自升级为{item.CurrentMemberCardConfigTitle}之日起{condition.GradeTimeYearCondition.GetDesc()}内，累计积分满{condition.ConditionValue}，";
                                                subStrList.Add($"自升级为{item.CurrentMemberCardConfigTitle}之日起{condition.GradeTimeYearCondition.GetDesc()}内，累计积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                            {
                                                subStr += $"自升级为{item.CurrentMemberCardConfigTitle}之日起{condition.GradeTimeYearCondition.GetDesc()}内，累计消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"自升级为{item.CurrentMemberCardConfigTitle}之日起{condition.GradeTimeYearCondition.GetDesc()}内，累计消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                            {
                                                subStr += $"自升级为{item.CurrentMemberCardConfigTitle}之日起{condition.GradeTimeYearCondition.GetDesc()}内，消费满{condition.ConditionValue}元，";
                                                subStrList.Add($"自升级为{item.CurrentMemberCardConfigTitle}之日起{condition.GradeTimeYearCondition.GetDesc()}内，消费满{condition.ConditionValue}元");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                            {
                                                subStr += $"自升级为{item.CurrentMemberCardConfigTitle}之日起{condition.GradeTimeYearCondition.GetDesc()}内，累计基础消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"自升级为{item.CurrentMemberCardConfigTitle}之日起{condition.GradeTimeYearCondition.GetDesc()}内，累计基础消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                            {
                                                subStr += $"自升级为{item.CurrentMemberCardConfigTitle}之日起{condition.GradeTimeYearCondition.GetDesc()}内，累计到访频满{condition.ConditionValue}元，";
                                                subStrList.Add($"自升级为{item.CurrentMemberCardConfigTitle}之日起{condition.GradeTimeYearCondition.GetDesc()}内，累计到访频满{condition.ConditionValue}元");
                                            }

                                            break;
                                        case UpGradeTimeCondition.FiscalYear:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                            {
                                                subStr += $"本财年累计积分满{condition.ConditionValue}，";
                                                subStrList.Add($"本财年累计积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                            {
                                                subStr += $"本财年累计消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"本财年累计消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                            {
                                                subStr += $"本财年消费满{condition.ConditionValue}元，";
                                                subStrList.Add($"本财年消费满{condition.ConditionValue}元");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                            {
                                                subStr += $"本财年累计基础消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"本财年累计基础消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                            {
                                                subStr += $"本财年累计到访频次满{condition.ConditionValue}次，";
                                                subStrList.Add($"本财年累计到访频次满{condition.ConditionValue}次");
                                            }

                                            break;
                                        case UpGradeTimeCondition.ForThreeMonth:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                            {
                                                subStr += $"连续三个月累计积分满{condition.ConditionValue}，";
                                                subStrList.Add($"连续三个月累计积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                            {
                                                subStr += $"连续三个月累计消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"连续三个月累计消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                            {
                                                subStr += $"连续三个月消费满{condition.ConditionValue}元，";
                                                subStrList.Add($"连续三个月消费满{condition.ConditionValue}元");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                            {
                                                subStr += $"连续三个月累计基础消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"连续三个月累计基础消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                            {
                                                subStr += $"连续三个月累计到访频次满{condition.ConditionValue}次，";
                                                subStrList.Add($"连续三个月累计到访频次满{condition.ConditionValue}次");
                                            }

                                            break;
                                        case UpGradeTimeCondition.RecentlyOne180Days:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                            {
                                                subStr += $"最近180天累计积分满{condition.ConditionValue}，";
                                                subStrList.Add($"最近180天累计积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                            {
                                                subStr += $"最近180天累计消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"最近180天累计消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                            {
                                                subStr += $"最近180天消费满{condition.ConditionValue}元，";
                                                subStrList.Add($"最近180天消费满{condition.ConditionValue}元");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                            {
                                                subStr += $"最近180天累计基础消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"最近180天累计基础消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                            {
                                                subStr += $"最近180天累计到访频次满{condition.ConditionValue}次，";
                                                subStrList.Add($"最近180天累计到访频次满{condition.ConditionValue}次");
                                            }

                                            break;
                                        case UpGradeTimeCondition.RecentlyOneNinetyDays:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                            {
                                                subStr += $"最近90天累计积分满{condition.ConditionValue}，";
                                                subStrList.Add($"最近90天累计积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                            {
                                                subStr += $"最近90天累计消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"最近90天累计消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                            {
                                                subStr += $"最近90天消费满{condition.ConditionValue}元，";
                                                subStrList.Add($"最近90天消费满{condition.ConditionValue}元");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                            {
                                                subStr += $"最近90天累计基础消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"最近90天累计基础消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                            {
                                                subStr += $"最近90天累计到访频次满{condition.ConditionValue}次，";
                                                subStrList.Add($"最近90天累计到访频次满{condition.ConditionValue}次");
                                            }

                                            break;
                                        case UpGradeTimeCondition.RecentlyOneThirtyDays:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                            {
                                                subStr += $"最近30天累计积分满{condition.ConditionValue}，";
                                                subStrList.Add($"最近30天消费满{condition.ConditionValue}元");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                            {
                                                subStr += $"最近30天累计消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"最近30天累计消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                            {
                                                subStr += $"最近30天消费满{condition.ConditionValue}元，";
                                                subStrList.Add($"最近30天消费满{condition.ConditionValue}元");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                            {
                                                subStr += $"最近30天累计基础消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"最近30天累计基础消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                            {
                                                subStr += $"最近30天累计到访频次满{condition.ConditionValue}次，";
                                                subStrList.Add($"最近30天累计到访频次满{condition.ConditionValue}次");
                                            }
                                            break;
                                        case UpGradeTimeCondition.RecentlyOneYear:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                            {
                                                subStr += $"最近一年累计积分满{condition.ConditionValue}，";
                                                subStrList.Add($"最近一年累计积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                            {
                                                subStr += $"最近一年累计消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"最近一年累计消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                            {
                                                subStr += $"最近一年消费满{condition.ConditionValue}元，";
                                                subStrList.Add($"最近一年消费满{condition.ConditionValue}元");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                            {
                                                subStr += $"最近一年累计基础消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"最近一年累计基础消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                            {
                                                subStr += $"最近一年累计到访频次满{condition.ConditionValue}次，";
                                                subStrList.Add($"最近一年累计到访频次满{condition.ConditionValue}次");
                                            }

                                            break;
                                        case UpGradeTimeCondition.TotalYear:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                            {
                                                subStr += $"办卡之日起{condition.GradeTimeYearCondition.GetDesc()}内，累计积分满{condition.ConditionValue}，";
                                                subStrList.Add($"办卡之日起{condition.GradeTimeYearCondition.GetDesc()}内，累计积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                            {
                                                subStr += $"办卡之日起{condition.GradeTimeYearCondition.GetDesc()}内，累计消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"办卡之日起{condition.GradeTimeYearCondition.GetDesc()}内，累计消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                            {
                                                subStr += $"办卡之日起{condition.GradeTimeYearCondition.GetDesc()}内，消费满{condition.ConditionValue}元，";
                                                subStrList.Add($"办卡之日起{condition.GradeTimeYearCondition.GetDesc()}内，消费满{condition.ConditionValue}元");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                            {
                                                subStr += $"办卡之日起{condition.GradeTimeYearCondition.GetDesc()}内，累计基础消费积分满{condition.ConditionValue}，";
                                                subStrList.Add($"办卡之日起{condition.GradeTimeYearCondition.GetDesc()}内，累计基础消费积分满{condition.ConditionValue}");
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                            {
                                                subStr += $"办卡之日起{condition.GradeTimeYearCondition.GetDesc()}内，累计到访频次满{condition.ConditionValue}次，";
                                                subStrList.Add($"办卡之日起{condition.GradeTimeYearCondition.GetDesc()}内，累计到访频次满{condition.ConditionValue}次");
                                            }
                                            break;
                                    }
                                }
                                if (!string.IsNullOrEmpty(subStr))
                                {
                                    subStr = subStr.Substring(0, subStr.Length - 1);
                                }
                                //str = str + subStr + "可升级为" + item.PositionMemberCardConfigTitle;
                                upList.Add(subStr);
                                if (item.ConditionType == 2)
                                {
                                    upListAnd.Add(curCardTitle + string.Join("且", subStrList.ToArray()));
                                }
                                else
                                {
                                    upListOr.Add(curCardTitle + string.Join("或", subStrList.ToArray()));
                                }
                            }
                        }
                        if (degradeList != null && degradeList.Count > 0 && response.Data.IsCardAutoDegrade)
                        {
                            //var _degradeList = degradeList.OrderBy(x => x.PositionCardLevel);
                            foreach (var item in degradeList)
                            {
                                if (item.GradeConditionList == null || item.GradeConditionList.Count == 0)
                                {
                                    continue;
                                }
                                var curCardTitle = string.Empty;
                                if (item.CurrentMemberCardConfigID != -1)
                                {
                                    curCardTitle = memberCardList.FirstOrDefault(t => t.ID == item.CurrentMemberCardConfigID)?.Title;
                                }
                                var str = curCardTitle;
                                foreach (var condition in item.GradeConditionList)
                                {
                                    var gradeYearConditionStr = string.Empty;
                                    switch (condition.DeGradeTimeCondition)
                                    {
                                        case DeGradeTimeCondition.CurrentTotalYear:
                                            switch (condition.GradeTimeYearCondition)
                                            {
                                                case GradeYearCondition.OneYear:
                                                case GradeYearCondition.TwoYear:
                                                case GradeYearCondition.ThreeYear:
                                                case GradeYearCondition.FourYear:
                                                case GradeYearCondition.FiveYear:
                                                    gradeYearConditionStr = $"{condition.GradeTimeYearCondition.GetValue()}年";
                                                    break;
                                                case GradeYearCondition.ThreeMonth:
                                                    gradeYearConditionStr = "3个月";
                                                    break;
                                                case GradeYearCondition.SixMonth:
                                                    gradeYearConditionStr = "6个月";
                                                    break;
                                                case GradeYearCondition.NineMonth:
                                                    gradeYearConditionStr = "9个月";
                                                    break;
                                                case GradeYearCondition.CustomYear:
                                                    gradeYearConditionStr = $"{condition.CustomNumber}年";
                                                    break;
                                                case GradeYearCondition.CustomMonth:
                                                    gradeYearConditionStr = $"{condition.CustomNumber}个月";
                                                    break;
                                                case GradeYearCondition.CustomDay:
                                                    gradeYearConditionStr = $"{condition.CustomNumber}日";
                                                    break;
                                                case GradeYearCondition.CustomYearOnDate:
                                                    gradeYearConditionStr = $"{condition.CustomNumber}年后{FormatCustomMonthDay(condition.CustomNumber, condition.CustomMonthDay)}";
                                                    break;
                                            };

                                            if (condition.DeGradeCondition == DeGradeCondition.BonusLess)
                                            {
                                                str += $"自升级为{item.CurrentMemberCardConfigTitle}之日起{gradeYearConditionStr}内，累计积分不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.MoneyLess)
                                            {
                                                str += $"自升级为{item.CurrentMemberCardConfigTitle}之日起{gradeYearConditionStr}内，累计消费不满{condition.ConditionValue}元，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.ConsumeTimeLess)
                                            {
                                                str += $"自升级为{item.CurrentMemberCardConfigTitle}之日起{gradeYearConditionStr}内，累计消费次数不满{condition.ConditionValue}次，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.ConsumeBonusLess)
                                            {
                                                str += $"自升级为{item.CurrentMemberCardConfigTitle}之日起{gradeYearConditionStr}内，累计消费积分不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.DayConsumeLess)
                                            {
                                                str += $"自升级为{item.CurrentMemberCardConfigTitle}之日起{gradeYearConditionStr}内，最高单日消费金额不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.CumulativeConsumeBonus)
                                            {
                                                str += $"自升级为{item.CurrentMemberCardConfigTitle}之日起{gradeYearConditionStr}内，累计基础消费积分不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.CumulativeVisitrate)
                                            {
                                                str += $"自升级为{item.CurrentMemberCardConfigTitle}之日起{gradeYearConditionStr}内，累计到访频次不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            break;
                                        case DeGradeTimeCondition.FiscalYear:
                                            if (condition.DeGradeCondition == DeGradeCondition.BonusLess)
                                            {
                                                str += $"本财年，累计积分不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.MoneyLess)
                                            {
                                                str += $"本财年，累计消费不满{condition.ConditionValue}元，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.ConsumeTimeLess)
                                            {
                                                str += $"本财年，累计消费不满{condition.ConditionValue}次，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.ConsumeBonusLess)
                                            {
                                                str += $"本财年，累计消费积分不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.DayConsumeLess)
                                            {
                                                str += $"本财年，最高单日消费金额不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.CumulativeConsumeBonus)
                                            {
                                                str += $"本财年，累计基础消费积分不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.CumulativeVisitrate)
                                            {
                                                str += $"本财年，累计到访频次不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            break;
                                        case DeGradeTimeCondition.RecentlyOneYear:
                                            if (condition.DeGradeCondition == DeGradeCondition.BonusLess)
                                            {
                                                str += $"最近一年，累计积分不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.MoneyLess)
                                            {
                                                str += $"最近一年，累计消费不满{condition.ConditionValue}元，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.ConsumeTimeLess)
                                            {
                                                str += $"最近一年，累计消费不满{condition.ConditionValue}次，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.ConsumeBonusLess)
                                            {
                                                str += $"最近一年，累计消费积分不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.DayConsumeLess)
                                            {
                                                str += $"最近一年，最高单日消费金额不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.CumulativeConsumeBonus)
                                            {
                                                str += $"最近一年，累计基础消费积分不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.CumulativeVisitrate)
                                            {
                                                str += $"最近一年，累计到访频次不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            break;
                                    }

                                }
                                if (!string.IsNullOrEmpty(str))
                                {
                                    str = str.Substring(0, str.Length - 1);
                                }
                                deList.Add(str);
                            }
                        }

                        mcGradeRule.UpgradeListOr = upListOr;
                        mcGradeRule.UpgradeListAnd = upListAnd;
                        mcGradeRule.UpgradeList = upList;
                        mcGradeRule.DownGradeList = deList;
                        if ((mcGradeRule.UpgradeList != null && mcGradeRule.UpgradeList.Count > 0) || (mcGradeRule.DownGradeList != null && mcGradeRule.DownGradeList.Count > 0))
                        {
                            result.Data.MCGradeChangeRuleList.Add(mcGradeRule);
                        }
                    }
                }
            }
            return result;
        }
        #endregion

        /// <summary>
        /// 会员攻略-获取升降级规则描述
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.MemberCardGradeChangeRuleModelResponse> GetGradeChangeRuleList([FromBody] ApiCModel.MemberCardGradeChangeRuleModelRequest request)
        {
            ApiCModel.MemberCardGradeChangeRuleModelResponse result = new ApiCModel.MemberCardGradeChangeRuleModelResponse();
            result.Data = new ApiCModel.MemberCardGradeChangeRuleModel();
            if (request == null || request.MallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            MallCardSettingGetRequest reqMCS = new MallCardSettingGetRequest()
            {
                MallID = request.MallID,
            };

            MallCardSettingResponse response = await Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMCS);

            //判断是否有会员卡配置项
            if (response.Code != CodeEnum.Success.GetValue())
            {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            }

            if (response.Data.IsCardAutoUpgrade == false && response.Data.IsCardAutoDegrade == false)
            {
                result.Data.ShowType = 0;
                return result;
            }
            else if (response.Data.IsCardAutoUpgrade == true && response.Data.IsCardAutoDegrade == false)
            {
                result.Data.ShowType = 2;
            }
            else if (response.Data.IsCardAutoUpgrade == false && response.Data.IsCardAutoDegrade == true)
            {
                result.Data.ShowType = 3;
            }
            else
            {
                result.Data.ShowType = 1;
            }

            GradeChangeRuleV2CModelRequest gcrRequest = new GradeChangeRuleV2CModelRequest()
            {
                MallID = request.MallID,
                UserID = UID
            };

            var gradeResult = await Service.Client.APIClient.GetInstance.GetGradeChangeRuleV2ListAsync(gcrRequest);
            if (gradeResult.Code == 1)
            {
                var list = gradeResult.Data;
                if (list != null && list.Count > 0)
                {
                    //升级
                    var upgradeList = list.FindAll(x => x.GradeType == GradeType.Upgrade);
                    //降级
                    var degradeList = list.FindAll(x => x.GradeType == GradeType.Degrade);
                    List<string> upList = new List<string>();//升级
                    List<string> deList = new List<string>();//降级
                    if (upgradeList != null && upgradeList.Count > 0)
                    {
                        var _upgradeList = upgradeList.OrderBy(x => x.PositionCardLevel);
                        foreach (var item in _upgradeList)
                        {
                            if (item.GradeConditionList == null || item.GradeConditionList.Count == 0)
                            {
                                continue;
                            }

                            var str = item.CurrentMemberCardConfigID == -1 ? item.PositionMemberCardConfigTitle + ": " : item.CurrentMemberCardConfigTitle + "升级为" + item.PositionMemberCardConfigTitle + ": ";
                            var subStr = "";
                            foreach (var condition in item.GradeConditionList)
                            {
                                subStr += (string.IsNullOrEmpty(subStr) ? string.Empty : "或");
                                switch (condition.UpGradeTimeCondition)
                                {
                                    case UpGradeTimeCondition.AllTime:

                                        if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                        {
                                            subStr += "累计积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                        {
                                            subStr += "消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                        {
                                            subStr += "消费满" + condition.ConditionValue + "元，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                        {
                                            subStr += "累计基础消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                        {
                                            subStr += "累计到访频次满" + condition.ConditionValue + "次，";
                                        }

                                        break;
                                    case UpGradeTimeCondition.CurrentDay:

                                        if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                        {
                                            subStr += "当天累计积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                        {
                                            subStr += "当天累计消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                        {
                                            subStr += "当天消费满" + condition.ConditionValue + "元，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                        {
                                            subStr += "当天累计基础消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                        {
                                            subStr += "当天累计到访频次满" + condition.ConditionValue + "次，";
                                        }

                                        break;
                                    case UpGradeTimeCondition.CurrentMonth:

                                        if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                        {
                                            subStr += "当月累计积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                        {
                                            subStr += "当月累计消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                        {
                                            subStr += "当月消费满" + condition.ConditionValue + "元，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                        {
                                            subStr += "当月累计基础消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                        {
                                            subStr += "当月累计到访频次满" + condition.ConditionValue + "次，";
                                        }

                                        break;
                                    case UpGradeTimeCondition.CurrentTotalYear:

                                        if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                        {
                                            subStr += "自升级为" + item.CurrentMemberCardConfigTitle + "之日起" + condition.GradeTimeYearCondition.GetDesc() + "内，累计积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                        {
                                            subStr += "自升级为" + item.CurrentMemberCardConfigTitle + "之日起" + condition.GradeTimeYearCondition.GetDesc() + "内，累计消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                        {
                                            subStr += "自升级为" + item.CurrentMemberCardConfigTitle + "之日起" + condition.GradeTimeYearCondition.GetDesc() + "内，消费满" + condition.ConditionValue + "元，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                        {
                                            subStr += "自升级为" + item.CurrentMemberCardConfigTitle + "之日起" + condition.GradeTimeYearCondition.GetDesc() + "内，累计基础消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                        {
                                            subStr += "自升级为" + item.CurrentMemberCardConfigTitle + "之日起" + condition.GradeTimeYearCondition.GetDesc() + "内，累计到访频次满" + condition.ConditionValue + "次，";
                                        }

                                        break;
                                    case UpGradeTimeCondition.FiscalYear:

                                        if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                        {
                                            subStr += "本财年累计积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                        {
                                            subStr += "本财年累计消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                        {
                                            subStr += "本财年消费满" + condition.ConditionValue + "元，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                        {
                                            subStr += "本财年累计基础消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                        {
                                            subStr += "本财年累计到访频次满" + condition.ConditionValue + "次，";
                                        }

                                        break;
                                    case UpGradeTimeCondition.ForThreeMonth:

                                        if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                        {
                                            subStr += "连续三个月累计积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                        {
                                            subStr += "连续三个月累计消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                        {
                                            subStr += "连续三个月消费满" + condition.ConditionValue + "元，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                        {
                                            subStr += "连续三个月累计基础消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                        {
                                            subStr += "连续三个月累计到访频次满" + condition.ConditionValue + "次，";
                                        }
                                        break;
                                    case UpGradeTimeCondition.RecentlyOne180Days:

                                        if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                        {
                                            subStr += "最近180天累计积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                        {
                                            subStr += "最近180天累计消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                        {
                                            subStr += "最近180天消费满" + condition.ConditionValue + "元，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                        {
                                            subStr += "最近180天累计基础消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                        {
                                            subStr += "最近180天累计到访频次满" + condition.ConditionValue + "次，";
                                        }

                                        break;
                                    case UpGradeTimeCondition.RecentlyOneNinetyDays:

                                        if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                        {
                                            subStr += "最近90天累计积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                        {
                                            subStr += "最近90天累计消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                        {
                                            subStr += "最近90天消费满" + condition.ConditionValue + "元，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                        {
                                            subStr += "最近90天累计基础消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                        {
                                            subStr += "最近90天累计到访频次满" + condition.ConditionValue + "次，";
                                        }

                                        break;
                                    case UpGradeTimeCondition.RecentlyOneThirtyDays:

                                        if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                        {
                                            subStr += "最近30天累计积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                        {
                                            subStr += "最近30天累计消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                        {
                                            subStr += "最近30天消费满" + condition.ConditionValue + "元，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                        {
                                            subStr += "最近30天累计基础消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                        {
                                            subStr += "最近30天累计到访频次满" + condition.ConditionValue + "次，";
                                        }

                                        break;
                                    case UpGradeTimeCondition.RecentlyOneYear:

                                        if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                        {
                                            subStr += "最近一年累计积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                        {
                                            subStr += "最近一年累计消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                        {
                                            subStr += "最近一年消费满" + condition.ConditionValue + "元，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                        {
                                            subStr += "最近一年累计基础消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                        {
                                            subStr += "最近一年累计到访频次满" + condition.ConditionValue + "次，";
                                        }

                                        break;
                                    case UpGradeTimeCondition.TotalYear:

                                        if (condition.UpGradeCondition == UpGradeCondition.BonusGreater)
                                        {
                                            subStr += "办卡之日起" + condition.GradeTimeYearCondition.GetDesc() + "内，累计积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                        {
                                            subStr += "办卡之日起" + condition.GradeTimeYearCondition.GetDesc() + "内，累计消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                        {
                                            subStr += "办卡之日起" + condition.GradeTimeYearCondition.GetDesc() + "内，消费满" + condition.ConditionValue + "元，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                                        {
                                            subStr += "办卡之日起" + condition.GradeTimeYearCondition.GetDesc() + "内，累计基础消费积分满" + condition.ConditionValue + "，";
                                        }
                                        else if (condition.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                                        {
                                            subStr += "办卡之日起" + condition.GradeTimeYearCondition.GetDesc() + "内，累计到访频次满" + condition.ConditionValue + "次，";
                                        }
                                        break;
                                }
                            }

                            str = str + subStr + "可升级为" + item.PositionMemberCardConfigTitle;
                            upList.Add(str);
                            //var str = "";
                            //if (item.UpGradeTimeCondition == UpGradeTimeCondition.RecentlyOneYear)
                            //{
                            //    str = item.CurrentMemberCardConfigTitle + "→" + item.PositionMemberCardConfigTitle + "：最近一年,在" + item.CurrentMemberCardConfigTitle + "等级时获得积分大于等于" + item.BonusCondition + ",可自动升级为" + item.PositionMemberCardConfigTitle;
                            //}
                            //else if (item.UpGradeTimeCondition == UpGradeTimeCondition.AllTime)
                            //{
                            //    str = item.CurrentMemberCardConfigTitle + "→" + item.PositionMemberCardConfigTitle + "：在" + item.CurrentMemberCardConfigTitle + "等级时获得积分大于等于" + item.BonusCondition + ",可自动升级为" + item.PositionMemberCardConfigTitle;
                            //}
                            //if(item.UpGradeTimeCondition== UpGradeTimeCondition.RecentlyOneYear)
                            //{
                            //    str = "升级到" + item.CurrentMemberCardConfigTitle + item.UpGradeTimeCondition.GetDesc() + ",积分" + item.UpGradeBonusCondition.GetDesc() + item.BonusCondition+"自动升级到"+ item.PositionMemberCardConfigTitle;
                            //}else if(item.UpGradeTimeCondition== UpGradeTimeCondition.AllTime)
                            //{
                            //    str = "积分" + item.UpGradeBonusCondition.GetDesc() + item.BonusCondition + "自动升级到" + item.PositionMemberCardConfigTitle;
                            //}
                            //str = "积分大于等于" + item.BonusCondition + ",自动升级为" + item.PositionMemberCardConfigTitle;
                            //upList.Add(str);
                        }
                    }
                    if (degradeList != null && degradeList.Count > 0)
                    {
                        var _degradeList = degradeList.OrderBy(x => x.PositionCardLevel);
                        foreach (var item in _degradeList)
                        {
                            var str = "";
                            if (item.GradeConditionList == null || item.GradeConditionList.Count == 0)
                            {
                                continue;
                            }

                            foreach (var condition in item.GradeConditionList)
                            {
                                switch (condition.DeGradeTimeCondition)
                                {
                                    case DeGradeTimeCondition.CurrentTotalYear:
                                        if (condition.DeGradeCondition == DeGradeCondition.BonusLess)
                                        {
                                            str += item.CurrentMemberCardConfigTitle + ": 自升级为" + item.CurrentMemberCardConfigTitle + "之日起" + condition.GradeTimeYearCondition.GetDesc() + "内，累计积分不满" + condition.ConditionValue + "，降级为" + item.PositionMemberCardConfigTitle;
                                        }
                                        else if (condition.DeGradeCondition == DeGradeCondition.MoneyLess)
                                        {
                                            str += item.CurrentMemberCardConfigTitle + ": 自升级为" + item.CurrentMemberCardConfigTitle + "之日起" + condition.GradeTimeYearCondition.GetDesc() + "内，累计消费不满" + condition.ConditionValue + "元，降级为" + item.PositionMemberCardConfigTitle;
                                        }
                                        else if (condition.DeGradeCondition == DeGradeCondition.ConsumeBonusLess)
                                        {
                                            str += item.CurrentMemberCardConfigTitle + ": 自升级为" + item.CurrentMemberCardConfigTitle + "之日起" + condition.GradeTimeYearCondition.GetDesc() + "内，累计消费积分不满" + condition.ConditionValue + "，降级为" + item.PositionMemberCardConfigTitle;
                                        }
                                        else if (condition.DeGradeCondition == DeGradeCondition.ConsumeTimeLess)
                                        {
                                            str += item.CurrentMemberCardConfigTitle + ": 自升级为" + item.CurrentMemberCardConfigTitle + "之日起" + condition.GradeTimeYearCondition.GetDesc() + "内，累计消费次数不满" + condition.ConditionValue + "次，降级为" + item.PositionMemberCardConfigTitle;
                                        }

                                        break;
                                    case DeGradeTimeCondition.FiscalYear:
                                        if (condition.DeGradeCondition == DeGradeCondition.BonusLess)
                                        {
                                            str += item.CurrentMemberCardConfigTitle + ": 本财年，累计积分不满" + condition.ConditionValue + "，降级为" + item.PositionMemberCardConfigTitle;
                                        }
                                        else if (condition.DeGradeCondition == DeGradeCondition.MoneyLess)
                                        {
                                            str += item.CurrentMemberCardConfigTitle + ": 本财年，累计消费不满" + condition.ConditionValue + "元，降级为" + item.PositionMemberCardConfigTitle;
                                        }
                                        else if (condition.DeGradeCondition == DeGradeCondition.ConsumeBonusLess)
                                        {
                                            str += item.CurrentMemberCardConfigTitle + ": 本财年，累计消费积分不满" + condition.ConditionValue + "，降级为" + item.PositionMemberCardConfigTitle;
                                        }
                                        else if (condition.DeGradeCondition == DeGradeCondition.ConsumeTimeLess)
                                        {
                                            str += item.CurrentMemberCardConfigTitle + ": 本财年，累计消费次数不满" + condition.ConditionValue + "次，降级为" + item.PositionMemberCardConfigTitle;
                                        }
                                        break;
                                    case DeGradeTimeCondition.RecentlyOneYear:
                                        if (condition.DeGradeCondition == DeGradeCondition.BonusLess)
                                        {
                                            str += item.CurrentMemberCardConfigTitle + ": 最近一年，累计积分不满" + condition.ConditionValue + "，降级为" + item.PositionMemberCardConfigTitle;
                                        }
                                        else if (condition.DeGradeCondition == DeGradeCondition.MoneyLess)
                                        {
                                            str += item.CurrentMemberCardConfigTitle + ": 最近一年，累计消费不满" + condition.ConditionValue + "元，降级为" + item.PositionMemberCardConfigTitle;
                                        }
                                        else if (condition.DeGradeCondition == DeGradeCondition.ConsumeBonusLess)
                                        {
                                            str += item.CurrentMemberCardConfigTitle + ": 最近一年，累计消费积分不满" + condition.ConditionValue + "，降级为" + item.PositionMemberCardConfigTitle;
                                        }
                                        else if (condition.DeGradeCondition == DeGradeCondition.ConsumeTimeLess)
                                        {
                                            str += item.CurrentMemberCardConfigTitle + ": 最近一年，累计消费次数不满" + condition.ConditionValue + "次，降级为" + item.PositionMemberCardConfigTitle;
                                        }
                                        break;
                                }

                            }

                            deList.Add(str);
                            // var str = "";
                            //str = item.CurrentMemberCardConfigTitle + "→" + item.PositionMemberCardConfigTitle + "：最近一年,在" + item.CurrentMemberCardConfigTitle + "等级时获得积分小于等于" + item.BonusCondition + ",自动降级为" + item.PositionMemberCardConfigTitle;
                            //if (item.UpGradeTimeCondition == UpGradeTimeCondition.RecentlyOneYear)
                            //{
                            //    str = "升级到" + item.CurrentMemberCardConfigID + item.UpGradeTimeCondition.GetDesc() + ",积分" + item.UpGradeBonusCondition.GetDesc() + item.BonusCondition + "自动升级到" + item.PositionMemberCardConfigID;
                            //}
                            //else if (item.UpGradeTimeCondition == UpGradeTimeCondition.AllTime)
                            //{
                            //    str = "积分" + item.UpGradeBonusCondition.GetDesc() + item.BonusCondition + "自动升级到" + item.PositionMemberCardConfigID;
                            //}
                            //str = "积分小于等于" + item.BonusCondition + ",自动降级为" + item.PositionMemberCardConfigTitle;
                            //deList.Add(str);
                        }
                    }

                    result.Code = 1;
                    result.Data.UpgradeList = upList;
                    result.Data.DownGradeList = deList;
                }
            }
            return result;
        }


        /// <summary>
        /// 会员攻略-获取会员卡升级条件&保级条件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.GradeMarginConditionCModelResponse> GetMallCardUpCondition([FromBody] ApiCModel.GradeMarginConditionCModelRequest request)
        {
            request.UserID = UID;
            return await userBusiness.GetMallCardUpConditionAsync(request);
        }

        /// <summary>
        /// 会员攻略-获取会员卡升级条件&保级条件2.0版本（保级条件返回多条，暂定制使用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.GradeMarginConditionCModelResponse> GetMallCardUpConditionV2([FromBody] ApiCModel.GradeMarginConditionCModelRequest request)
        {
            request.UserID = UID;
            return await userBusiness.GetMallCardUpConditionV2Async(request);
        }

        /// <summary>
        /// 会员攻略-获取会员卡等级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.MemberRaidersCardModelResponse> GetMemberRaidersCard([FromBody] ApiCModel.MemberRaidersCardModelRequest request)
        {
            ApiCModel.MemberRaidersCardModelResponse result = new ApiCModel.MemberRaidersCardModelResponse();
            result.Data = new ApiCModel.MemberRaidersCardModel();
            List<ApiCModel.MemberRaidersCardConfigModel> list = new List<ApiCModel.MemberRaidersCardConfigModel>();

            if (request == null || request.MallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            MemberCardConfigRequest mccRequest = new MemberCardConfigRequest()
            {
                MallID = request.MallID
            };

            MallCardGetRequest mcRequest = new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = UID
            };

            var mallCard = await Service.Client.APIClient.GetInstance.GetMallCardAsync(mcRequest);

            if (mallCard.Code == CodeEnum.Success.GetValue())
            {
                if (mallCard.Data != null && mallCard.Data.CardTypeID.HasValue)
                {
                    result.Data.MenberCardConfigID = mallCard.Data.CardTypeID.Value;
                }
            }

            var memberCardConfigResult = Service.Client.APIClient.GetInstance.GetMemberCardConfig(mccRequest);
            if (memberCardConfigResult.Code == CodeEnum.Success.GetValue())
            {
                if (memberCardConfigResult.Data != null && memberCardConfigResult.Data.Count > 0)
                {
                    memberCardConfigResult.Data.ForEach((t) =>
                    {
                        list.Add(new ApiCModel.MemberRaidersCardConfigModel()
                        {
                            ID = t.ID,
                            Title = t.Title,
                            CardLevel = t.CardLevel
                        });
                    });
                }
            }
            result.Data.MemberCardConfigList = list;
            return result;
        }

        #endregion

        #endregion

        #region 会员行为，获取会员卡信息，及跳转的URL【大pos】
        /// <summary>
        /// 获取会员卡信息，及跳转的URL【大pos】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.InnerAPIMallCardResponse> MemberBehavior(ApiCModel.InnerAPIMallCardRequest request)
        {
            ApiCModel.InnerAPIMallCardResponse result = new ApiCModel.InnerAPIMallCardResponse();
            result.Data = new ApiCModel.InnerAPIMallCardCModel();
            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result.Data.MallID = request.MallID;

            //是否拥有会员卡
            MallCardGetRequest reqMC = new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = UID
            };
            var resMC = await Service.Client.APIClient.GetInstance.GetMallCardAsync(reqMC);
            if (resMC.Code == CodeEnum.Success.GetValue())
            {
                result.Data.IsHasMallCard = true;
                result.Data.CardNo = resMC.Data.CardNo;
                result.Data.CardTitle = resMC.Data.CardTitle;
            }
            else
            {
                result.Data.IsHasMallCard = false;
            }


            //获取会员卡配置信息
            MallCardSettingGetRequest reqMCS = new MallCardSettingGetRequest()
            {
                MallID = request.MallID,
            };
            var resMCS = await Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMCS);
            if (resMCS.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMCS.Code;
                result.Message = resMCS.Message;
                return result;
            }
            int type = 0;
            string url = "";
            if (!result.Data.IsHasMallCard)//如果没有卡
            {
                if (resMCS.Data.IsThirdCRM)//如果是第三方会员卡，开卡
                {
                    if (resMCS.Data.IsOpenCard && resMCS.Data.IsBingCard)
                    {
                        type = 3;
                        url = "/obc";
                    }
                    else if (resMCS.Data.IsOpenCard)
                    {
                        type = 1;
                        url = "/obc";
                    }
                    else if (resMCS.Data.IsBingCard)
                    {
                        type = 2;
                        url = "/obc";
                    }
                }
                else//如果是第三方会员卡，判断开关
                {
                    type = 1;
                    url = "/obc";
                }
            }
            else
            {
                if (resMCS.Data.IsThirdCRM && resMCS.Data.IsChangeMallCard)
                {
                    type = 4;
                    url = "/ChangeCard";
                }
            }
            result.Data.Type = type;
            result.Data.Url = Config.SiteDomain_UserCenter + request.MallID + url;

            return result;
        }
        #endregion

        #region 退出登录
        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel> LoginOut(LoginOutRequest request)
        {
            Service.ContractModel.LoginOutRequest requestmodel = new Service.ContractModel.LoginOutRequest();
            requestmodel.UserID = UID;
            var token = request.Header.Token;
            if (token.IndexOf(',') > -1)
            {
                token = token.Split(',')[0];
            }
            requestmodel.Header.Token = token;
            requestmodel.MallID = request.MallID;
            requestmodel.OpenID = request.OpenID;
            if (request.SNSType != 0)
            {
                requestmodel.SNSType = request.SNSType;
            }
            return await Service.Client.APIClient.GetInstance.LoginOutAsync(requestmodel);
        }
        #endregion

        #region 新人礼包
        /// <summary>
        /// 新人礼包
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<GetUserGiftPackageResponse> GetUserGiftPackage(GetUserGiftPackageRequest request)
        {
            request.UserID = UID;
            return await Service.Client.APIClient.GetInstance.GetUserGiftPackageAsync(request);
        }
        #endregion

        #region 自助积分

        /// <summary>
        /// 自助积分获取会员卡信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<MallCardGetResponse> GetMallCardInfo([FromBody] MallCardGetRequest request)
        {
            //获取会员卡信息
            request.UserID = UID;
            return await Service.Client.APIClient.GetInstance.GetMallCardAsync(request);
        }
        [CheckUserToken]
        [HttpPost]
        public async Task<MallCardGetResponse> GetMallCardInfo_Encrypt([FromBody] MallCardGetRequest request)
        {
            //获取会员卡信息
            request.UserID = UID;
            var res = await Service.Client.APIClient.GetInstance.GetMallCardAsync(request);
            if (res != null && res.Data != null)
            {
                if (!string.IsNullOrEmpty(res.Data.Mobile))
                {
                    res.Data.Mobile = RSAUtraUtil.Encrypt_AES(res.Data.Mobile);
                }
                if (!string.IsNullOrEmpty(res.Data.UserName))
                {
                    res.Data.UserName = RSAUtraUtil.Encrypt_AES(res.Data.UserName);
                }
            }
            return res;
        }

        /// <summary>
        /// 拍照积分记录登记
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel> RegisterPosTicket([FromBody] RegisterPosTicketRequest request)
        {
            request.UID = UID;
            try
            {
                if (!string.IsNullOrEmpty(request.DeviceID) && request.DeviceID.Length > 30)
                {
                    return Errors("POS机号太长");
                }
                if (!string.IsNullOrEmpty(request.ShopName) && request.ShopName.Length > 60)
                {
                    return Errors("商户名称太长");
                }
                if (request.Amount > 99999999)
                {
                    return Errors("金额超出最大限制");
                }
                if (string.IsNullOrEmpty(request.TradeTimeStr))
                {
                    request.TradeTime = null;
                }
                else
                {
                    DateTime t = DateTime.Now;

                    if (DateTime.TryParse(request.TradeTimeStr, out t))
                    {
                        request.TradeTime = Convert.ToDateTime(request.TradeTimeStr);
                    }
                    else
                    {
                        return Errors("消费时间格式不正确");
                    }
                    //if (request.TradeTime > DateTime.Now)
                    //{
                    //    return Errors("消费时间不能大于当前时间");
                    //}
                }
                if (!string.IsNullOrEmpty(request.Additional1) && request.Additional1.Length > 100)
                {
                    return Errors("附加1内容太长");
                }
                if (!string.IsNullOrEmpty(request.Additional2) && request.Additional2.Length > 100)
                {
                    return Errors("附加2内容太长");
                }

                var checkRes = await ClientUser.Service.Client.APIClient.GetInstance.CheckPosTicketBonusIsExistAsync(new CheckPTBonusIsExistRequest()
                {
                    MallID = request.MallID,
                    UID = request.UID,
                    PosTicketPhotoList = request.PosTicketPhotoList,
                    ShopID = request.ShopID,
                    Amount = request.Amount,
                    TradeTime = request.TradeTime,
                    DeviceID = request.DeviceID,
                    SerialNo = request.SerialNo,
                    Additional1 = request.Additional1,
                    Additional2 = request.Additional2,
                    PayType = request.PayType
                });

                if (checkRes.Code == CodeEnum.Success.GetValue())
                {
                    if (checkRes.Data != null && checkRes.Data.IsExist)
                    {
                        ResponseModel rest = new ResponseModel();
                        rest.Code = -1;
                        rest.Message = "不可重复提交相同的申请！";
                        return rest;
                    }
                }
                else
                {
                    ResponseModel rest = new ResponseModel();
                    rest.Code = checkRes.Code;
                    rest.Message = checkRes.Message;
                    return rest;
                }

                return await ClientUser.Service.Client.APIClient.GetInstance.RegisterPosTicketAsync(request);
            }
            catch (Exception)
            {
                ResponseModel rest = new ResponseModel();
                rest.Code = -1;
                rest.Message = "参数错误";
                return rest;
            }
        }
        #region AI小票相关API接口
        /// <summary>
        /// 拍照积分记录登记(旧版小票小程序提交)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //[CheckUserToken]
        [HttpPost]
        public async Task<Mc.Consume.Service.ContractModel.AddPosTicketResponse> RegisterPosTicketAuto([FromBody] Mc.Consume.Service.ContractModel.AddPosTicketRequest request)
        {
            long userid = request.UID != 0 ? request.UID : UID;
            Mc.Consume.Service.ContractModel.AddPosTicketResponse res = new Consume.Service.ContractModel.AddPosTicketResponse();
            request.UID = userid;
            try
            {
                UserReceiptDiscern userrecipt = null;
                CheckPTBonusIsExistResponse checkRes = null;
                if (string.IsNullOrEmpty(request.CheckCode))
                {
                    if (!string.IsNullOrEmpty(request.DeviceID) && request.DeviceID.Length > 30)
                    {
                        res.Code = -1;
                        res.Message = "POS机号太长";
                        return res;
                    }
                    if (!string.IsNullOrEmpty(request.ShopName) && request.ShopName.Length > 60)
                    {
                        //return Errors("商户名称太长");
                        res.Code = -1;
                        res.Message = "商户名称太长";
                        return res;
                    }
                    if (string.IsNullOrEmpty(request.TradeTimeStr))
                    {
                        request.TradeTime = null;
                    }
                    else
                    {
                        DateTime t = DateTime.Now;

                        if (DateTime.TryParse(request.TradeTimeStr, out t))
                        {
                            request.TradeTime = Convert.ToDateTime(request.TradeTimeStr);
                        }
                        else
                        {
                            //return Errors("消费时间格式不正确");
                            res.Code = -1;
                            res.Message = "消费时间格式不正确";
                            return res;
                        }
                        //if (request.TradeTime > DateTime.Now)
                        //{
                        //    return Errors("消费时间不能大于当前时间");
                        //}
                    }
                    if (!string.IsNullOrEmpty(request.Additional1) && request.Additional1.Length > 100)
                    {
                        //return Errors("附加1内容太长");
                        res.Code = -1;
                        res.Message = "附加1内容太长";
                        return res;
                    }
                    if (!string.IsNullOrEmpty(request.Additional2) && request.Additional2.Length > 100)
                    {
                        //return Errors("附加2内容太长");
                        res.Code = -1;
                        res.Message = "附加2内容太长";
                        return res;
                    }
                    checkRes = await ClientUser.Service.Client.APIClient.GetInstance.CheckPosTicketBonusIsExistAsync(new CheckPTBonusIsExistRequest()
                    {
                        MallID = request.MallID,
                        UID = request.UID,
                        PosTicketPhotoList = request.PosTicketPhotoList,
                        ShopID = request.ShopID,
                        Amount = request.Amount,
                        TradeTime = request.TradeTime,
                        DeviceID = request.DeviceID,
                        SerialNo = request.SerialNo,
                        Additional1 = request.Additional1,
                        Additional2 = request.Additional2,
                        PayType = request.PayType
                    });
                    if (checkRes.Code == CodeEnum.Success.GetValue())
                    {
                        if (checkRes.Data != null && checkRes.Data.IsExist)
                        {
                            res.Code = -1;
                            res.Message = "不可重复提交相同的申请！";
                            return res;
                        }
                    }
                    else
                    {
                        res.Code = checkRes.Code;
                        res.Message = checkRes.Message;
                        return res;
                    }
                }
                else
                {
                    userrecipt = await userReceiptDiscernRepo.GetAsync(t => t.CheckCode == request.CheckCode && t.MallID == request.MallID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                    if (userrecipt != null && userrecipt.isCommit)
                    {
                        return res;
                    }
                    else
                    {
                        var nodata = userrecipt.OcrDataList.Where(t => t.Key == "no").FirstOrDefault();
                        var shopdata = userrecipt.OcrDataList.Where(t => t.Key == "shop").FirstOrDefault();
                        var moneydata = userrecipt.OcrDataList.Where(t => t.Key == "money").FirstOrDefault();
                        var datedata = userrecipt.OcrDataList.Where(t => t.Key == "date").FirstOrDefault();
                        request.PosTicketPhotoList = new List<string>();
                        request.PosTicketPhotoList.Add(userrecipt.ImageUrl);
                        request.SerialNo = nodata != null ? nodata.Value : "";
                        if (shopdata != null && (!string.IsNullOrWhiteSpace(shopdata.Code) || !string.IsNullOrWhiteSpace(shopdata.RefID)))
                        {
                            long shopID;
                            Mc.Mall.Entity.Shop shop = null;
                            if (long.TryParse(shopdata.RefID, out shopID))
                            {
                                shop = await shopRepo.GetAsync(s => s.MallID == userrecipt.MallID && s.ID == shopID && s.Status == Mall.Enum.Status.Normal);
                            }
                            if (shop == null && !string.IsNullOrWhiteSpace(shopdata.Code))
                            {
                                shop = await shopRepo.GetAsync(s => s.MallID == userrecipt.MallID && s.ShopCode == shopdata.Code && s.Status == Mall.Enum.Status.Normal);
                            }
                            //var shop = await shopRepo.GetAsync(s => s.MallID == userrecipt.MallID && s.ShopCode == shopdata.Code && s.Status == Status.Normal);
                            if (shop != null)
                            {
                                request.ShopID = shop.ID;
                                request.ShopName = shop.Name;
                            }
                        }
                        if (moneydata != null && !string.IsNullOrEmpty(moneydata.Value))
                        {
                            double moneydouble;
                            if (double.TryParse(moneydata.Value, out moneydouble))
                            {
                                request.Amount = moneydouble;
                            }
                        }
                        if (datedata != null && !string.IsNullOrEmpty(datedata.Value))
                        {
                            DateTime consumedt;
                            if (DateTime.TryParse(datedata.Value, out consumedt))
                            {
                                request.TradeTime = consumedt;
                            }
                        }
                    }

                }
                var resconsume = await Mc.Consume.Service.Client.APIClient.GetInstance.AddPosTicketAsync(request);
                if (resconsume.Code == 1 && userrecipt != null)
                {
                    userrecipt.isCommit = true;
                    await userReceiptDiscernRepo.UpdateOneAsync(t => t.ID == userrecipt.ID, UserReceiptDiscernRepo.Update.Set("isCommit", userrecipt.isCommit));
                }
                else if (resconsume.Code == 3)
                {
                    var replaylist = await rVMallQuickReplyRepo.GetListAsync(t => t.MallID == request.MallID);
                    if (replaylist != null)
                    {
                        var errstr = replaylist.Where(t => t.ReplyType == "重复积分").FirstOrDefault();
                        resconsume.Message = (errstr != null && !string.IsNullOrEmpty(errstr.ReplyContent)) ? errstr.ReplyContent : resconsume.Message;
                    }
                }
                return resconsume;
                //return await ClientUser.Service.Client.APIClient.GetInstance.RegisterPosTicketAsync(request);
            }
            catch (Exception)
            {
                res.Code = -1;
                res.Message = "参数错误";
                return res;
            }
        }
        /// <summary>
        /// 拍照积分记录登记(新版小票小程序提交)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<Mc.Consume.Service.ContractModel.AddPosTicketResponse> RegisterPosTicketAutoV2([FromBody] Mc.Consume.Service.ContractModel.AddPosTicketRequest request)
        {
            //long userid = request.UID != 0 ? request.UID : UID;
            long userid = UID;
            Mc.Consume.Service.ContractModel.AddPosTicketResponse res = new Consume.Service.ContractModel.AddPosTicketResponse();
            request.UID = userid;

            if (request == null || request.MallID <= 0 || request.UID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            try
            {
                //用户单日小票提交上限(默认50)
                var userSubmitLimit = 50;
                var mallRuleConfig = await rVMallRuleConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Status.Normal && t.IsEnable);
                if (mallRuleConfig != null && mallRuleConfig.UserDayReceiptSubmitLimit > 0)
                {
                    userSubmitLimit = mallRuleConfig.UserDayReceiptSubmitLimit;
                }
                #region 商场&&用户小票提交统计
                //商场小票提交统计
                var mallSubmitStatistic = await mallReceiptSubmitStatisticRepo.GetAsync(t => t.MallID == request.MallID);
                //用户小票提交统计
                var userSubmitStatistic = await userReceiptSubmitStatisticRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == userid);

                if (mallSubmitStatistic != null && mallSubmitStatistic.StatisticDate.ToString("yyyy-MM-dd") == DateTime.Now.ToString("yyyy-MM-dd"))
                {
                    if (mallSubmitStatistic.Count + 1 > 50000)
                    {
                        res.Code = 201;
                        res.Message = "抱歉，今日积分上传已超限，您暂时无法使用拍照积分。感谢您的理解！";
                        return res;
                    }
                }
                if (userSubmitStatistic != null && userSubmitStatistic.StatisticDate.ToString("yyyy-MM-dd") == DateTime.Now.ToString("yyyy-MM-dd"))
                {
                    if (userSubmitStatistic.Count + 1 > userSubmitLimit)
                    {
                        res.Code = 201;
                        res.Message = "抱歉，今日积分上传已超限，您暂时无法使用拍照积分。感谢您的理解！";
                        return res;
                    }
                }
                if (mallSubmitStatistic == null)
                {
                    mallSubmitStatistic = new MallReceiptSubmitStatistic() { MallID = request.MallID, StatisticDate = DateTime.Now.Date, UpdateTime = DateTime.Now, Count = 1 };
                    await mallReceiptSubmitStatisticRepo.InsertAsync(mallSubmitStatistic);
                }
                else if (mallSubmitStatistic.StatisticDate.Date != DateTime.Now.Date)
                {
                    await mallReceiptSubmitStatisticRepo.UpdateOneAsync(t => t.ID == mallSubmitStatistic.ID, MallReceiptSubmitStatisticRepo.Update.Set("StatisticDate", DateTime.Now.Date).Set("Count", 1).Set("UpdateTime", DateTime.Now));
                }
                else
                {
                    await mallReceiptSubmitStatisticRepo.UpdateOneAsync(t => t.ID == mallSubmitStatistic.ID, MallReceiptSubmitStatisticRepo.Update.Inc("Count", 1).Set("UpdateTime", DateTime.Now));
                }
                if (userSubmitStatistic == null)
                {
                    userSubmitStatistic = new UserReceiptSubmitStatistic() { MallID = request.MallID, UserID = userid, StatisticDate = DateTime.Now.Date, UpdateTime = DateTime.Now, Count = 1 };
                    await userReceiptSubmitStatisticRepo.InsertAsync(userSubmitStatistic);
                }
                else if (userSubmitStatistic.StatisticDate.Date != DateTime.Now.Date)
                {
                    await userReceiptSubmitStatisticRepo.UpdateOneAsync(t => t.ID == userSubmitStatistic.ID, UserReceiptSubmitStatisticRepo.Update.Set("StatisticDate", DateTime.Now.Date).Set("Count", 1).Set("UpdateTime", DateTime.Now));
                }
                else
                {
                    await userReceiptSubmitStatisticRepo.UpdateOneAsync(t => t.ID == userSubmitStatistic.ID, UserReceiptSubmitStatisticRepo.Update.Inc("Count", 1).Set("UpdateTime", DateTime.Now));
                }
                #endregion

                UserReceiptDiscern userrecipt = null;
                CheckPTBonusIsExistResponse checkRes = null;
                Entity.OutSourcing.RVShopRuleConfig shopRuleConfig = null;
                if (string.IsNullOrEmpty(request.CheckCode))
                {
                    if (!string.IsNullOrEmpty(request.DeviceID) && request.DeviceID.Length > 30)
                    {
                        res.Code = -1;
                        res.Message = "POS机号太长";
                        return res;
                    }
                    if (!string.IsNullOrEmpty(request.ShopName) && request.ShopName.Length > 60)
                    {
                        //return Errors("商户名称太长");
                        res.Code = -1;
                        res.Message = "商户名称太长";
                        return res;
                    }
                    if (string.IsNullOrEmpty(request.TradeTimeStr))
                    {
                        request.TradeTime = null;
                    }
                    else
                    {
                        DateTime t = DateTime.Now;
                        if (DateTime.TryParse(request.TradeTimeStr, out t))
                        {
                            request.TradeTime = Convert.ToDateTime(request.TradeTimeStr);
                        }
                        else
                        {
                            res.Code = -1;
                            res.Message = "消费时间格式不正确";
                            return res;
                        }
                    }
                    if (!string.IsNullOrEmpty(request.Additional1) && request.Additional1.Length > 100)
                    {
                        res.Code = -1;
                        res.Message = "附加1内容太长";
                        return res;
                    }
                    if (!string.IsNullOrEmpty(request.Additional2) && request.Additional2.Length > 100)
                    {
                        res.Code = -1;
                        res.Message = "附加2内容太长";
                        return res;
                    }

                    var checkRequest = new CheckPTBonusIsExistRequest()
                    {
                        MallID = request.MallID,
                        UID = request.UID,
                        PosTicketPhotoList = request.PosTicketPhotoList,
                        ShopID = request.ShopID,
                        Amount = request.Amount,
                        TradeTime = request.TradeTime,
                        DeviceID = request.DeviceID,
                        //SerialNo = request.SerialNo,
                        Additional1 = request.Additional1,
                        Additional2 = request.Additional2,
                        PayType = request.PayType
                    };

                    if (request.ShopID > 0)
                    {
                        shopRuleConfig = await rvShopRuleConfigRepo.GetAsync(t => t.MallID == request.MallID && t.ShopID == request.ShopID && t.IsEnable && t.Status == Status.Normal);
                    }

                    //商户规则开启了流水号去重
                    if ((shopRuleConfig != null && shopRuleConfig.IsSerialNumRemoveDuplicate))
                    {
                        checkRequest.SerialNo = request.SerialNo;
                    }
                    else
                    {
                        request.SerialNo = "";
                    }

                    checkRes = await ClientUser.Service.Client.APIClient.GetInstance.CheckPosTicketBonusIsExistAsync(checkRequest);
                    if (checkRes.Code == CodeEnum.Success.GetValue())
                    {
                        if (checkRes.Data != null && checkRes.Data.IsExist)
                        {
                            res.Code = -1;
                            res.Message = "不可重复提交相同的申请！";
                            return res;
                        }
                    }
                    else
                    {
                        res.Code = checkRes.Code;
                        res.Message = checkRes.Message;
                        return res;
                    }
                }
                else
                {
                    userrecipt = await userReceiptDiscernRepo.GetAsync(t => t.CheckCode == request.CheckCode && t.MallID == request.MallID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                    if (userrecipt != null && userrecipt.isCommit)
                    {
                        return res;
                    }
                    else
                    {
                        var nodata = userrecipt.OcrDataList.Where(t => t.Key == "no").FirstOrDefault();
                        var shopdata = userrecipt.OcrDataList.Where(t => t.Key == "shop").FirstOrDefault();
                        var moneydata = userrecipt.OcrDataList.Where(t => t.Key == "money").FirstOrDefault();
                        var datedata = userrecipt.OcrDataList.Where(t => t.Key == "date").FirstOrDefault();
                        request.PosTicketPhotoList = new List<string>();
                        request.PosTicketPhotoList.Add(userrecipt.ImageUrl);

                        //小程序AI小票提交时，“PosTicketPhoto”作为补充凭证小票传入，并且添加到小票图片集合中
                        if (!string.IsNullOrEmpty(request.PosTicketPhoto)
                            && !request.PosTicketPhotoList.Contains(request.PosTicketPhoto))
                        {
                            request.PosTicketPhotoList.Add(request.PosTicketPhoto);
                        }

                        request.SerialNo = "";

                        if (shopdata != null && (!string.IsNullOrWhiteSpace(shopdata.Code) || !string.IsNullOrWhiteSpace(shopdata.RefID)))
                        {
                            long shopID;
                            Mc.Mall.Entity.Shop shop = null;
                            if (long.TryParse(shopdata.RefID, out shopID))
                            {
                                shop = await shopRepo.GetAsync(s => s.MallID == userrecipt.MallID && s.ID == shopID && s.Status == Mall.Enum.Status.Normal);
                            }
                            if (shop == null && !string.IsNullOrWhiteSpace(shopdata.Code))
                            {
                                shop = await shopRepo.GetAsync(s => s.MallID == userrecipt.MallID && s.ShopCode == shopdata.Code && s.Status == Mall.Enum.Status.Normal);
                            }
                            //var shop = await shopRepo.GetAsync(s => s.MallID == userrecipt.MallID && s.ShopCode == shopdata.Code && s.Status == Status.Normal);
                            if (shop != null)
                            {
                                request.ShopID = shop.ID;
                                request.ShopName = shop.Name;

                                shopRuleConfig = await rvShopRuleConfigRepo.GetAsync(t => t.MallID == request.MallID && t.ShopID == shop.ID && t.IsEnable && t.Status == Status.Normal);
                                //商户规则开启了流水号去重或者小票识别的模板类型为"发票"时，流水号参数赋值
                                if ((shopRuleConfig != null && shopRuleConfig.IsSerialNumRemoveDuplicate)
                                    || (userrecipt != null && userrecipt.TemplateType == "2"))
                                {
                                    request.SerialNo = nodata != null ? nodata.Value : "";
                                }
                            }
                        }
                        if (moneydata != null && !string.IsNullOrEmpty(moneydata.Value))
                        {
                            double moneydouble;
                            if (double.TryParse(moneydata.Value, out moneydouble))
                            {
                                request.Amount = moneydouble;
                            }
                        }
                        if (datedata != null && !string.IsNullOrEmpty(datedata.Value))
                        {
                            DateTime consumedt;
                            if (DateTime.TryParse(datedata.Value, out consumedt))
                            {
                                request.TradeTime = consumedt;
                            }
                        }
                    }

                }
                var resconsume = await Mc.Consume.Service.Client.APIClient.GetInstance.AddPosTicketAsync(request);
                if (resconsume.Code == 1 && userrecipt != null)
                {
                    userrecipt.isCommit = true;
                    await userReceiptDiscernRepo.UpdateOneAsync(t => t.ID == userrecipt.ID, UserReceiptDiscernRepo.Update.Set("isCommit", userrecipt.isCommit));
                }
                else if (resconsume.Code == 3)
                {
                    var replaylist = await rVMallQuickReplyRepo.GetListAsync(t => t.MallID == request.MallID);
                    if (replaylist != null)
                    {
                        var errstr = replaylist.Where(t => t.ReplyType == "重复积分").FirstOrDefault();
                        resconsume.Message = (errstr != null && !string.IsNullOrEmpty(errstr.ReplyContent)) ? errstr.ReplyContent : resconsume.Message;
                    }
                }
                return resconsume;
                //return await ClientUser.Service.Client.APIClient.GetInstance.RegisterPosTicketAsync(request);
            }
            catch (Exception)
            {
                res.Code = -1;
                res.Message = "参数错误";
                return res;
            }
        }
        /// <summary>
        /// 获取AI小票审核商户信息列表
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [CheckUserToken(IsThrowException = false)]
        [HttpPost]
        public async Task<ApiCModel.GetReceiptShopListResponse> GetReceiptShopList([FromBody] ApiCModel.GetReceiptShopListRequest request)
        {
            ApiCModel.GetReceiptShopListResponse res = new ApiCModel.GetReceiptShopListResponse();
            res.Data = new List<ApiCModel.AiReceiptShopCModel>();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var shopList = await shopRepo.GetShopList(request.MallID, request.ShopName);
            List<Entity.OutSourcing.RVShopRuleConfig> shopRuleConfigList = null;
            if (shopList?.Count > 0)
            {
                var shopIDList = shopList.Select(t => t.ID).ToList();
                shopRuleConfigList = await rvShopRuleConfigRepo.GetListAsync(t => t.MallID == request.MallID && shopIDList.Contains(t.ShopID) && t.Status == Status.Normal && t.IsEnable, includeFieldExp: t => new { t.MallID, t.ShopID, t.ShopBonusType });
            }
            foreach (var shop in shopList)
            {
                ShopBonusType shopBonusType = ShopBonusType.NotBonus;
                if (shopRuleConfigList?.Count > 0)
                {
                    var shopRuleConfig = shopRuleConfigList.FirstOrDefault(t => t.MallID == shop.MallID && t.ShopID == shop.ID);
                    if (shopRuleConfig != null)
                    {
                        shopBonusType = shopRuleConfig.ShopBonusType;
                    }
                }
                res.Data.Add(new ApiCModel.AiReceiptShopCModel()
                {
                    ID = shop.ID,
                    Name = shop.Name,
                    BlockID = shop.BlockID,
                    BlockName = shop.BlockName,
                    DoorNo = shop.DoorNo,
                    SubCommercialTypeName = shop.SubCommercialTypeName,
                    ReceiptShopBonusType = shopBonusType
                });
            }

            //根据AI小票审核商户积分类型排序
            if (res.Data?.Count > 0)
            {
                res.Data = res.Data.OrderBy(t => t.ReceiptShopBonusType).ToList();
            }

            return res;
        }
        /// <summary>
        /// 获取AI小票审核商户规则配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken(IsThrowException = false)]
        [HttpPost]
        public async Task<ApiCModel.GetRVShopRuleConfigResponse> GetRVShopRuleConfig([FromBody] ApiCModel.GetRVShopRuleConfigRequest request)
        {
            ApiCModel.GetRVShopRuleConfigResponse res = new ApiCModel.GetRVShopRuleConfigResponse();

            if (request == null || request.MallID <= 0 || request.ShopID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var shopRuleConfig = await rvShopRuleConfigRepo.GetAsync(t => t.MallID == request.MallID && t.ShopID == request.ShopID && t.Status == Status.Normal && t.IsEnable);
            if (shopRuleConfig != null)
            {
                res.Data = new ApiCModel.RVShopRuleConfigCModel();
                res.Data = ModelConverter.ConvertObject<Entity.OutSourcing.RVShopRuleConfig, ApiCModel.RVShopRuleConfigCModel>(shopRuleConfig);
            }

            return res;
        }

        /// <summary>
        /// 获取AI小票审核商场规则配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.GetRVMallRuleConfigResponse> GetRVMallRuleConfig([FromBody] ApiCModel.GetRVMallRuleConfigRequest request)
        {
            ApiCModel.GetRVMallRuleConfigResponse res = new ApiCModel.GetRVMallRuleConfigResponse();

            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var mallRuleConfig = await rVMallRuleConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Status.Normal && t.IsEnable);
            if (mallRuleConfig != null)
            {
                res.Data = new ApiCModel.RVMallRuleConfigCModel();
                res.Data = ModelConverter.ConvertObject<Entity.OutSourcing.RVMallRuleConfig, ApiCModel.RVMallRuleConfigCModel>(mallRuleConfig);
            }

            return res;
        }
        #endregion
        /// <summary>
        /// 拍照申请记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.PosTicketBonusResponse> GetPosTicketBonusList([FromBody] PosTicketBonusRequest request)
        {
            request.UserID = UID;
            ApiCModel.PosTicketBonusResponse result = new ContractModel.PosTicketBonusResponse();
            result.Data = new ContractModel.PosTicketBonusListCModel();
            result.Data.GetPosTicketBonusList = new List<ContractModel.PosTicketBonusCModel>();

            var resList = await ClientUser.Service.Client.APIClient.GetInstance.GetPosTicketBonusAsync(request);
            if (resList.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resList.Code;
                resList.Message = resList.Message;
                return result;
            }

            var blist = new List<ApiCModel.PosTicketBonusCModel>();
            if (resList.Data.Count > 0)
                foreach (var item in resList.Data)
                {
                    blist.Add(GetPTBonusData(item));
                }

            result.Data.GetPosTicketBonusList = blist;

            return result;
        }

        private ApiCModel.PosTicketBonusCModel GetPTBonusData(PosTicketBonusCModel bonus)
        {
            return new ApiCModel.PosTicketBonusCModel()
            {
                PosTicketPhoto = bonus.PosTicketPhoto,
                Amount = bonus.Amount,
                Bonus = bonus.Bonus,
                Reason = bonus.Reason,
                CreateTime = bonus.CreateTime,
                ApprovedTime = bonus.ApprovedTime,
                Status = bonus.Status.GetValue(),
                IsOnlyMark = bonus.IsOnlyMark
            };
        }

        /// <summary>
        /// 获取扫码积分配置的领取说明
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.GetMallBonusConfigResponse> GetConsumeConfig(GetConsumeConfigRequest request)
        {
            ApiCModel.GetMallBonusConfigResponse response = new ApiCModel.GetMallBonusConfigResponse();
            response.Data = new ApiCModel.MallBonusConfigCModel();

            string consumeDesc = string.Empty;
            var result = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(request);
            response.Code = result.Code;
            response.Message = result.Message;
            response.Data.ConsumeDesc = result.Data.ConsumeDesc;
            response.Data.ConsumeCenterDesc = result.Data.ConsumeCenterDesc;
            response.Data.ConsumeCenterDescURL = result.Data.ConsumeCenterDescURL;

            return response;
        }


        /// <summary>
        /// 自助积分指南
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [CheckUserToken]
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<ApiCModel.SelfIntegralGuideRes>> GetSelfIntegralGuide([FromBody] GetConsumeConfigRequest request)
        {
            Service.ContractModel.ResponseModel<ApiCModel.SelfIntegralGuideRes> response = new Service.ContractModel.ResponseModel<ApiCModel.SelfIntegralGuideRes>();

            string consumeDesc = string.Empty;
            var mallruleconfig = await rVMallRuleConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal);

            var result = (await mallConfigRepo.GetAsync(x => x.MallID == request.MallID));
            ApiCModel.SelfIntegralGuideRes model = new ContractModel.SelfIntegralGuideRes();
            model.BonusGuide = result.BonusGuide;
            model.IsPhotoBonus = result.IsPhotoBonus;
            model.IsScanBonus = result.IsScanBonus;
            model.ConsumeDesc = result.ConsumeDesc;
            model.ConsumeDay = result.ConsumeDay;
            model.IsUserInfo = result.IsUserInfo;
            model.IsManyPhoto = result.IsManyPhoto;
            //model.IsOpenInvoiceDiscern = result.IsOpenInvoiceDiscern;
            var rvConfig = await _aiReceiptVerifyBusiness.GetReceiptVerifyConfig(request.MallID);
            if (rvConfig != null)
            {
                model.IsOpenInvoiceDiscern = rvConfig.IsOpenInvoiceDiscern;
            }

            if (mallruleconfig != null
                && mallruleconfig.IsEnable
                && mallruleconfig.IsInvoiceAutomaticPass
                && rvConfig != null && rvConfig.IsOpenInvoiceDiscern && rvConfig.IsMallcooOutSource)
            {
                model.IsAutoReceiptDiscern = true;
            }

            response.Code = 1;
            response.Message = "获取成功!";
            response.Data = model;// new { BonusGuide = result.BonusGuide, IsPhotoBonus = result.IsPhotoBonus, IsScanBonus = result.IsScanBonus, ConsumptionMsg = result.ConsumptionMsg, ConsumptionTime = result.ConsumptionTime };  //目前只要一个
            return response;
        }

        /// <summary>
        /// 拍照积分列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<List<ApiCModel.PosTicketBonusCModel>>> GetPosTicketBonusListAll([FromBody] ApiCModel.PosTicketBonusReq request)
        {
            request.UserID = UID;
            List<PosTicketBonus> bonusList = await posTicketBonusRepo.GetList(request.MallID, request.UserID, request.PosTicketBonusStatus, request.PageIndex, request.PageSize);
            Service.ContractModel.ResponseModel<List<ApiCModel.PosTicketBonusCModel>> response = new Service.ContractModel.ResponseModel<List<ApiCModel.PosTicketBonusCModel>>();
            response.Code = 1;
            response.Message = "获取成功!";
            response.Data = bonusList.Select(x => new ApiCModel.PosTicketBonusCModel
            {
                ID = x.ID,
                Amount = x.Amount,
                ApprovedTime = x.ApprovedTime,
                Bonus = x.Bonus,
                CreateTime = x.CreateTime,
                IsOnlyMark = x.IsOnlyMark,
                PosTicketPhoto = x.PosTicketPhotoList != null && x.PosTicketPhotoList.Count > 0 ? x.PosTicketPhotoList[0] : "",
                Reason = x.Reason,
                Status = (int)x.Status
            }).ToList();
            return response;
        }
        /// <summary>
        /// 拍照积分详细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<ApiCModel.PosTicketBonusCModel>> ApplyRecordDetals(ApiCModel.PosTicketBonusIdReq request)
        {
            Service.ContractModel.ResponseModel<ApiCModel.PosTicketBonusCModel> response = new Service.ContractModel.ResponseModel<ApiCModel.PosTicketBonusCModel>();
            if (request.ID <= 0)
            {
                response.Code = -1;
                response.Message = "参数错误";
                return response;
            }

            var model = await posTicketBonusRepo.GetById(request.ID, UID);
            if (model == null)
            {
                response.Code = 1;
                response.Message = "数据不存在";
                response.Data = null;
                return response;
            }
            response.Code = 1;
            response.Message = "获取成功!";
            response.Data = new ApiCModel.PosTicketBonusCModel
            {
                ID = model.ID,
                Amount = model.Amount,
                ApprovedTime = model.ApprovedTime,
                Bonus = model.Bonus,
                CreateTime = model.CreateTime,
                IsOnlyMark = model.IsOnlyMark,
                //PosTicketPhoto = model.PosTicketPhoto,
                PosTicketPhotoList = model.PosTicketPhotoList,
                Reason = model.Reason,
                Status = (int)model.Status
            };
            return response;
        }
        /// <summary>
        /// 拍照积分撤销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<bool>> ApplyRecordRevoke(ApiCModel.PosTicketBonusIdReq request)
        {
            Service.ContractModel.ResponseModel<bool> response = new Service.ContractModel.ResponseModel<bool>();
            if (request.ID <= 0)
            {
                response.Code = -1;
                response.Message = "参数错误";
                return response;
            }
            var model = await posTicketBonusRepo.GetById(request.ID, UID);
            if (model == null)
            {
                response.Code = -1;
                response.Message = "数据不存在了";
                return response;
            }

            if (model.Status != 0)
            {
                response.Code = -1;
                response.Message = "您申请的积分已处理了";
                return response;
            }
            var res = posTicketBonusRepo.FindOneAndUpdateAsync(x => x.ID == model.ID,
            t => t.Set(x => x.DelStatus, Status.Deleted));
            if (res == null)
            {
                response.Code = -1;
                response.Message = "处理失败";
                return response;
            }
            else
            {
                response.Code = 1;
                response.Message = "撤销成功";
                return response;
            }
        }
        /// <summary>
        /// 是否上传用户资料
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// 
        [CheckUserToken]
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<bool>> IsUploadUserInfo(GetConsumeConfigRequest request)
        {
            if (request.MallID <= 0)
            {
                return Errors<bool>(CodeEnum.ParamsError.GetDesc(), false);
            }
            var result = await GetBonusConfigByMid(request);
            if (result == null)
            {
                return Errors<bool>(CodeEnum.MallNotExist.GetDesc(), false);
            }
            else
            {
                var isTrue = false;
                if (result.IsUserInfo || result.IsManyPhoto)
                {
                    isTrue = true;
                }
                return Success<bool>(isTrue);
            }
        }

        /// <summary>
        /// 获取积分全局配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// 
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.SelfIntegralGuideRes> GetBonusConfigByMid(GetConsumeConfigRequest request)
        {

            var result = (await mallConfigRepo.GetListAsync(x => x.MallID == request.MallID)).FirstOrDefault();
            if (result == null)
            {
                return null;// Error<ApiCModel.SelfIntegralGuideRes>(CodeEnum.MallNotExist.GetDesc(), null);
            }
            else
            {
                ApiCModel.SelfIntegralGuideRes model = new ContractModel.SelfIntegralGuideRes();
                model.BonusGuide = result.BonusGuide;
                model.IsPhotoBonus = result.IsPhotoBonus;
                model.IsScanBonus = result.IsScanBonus;
                model.ConsumeDesc = result.ConsumeDesc;
                model.ConsumeDay = result.ConsumeDay;
                model.IsUserInfo = result.IsUserInfo;
                model.GuideCopy = result.GuideCopy;
                model.IsManyPhoto = result.IsManyPhoto;
                return model;
            }
        }
        /// <summary>
        /// 获取商户信息
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<List<ApiCModel.ShopRes>>> GetShopList(ShopReq req)
        {
            List<ApiCModel.ShopRes> list = new List<ApiCModel.ShopRes>();
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == req.MallID);
            var shopList = await shopRepo.GetShopList(req.MallID, req.ShopName);
            //var res = shopList.Select(x => new ApiCModel.ShopRes()
            //{
            //    ID = x.ID,
            //    Name = x.Name,
            //    BlockID = x.BlockID,
            //    BlockName = x.BlockName,
            //    DoorNo = x.DoorNo,
            //    SubCommercialTypeName = x.SubCommercialTypeName,
            //}).ToList();

            foreach (var shop in shopList)
            {
                var isBonusShop = true;
                if (mallConfig != null && mallConfig.NotPosTicketBonusShopList?.Count > 0 && mallConfig.NotPosTicketBonusShopList.Contains(shop.ID))
                {
                    isBonusShop = false;
                }
                //强单号商户判断
                var isStrongSerialNumberShop = false;
                if (mallConfig != null && mallConfig.StrongSerialNumberShopList?.Count > 0 && mallConfig.StrongSerialNumberShopList.Contains(shop.ID))
                {
                    isStrongSerialNumberShop = true;
                }
                list.Add(new ApiCModel.ShopRes()
                {
                    ID = shop.ID,
                    Name = shop.Name,
                    BlockID = shop.BlockID,
                    BlockName = shop.BlockName,
                    DoorNo = shop.DoorNo,
                    SubCommercialTypeName = shop.SubCommercialTypeName,
                    IsBonusShop = isBonusShop,
                    IsStrongSerialNumberShop = isStrongSerialNumberShop
                });
            }
            return Success(list);
        }

        /// <summary>
        /// 获取商场积分配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.GetMallConfigResponse> GetMallBonusConfig(ApiCModel.GetMallConfigRequest request)
        {
            ApiCModel.GetMallConfigResponse res = new ApiCModel.GetMallConfigResponse();
            res.Data = new ApiCModel.MallConfigCModel();
            res.Data.PosTicketBonusDataList = new List<ApiCModel.PosTicketBonusData>();
            var mc = await mcRepo.GetAsync(t => t.MallID == request.MallID);
            if (mc != null)
            {
                res.Data.IsUserInfo = mc.IsUserInfo;
                res.Data.IsManyPhoto = mc.IsManyPhoto;
                res.Data.ManyPhotoType = mc.ManyPhotoType;
                res.Data.ManyPhotoMinNumber = mc.ManyPhotoMinNumber;
                res.Data.ManyPhotoMaxNumber = mc.ManyPhotoMaxNumber;
                res.Data.PhotoNumber = mc.PhotoNumber;
                res.Data.PosTicketBonusBottomDesc = mc.PosTicketBonusBottomDesc;
                if (mc.PosTicketBonusDataList != null && mc.PosTicketBonusDataList.Count > 0)
                {
                    mc.PosTicketBonusDataList.ForEach(t => res.Data.PosTicketBonusDataList.Add(new ApiCModel.PosTicketBonusData()
                    {
                        Name = t.Name,
                        ShowName = t.ShowName,
                        IsRequired = t.IsRequired,
                        IsShow = t.IsShow
                    }));
                }
            }
            return res;
        }

        #endregion

        #region 修改手机号
        /// <summary>
        /// 获取短信验证码 并记录此次发送记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        [Intercept]
        public async Task<SendSMSCodeResponse> GetCodeForChangeMobile(SendSMSCodeRequest request)
        {
            SendSMSCodeResponse result = new SendSMSCodeResponse();

            if (request.Mobile == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            //验证User
            var resUser = await userBusiness.Get(request.MallID, request.Mobile, UID);
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }
            if (resUser.Data != null)
            {
                if (resUser.Data.Mobile != request.Mobile)
                {
                    result.Code = -1;
                    result.Message = "您的手机号不正确，请退出，重新操作";
                    return result;
                }
            }

            //是否需要图形验证码
            var resVC = await gvBusiness.CheckClient(request.MallID, request.Keyword, request.Scene, request.GraphicVCode, request.GraphicType);
            if (resVC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resVC.Code;
                result.Message = resVC.Message;
                return result;
            }
            
            return await _GetCode(request);
        }

        [HttpPost]
        [CheckUserToken]
        [Intercept]
        public async Task<SendSMSCodeResponse> GetCodeForChangeMobile_Encrypt(SendSMSCodeRequest request)
        {
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = RSAUtraUtil.Decrypt_AES(request.Mobile);
            }
            var res = await GetCodeForChangeMobile(request);
            return res;
        }

        [HttpPost]
        [CheckUserToken]
        [Intercept]
        public async Task<SendSMSCodeResponse> GetCodeForChangeMobile_Encrypt_Slide(ApiCModel.SendSMSCodeRequest request)
        {
            SendSMSCodeResponse result = new SendSMSCodeResponse();

            if (request.Mobile == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = RSAUtraUtil.Decrypt_AES(request.Mobile);
            }

            //验证User
            var resUser = await userBusiness.Get(request.MallID, request.Mobile, UID);
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }
            if (resUser.Data != null)
            {
                if (resUser.Data.Mobile != request.Mobile)
                {
                    result.Code = -1;
                    result.Message = "您的手机号不正确，请退出，重新操作";
                    return result;
                }
            }

            //是否需要图形验证码
            if (request.VerifySlideTokenCRequest != null)
            {
                //尝试获取IP
                request.VerifySlideTokenCRequest.IP = GetIPUtil.GetUserIPByDefault(request.VerifySlideTokenCRequest.IP);
            }
            var resVC = await gvBusiness.CheckClient_Slide(request.MallID, request.Keyword, request.Scene, request.GraphicVCode, request.GraphicType, request.VerifySlideTokenCRequest);
            if (resVC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resVC.Code;
                result.Message = resVC.Message;
                return result;
            }

            var _request= ModelConverter.ConvertObject<ApiCModel.SendSMSCodeRequest, SendSMSCodeRequest>(request);

            return await _GetCode(_request);
        }

        /// <summary>
        /// 验证短信验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<VerSMSCodeResponse> CheckCodeForChangeMobile(VerSMSCodeRequest request)
        {
            VerSMSCodeResponse result = new VerSMSCodeResponse();

            //验证User
            var resUser = await userBusiness.Get(request.MallID, request.Mobile, UID);
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }
            if (resUser.Data != null)
            {
                if (resUser.Data.Mobile != request.Mobile)
                {
                    result.Code = -1;
                    result.Message = "您的手机号不正确，请退出，重新操作";
                    return result;
                }
            }

            //验证短信验证码
            result = await _CheckCode(request);
            return result;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<VerSMSCodeResponse> CheckCodeForChangeMobile_Encrypt(VerSMSCodeRequest request)
        {
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = RSAUtraUtil.Decrypt_AES(request.Mobile);
            }
            var res = await CheckCodeForChangeMobile(request);
            return res;
        }

        /// <summary>
        /// 验证手机号（包括猫酷 及 第三方手机号） 并发送短信验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        [Intercept]
        public async Task<ApiCModel.ChangeMobileCheckResponse> CheckChangeMobileForSendCode(ApiCModel.CheckChangeMobileSendRequest request)
        {
            ApiCModel.ChangeMobileCheckResponse result = new ApiCModel.ChangeMobileCheckResponse();
            result.Data = new ApiCModel.ChangeMobileCheckCModel();

            if (request.Mobile == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //是否需要图形验证码
            var resVC = await gvBusiness.CheckClient(request.MallID, request.Keyword, request.Scene, request.GraphicVCode, request.GraphicType);
            if (resVC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resVC.Code;
                result.Message = resVC.Message;
                return result;
            }

            //验证手机号是否存在
            ChangeUserMobileRequest reqCUM = new ChangeUserMobileRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                UID = UID
            };
            var resCUM = await Service.Client.APIClient.GetInstance.ChangeUserMobileCheckAsync(reqCUM);
            if (resCUM.Code != CodeEnum.Success.GetValue())
            {
                result.Data.IsMobileHas = true;
                result.Code = resCUM.Code;
                result.Message = resCUM.Message;
                return result;
            }

            //如果手机号不存在
            if (!result.Data.IsMobileHas)
            {
                //获取短信验证码
                SendSMSCodeRequest reqCode = new SendSMSCodeRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    SMSType = request.SMSType
                };
                var resCode = await _GetCode(reqCode);
                if (resCode.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resCode.Code;
                    result.Message = resCode.Message;
                    return result;
                }
                else
                {
                    result.Data.IsSendCode = true;
                }
            }

            return result;
        }

        [HttpPost]
        [CheckUserToken]
        [Intercept]
        public async Task<ApiCModel.ChangeMobileCheckResponse> CheckChangeMobileForSendCode_Encrypt(ApiCModel.CheckChangeMobileSendRequest request)
        {
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = RSAUtraUtil.Decrypt_AES(request.Mobile);
            }
            var res = await CheckChangeMobileForSendCode(request);
            return res;
        }

        [HttpPost]
        [CheckUserToken]
        [Intercept]
        public async Task<ApiCModel.ChangeMobileCheckResponse> CheckChangeMobileForSendCode_Encrypt_Slide(ApiCModel.CheckChangeMobileSendRequest request)
        {
            ApiCModel.ChangeMobileCheckResponse result = new ApiCModel.ChangeMobileCheckResponse();
            result.Data = new ApiCModel.ChangeMobileCheckCModel();

            if (request.Mobile == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = RSAUtraUtil.Decrypt_AES(request.Mobile);
            }

            //是否需要图形验证码
            if (request.VerifySlideTokenCRequest != null)
            {
                //尝试获取IP
                request.VerifySlideTokenCRequest.IP = GetIPUtil.GetUserIPByDefault(request.VerifySlideTokenCRequest.IP);
            }
            var resVC = await gvBusiness.CheckClient_Slide(request.MallID, request.Keyword, request.Scene, request.GraphicVCode, request.GraphicType, request.VerifySlideTokenCRequest);
            if (resVC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resVC.Code;
                result.Message = resVC.Message;
                return result;
            }

            //验证手机号是否存在
            ChangeUserMobileRequest reqCUM = new ChangeUserMobileRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                UID = UID
            };
            var resCUM = await Service.Client.APIClient.GetInstance.ChangeUserMobileCheckAsync(reqCUM);
            if (resCUM.Code != CodeEnum.Success.GetValue())
            {
                result.Data.IsMobileHas = true;
                result.Code = resCUM.Code;
                result.Message = resCUM.Message;
                return result;
            }

            //如果手机号不存在
            if (!result.Data.IsMobileHas)
            {
                //获取短信验证码
                SendSMSCodeRequest reqCode = new SendSMSCodeRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    SMSType = request.SMSType
                };
                var resCode = await _GetCode(reqCode);
                if (resCode.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resCode.Code;
                    result.Message = resCode.Message;
                    return result;
                }
                else
                {
                    result.Data.IsSendCode = true;
                }
            }

            return result;
        }

        /// <summary>
        /// 验证手机号是否存在（包括猫酷 及 第三方手机号）
        /// 验证短信验证码
        /// 修改手机号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ApiCModel.ChangeMobileCheckResponse> CheckChangeMobileForCheckCode(ApiCModel.CheckChangeMobileVCodeRequest request)
        {
            ApiCModel.ChangeMobileCheckResponse result = new ApiCModel.ChangeMobileCheckResponse();
            result.Data = new ApiCModel.ChangeMobileCheckCModel();

            if (request.Mobile == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            //获取商场配置信息
            var resMC = await mcRepo.GetAsync(x => x.MallID == request.MallID);
            bool isAllowChangeMobile = false;
            if (resMC != null)
            {
                isAllowChangeMobile = resMC.IsAllowChangeMobile;
            }
            if (!isAllowChangeMobile)
            {
                result.Code = CodeEnum.MallNotAllowChangeMobile.GetValue();
                result.Message = CodeEnum.MallNotAllowChangeMobile.GetDesc();
                return result;
            }

            ////是否需要图形验证码
            //var resVC = await gvBusiness.CheckClient(request.MallID, request.Keyword, request.Scene, request.GraphicVCode, request.GraphicType);
            //if (resVC.Code != CodeEnum.Success.GetValue())
            //{
            //    result.Code = resVC.Code;
            //    result.Message = resVC.Message;
            //    return result;
            //}

            //验证手机号是否存在
            ChangeUserMobileRequest reqCUM = new ChangeUserMobileRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                UID = UID
            };
            var resCUM = await Service.Client.APIClient.GetInstance.ChangeUserMobileCheckAsync(reqCUM);
            if (resCUM.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resCUM.Code;
                result.Message = resCUM.Message;
                result.Data.IsMobileHas = true;
                return result;
            }

            //如果手机号不存在
            if (!result.Data.IsMobileHas)
            {
                //验证短信验证码
                VerSMSCodeRequest reqCode = new VerSMSCodeRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    SMSType = request.SMSType,
                    VCode = request.VCode
                };
                var resCode = await _CheckCode(reqCode);
                if (resCode.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resCode.Code;
                    result.Message = resCode.Message;
                    return result;
                }
                else
                {
                    result.Data.IsCodeSuccess = true;
                }
            }

            if (result.Data.IsCodeSuccess)
            {
                //修改手机号
                ChangeUserMobileRequest reqCUM2 = new ChangeUserMobileRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    UID = UID
                };
                var resCUM2 = await Service.Client.APIClient.GetInstance.ChangeUserMobileAsync(reqCUM2);
                if (resCUM2.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resCUM2.Code;
                    result.Message = resCUM2.Message;
                    return result;
                }
            }

            return result;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<ApiCModel.ChangeMobileCheckResponse> CheckChangeMobileForCheckCode_Encrypt(ApiCModel.CheckChangeMobileVCodeRequest request)
        {
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = RSAUtraUtil.Decrypt_AES(request.Mobile);
            }
            var res = await CheckChangeMobileForCheckCode(request);
            return res;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        [Intercept]
        public async Task<ResponseModel> ChangeUserMobile(ApiCModel.ChangeMobileRequest request)
        {
            ResponseModel result = new ResponseModel();
            //是否需要图形验证码
            var resVC = await gvBusiness.CheckService(request.MallID, request.Keyword, request.Scene, request.GraphicType, request.GraphicVCode);
            if (resVC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resVC.Code;
                result.Message = resVC.Message;
                return result;
            }

            //修改手机号
            ChangeUserMobileRequest reqCUM = new ChangeUserMobileRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                UID = UID
            };
            return await Service.Client.APIClient.GetInstance.ChangeUserMobileAsync(reqCUM);
        }
        #endregion
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> RegisterShippingAddress([FromBody] ApiCModel.ShippingAddressRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null)
            {
                return Errors("参数异常");
            }
            if (request.IsDefaultAddress)
            {
                await shippingAddressRepo.UpdateManyAsync(t => t.IsDefaultAddress == true && t.UID == UID, ShippingAddressRepo.Update.Set(t => t.IsDefaultAddress, false));
            }
            if (request.ID > 0)
            {
                var update = ShippingAddressRepo.Update.Set(t => t.ShippingName, request.ShippingName)
                    .Set(t => t.Mobile, request.Mobile)
                    .Set(t => t.Post, request.Post)
                    .Set(t => t.ProvincialAreas, request.ProvincialAreas)
                    .Set(t => t.Address, request.Address)
                    .Set(t => t.IsDefaultAddress, request.IsDefaultAddress)
                    .Set(t => t.UpdateTime, DateTime.Now);
                await shippingAddressRepo.FindOneAndUpdateAsync(t => t.ID == request.ID && t.UID == UID, update);
            }
            else
            {
                ShippingAddress entity = new ShippingAddress()
                {
                    UID = UID,
                    ShippingName = request.ShippingName,
                    Mobile = request.Mobile,
                    Post = request.Post,
                    ProvincialAreas = request.ProvincialAreas,
                    Address = request.Address,
                    IsDefaultAddress = request.IsDefaultAddress
                };

                await shippingAddressRepo.InsertAsync(entity);
            }

            return res;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> RegisterShippingAddress_Encrypt([FromBody] ApiCModel.ShippingAddressRequest request)
        {
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                request.Mobile = RSAUtraUtil.Decrypt_AES(request.Mobile);
            }
            var res = await RegisterShippingAddress(request);
            return res;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<ApiCModel.ShippingAddressResponse> GetShippingAddressList()
        {
            ApiCModel.ShippingAddressResponse res = new ApiCModel.ShippingAddressResponse();
            res.Data = new List<ApiCModel.ShippingAddressCModel>();
            var list = await shippingAddressRepo.GetList(UID);
            if (list != null && list.Count > 0)
            {
                list.ForEach(t => res.Data.Add(new ApiCModel.ShippingAddressCModel()
                {
                    ID = t.ID,
                    UID = t.UID,
                    ShippingName = t.ShippingName,
                    Mobile = t.Mobile,
                    Post = t.Post,
                    ProvincialAreas = t.ProvincialAreas,
                    Address = t.Address,
                    IsDefaultAddress = t.IsDefaultAddress
                }));
            }
            return res;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<ApiCModel.ShippingAddressResponse> GetShippingAddressList_Encrypt()
        {
            var res = await GetShippingAddressList();
            if (res != null && res.Data != null)
            {
                foreach (var item in res.Data)
                {
                    if (!string.IsNullOrEmpty(item.Mobile))
                    {
                        item.Mobile = RSAUtraUtil.Encrypt_AES(item.Mobile);
                    }
                }
            }
            return res;

        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<ApiCModel.ShippingAddressCModel>> GetShippingAddress([FromBody] ApiCModel.ShippingAddressRequest request)
        {
            Service.ContractModel.ResponseModel<ApiCModel.ShippingAddressCModel> res = new Service.ContractModel.ResponseModel<ApiCModel.ShippingAddressCModel>();
            res.Data = new ApiCModel.ShippingAddressCModel();
            if (request == null || request.ID <= 0)
            {
                Errors("参数异常");
            }

            var shippingAddress = await shippingAddressRepo.GetById(request.ID, UID);
            if (shippingAddress != null)
            {
                res.Data.ID = shippingAddress.ID;
                res.Data.UID = shippingAddress.UID;
                res.Data.ShippingName = shippingAddress.ShippingName;
                res.Data.Mobile = shippingAddress.Mobile;
                res.Data.Post = shippingAddress.Post;
                res.Data.ProvincialAreas = shippingAddress.ProvincialAreas;
                res.Data.Address = shippingAddress.Address;
                res.Data.IsDefaultAddress = shippingAddress.IsDefaultAddress;
            }
            return res;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<ApiCModel.ShippingAddressCModel>> GetShippingAddress_Encrypt([FromBody] ApiCModel.ShippingAddressRequest request)
        {
            if (request == null || request.ID <= 0)
            {
                Errors("参数异常");
            }

            var res = await GetShippingAddress(request);
            if (res != null && res.Data != null)
            {
                if (!string.IsNullOrEmpty(res.Data.Mobile))
                {
                    res.Data.Mobile = RSAUtraUtil.Encrypt_AES(res.Data.Mobile);
                }
            }
            return res;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> DelShippingAddress([FromBody] ApiCModel.ShippingAddressRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.ID <= 0)
            {
                Errors("参数异常");
            }

            await shippingAddressRepo.FindOneAndUpdateAsync(t => t.ID == request.ID, ShippingAddressRepo.Update.Set(t => t.Status, Status.Deleted));

            return res;
        }

        #region 用户注销账号
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> UserAccountLoginOff(LoginOffRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            request.UserID = UID;
            request.UserLoginOffWays = Enum.UserLoginOffWays.UserInitiative;
            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginOffAsync(request);
            if (response.Code != CodeEnum.Success.GetValue())
            {
                res.Code = response.Code;
                res.Message = response.Message;
                return res;
            }

            return res;
        }
        #endregion
        #region 用户协议
        /// <summary>
        /// 检查用户是否需要确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException = false)]
        public async Task<CheckUserAgreementConfirmResponse> CheckUserAgreementConfirm(CheckUserAgreementConfirmRequest request)
        {

            CheckUserAgreementConfirmResponse res = new CheckUserAgreementConfirmResponse();
            res.Data = new CheckUserAgreementConfirmModel();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            if (UID <= 0)
            {
                return res;
            }

            request.UserID = UID;
            var userAgreementConfig = await userAgreementConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal);
            if (userAgreementConfig == null || !userAgreementConfig.IsOpenUserAgreement)
            {
                return res;
            }


            if (userAgreementConfig.IsUseGroupUserAgreement)
            {
                var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal);
                if (mall == null)
                {
                    res.Code = CodeEnum.MallNotExist.GetValue();
                    res.Message = CodeEnum.MallNotExist.GetDesc();
                    return res;
                }
                var groupUserAgreement = await groupUserAgreementRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IsEnable && t.Status == Status.Normal);
                if (groupUserAgreement == null)
                {
                    return res;
                }

                var userAC = await groupUserAgreementConfirmationRepo.GetAsync(t => t.GroupID == mall.GroupID && t.UserID == request.UserID && t.UserAgreementID == groupUserAgreement.ID, readPreference: ReadPreference.PrimaryPreferred);
                if (userAC == null && groupUserAgreement.IsForcedConfirmation)
                {
                    res.Data.IsNeedConfirmation = true;
                    res.Data.UserAgreement = new UserAgreementModel();
                    res.Data.UserAgreement = ModelConverter.ConvertObject<GroupUserAgreement, UserAgreementModel>(groupUserAgreement);
                }
                return res;
            }
            else
            {
                var userAgreement = await userAgreementRepo.GetAsync(t => t.MallID == request.MallID && t.IsEnable && t.Status == Mall.Enum.Status.Normal);
                if (userAgreement == null)
                {
                    return res;
                }

                var userAC = await userAgreementConfirmationRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.UserAgreementID == userAgreement.ID, readPreference: ReadPreference.PrimaryPreferred);
                if (userAC == null && userAgreement.IsForcedConfirmation)
                {
                    res.Data.IsNeedConfirmation = true;
                    res.Data.UserAgreement = new UserAgreementModel();
                    res.Data.UserAgreement = ModelConverter.ConvertObject<UserAgreement, UserAgreementModel>(userAgreement);
                }
                return res;
            }
        }
        /// <summary>
        /// 用户确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> UserAgreementConfirm(UserAgreementConfirmRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            request.UserID = UID;
            res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UserAgreementConfirmAsync(request);
            return res;
        }
        #endregion

        /// <summary>
        /// 拍照积分单记录-根据ID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.GetPosTicketBonusByIDResponse> GetPosTicketBonusByID([FromBody] ApiCModel.GetPosTicketBonusByIDRequest request)
        {
            ApiCModel.GetPosTicketBonusByIDResponse res = new ContractModel.GetPosTicketBonusByIDResponse();

            if (request == null || request.ID <= 0 || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var posTicket = await posTicketBonusRepo.GetAsync(t => t.ID == request.ID && t.MallID == request.MallID, readPreference: ReadPreference.PrimaryPreferred);
            if (posTicket != null)
            {
                res.Data = new ContractModel.PosTicketBonusCModel();
                res.Data.ID = posTicket.ID;
                res.Data.Status = (int)posTicket.Status;
                res.Data.Bonus = posTicket.Bonus;
                res.Data.Amount = posTicket.Amount;
                res.Data.Reason = posTicket.Reason;
                res.Data.PosTicketPhoto = posTicket.PosTicketPhoto;
                res.Data.PosTicketPhotoList = posTicket.PosTicketPhotoList;
                res.Data.IsOnlyMark = posTicket.IsOnlyMark;
                res.Data.CreateTime = posTicket.CreateTime;
                res.Data.ApprovedTime = posTicket.ApprovedTime;
            }

            return res;
        }

        /// <summary>
        /// 获取拍照积分小票图片
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //[CheckUserToken]
        [HttpPost]
        public async Task<System.Net.Http.HttpResponseMessage> GetPosTicketImage([FromBody] ApiCModel.GetPosTicketImageRequest request)
        {
            if (request == null
                || request.ID <= 0
                || request.MallID <= 0
                || string.IsNullOrEmpty(request.Photo))
            {
                return null;
            }

            var posTicket = await posTicketBonusRepo.GetAsync(t => t.ID == request.ID && t.MallID == request.MallID, readPreference: ReadPreference.PrimaryPreferred);
            if (posTicket == null)
            {
                return null;
            }

            if (UID != posTicket.UID)
            {
                return null;
            }

            var photo = imgFolder + "/" + request.Photo;
            var imageUrl = ImageUtility.GetPhotoByUrl(photo, request.PhotoWidth, request.PhotoHeight);
            var imageByte = ImageTools.GetImageByte(imageUrl);

            var result = new System.Net.Http.HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new ByteArrayContent(imageByte.ToArray())
            };

            result.Content.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
            return result;
        }

        /// <summary>
        /// 将MM/dd格式转为中文月日描述，如02/05→2月5日
        /// </summary>
        private static string FormatCustomMonthDay(int customNumber,string customMonthDay)
        {
            if (string.IsNullOrWhiteSpace(customMonthDay) || !customMonthDay.Contains("/"))
            {
                return customMonthDay ?? string.Empty;
            }
            string[] parts = customMonthDay.Split("/");
            if (parts.Length < 2 || !int.TryParse(parts[0], out var month) || !int.TryParse(parts[1], out var day))
            {
                return customMonthDay;
            }
            //int month = int.Parse(parts[0].Trim());
            //int day = int.Parse(parts[1].Trim());
            if (month < 1 || month > 12 || day < 1)
            {
                return string.Empty;
            }
            var year = DateTime.Now.Year + customNumber;
            int maxDay = DateTime.DaysInMonth(year, month);
            if (day > maxDay)
            {
                day = maxDay;
            }
            var myDate = new DateTime(year, month, day);
            myDate = myDate.AddDays(-1);
            return $"{myDate.Month}月{myDate.Day}日";
        }
    }
}
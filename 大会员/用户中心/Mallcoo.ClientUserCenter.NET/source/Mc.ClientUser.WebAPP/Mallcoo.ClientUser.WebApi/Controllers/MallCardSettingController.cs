using System.Collections;
using Mc.ClientUser.API.Business;
using Mc.ClientUser.API.HostCore.Util;
using Mc.ClientUser.API.Repository;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using ApiCModel = Mc.ClientUser.API.ContractModel;
using MallServiceModel = Mc.Mall.Service.ContractModel;

namespace Mc.ClientUser.API.HostCore.Controllers
{
    /// <summary>
    /// 会员卡配置
    /// </summary>
    public class MallCardSettingController : BaseApiController
    {
        private static MallCardSettingRepo mcsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        private static MallConfigRepo mcRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }

        private MallCardSettingBusiness mcsBusiness = new MallCardSettingBusiness();
        private UserBusiness userBusiness = new UserBusiness();
        #region 获取商场会员卡相关配置（开卡） GetForOpenCard
        /// <summary>
        /// 获取商场会员卡相关配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ApiCModel.MallCardSettingResponse> GetForOpenCard(ApiCModel.MallCardSettingGetRequest request)
        {
            ApiCModel.MallCardSettingResponse result = new ApiCModel.MallCardSettingResponse();
            result.Data = new ContractModel.MallCardSettingCModel();
            
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            MallCardSettingGetRequest reqMCS = new MallCardSettingGetRequest();
            reqMCS.MallID = request.MallID;
            reqMCS.SNSType = request.SNSType;
            MallCardSettingResponse response = await Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMCS);
            //判断是否有会员卡配置项
            if (response.Code != CodeEnum.Success.GetValue())
            {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            }
            //获取用户协议配置
            //var resUAConfig = await Service.Client.APIClient.GetInstance.GetUserAgreementConfigAsync(new GetUserAgreementConfigRequest() { MallID = request.MallID });
            var resUAConfig = await UserAgreementBusiness.GetUserAgreementConfig(new GetUserAgreementConfigV2Request() { MallID = request.MallID });
            if (resUAConfig.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUAConfig.Code;
                result.Message = resUAConfig.Message;
                return result;
            }
            var resMCS = ModelConverter.ConvertObject<MallCardSettingCModel, ApiCModel.MallCardSettingCModel>(response.Data);
            if (resMCS == null)
            {
                return result;
            }
            resMCS.BindCardFieldsList = ModelConverter.ConvertObject<List<MallCardFieldsSettingCModel>, List<ApiCModel.MallCardFieldsSettingCModel>>(response.Data.MustFieldsList);
            resMCS.IsBindCard = response.Data.IsBingCard;
            var cardList = resMCS.RequiredFieldsList;
            if (cardList != null && cardList.Count > 0)
            {
                cardList = _GetCardFieldsList(cardList, resMCS.MallCardOptionsList, false);
            }

            //绑卡字段
            //var bindCardList = ((response.Data.IsBingCard || response.Data.IsChangeMallCard) && response.Data.BindSearchType != BindSearchType.ChangBindCard) ? resMCS.BindCardFieldsList : new List<ContractModel.MallCardFieldsSettingCModel>();
            var bindCardList = new List<ContractModel.MallCardFieldsSettingCModel>();
            if (request.BindSearchType.HasValue)//换绑
            {
                if (response.Data.IsChangeMallCard && response.Data.BindSearchType != BindSearchType.BindCard)
                {
                    bindCardList = resMCS.BindCardFieldsList;
                }
            }
            else if (response.Data.IsBingCard && response.Data.BindSearchType != BindSearchType.ChangBindCard)
            {
                bindCardList = resMCS.BindCardFieldsList;
            }

            if (bindCardList != null && bindCardList.Count > 0)
            {
                bindCardList = _GetCardFieldsList(bindCardList, resMCS.MallCardOptionsList, true);
            }
            resMCS.RequiredFieldsList = cardList;
            resMCS.BindCardFieldsList = bindCardList;

            //是否有绑卡字段
            //request.BindSearchType = request.BindSearchType.HasValue ? request.BindSearchType : BindSearchType.BindCard;
            var haveBindCardFieldsList = false;
            if (bindCardList != null && bindCardList.Count > 0)
            {
                if (request.BindSearchType.HasValue)
                {
                    //当绑卡字段有值，业务类型是换绑，换绑按钮同时打开，且绑卡查询类型是“换绑”或“绑卡或开卡”时，则显示绑卡字段
                    if ((request.BindSearchType.Value == BindSearchType.ChangBindCard) && (response.Data.IsChangeMallCard) && (response.Data.BindSearchType == BindSearchType.ChangBindCard || response.Data.BindSearchType == BindSearchType.ChangAndBindCard))
                    {
                        haveBindCardFieldsList = true;
                    }
                }
                else
                {
                    //当绑卡字段有值，业务类型是绑卡,绑卡按钮同时打开，且绑卡查询类型是“绑卡”或“绑卡或开卡”时，则显示绑卡字段
                    if ((response.Data.IsBingCard) && (response.Data.BindSearchType == BindSearchType.BindCard || response.Data.BindSearchType == BindSearchType.ChangAndBindCard))
                    {
                        haveBindCardFieldsList = true;
                    }
                }
            }

            result.Data = resMCS;
            result.Data.HaveBindCardFieldsList = haveBindCardFieldsList;
            #region Old 用户协议
            //用户协议版本 0：不展示用户协议；1：标准版用户协议；2：自定义文案
            //if (resMCS.IsDefaultUserAgreementContent)
            //{
            //    if (resMCS.UserAgreementVersion == 0)
            //    {
            //        result.Data.UserAgreementVer = 1;
            //    }
            //    else if (resMCS.UserAgreementVersion == 1)
            //    {
            //        result.Data.UserAgreementVer = 2;
            //    }
            //}
            //else
            //{
            //    result.Data.UserAgreementVer = 0;
            //}
            #endregion
            #region New 用户协议
            //用户协议版本 0：不展示用户协议；1：标准版用户协议；2：自定义文案
            if (resUAConfig.Data != null)
            {
                result.Data.IsDefaultUserAgreementContent = resUAConfig.Data.IsOpenUserAgreement;
                //用户协议开关开启&&存在用户协议内容
                if (resUAConfig.Data.IsOpenUserAgreement && resUAConfig.Data.UserAgreement != null)
                {
                    if (resUAConfig.Data.UserAgreement.AgreementShowType == 0)
                    {
                        result.Data.UserAgreementVer = 1;
                    }
                    else if (resUAConfig.Data.UserAgreement.AgreementShowType == 1)
                    {
                        result.Data.UserAgreementVer = 2;
                    }

                    result.Data.UserAgreementName = resUAConfig.Data.UserAgreement.AgreementName;
                    result.Data.UserAgreementVersion = resUAConfig.Data.UserAgreement.AgreementShowType;
                    result.Data.UserAgreementContent = resUAConfig.Data.UserAgreement.AgreementContent;
                    result.Data.UserAgreementDiyDesc = resUAConfig.Data.UserAgreement.AgreementDiyContent;
                    result.Data.IsDefultCheckedUserAgreement = resUAConfig.Data.UserAgreement.IsDefultChecked;
                    result.Data.PrivacyAgreementName = resUAConfig.Data.UserAgreement.PrivacyAgreementName;
                    result.Data.PrivacyAgreementContent = resUAConfig.Data.UserAgreement.PrivacyAgreementContent;
                }
                else
                {
                    result.Data.UserAgreementVer = 0;
                }
            }
            else
            {
                result.Data.UserAgreementVer = 0;
                result.Data.IsDefaultUserAgreementContent = false;
            }
            #endregion
            //是否需要图形验证码
            MallServiceModel.GetMallConfigRequest reqMallConfig = new MallServiceModel.GetMallConfigRequest()
            {
                MallID = request.MallID
            };
            /*var resMallConfig = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(reqMallConfig);
            if (resMallConfig.Code == CodeEnum.Success.GetValue())
            {
                result.Data.IsRegVerifiCode = resMallConfig.Data.IsRegVerifiCode;
                result.Data.IsRegVerifiCodePlat= resMallConfig.Data.IsRegVerifiCodePlat;
                result.Data.IsInternationalMobileNumber = resMallConfig.Data.IsInternationalMobileNumber;
                //result.Data.InternationalMobileCodeList = resMallConfig.Data.MobileCodeList;
            }*/

            var resMallConfig = await mcRepo.GetAsync(x => x.MallID == request.MallID);
            if (resMallConfig != null)
            {
                result.Data.IsRegVerifiCode = resMallConfig.IsRegVerifiCode;
                result.Data.IsRegVerifiCodePlat = resMallConfig.IsRegVerifiCodePlat;
                result.Data.IsInternationalMobileNumber = resMallConfig.IsInternationalMobileNumber;
            }

            //获取会员卡文本信息
            var resMCST = await mcsRepo.GetAsync(t => t.MallID == request.MallID);
            if (resMCST != null)
            {
                result.Data.UseRegDesc = resMCST.UseRegDesc;
                //result.Data.UserAgreementContent = resMCST.UserAgreementContent;
                result.Data.RegisterSuccessTip = resMCST.RegisterSuccessTip;
                result.Data.OpenSuccsessTip = resMCST.OpenSuccsessTip;
                //result.Data.UserAgreementDiyDesc = resMCST.UserAgreementDiyDesc;
            }

            return result;
        }

        private List<ApiCModel.MallCardFieldsSettingCModel> _GetCardFieldsList(List<ApiCModel.MallCardFieldsSettingCModel> cardList, List<ApiCModel.MallCardOptionsCModel> mallCardOptionsList, bool haveBindCardFieldsList)
        {
            if (cardList != null && cardList.Count > 0)
            {
                if (!haveBindCardFieldsList)
                {
                    for (int i = cardList.Count - 1; i >= 0; i--)
                    {
                        if (!cardList[i].IsCard)
                        {
                            cardList.RemoveAt(i);
                            continue;
                        }
                    }
                }
                for (int i = 0; i < cardList.Count; i++)
                {
                    //显示是否必填
                    if (cardList[i].IsMust)
                    {
                        cardList[i].PlaceHolder = (string.IsNullOrWhiteSpace(cardList[i].PlaceHolder) ? cardList[i].Desc : cardList[i].PlaceHolder) + "(必填)";
                    }
                    else
                    {
                        cardList[i].PlaceHolder = (string.IsNullOrWhiteSpace(cardList[i].PlaceHolder) ? cardList[i].Desc : cardList[i].PlaceHolder);
                    }

                    if (mallCardOptionsList[i].OptionsRelations != null)
                    {
                        var optionList = new List<ApiCModel.OptionsRelationsCModel>();

                        var opres = mallCardOptionsList.FirstOrDefault(t => t.Name == cardList[i].Name);
                        if (opres != null && opres.OptionsRelations != null && opres.OptionsRelations.Count > 0)
                        {
                            foreach (var item in opres.OptionsRelations)
                            {
                                ApiCModel.OptionsRelationsCModel model = new ContractModel.OptionsRelationsCModel()
                                {
                                    ID = item.Key,
                                    Name = item.Value
                                };
                                optionList.Add(model);
                            }
                        }

                        cardList[i].OptionsRelationsCModel = optionList;
                    }
                }
            }
            return cardList;
        }

        #endregion

        #region 获取商场会员卡相关配置（完善会员资料） GetForMemberCard
        /// <summary>
        /// 获取商场会员卡相关配置（完善会员资料）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.MallCardSettingResponse> GetForMemberCard(MallCardSettingGetRequest request)
        {
            ApiCModel.MallCardSettingResponse result = new ApiCModel.MallCardSettingResponse();
            result.Data = new ApiCModel.MallCardSettingCModel();

            MallCardSettingResponse response = await Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(request);
            //判断是否有会员卡配置项
            if (response.Code != CodeEnum.Success.GetValue())
            {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            }

            //获取会员卡信息
            UserGetRequest reqUI = new UserGetRequest()
            {
                MallID = request.MallID,
                UID = UID
            };
            var resUI = Service.Client.APIClient.GetInstance.GetUser(reqUI);
            var userInfo = resUI.Data;

            //会员卡状态
            var reqMCSt = new GetMallCardStatusRequest()
            {
                MallID = request.MallID,
                UserID = UID,
                SNSType = request.SNSType
            };
            var resMCSt = await Service.Client.APIClient.GetInstance.GetMallCardStatusAsync(reqMCSt);

            var resMCS = ModelConverter.ConvertObject<MallCardSettingCModel, ApiCModel.MallCardSettingCModel>(response.Data);
            if (resMCS == null)
            {
                return result;
            }
            resMCS.IsBindCard = response.Data.IsBingCard;

            var cardList = new List<ApiCModel.MallCardFieldsSettingCModel>();
            if (resMCSt.Code == CodeEnum.Success.GetValue())//如果是会员，则显示会员和用户信息；如果是用户，则只显示用户信息
            {
                cardList = resMCS.RequiredFieldsList;
            }

            var memberList = resMCS.ProfileFieldsList;

            if (memberList != null && memberList.Count > 0)
            {
                foreach (var member in memberList)
                {
                    cardList.Add(member);
                }
            }
            if (cardList != null && cardList.Count > 0)
            {
                for (int i = 0; i < cardList.Count; i++)
                {
                    //显示是否必填
                    if (cardList[i].IsMust)
                    {
                        cardList[i].PlaceHolder = (string.IsNullOrWhiteSpace(cardList[i].PlaceHolder) ? cardList[i].Desc : cardList[i].PlaceHolder) + "(必填)";
                    }
                    else
                    {
                        cardList[i].PlaceHolder = (string.IsNullOrWhiteSpace(cardList[i].PlaceHolder) ? cardList[i].Desc : cardList[i].PlaceHolder);
                    }

                    if (resMCS.MallCardOptionsList[i].OptionsRelations != null)
                    {
                        Dictionary<string, string> ptionsRelations = new Dictionary<string, string>();
                        var optionList = new List<ApiCModel.OptionsRelationsCModel>();
                        var ff = resMCS.MallCardOptionsList.FirstOrDefault(t => t.Name == cardList[i].Name);
                        if (ff != null && ff.OptionsRelations != null)
                        {
                            ptionsRelations = ff.OptionsRelations;
                        }

                        foreach (var item in ptionsRelations)
                        {
                            ApiCModel.OptionsRelationsCModel model = new ContractModel.OptionsRelationsCModel()
                            {
                                ID = item.Key,
                                Name = item.Value
                            };
                            optionList.Add(model);
                        }
                        cardList[i].OptionsRelationsCModel = optionList;
                    }
                    cardList[i].Value = GetMemberInfoForUpdate(request.MallID, cardList[i], userInfo);
                }
            }
            resMCS.RequiredFieldsList = cardList;
            result.Data = resMCS;

            //获取会员卡文本信息
            var resMCST = await mcsRepo.GetAsync(t => t.MallID == request.MallID);
            if (resMCST != null)
            {
                result.Data.UseRegDesc = resMCST.UseRegDesc;
                result.Data.UserAgreementContent = resMCST.UserAgreementContent;
                result.Data.RegisterSuccessTip = resMCST.RegisterSuccessTip;
                result.Data.OpenSuccsessTip = resMCST.OpenSuccsessTip;
            }

            return result;
        }

        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.MallCardSettingResponse> GetForMemberCard_Encrypt(MallCardSettingGetRequest request)
        {
            var res = await GetForMemberCard(request);
            if (res != null && res.Data != null)
            {
                if (!string.IsNullOrEmpty(res.Data.Mobile))
                {
                    res.Data.Mobile = RSAUtraUtil.Encrypt_AES(res.Data.Mobile);
                }

                List<OpenMallCardField> sensitiveFieldList = new List<OpenMallCardField>() {
                        OpenMallCardField.UserName,
                        OpenMallCardField.Mobile,
                        OpenMallCardField.Gender,
                        OpenMallCardField.IDNum,
                        OpenMallCardField.Birthday,
                        OpenMallCardField.Address,
                        OpenMallCardField.Business,
                        OpenMallCardField.Email,
                        OpenMallCardField.CarNO,
                        OpenMallCardField.Credentials
                    };
                if (res.Data.RequiredFieldsList != null && res.Data.RequiredFieldsList.Count > 0)
                {
                    foreach (var field in res.Data.RequiredFieldsList)
                    {
                        //对隐私字段加密
                        if (string.IsNullOrEmpty(field.Value) == false && field.Encrypted == false && sensitiveFieldList.Contains(field.OpenMallCardField))
                        {
                            field.Value = RSAUtraUtil.Encrypt_AES(field.Value);
                            field.Encrypted = true;
                        }
                    }
                }

                if (res.Data.BindCardFieldsList != null && res.Data.BindCardFieldsList.Count > 0)
                {
                    foreach (var field in res.Data.BindCardFieldsList)
                    {
                        //对隐私字段加密
                        if (string.IsNullOrEmpty(field.Value) == false && field.Encrypted == false && sensitiveFieldList.Contains(field.OpenMallCardField))
                        {
                            field.Value = RSAUtraUtil.Encrypt_AES(field.Value);
                            field.Encrypted = true;
                        }
                    }
                }

                if (res.Data.ProfileFieldsList != null && res.Data.ProfileFieldsList.Count > 0)
                {
                    foreach (var field in res.Data.ProfileFieldsList)
                    {
                        //对隐私字段加密
                        if (string.IsNullOrEmpty(field.Value) == false && field.Encrypted == false && sensitiveFieldList.Contains(field.OpenMallCardField))
                        {
                            field.Value = RSAUtraUtil.Encrypt_AES(field.Value);
                            field.Encrypted = true;
                        }
                    }
                }
            }
            return res;
        }

        #endregion

        #region 获取完善会员信息 GetMemberInfoForUpdate
        /// <summary>
        /// 获取完善会员信息
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="rfList"></param>
        /// <returns></returns>
        private string GetMemberInfoForUpdate(long MallID, ApiCModel.MallCardFieldsSettingCModel rfList, UserCModel mallCard)
        {
            //会员选项值（exp：完善个人信息显示的值）
            ApiCModel.MallCardSettingCModel mcSetting = new ApiCModel.MallCardSettingCModel();
            mcSetting.MallCardValuesList = new List<API.ContractModel.MallCardValuesCModel>();
            string val = null;
            if (mallCard!=null && rfList != null)
            {
                var item = rfList;
                //if (item.OpenMallCardField == OpenMallCardField.Province)
                //{
                //    List<string> pcd = new List<string>();
                //    pcd.Add("ProvinceID");
                //    pcd.Add("CityID");
                //    pcd.Add("DistrictsID");
                //    pcd.Add("Province");
                //    pcd.Add("City");
                //    pcd.Add("Districts");
                //    for (int i = 0; i < pcd.Count; i++)
                //    {
                //        val += GetMemberInfo(mallCard, pcd[i]);
                //        if (!string.IsNullOrWhiteSpace(val) && val != "0")
                //        {
                //            if (i < 2)
                //            {
                //                val += ",";
                //            }
                //            else if (i == 2)
                //            {
                //                val += "|";
                //            }
                //            else if (i != 5)
                //            {
                //                val += " ";
                //            }
                //        }
                //        else
                //        {
                //            val = "";
                //        }

                //    }
                //}
                //else 
                if ((item.Type == 5 || item.Type == 14) && item.IsPre == true)
                {
                    val = GetMemberInfo(mallCard, item.Name + "List");
                }
                else
                {
                    val = GetMemberInfo(mallCard, item.Name);
                }
            }
            return val;
        }

        private string GetMemberInfo(UserCModel mallCard, string name)
        {
            string val = null;
            foreach (System.Reflection.PropertyInfo pi in mallCard.GetType().GetProperties())
            {
                object obj = pi.GetValue(mallCard, null);
                if (name == "IsPostal")
                {
                    name = "IsPostal_New";
                }
                if (name == "ChildrenCount")
                {
                    name = "ChildrenCount_New";
                }
                if (pi.Name.Equals(name + "_New") || pi.Name.Equals(name))
                {
                    Type type = pi.PropertyType;
                    if (type.FullName.Contains("System.Collections.Generic.List"))
                    {
                        string thisVal = "";
                        if (obj != null)
                        {
                            IEnumerable list = obj as IEnumerable;
                            foreach (var item in list)
                            {
                                thisVal += Convert.ToInt32(item).ToString() + ",";
                            }
                        }
                        val = thisVal;
                    }
                    else if (type.FullName.Contains("Mc.Mall.Enum") || type.FullName.Contains("Mc.ClientUser.Enum"))
                    {
                        val = obj != null ? Convert.ToInt32(obj).ToString() : "";
                        if (name == "Gender")
                        {
                            val = obj != null && Convert.ToInt32(obj) != 0 ? Convert.ToInt32(obj).ToString() : "";
                        }
                    }
                    else if (type.FullName.Contains("System.DateTime"))
                    {
                        val = obj != null ? Convert.ToDateTime(obj).ToLocalTime().ToString("yyyy-MM-dd") : "";
                    }
                    else if (type.FullName.Contains("System.Boolean"))
                    {
                        val = obj != null ? Convert.ToInt32(obj).ToString() : null;
                        //if (name == "IsPostal")
                        //{
                        //    val = obj.ToString() != "0" ? obj.ToString() : null;
                        //}
                    }
                    else
                    {
                        val = obj != null ? obj.ToString() : "";
                        if (name == "Age")//兼容年龄字段的不可为空（老数据）
                        {
                            val = obj.ToString() != "0" ? obj.ToString() : "";
                        }
                        if (name == "Credentials")
                        {
                            val = Convert.ToInt32(mallCard.CredentialsType).ToString();
                            if (obj != null)
                            {
                                val = string.Format("{0},{1}", val, obj.ToString());
                            }

                        }
                        //if (name == "")
                        //{
                        //    val = obj.ToString() != "0" ? obj.ToString() : null;
                        //}
                    }
                    break;
                }
            }
            return val;
        }
        #endregion

        #region 开卡 or 绑卡
        [CheckUserToken]
        [HttpPost]
        public async Task<ApiCModel.OBCGetResponse> CheckOBC(ApiCModel.OBCGetRequest request)
        {
            string mobile = "";
            ApiCModel.OBCGetResponse result = new ApiCModel.OBCGetResponse();
            result.Data = new ContractModel.OBCCModel();
            //获取开关
            var resMCS = await mcsBusiness.GetForMember(request.MallID);
            if (resMCS.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMCS.Code;
                result.Message = resMCS.Message;
                return result;
            }
            //获取用户协议配置
            var resUAConfig = await Service.Client.APIClient.GetInstance.GetUserAgreementConfigAsync(new GetUserAgreementConfigRequest() { MallID = request.MallID });
            if (resUAConfig.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUAConfig.Code;
                result.Message = resUAConfig.Message;
                return result;
            }
            result.Data.Html = resMCS.Data.Html;
            result.Data.RequiredFieldsList = resMCS.Data.RequiredFieldsList;
            result.Data.BindCardFieldsList = resMCS.Data.BindCardFieldsList;
            var haveBindCardFieldsList = resMCS.Data.BindCardFieldsList != null && resMCS.Data.BindCardFieldsList.Count > 0 ? true : false;
            result.Data.HaveBindCardFieldsList = resMCS.Data.IsBingCard && (resMCS.Data.BindSearchType == BindSearchType.BindCard || resMCS.Data.BindSearchType == BindSearchType.ChangAndBindCard) ? haveBindCardFieldsList : false;
            result.Data.IsHasPwd = resMCS.Data.HaveAppPassword;
            //result.Data.IsDefaultUserAgreementContent = resMCS.Data.IsDefaultUserAgreementContent;
            //result.Data.UserAgreementContent = resMCS.Data.UserAgreementContent;
            result.Data.IsThirdCRM = resMCS.Data.IsThirdCRM;
            result.Data.IsOpenCard = resMCS.Data.IsOpenCard;
            result.Data.IsBindCard = resMCS.Data.IsBindCard;
            result.Data.IsRegVerifiCode = resMCS.Data.IsRegVerifiCode;
            result.Data.UseRegDesc = resMCS.Data.UseRegDesc;
            result.Data.RegisterSuccessTip = resMCS.Data.RegisterSuccessTip;
            result.Data.OpenSuccsessTip = resMCS.Data.OpenSuccsessTip;
            #region old 用户协议
            //用户协议版本 0：不展示用户协议；1：标准版用户协议；2：自定义文案
            //if (resMCS.Data.IsDefaultUserAgreementContent)
            //{
            //    if (resMCS.Data.UserAgreementVersion == 0)
            //    {
            //        result.Data.UserAgreementVer = 1;
            //    }
            //    else if (resMCS.Data.UserAgreementVersion == 1)
            //    {
            //        result.Data.UserAgreementVer = 2;
            //    }
            //}
            //else
            //{
            //    result.Data.UserAgreementVer = 0;
            //}
            #endregion
            #region New 用户协议
            //用户协议版本 0：不展示用户协议；1：标准版用户协议；2：自定义文案
            if (resUAConfig.Data != null)
            {
                result.Data.IsDefaultUserAgreementContent = resUAConfig.Data.IsOpenUserAgreement;

                //用户协议开关开启&&存在用户协议内容
                if (resUAConfig.Data.IsOpenUserAgreement && resUAConfig.Data.UserAgreement != null)
                {
                    if (resUAConfig.Data.UserAgreement.AgreementShowType == 0)
                    {
                        result.Data.UserAgreementVer = 1;
                    }
                    else if (resUAConfig.Data.UserAgreement.AgreementShowType == 1)
                    {
                        result.Data.UserAgreementVer = 2;
                    }

                    result.Data.UserAgreementName = resUAConfig.Data.UserAgreement.AgreementName;
                    result.Data.UserAgreementVersion = resUAConfig.Data.UserAgreement.AgreementShowType;
                    result.Data.UserAgreementContent = resUAConfig.Data.UserAgreement.AgreementContent;
                    result.Data.UserAgreementDiyDesc = resUAConfig.Data.UserAgreement.AgreementDiyContent;
                    result.Data.IsDefultCheckedUserAgreement = resUAConfig.Data.UserAgreement.IsDefultChecked;
                    result.Data.PrivacyAgreementName = resUAConfig.Data.UserAgreement.PrivacyAgreementName;
                    result.Data.PrivacyAgreementContent = resUAConfig.Data.UserAgreement.PrivacyAgreementContent;
                }
                else
                {
                    result.Data.UserAgreementVer = 0;
                }
            }
            else
            {
                result.Data.UserAgreementVer = 0;
                result.Data.IsDefaultUserAgreementContent = false;
            }
            #endregion

            //获取会员卡文本信息
            var resMCST = await mcsRepo.GetAsync(t => t.MallID == request.MallID);
            if (resMCST != null)
            {
                result.Data.UseRegDesc = resMCST.UseRegDesc;
                //result.Data.UserAgreementContent = resMCST.UserAgreementContent;
                result.Data.RegisterSuccessTip = resMCST.RegisterSuccessTip;
                result.Data.OpenSuccsessTip = resMCST.OpenSuccsessTip;
                //result.Data.UserAgreementDiyDesc = resMCST.UserAgreementDiyDesc;
            }
            //获取商场配置信息 —— 集团手机号
            var resMC = await mcRepo.GetAsync(x => x.MallID == request.MallID);
            if (resMC != null)
            {
                result.Data.IsInternationalMobileNumber = resMC.IsInternationalMobileNumber;
                //result.Data.InternationalMobileCodeList = resMC.MobileCodeList;
            }

            if (string.IsNullOrWhiteSpace(request.Mobile))
            {
                //根据UID获取用户
                var resUserM = await userBusiness.Get(mallID: request.MallID, uID: UID);
                if (resUserM.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resUserM.Code;
                    result.Message = resUserM.Message;
                    return result;
                }
                result.Data.IsSetPwd = resUserM.Data.IsHasPwdUser;
                if (!string.IsNullOrWhiteSpace(resUserM.Data.Mobile))
                {
                    mobile = resUserM.Data.Mobile;
                    request.Mobile = mobile;
                    return await _CheckOBC_OpenOrBind(resMCS.Data, result, request);
                }
                else//如果手机号不存在，填写手机号
                {
                    result.Code = CodeEnum.UserPhoneIsNull.GetValue();
                    result.Message = CodeEnum.UserPhoneIsNull.GetDesc();
                    return result;
                }
            }

            return await _CheckOBC_OpenOrBind(resMCS.Data, result, request);
        }

        private async Task<ApiCModel.OBCGetResponse> _CheckOBC_OpenOrBind(ApiCModel.MallCardSettingCModel mcData, ApiCModel.OBCGetResponse result, ApiCModel.OBCGetRequest request)
        {
            result.Data.Mobile = request.Mobile;

            //如果是第三方CRM，则绑卡（选卡）
            if (mcData.IsThirdCRM)
            {
                //选卡
                MallCardThirdGetRequest reqMCT = new MallCardThirdGetRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile
                };
                var resMCT = await userBusiness.GetUserCardThirdList(reqMCT);
                if (resMCT.Code == CodeEnum.Success.GetValue() && resMCT.Data.ThirdCardList != null)
                {
                    if (mcData.IsBindCard)//支持绑卡
                    {
                        result.Code = CodeEnum.UserBindCard.GetValue();
                        result.Data.ThirdCardList = resMCT.Data.ThirdCardList;
                        result.Data.OVList = resMCT.Data.OVList;
                        return result;
                    }
                    if (mcData.IsOpenCard)
                    {
                        result.Code = CodeEnum.UserOpenCard.GetValue();
                        result.Message = CodeEnum.UserOpenCard.GetDesc();
                        return result;
                    }
                    else//不支持绑卡
                    {
                        result.Code = CodeEnum.MallCardBindIsNull.GetValue();
                        result.Message = CodeEnum.MallCardBindIsNull.GetDesc();
                        return result;
                    }
                }
                else
                {
                    if (result.Data.HaveBindCardFieldsList)
                    {
                        result.Code = CodeEnum.UserBindCard.GetValue();
                        result.Message = CodeEnum.UserBindCard.GetDesc();
                        return result;
                    }
                    else
                    {
                        if (mcData.IsOpenCard)
                        {
                            result.Code = CodeEnum.UserOpenCard.GetValue();
                            result.Message = CodeEnum.UserOpenCard.GetDesc();
                            return result;
                        }
                        else if (mcData.IsBindCard)
                        {
                            result.Code = CodeEnum.UserBindCard.GetValue();
                            result.Message = CodeEnum.UserBindCard.GetDesc();
                            return result;
                        }
                        else
                        {
                            result.Code = CodeEnum.ConfigIsError.GetValue();
                            result.Message = CodeEnum.ConfigIsError.GetDesc();
                            return result;
                        }
                    }
                }
            }
            else//如果不是第三方CRM，则开卡
            {
                result.Code = CodeEnum.UserOpenCard.GetValue();
                result.Message = CodeEnum.UserOpenCard.GetDesc();
                return result;
            }

            return result;
        }
        #endregion

        #region 获取商场会员卡相关配置 

        /// <summary>
        /// 获取商场会员卡相关配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ApiCModel.MallCardSettingResponse> Get(MallCardSettingGetRequest request)
        {
            if (request == null)
            {
                var result = new ApiCModel.MallCardSettingResponse();
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            return await mcsBusiness.Get(request.MallID);
        }

        /// <summary>
        /// 获取商场会员卡配置 及 商场配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ApiCModel.MallCardSettingAndMallConfigResponse> GetMallCardSettingAndMallConfig(MallCardSettingGetRequest request)
        {
            ApiCModel.MallCardSettingAndMallConfigResponse result = new ContractModel.MallCardSettingAndMallConfigResponse();
            result.Data = new ContractModel.MallCardSettingAndMallConfigCModel();
            var resMCS = await mcsBusiness.Get(request.MallID);
            if (resMCS.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMCS.Code;
                result.Message = resMCS.Message;
                return result;
            }
            result.Data = ModelConverter.ConvertObject<ApiCModel.MallCardSettingCModel, ContractModel.MallCardSettingAndMallConfigCModel>(resMCS.Data);

            //获取商场配置信息
            var resMC = await mcRepo.GetAsync(x => x.MallID == request.MallID);
            if (resMC != null)
            {
                result.Data.IsAllowChangeMobile = resMC.IsAllowChangeMobile;
                result.Data.IsChangeAccount = resMC.IsChangeAccount;
            }

            return result;
        }
        #endregion
    }
}

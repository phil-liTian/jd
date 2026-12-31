using EnumsNET;
using Mc.ClientUser.Business;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver.Linq;
using MongoDB.Repository;
using RabbitMQ.Client.Framing.Impl;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service
{
    /// <summary>
    /// 会员卡设置
    /// </summary>
    public static class MallCardSettingService
    {
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        private static MallRepo mallrepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static MallCardFieldsSettingRepo mallCardFieldsSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardFieldsSettingRepo>();
            }
        }
        private static MemberCardConfigEquitySettingRepo memberCardConfigEquitySettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigEquitySettingRepo>();
            }
        }
        

        /// <summary>
        /// 会员卡配置缓存过期时间配置
        /// </summary>
        private static ConcurrentDictionary<string, DateTime> mallCardSettingOutTimeDict = new ConcurrentDictionary<string, DateTime>();
        /// <summary>
        ///  会员卡配置，每1分钟更新一次
        /// </summary>
        private static ConcurrentDictionary<string, MallCardSettingCModel> mallCardSettingDict = new ConcurrentDictionary<string, MallCardSettingCModel>();

        /// <summary>
        ///  会员卡配置缓存修改
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="model"></param>
        private static void updmallCardSettingDict(long mallID,bool? includeUnDiplay,  MallCardSettingCModel model)
        {
            string key = mallID.ToString();
            if (includeUnDiplay.HasValue && includeUnDiplay.Value)
            {
                key += "_1";
            }

            if (mallCardSettingOutTimeDict.ContainsKey(key))
            {
                mallCardSettingOutTimeDict.TryRemove(key, out _);
            }

            if (mallCardSettingDict.ContainsKey(key))
            {
                mallCardSettingDict.TryRemove(key, out _);
            }

            mallCardSettingOutTimeDict.TryAdd(key, DateTime.Now.AddMinutes(1));
            mallCardSettingDict.TryAdd(key, model);
        }


        /// <summary>
        /// Get会员卡设置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MallCardSettingResponse> GetMallCardSetting(MallCardSettingGetRequest request)
        {
            MallCardSettingResponse res = new MallCardSettingResponse();

            try
            {
                string key = request.MallID.ToString();
                if (request.IncludeUnDiplay.HasValue && request.IncludeUnDiplay.Value)
                {
                    key += "_1";
                }

                if (mallCardSettingOutTimeDict.ContainsKey(key)
                      && mallCardSettingOutTimeDict[key] > DateTime.Now
                      && mallCardSettingDict.ContainsKey(key))
                {
                    res.Data = mallCardSettingDict[key];
                    return res;
                }
            }
            catch (Exception ex)
            {

            }

            // var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == request.MallID, includeFieldExp: t => new { t.ID, t.MallID, t.StrategyType, t.StrategyURL, t.HaveAppPassword, t.UseRegDesc, t.IsBingMallCard, t.IsThirdCRM, t.CRMType, t.IsCardAutoDegrade, t.IsCardAutoUpgrade, t.FiscalStartMonth, t.IsOpenCard, t.IsChangeMallCard, t.IsWXOpenCard, t.IsModifyFields, t.LoginType, t.IsRegisterOpenCard, t.IsDefaultUserAgreementContent, t.IsWXCreatUser, t.BindSearchType, t.CompleteMaterialDesc, t.IsUserAccountLogout, t.UserAgreementVersion, t.CodeDisplayMode, t.IsCodeRefresh, t.CodeActiveRefreshNumber, t.RequiredFieldsList, t.ProfileFieldsList, t.MustFieldsList }); //await userContext.GetMallCardSetting(request.MallID);
            if (mallcardsetting != null)
            {
                res.Data = new MallCardSettingCModel();
                res.Data.ID = mallcardsetting.ID;
                res.Data.MallID = mallcardsetting.MallID;
                res.Data.HaveAppPassword = mallcardsetting.HaveAppPassword;
                res.Data.UseRegDesc = mallcardsetting.UseRegDesc;
                //res.Data.CardUseDesc = mallcardsetting.CardUseDesc;
                res.Data.IsBingCard = mallcardsetting.IsBingMallCard;
                res.Data.IsThirdCRM = mallcardsetting.IsThirdCRM;
                res.Data.CRMType = mallcardsetting.CRMType;
                res.Data.StrategyType=mallcardsetting.StrategyType;
                res.Data.StrategyURL = mallcardsetting.StrategyURL;
                if (res.Data.CRMType != 1 && res.Data.CRMType != 2)
                {
                    var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
                    var res_group = await userContext.GetMallCardSettingAsync(request.MallID);
                    if (res_group?.Data != null)
                    {
                        res.Data.IsCardAutoDegrade = res_group.Data.IsCardAutoDegrade;
                        res.Data.IsCardAutoUpgrade = res_group.Data.IsCardAutoUpgrade;
                        res.Data.FiscalStartMonth = res_group.Data.FiscalStartMonth;
                    }
                    else
                    {
                        res.Data.IsCardAutoDegrade = false;
                        res.Data.IsCardAutoUpgrade = false;
                    }
                }
                else
                {
                    res.Data.IsCardAutoDegrade = mallcardsetting.IsCardAutoDegrade;
                    res.Data.IsCardAutoUpgrade = mallcardsetting.IsCardAutoUpgrade;
                    res.Data.FiscalStartMonth = mallcardsetting.FiscalStartMonth;
                }


                res.Data.IsOpenCard = mallcardsetting.IsOpenCard;
                res.Data.IsChangeMallCard = mallcardsetting.IsChangeMallCard;
                res.Data.IsWXOpenCard = mallcardsetting.IsWXOpenCard;
                res.Data.IsModifyFields = mallcardsetting.IsModifyFields;
                res.Data.LoginType = mallcardsetting.LoginType;
                res.Data.IsRegisterOpenCard = mallcardsetting.IsRegisterOpenCard;
                res.Data.IsDefaultUserAgreementContent = mallcardsetting.IsDefaultUserAgreementContent;
                //res.Data.UserAgreementContent = mallcardsetting.UserAgreementContent;
                res.Data.IsWXCreatUser = mallcardsetting.IsWXCreatUser;
                res.Data.BindSearchType = mallcardsetting.BindSearchType;
                res.Data.CompleteMaterialDesc = mallcardsetting.CompleteMaterialDesc;
                res.Data.IsUserAccountLogout = mallcardsetting.IsUserAccountLogout;
                res.Data.MallCardOptionsList = new List<MallCardOptionsCModel>();
                res.Data.MustFieldsList = new List<MallCardFieldsSettingCModel>();
                res.Data.ProfileFieldsList = new List<MallCardFieldsSettingCModel>();
                res.Data.RequiredFieldsList = new List<MallCardFieldsSettingCModel>();
                //res.Data.RegisterSuccessTip = mallcardsetting.RegisterSuccessTip;
                //res.Data.OpenSuccsessTip = mallcardsetting.OpenSuccsessTip;
                res.Data.UserAgreementVersion = mallcardsetting.UserAgreementVersion;
                //res.Data.UserAgreementDiyDesc = mallcardsetting.UserAgreementDiyDesc;
                #region {条形二维码配置}
                res.Data.CodeDisplayMode = mallcardsetting.CodeDisplayMode;
                res.Data.IsCodeRefresh = mallcardsetting.IsCodeRefresh;
                res.Data.CodeActiveRefreshNumber = mallcardsetting.CodeActiveRefreshNumber;
                #endregion

                var mallcardfieldssettinglist = await mallCardFieldsSettingRepo.GetListAsync();

                if (mallcardsetting.RequiredFieldsList != null && mallcardsetting.RequiredFieldsList.Count > 0)
                {
                    List<MallCardFieldsSettingCModel> mallCardFieldsSettingCModelList = new List<MallCardFieldsSettingCModel>();
                    List<MallCardOptionsCModel> mallCardOptionsList = new List<MallCardOptionsCModel>();
                    foreach (var item in mallcardsetting.RequiredFieldsList)
                    {
                        //不在C端显示不添加到返回值
                        if (!item.IsDisplay)
                        {
                            if (request.IncludeUnDiplay == null || !request.IncludeUnDiplay.Value)
                            {
                                continue;
                            }
                        }

                        var fieldssetting = mallcardfieldssettinglist.Where(x => x.OpenMallCardField == item.OpenMallCardField).FirstOrDefault();
                        int minlen = 0;
                        int maxlen = 0;
                        if (item.MinLength == 0 && item.MaxLength == 0 && fieldssetting != null)
                        {
                            minlen = fieldssetting.MinLength;
                            maxlen = fieldssetting.MaxLength;
                        }
                        else
                        {
                            minlen = item.MinLength;
                            maxlen = item.MaxLength;
                        }
                        mallCardFieldsSettingCModelList.Add(new MallCardFieldsSettingCModel
                        {
                            ID = item.ID,
                            Name = item.Name,
                            OpenMallCardField = item.OpenMallCardField,
                            Desc = item.Desc,
                            Icon = item.Icon,
                            IsCard = item.IsCard,
                            IsMust = item.IsMust,
                            IsModify = item.IsModify,
                            //Field = new MallCardFieldsCModel() { _id = item.Field.ID, Name = item.Field.Name, Desc = item.Field.Desc, Sort = item.Field.Sort },
                            MaxLength = maxlen,
                            MinLength = minlen,
                            PlaceHolder = item.PlaceHolder,
                            Sort = item.Sort,
                            Type = item.Type,
                            IsPre = item.IsPre,
                            IsDisplay = item.IsDisplay,
                            IsDefaultValue = item.IsDefaultValue,
                            DefaultValue = item.IsPre && item.IsDefaultValue && !string.IsNullOrWhiteSpace(item.DefaultValue) ? MallCardSettingBusiness.GetFieldDefaultValues(item.OpenMallCardField, item.DefaultValue) : item.DefaultValue
                        });

                        mallCardOptionsList.Add(new MallCardOptionsCModel()
                        {
                            Name = item.Name,
                            OptionsRelations = MallCardSettingBusiness.GetFieldOptions(item.OpenMallCardField, item)
                        });
                    }
                    res.Data.RequiredFieldsList = mallCardFieldsSettingCModelList;
                    res.Data.MallCardOptionsList.AddRange(mallCardOptionsList);
                }
                if (mallcardsetting.ProfileFieldsList != null && mallcardsetting.ProfileFieldsList.Count > 0)
                {
                    List<MallCardFieldsSettingCModel> mallCardFieldsSettingCModelList = new List<MallCardFieldsSettingCModel>();
                    List<MallCardOptionsCModel> mallCardOptionsList = new List<MallCardOptionsCModel>();
                    foreach (var item in mallcardsetting.ProfileFieldsList)
                    {
                        //不在C端显示不添加到返回值
                        if (!item.IsDisplay)
                        {
                            if (request.IncludeUnDiplay == null || !request.IncludeUnDiplay.Value)
                            {
                                continue;
                            }
                        }

                        var fieldssetting = mallcardfieldssettinglist.Where(x => x.OpenMallCardField == item.OpenMallCardField).FirstOrDefault();
                        int minlen = 0;
                        int maxlen = 0;
                        if (item.MinLength == 0 && item.MaxLength == 0 && fieldssetting != null)
                        {
                            minlen = fieldssetting.MinLength;
                            maxlen = fieldssetting.MaxLength;
                        }
                        else
                        {
                            minlen = item.MinLength;
                            maxlen = item.MaxLength;
                        }
                        mallCardFieldsSettingCModelList.Add(new MallCardFieldsSettingCModel
                        {
                            ID = item.ID,
                            Name = item.Name,
                            OpenMallCardField = item.OpenMallCardField,
                            Desc = item.Desc,
                            Icon = item.Icon,
                            IsCard = item.IsCard,
                            IsMust = item.IsMust,
                            IsModify = item.IsModify,
                            //Field = new MallCardFieldsCModel() { _id = item.Field.ID, Name = item.Field.Name, Desc = item.Field.Desc, Sort = item.Field.Sort },
                            MaxLength = maxlen,
                            MinLength = minlen,
                            PlaceHolder = item.PlaceHolder,
                            Sort = item.Sort,
                            Type = item.Type,
                            IsPre = item.IsPre,
                            IsDisplay = item.IsDisplay,
                            IsDefaultValue = item.IsDefaultValue,
                            DefaultValue = item.IsPre && item.IsDefaultValue && !string.IsNullOrWhiteSpace(item.DefaultValue) ? MallCardSettingBusiness.GetFieldDefaultValues(item.OpenMallCardField, item.DefaultValue) : item.DefaultValue
                        });

                        mallCardOptionsList.Add(new MallCardOptionsCModel()
                        {
                            Name = item.Name,
                            OptionsRelations = MallCardSettingBusiness.GetFieldOptions(item.OpenMallCardField, item)
                        });
                    }
                    res.Data.ProfileFieldsList = mallCardFieldsSettingCModelList;
                    res.Data.MallCardOptionsList.AddRange(mallCardOptionsList);
                }
                if (mallcardsetting.MustFieldsList != null && mallcardsetting.MustFieldsList.Count > 0)
                {
                    List<MallCardFieldsSettingCModel> mallCardFieldsSettingCModelList = new List<MallCardFieldsSettingCModel>();
                    List<MallCardOptionsCModel> mallCardOptionsList = new List<MallCardOptionsCModel>();
                    foreach (var item in mallcardsetting.MustFieldsList)
                    {
                        //不在C端显示不添加到返回值
                        if (!item.IsDisplay)
                        {
                            if (request.IncludeUnDiplay == null || !request.IncludeUnDiplay.Value)
                            {
                                continue;
                            }
                        }

                        var fieldssetting = mallcardfieldssettinglist.Where(x => x.OpenMallCardField == item.OpenMallCardField).FirstOrDefault();
                        int minlen = 0;
                        int maxlen = 0;
                        if (item.MinLength == 0 && item.MaxLength == 0 && fieldssetting != null)
                        {
                            minlen = fieldssetting.MinLength;
                            maxlen = fieldssetting.MaxLength;
                        }
                        else
                        {
                            minlen = item.MinLength;
                            maxlen = item.MaxLength;
                        }
                        mallCardFieldsSettingCModelList.Add(new MallCardFieldsSettingCModel
                        {
                            ID = item.ID,
                            Name = item.Name,
                            OpenMallCardField = item.OpenMallCardField,
                            Desc = item.Desc,
                            Icon = item.Icon,
                            IsCard = item.IsCard,
                            IsMust = item.IsMust,
                            IsModify = item.IsModify,
                            //Field = new MallCardFieldsCModel() { _id = item.Field.ID, Name = item.Field.Name, Desc = item.Field.Desc, Sort = item.Field.Sort },
                            MaxLength = maxlen,
                            MinLength = minlen,
                            PlaceHolder = item.PlaceHolder,
                            Sort = item.Sort,
                            Type = item.Type,
                            IsPre = item.IsPre,
                            IsDisplay = item.IsDisplay,
                            IsDefaultValue = item.IsDefaultValue,
                            DefaultValue = item.IsPre && item.IsDefaultValue && !string.IsNullOrWhiteSpace(item.DefaultValue) ? MallCardSettingBusiness.GetFieldDefaultValues(item.OpenMallCardField, item.DefaultValue) : item.DefaultValue
                        });

                        mallCardOptionsList.Add(new MallCardOptionsCModel()
                        {
                            Name = item.Name,
                            OptionsRelations = MallCardSettingBusiness.GetFieldOptions(item.OpenMallCardField, item)
                        });
                    }
                    res.Data.MustFieldsList = mallCardFieldsSettingCModelList;
                    res.Data.MallCardOptionsList.AddRange(mallCardOptionsList);
                }

                updmallCardSettingDict(request.MallID,request.IncludeUnDiplay, res.Data);
            }
            else
            {
                res.Code = CodeEnum.MallCardSettingIsError.GetValue();
                res.Message = CodeEnum.MallCardSettingIsError.GetDesc();
            }
            return res;

        }

        /// <summary>
        /// 获取会员权益配置-可见范围
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MemberCardConfigEquitySettingResponse> GetMemberCardConfigEquitySetting(MemberCardConfigEquitySettingRequest request)
        {
            MemberCardConfigEquitySetting itemSetting = await memberCardConfigEquitySettingRepo.GetAsync(g => g.MallID == request.MallID && g.Status == Status.Normal);
            //List<MemberCardConfigEquitySettingCModel> listModel = new List<MemberCardConfigEquitySettingCModel>();
            
            if (itemSetting != null)
            {
                //foreach (var item in itemSetting)
                //{
                MemberCardConfigEquitySettingResponse res = new MemberCardConfigEquitySettingResponse();
                MemberCardConfigEquitySettingCModel cModel = new MemberCardConfigEquitySettingCModel
                {
                    ID = itemSetting.ID,
                    CreateTime = itemSetting.CreateTime,
                    Creator = itemSetting.Creator,
                    CreatorID = itemSetting.CreatorID,
                    UpdateTime = itemSetting.UpdateTime,
                    Updator = itemSetting.Updator,
                    UpdatorID = itemSetting.UpdatorID,
                    MallID = itemSetting.MallID,
                    MemberCardConfigEquitySettingDetailList = new List<MemberCardConfigEquitySettingDetailCModel>()
                };
                if (itemSetting.MemberCardConfigEquitySettingDetails?.Count > 0)
                {
                    foreach (var itemDetail in itemSetting.MemberCardConfigEquitySettingDetails)
                    {
                        cModel.MemberCardConfigEquitySettingDetailList.Add(new MemberCardConfigEquitySettingDetailCModel { MemberCardConfigID = itemDetail.MemberCardConfigID, VisibilityCardTypeIDs = itemDetail.VisibilityCardTypeIDs });
                    }
                }
                res.Data = cModel;
                return res;
            }            
            return new MemberCardConfigEquitySettingResponse { Code = CodeEnum.DataIsNull.GetValue(), Message = CodeEnum.DataIsNull.GetDesc() };
            
        }


        /// <summary>
        /// 保存会员权益配置-可见范围
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MemberCardConfigEquitySettingSaveResponse> MemberCardConfigEquitySettingSave(MemberCardConfigEquitySettingSaveRequest request)
        {
            MemberCardConfigEquitySettingSaveResponse res = new MemberCardConfigEquitySettingSaveResponse();
            if (request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = "MallID 错误";
                return res;
            }
            var mall = await mallrepo.GetAsync(g => g.ID == request.MallID && g.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = "MallID 错误";
                return res;
            }
            var setting= await memberCardConfigEquitySettingRepo.GetAsync(g => g.MallID == request.MallID && g.Status == Status.Normal);

            if (setting == null)
            {
                setting = new MemberCardConfigEquitySetting
                {
                    CreateTime = DateTime.Now,
                    MallID = request.MallID,
                    Status = Status.Normal,
                    Creator = request.Updator,
                    CreatorID = request.UpdatorID,
                    UpdateTime = DateTime.Now,
                    Updator = request.Updator,
                    UpdatorID = request.UpdatorID,
                    MemberCardConfigEquitySettingDetails = new List<MemberCardConfigEquitySettingDetail>(),
                };

                if (request.MemberCardConfigEquitySettingList?.Count > 0)
                {
                    foreach (var item in request.MemberCardConfigEquitySettingList)
                    {
                        var myDetail = setting.MemberCardConfigEquitySettingDetails.FirstOrDefault(w => w.MemberCardConfigID == item.MemberCardConfigID);
                        if (myDetail != null)
                        {
                            myDetail.VisibilityCardTypeIDs.AddRange(item.VisibilityCardTypeIDs);
                        }
                        else
                        {
                            MemberCardConfigEquitySettingDetail detail = new MemberCardConfigEquitySettingDetail
                            {
                                MemberCardConfigID = item.MemberCardConfigID,
                                VisibilityCardTypeIDs = item.VisibilityCardTypeIDs
                            };
                            setting.MemberCardConfigEquitySettingDetails.Add(detail);
                        }
                    }
                }
                await memberCardConfigEquitySettingRepo.InsertAsync(setting);
            }
            else
            {
                var oldomcc = setting.ToBsonDocument();
                setting.MemberCardConfigEquitySettingDetails = new List<MemberCardConfigEquitySettingDetail>();
                if (request.MemberCardConfigEquitySettingList?.Count > 0)
                {
                    foreach (var item in request.MemberCardConfigEquitySettingList)
                    {
                        var myDetail = setting.MemberCardConfigEquitySettingDetails.FirstOrDefault(w => w.MemberCardConfigID == item.MemberCardConfigID);
                        if (myDetail != null)
                        {
                            myDetail.VisibilityCardTypeIDs.AddRange(item.VisibilityCardTypeIDs);
                        }
                        else
                        {
                            MemberCardConfigEquitySettingDetail detail = new MemberCardConfigEquitySettingDetail
                            {
                                MemberCardConfigID = item.MemberCardConfigID,
                                VisibilityCardTypeIDs = item.VisibilityCardTypeIDs
                            };
                            setting.MemberCardConfigEquitySettingDetails.Add(detail);
                        }                        
                    }
                }
                setting.UpdateTime = DateTime.Now;
                setting.Updator = request.Updator;
                setting.UpdatorID= request.UpdatorID;
                await memberCardConfigEquitySettingRepo.UpdateAsync(t => t.ID == setting.ID, setting, oldomcc);
            }

            return res;
        }

        public static async Task<MallCardSettingResponse> InitMallCardSetting(MallCardSettingGetRequest request)
        {
            MallCardSettingResponse res = new MallCardSettingResponse();
            var userContext = ThirdPartContext.GetUserHelper(request.MallID);

            try
            {
                var mcs = await mallCardSettingRepo.GetAsync(t => t.MallID == request.MallID);
                if (mcs != null)
                {
                    return res;
                }

                //var mall = await mallrepo.GetAsync(x => x.ID == request.MallID, x => new { x.Name });
                MallCardSetting m0 = new MallCardSetting();
                if (request.CRMType > 0)
                {
                    m0.CRMType = request.CRMType;
                    if (m0.CRMType == 2 || m0.CRMType == 4 || m0.CRMType == 5)
                    {
                        m0.IsThirdCRM = true;
                    }
                    else
                    {
                        m0.IsThirdCRM = false;
                    }
                }
                m0.MallID = request.MallID;
                //if (mall != null && !string.IsNullOrEmpty(mall.Name))
                //{
                m0.HaveAppPassword = true;
                // m0.MallName = mall.Name;
                m0.RegisterSuccessTip = "恭喜您注册成功";
                m0.OpenSuccsessTip = "您的线上会员卡开通请求已受理，预计10分钟内开卡完成";
                m0.CardUseDesc = "凭此会员卡可在商场服务台或店铺积分";
                m0.UseRegDesc = "若您已经是会员，请填写会员卡预留的手机号。若您预留的手机号和正在使用的手机号不符，请到商场服务台更新后再进行会员注册。如有疑问，请拨打：400-048-0848";
                //}
                await mallCardSettingRepo.InsertAsync(m0);
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = ex.ToString();
                return res;
            }

            res.Code = CodeEnum.Success.GetValue();
            return res;
        }

        [Obsolete]
        public static async Task<MallCardFieldsSettingResponse> GetMallCardFieldsSetting()
        {
            MallCardFieldsSettingResponse res = new MallCardFieldsSettingResponse();
            var list = await mallCardFieldsSettingRepo.GetListAsync();
            if (list != null && list.Count > 0)
            {
                List<MallCardFieldsSettingCModel> modellist = new List<ContractModel.MallCardFieldsSettingCModel>();
                foreach (var item in list)
                {
                    modellist.Add(new MallCardFieldsSettingCModel
                    {
                        ID = item.ID,
                        Name = item.Name,
                        OpenMallCardField = item.OpenMallCardField,
                        Desc = item.Desc,
                        Type = item.Type,
                        Icon = item.Icon,
                        PlaceHolder = item.PlaceHolder,
                        MinLength = item.MinLength,
                        MaxLength = item.MaxLength,
                        IsCard = item.IsCard,
                        IsMust = item.IsMust,
                        IsModify = item.IsModify,
                        Sort = item.Sort,
                        IsDisplay = item.IsDisplay,
                        IsDefaultValue = item.IsDefaultValue,
                        DefaultValue = item.DefaultValue
                    });
                }
                res.Data = modellist;
            }
            return res;
        }

        public static async Task<ResponseModel> PostMallCardSetting(MallCardSettingPostRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallCardSettingCModel == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            if (string.IsNullOrEmpty(request.MallCardSettingCModel.ID))//新增
            {
                var set = await mallCardSettingRepo.GetAsync(x => x.MallID == request.MallCardSettingCModel.MallID);
                if (set != null)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "已添加该商场配置!";
                    return res;
                }
                MallCardSetting model = new MallCardSetting();
                model.ID = null;
                model.IsThirdCRM = request.MallCardSettingCModel.IsThirdCRM;
                model.IsOpenCard = request.MallCardSettingCModel.IsOpenCard;
                model.IsBingMallCard = request.MallCardSettingCModel.IsBingCard;
                model.IsChangeMallCard = request.MallCardSettingCModel.IsChangeMallCard;
                model.IsModifyFields = request.MallCardSettingCModel.IsModifyFields;
                model.IsRegisterOpenCard = request.MallCardSettingCModel.IsRegisterOpenCard;
                model.IsWXOpenCard = request.MallCardSettingCModel.IsWXOpenCard;
                model.HaveAppPassword = request.MallCardSettingCModel.HaveAppPassword;
                model.IsWXCreatUser = request.MallCardSettingCModel.IsWXCreatUser;
                //model.CardUseDesc = request.MallCardSettingCModel.CardUseDesc;
                model.UseRegDesc = request.MallCardSettingCModel.UseRegDesc;
                model.IsDefaultUserAgreementContent = request.MallCardSettingCModel.IsDefaultUserAgreementContent;
                //model.UserAgreementContent = request.MallCardSettingCModel.UserAgreementContent;
                //model.RegisterSuccessTip = request.MallCardSettingCModel.RegisterSuccessTip;
                //model.OpenSuccsessTip = request.MallCardSettingCModel.OpenSuccsessTip;

                await mallCardSettingRepo.InsertAsync(model);
            }
            else
            {
                var model = await mallCardSettingRepo.GetAsync(x => x.ID == request.MallCardSettingCModel.ID);
                model.IsThirdCRM = request.MallCardSettingCModel.IsThirdCRM;
                model.IsOpenCard = request.MallCardSettingCModel.IsOpenCard;
                model.IsBingMallCard = request.MallCardSettingCModel.IsBingCard;
                model.IsChangeMallCard = request.MallCardSettingCModel.IsChangeMallCard;
                model.IsModifyFields = request.MallCardSettingCModel.IsModifyFields;
                model.IsRegisterOpenCard = request.MallCardSettingCModel.IsRegisterOpenCard;
                model.IsWXOpenCard = request.MallCardSettingCModel.IsWXOpenCard;
                model.HaveAppPassword = request.MallCardSettingCModel.HaveAppPassword;
                model.IsWXCreatUser = request.MallCardSettingCModel.IsWXCreatUser;
                //model.CardUseDesc = request.MallCardSettingCModel.CardUseDesc;
                model.UseRegDesc = request.MallCardSettingCModel.UseRegDesc;
                model.IsDefaultUserAgreementContent = request.MallCardSettingCModel.IsDefaultUserAgreementContent;
                //model.UserAgreementContent = request.MallCardSettingCModel.UserAgreementContent;
                //model.RegisterSuccessTip = request.MallCardSettingCModel.RegisterSuccessTip;
                //model.OpenSuccsessTip = request.MallCardSettingCModel.OpenSuccsessTip;

                await mallCardSettingRepo.UpdateOneAsync(x => x.ID == model.ID, model);
            }
            return res;
        }

        /// <summary>
        /// 获取会员开卡配置-开放平台
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MallCardSettingForOpenResponse> GetMallCardSettingForOpen(MallCardSettingForOpenRequest request)
        {
            MallCardSettingForOpenResponse res = new MallCardSettingForOpenResponse();

            var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == request.MallID, includeFieldExp: t => new { t.ID, t.MallID, t.HaveAppPassword, t.UseRegDesc, t.IsBingMallCard, t.IsThirdCRM, t.CRMType, t.IsCardAutoDegrade, t.IsCardAutoUpgrade, t.FiscalStartMonth, t.IsOpenCard, t.IsChangeMallCard, t.IsWXOpenCard, t.IsModifyFields, t.LoginType, t.IsRegisterOpenCard, t.IsDefaultUserAgreementContent, t.IsWXCreatUser, t.BindSearchType, t.CompleteMaterialDesc, t.IsUserAccountLogout, t.UserAgreementVersion, t.CodeDisplayMode, t.IsCodeRefresh, t.CodeActiveRefreshNumber, t.RequiredFieldsList, t.ProfileFieldsList, t.MustFieldsList });
            if (mallCardSetting == null)
            {
                return res;
            }

            res.Data = new MallCardSettingForOpenCModel();
            res.Data.MallCardOptionsList = new List<MallCardOptionsCModel>();
            res.Data.MustFieldsList = new List<MallCardFieldsSettingCModel>();
            res.Data.ProfileFieldsList = new List<MallCardFieldsSettingCModel>();
            res.Data.RequiredFieldsList = new List<MallCardFieldsSettingCModel>();
            
            var mallcardfieldssettinglist = await mallCardFieldsSettingRepo.GetListAsync();

            if (mallCardSetting.RequiredFieldsList?.Count > 0)
            {
                List<MallCardFieldsSettingCModel> mallCardFieldsSettingCModelList = new List<MallCardFieldsSettingCModel>();
                List<MallCardOptionsCModel> mallCardOptionsList = new List<MallCardOptionsCModel>();
                foreach (var item in mallCardSetting.RequiredFieldsList)
                {
                    //不在C端显示不添加到返回值
                    if (!item.IsDisplay)
                    {
                        continue;
                    }

                    var fieldssetting = mallcardfieldssettinglist.Where(x => x.OpenMallCardField == item.OpenMallCardField).FirstOrDefault();
                    int minlen = 0;
                    int maxlen = 0;
                    if (item.MinLength == 0 && item.MaxLength == 0 && fieldssetting != null)
                    {
                        minlen = fieldssetting.MinLength;
                        maxlen = fieldssetting.MaxLength;
                    }
                    else
                    {
                        minlen = item.MinLength;
                        maxlen = item.MaxLength;
                    }
                    mallCardFieldsSettingCModelList.Add(new MallCardFieldsSettingCModel
                    {
                        ID = item.ID,
                        Name = item.Name,
                        OpenMallCardField = item.OpenMallCardField,
                        Desc = item.Desc,
                        Icon = item.Icon,
                        IsCard = item.IsCard,
                        IsMust = item.IsMust,
                        IsModify = item.IsModify,
                        //Field = new MallCardFieldsCModel() { _id = item.Field.ID, Name = item.Field.Name, Desc = item.Field.Desc, Sort = item.Field.Sort },
                        MaxLength = maxlen,
                        MinLength = minlen,
                        PlaceHolder = item.PlaceHolder,
                        Sort = item.Sort,
                        Type = item.Type,
                        IsPre = item.IsPre,
                        IsDisplay = item.IsDisplay,
                        IsDefaultValue = item.IsDefaultValue,
                        DefaultValue = item.IsPre && item.IsDefaultValue && !string.IsNullOrWhiteSpace(item.DefaultValue) ? MallCardSettingBusiness.GetFieldDefaultValues(item.OpenMallCardField, item.DefaultValue) : item.DefaultValue
                    });

                    mallCardOptionsList.Add(new MallCardOptionsCModel()
                    {
                        Name = item.Name,
                        OptionsRelations = MallCardSettingBusiness.GetFieldOptions(item.OpenMallCardField, item)
                    });
                }
                res.Data.RequiredFieldsList = mallCardFieldsSettingCModelList;
                res.Data.MallCardOptionsList.AddRange(mallCardOptionsList);
            }
            if (mallCardSetting.ProfileFieldsList?.Count > 0)
            {
                List<MallCardFieldsSettingCModel> mallCardFieldsSettingCModelList = new List<MallCardFieldsSettingCModel>();
                List<MallCardOptionsCModel> mallCardOptionsList = new List<MallCardOptionsCModel>();
                foreach (var item in mallCardSetting.ProfileFieldsList)
                {
                    //不在C端显示不添加到返回值
                    if (!item.IsDisplay)
                    {
                        continue;
                    }

                    var fieldssetting = mallcardfieldssettinglist.Where(x => x.OpenMallCardField == item.OpenMallCardField).FirstOrDefault();
                    int minlen = 0;
                    int maxlen = 0;
                    if (item.MinLength == 0 && item.MaxLength == 0 && fieldssetting != null)
                    {
                        minlen = fieldssetting.MinLength;
                        maxlen = fieldssetting.MaxLength;
                    }
                    else
                    {
                        minlen = item.MinLength;
                        maxlen = item.MaxLength;
                    }
                    mallCardFieldsSettingCModelList.Add(new MallCardFieldsSettingCModel
                    {
                        ID = item.ID,
                        Name = item.Name,
                        OpenMallCardField = item.OpenMallCardField,
                        Desc = item.Desc,
                        Icon = item.Icon,
                        IsCard = item.IsCard,
                        IsMust = item.IsMust,
                        IsModify = item.IsModify,
                        //Field = new MallCardFieldsCModel() { _id = item.Field.ID, Name = item.Field.Name, Desc = item.Field.Desc, Sort = item.Field.Sort },
                        MaxLength = maxlen,
                        MinLength = minlen,
                        PlaceHolder = item.PlaceHolder,
                        Sort = item.Sort,
                        Type = item.Type,
                        IsPre = item.IsPre,
                        IsDisplay = item.IsDisplay,
                        IsDefaultValue = item.IsDefaultValue,
                        DefaultValue = item.IsPre && item.IsDefaultValue && !string.IsNullOrWhiteSpace(item.DefaultValue) ? MallCardSettingBusiness.GetFieldDefaultValues(item.OpenMallCardField, item.DefaultValue) : item.DefaultValue
                    });

                    mallCardOptionsList.Add(new MallCardOptionsCModel()
                    {
                        Name = item.Name,
                        OptionsRelations = MallCardSettingBusiness.GetFieldOptions(item.OpenMallCardField, item)
                    });
                }
                res.Data.ProfileFieldsList = mallCardFieldsSettingCModelList;
                res.Data.MallCardOptionsList.AddRange(mallCardOptionsList);
            }
            if (mallCardSetting.MustFieldsList?.Count > 0)
            {
                List<MallCardFieldsSettingCModel> mallCardFieldsSettingCModelList = new List<MallCardFieldsSettingCModel>();
                List<MallCardOptionsCModel> mallCardOptionsList = new List<MallCardOptionsCModel>();
                foreach (var item in mallCardSetting.MustFieldsList)
                {
                    //不在C端显示不添加到返回值
                    if (!item.IsDisplay)
                    {
                        continue;
                    }

                    var fieldssetting = mallcardfieldssettinglist.Where(x => x.OpenMallCardField == item.OpenMallCardField).FirstOrDefault();
                    int minlen = 0;
                    int maxlen = 0;
                    if (item.MinLength == 0 && item.MaxLength == 0 && fieldssetting != null)
                    {
                        minlen = fieldssetting.MinLength;
                        maxlen = fieldssetting.MaxLength;
                    }
                    else
                    {
                        minlen = item.MinLength;
                        maxlen = item.MaxLength;
                    }
                    mallCardFieldsSettingCModelList.Add(new MallCardFieldsSettingCModel
                    {
                        ID = item.ID,
                        Name = item.Name,
                        OpenMallCardField = item.OpenMallCardField,
                        Desc = item.Desc,
                        Icon = item.Icon,
                        IsCard = item.IsCard,
                        IsMust = item.IsMust,
                        IsModify = item.IsModify,
                        //Field = new MallCardFieldsCModel() { _id = item.Field.ID, Name = item.Field.Name, Desc = item.Field.Desc, Sort = item.Field.Sort },
                        MaxLength = maxlen,
                        MinLength = minlen,
                        PlaceHolder = item.PlaceHolder,
                        Sort = item.Sort,
                        Type = item.Type,
                        IsPre = item.IsPre,
                        IsDisplay = item.IsDisplay,
                        IsDefaultValue = item.IsDefaultValue,
                        DefaultValue = item.IsPre && item.IsDefaultValue && !string.IsNullOrWhiteSpace(item.DefaultValue) ? MallCardSettingBusiness.GetFieldDefaultValues(item.OpenMallCardField, item.DefaultValue) : item.DefaultValue
                    });

                    mallCardOptionsList.Add(new MallCardOptionsCModel()
                    {
                        Name = item.Name,
                        OptionsRelations = MallCardSettingBusiness.GetFieldOptions(item.OpenMallCardField, item)
                    });
                }
                res.Data.MustFieldsList = mallCardFieldsSettingCModelList;
                res.Data.MallCardOptionsList.AddRange(mallCardOptionsList);
            }

            return res;

        }
    }
}

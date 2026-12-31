using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.Service.ContractModel.XHJ;
using Mc.Custom.Code;
using Mc.Custom.Entity.Consume;
using Mc.Custom.Entity.ITC;
using Mc.MallCardHelper;
using Mc.Util;
using Mc.Web.Util;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json.Linq;
using Senparc.CO2NET.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 新鸿基
    /// </summary>
    public class XHJService
    {
        private static MLong_CustomRepostory<XHJMemberCardRights> xhjCardRightsRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<XHJMemberCardRights>>();
        private static MLong_CustomRepostory<XHJMemberCardShop> xhjCardShopRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<XHJMemberCardShop>>();

        private static XHJConsumeAIAnalyseRepo xHJConsumeAIAnalyseRepo => RepositoryContainer.Resolve<XHJConsumeAIAnalyseRepo>();

        const string ExMallConfig_XHJ_MemberUpgradeTag_PlanIds = "XHJ_MemberUpgradeTag_PlanId"; //定制标签 ID



        #region 会员资料
        /// <summary>
        /// 提交用户信息
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> PostUserInfo(PostUserInfoRequest request)
        {
            #region  验证是否可提交
            var checkRes = await CheckPost(new CheckPostRequest()
            {
                MemberType = 0,
                Mallid = request.Mallid,
                UID = request.UID,
            });
            if (checkRes.Code != 1)
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = checkRes.Message,
                };
            }
            #endregion
            #region 获取会员信息
            var resCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest() { MallID = request.Mallid, UserID = request.UID });
            if (resCard.Code != 1)
            {
                return new ResponseModel()
                {
                    Code = resCard.Code,
                    Message = resCard.Message,
                };
            }
            #endregion
            #region 插入数据到线下crm
            var resMemberAudit = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {

                MallID = request.Mallid,
                Method = "MemberAudit",
                Args = new List<string>()
                {
                    "0",
                    "",
                    resCard.Data.RefID,
                    request.mcSetting
                }
            });
            if (resMemberAudit.Code != 1)
            {
                return new ResponseModel()
                {
                    Code = resMemberAudit.Code,
                    Message = resMemberAudit.Message,
                };
            }
            //处理返回值
            var dataObj = Newtonsoft.Json.JsonConvert.DeserializeObject<MemberAuditResModel>(resMemberAudit.Data);
            if (dataObj.bizCode != 1 || !dataObj.data)
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = dataObj.msg,
                };
            }
            #endregion
            return new ResponseModel() { };
        }
        /// <summary>
        ///判断是否提交过  返回1：未审核；2：审核通过,
        /// </summary>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> CheckPost(CheckPostRequest request)
        {
            var userid = "";
            if (request.MemberType == 1 && string.IsNullOrEmpty(request.Mobile))
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "手机号不能为空"
                };
            }
            else if (request.MemberType == 0 && request.UID <= 0)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 320,
                    Message = "用户身份不能为空"
                };
            }
            var cardTyepConfigRes = await Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = request.Mallid,
                ConfigKey = "XHJ_MemberAuditing_Config"
            });
            if (cardTyepConfigRes.Code != 1 || cardTyepConfigRes.Data == null)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = cardTyepConfigRes.Message
                };
            }
            var MemberAuditingConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<MemberAuditingConfigModel>(cardTyepConfigRes.Data.ConfigValue);
            if (request.MemberType == 0)
            {
                #region 获取会员信息
                var resCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest() { MallID = request.Mallid, UserID = request.UID });
                if (resCard.Code != 1)
                {
                    return new ResponseModel()
                    {
                        Code = resCard.Code,
                        Message = resCard.Message,
                    };
                }
                userid = resCard.Data.RefID;
                #endregion
                if (!resCard.Data.CardTypeID.HasValue)
                {
                    return new ResponseModel()
                    {
                        Code = 0,
                        Message = "卡级错误",
                    };
                }
                if (MemberAuditingConfig.NeedAuditCardTypeIDs.Exists(x => x == resCard.Data.CardTypeID.Value))
                {

                }
                else if (MemberAuditingConfig.NotAuditCardTypeIDs.Exists(x => x == resCard.Data.CardTypeID.Value))
                {

                    return new ResponseModel()
                    {
                        Code = 10002,
                        Message = $"您当前为{resCard.Data.CardTitle}会员，无需提交会员审核",
                    };
                }
                else
                {
                    return new ResponseModel()
                    {
                        Code = 0,
                        Message = $"您当前的消费，还不够，无法进行会员审核的提交",
                    };

                }
            }
            else if (request.MemberType == 1)
            {
                #region 获取会员信息
                var resCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest() { MallID = request.Mallid, Mobile = request.Mobile });
                #endregion
                if (resCard.Code == 1 && resCard.Data != null && resCard.Data.CardTypeID.HasValue)
                {
                    if (resCard.Data.CardTypeID.Value == MemberAuditingConfig.InviteAuditCardTypeID)
                    {
                        return new ResponseModel()
                        {
                            Code = 10002,
                            Message = $"您当前为{resCard.Data.CardTitle}会员，无需提交会员审核",
                        };
                    }
                    else
                    {

                    }
                }
            }
            else
            {

                return new ResponseModel<bool>
                {
                    Code = 0,
                    Message = "参数异常"
                };
            }
            #region 验证是否可提交
            var resCheckApply = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {

                MallID = request.Mallid,
                Method = "MemberCheckApply",
                Args = new List<string>()
                {
                    request.Mobile,
                    userid,
                    request.MemberType.ToString()
                }
            });
            if (resCheckApply.Code != 1)
            {
                return new ResponseModel()
                {
                    Code = resCheckApply.Code,
                    Message = resCheckApply.Message,
                };
            }
            //处理返回值
            var dataObj = Newtonsoft.Json.JsonConvert.DeserializeObject<MemberAuditResModel>(resCheckApply.Data);
            if (dataObj.bizCode != 1 || !dataObj.data)
            {
                return new ResponseModel()
                {
                    Code = 10002,
                    Message = dataObj.msg,
                };
            }
            #endregion
            return new ResponseModel();
        }
        /// <summary>
        /// 获取商场会员资料配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MallCardSettingResponse> GetMallCardSetting(BaseMallIdRequest request)
        {

            var mallSettingRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(new ClientUser.Service.ContractModel.MallCardSettingGetRequest()
            {
                MallID = request.Mallid
            });
            var result = new MallCardSettingCModel()
            {
                RequiredFieldsList = new List<MallCardFieldsSettingCModel>()
            };
            //判断是否有会员卡配置项
            if (mallSettingRes.Code != 1)
            {
                return new MallCardSettingResponse() { Data = result };
            }
            var cardList = new List<MallCardFieldsSettingCModel>();
            var resMCS = mallSettingRes.Data;
            if (resMCS.RequiredFieldsList != null && resMCS.RequiredFieldsList.Count > 0)
            {
                cardList.AddRange(
                    ModelConverter.ConvertObject<List<Mc.ClientUser.Service.ContractModel.MallCardFieldsSettingCModel>, List<MallCardFieldsSettingCModel>>(resMCS.RequiredFieldsList)
                    );
            }
            var memberList = resMCS.ProfileFieldsList;
            if (memberList != null && memberList.Count > 0)
            {
                cardList.AddRange(
                     ModelConverter.ConvertObject<List<Mc.ClientUser.Service.ContractModel.MallCardFieldsSettingCModel>, List<MallCardFieldsSettingCModel>>(memberList)
                     );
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
                        var optionList = new List<OptionsRelationsCModel>();
                        var ff = resMCS.MallCardOptionsList.FirstOrDefault(t => t.Name == cardList[i].Name);
                        if (ff != null && ff.OptionsRelations != null)
                        {
                            ptionsRelations = ff.OptionsRelations;
                        }

                        foreach (var item in ptionsRelations)
                        {
                            OptionsRelationsCModel model = new OptionsRelationsCModel()
                            {
                                ID = item.Key,
                                Name = item.Value
                            };
                            optionList.Add(model);
                        }
                        cardList[i].OptionsRelationsCModel = optionList;
                    }
                    cardList[i].Value = "";
                }
            }
            result.RequiredFieldsList = cardList;
            return new MallCardSettingResponse()
            {

                Data = result
            };
        }
        /// <summary>
        /// 提交特邀用户信息
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> PostInviteUserInfo(PostUserInfoRequest request)
        {
            if (string.IsNullOrEmpty(request.Mobile))
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = "手机号不能为空"
                };
            }
            #region  验证是否可提交
            var checkRes = await CheckPost(new CheckPostRequest()
            {
                MemberType = 1,
                Mallid = request.Mallid,
                Mobile = request.Mobile
            });
            if (checkRes.Code != 1)
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = checkRes.Message,
                };
            }
            #endregion
            #region 插入数据到线下crm
            var resMemberAudit = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {

                MallID = request.Mallid,
                Method = "MemberAudit",
                Args = new List<string>()
                {
                    "1",
                    request.Mobile,
                    "",
                    request.mcSetting
                }
            });
            if (resMemberAudit.Code != 1)
            {
                return new ResponseModel()
                {
                    Code = resMemberAudit.Code,
                    Message = resMemberAudit.Message,
                };
            }
            //处理返回值
            var dataObj = Newtonsoft.Json.JsonConvert.DeserializeObject<MemberAuditResModel>(resMemberAudit.Data);
            if (dataObj.bizCode != 1 || !dataObj.data)
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = dataObj.msg,
                };
            }
            return new ResponseModel();
            #endregion
        }
        #endregion

        #region 更新 用户 remark 
        /// <summary>
        /// 修改用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns> 
        public static async Task<ResponseModel> UpdateUserRemark(UpdateUserRemarkRequest request)
        {
            #region 获取会员信息
            var resCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest() { MallID = request.Mallid, UserID = request.UID });
            if (resCard.Code != 1)
            {
                return new ResponseModel
                {
                    Code = resCard.Code,
                    Message = resCard.Message,
                };
            }
            #endregion
            var userRequest = new ClientUser.Service.ContractModel.UserPostRequestV2()
            {
                UserInfo = $"{{\"Remark20\":\"{request.UpdateRemark}\",\"UpdateTime\":\"{DateTime.Now}\"}}",
                UserPostCModel = new ClientUser.Service.ContractModel.UserPostCModel()
                {
                    MallID = request.Mallid,
                    ID = request.UID,
                }
            };
            var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(userRequest);
            return new ResponseModel { Code = userResponse.Code, Message = userResponse.Message };
        }
        #endregion

        #region 商品列表
        /// <summary>
        /// 商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<IapmGiftResponse> QueryGoodsList(IapmGiftRequest request)
        {
            IapmGiftResponse response = new IapmGiftResponse();
            try
            {
                string appID = "wxf7b94eada8cc0e74";
                var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = request.Mallid,
                    ConfigKey = "XHJ_GoodUrlAppID"
                });
                if (mallExtentionConfig.Code == 1)
                {
                    appID = mallExtentionConfig.Data.ConfigValue;
                }
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Mallid,
                    Method = "QueryGoodsList",
                    Args = new List<string>() { request.PageIndex, request.PageSize }
                });
                if (result.Code != 1)
                {
                    response.Code = result.Code;
                    response.Message = result.Message;
                    return response;
                }
                var giftModels = result.Data.ToJsonObject<List<IapmGiftModel>>();
                giftModels.ForEach(s => s.AppID = appID);
                response.Data = giftModels.Where(s => s.is_kill_goods == 1).ToList();
                return response;
            }
            catch (Exception ex)
            {
                response.Code = 500;
                response.Message = ex.Message;
                return response;
            }
        }

        /// <summary>
        /// 【iAPM-10238】新鸿基第三方Ai小票识别打通需求
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> ConsumeBonus_AIDeal(SubMQConsumeBonus request)
        {
            try
            {
                if(request.ConsBonusOrigin != ClientUser.Enum.ConsBonusOrigin.CRMRecord
                        && request.ConsBonusOrigin != ClientUser.Enum.ConsBonusOrigin.PhotoBonus)
                {
                    return new MQNoResultResponse();
                }
                var userInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest { 
                    MallID = request.MallID,
                    UID = request.UserID
                } );
                if (userInfo.Code != 1 && userInfo.Data != null)
                {
                    return new MQNoResultResponse()
                    {
                        Code = userInfo.Code,
                        Message = userInfo.Message
                    };
                }
                var mallCardInfo = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UserID
                });
                if (mallCardInfo.Code != 1 && mallCardInfo.Data != null)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallCardInfo.Code,
                        Message = mallCardInfo.Message
                    };
                }
                var member = mallCardInfo.Data;
                var user = userInfo.Data;
                var photos = new List<PhotoModel>();
                if (request.ConsumePhotoList != null && request.ConsumePhotoList.Count > 0)
                {
                    foreach (var photo in request.ConsumePhotoList)
                    {
                        if (!string.IsNullOrWhiteSpace(photo))
                        {
                            var _photo = photo.Replace("_0.", "_100.");
                            photos.Add(new PhotoModel
                            {
                                Url = _photo,
                                FileName = _photo.Substring(_photo.LastIndexOf("/") + 1).Split('.')[0]
                            });
                        }
                    }
                }

                var model = new XHJConsumeAIAnalyse
                {
                    CardID = member.RefID,
                    CardNo = member.CardNo,
                    CardTypeID = member.CardTypeID,
                    CardTypeName = member.CardTitle,
                    ConsumeOrigin = (int)request.ConsBonusOrigin,
                    MallID = request.MallID,
                    Mobile = member.Mobile,
                    PosID = request.DeviceID,
                    ShopCode = request.ShopCode,
                    ShopID = request.ShopID,
                    ShopName = request.ShopName,
                    TradeAmount = request.Amount,
                    TradeSerialNo = request.TradeSerialNo,
                    TradeTime = request.TradeTime,
                    TradeNo = request.TradeNo,
                    TradeID = request.TradeID,
                    UID = request.UserID,
                    UserName = request.UserName,
                    CreateTime = DateTime.Now,
                    OpenCardTime = member.CreateTime,
                    Birthday = user.Birthday,
                    Gender = user.Gender_New.HasValue ? (int)user.Gender_New.Value : 0,
                    Photos= photos
                };
                await xHJConsumeAIAnalyseRepo.InsertAsync(model);
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 500, Message = ex.Message };
            }
            return new MQNoResultResponse();
        }

        /// <summary>
        /// 查询消费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<PageResponseModel<List<MemberConsumeModel>>> QueryConsumeList(MemberConsumeRequest request)
        {
            var filter = Builders<XHJConsumeAIAnalyse>.Filter.Where(e => e.MallID == request.MallID);
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                filter = Builders<XHJConsumeAIAnalyse>.Filter.And(filter,
                    Builders<XHJConsumeAIAnalyse>.Filter.Where(e => e.Mobile == request.Mobile));
            }
            if (!string.IsNullOrEmpty(request.ShopName))
            {
                filter = Builders<XHJConsumeAIAnalyse>.Filter.And(filter,
                    Builders<XHJConsumeAIAnalyse>.Filter.Where(e => e.ShopName == request.ShopName));
            }
            if (request.ShopID.HasValue)
            {
                filter = Builders<XHJConsumeAIAnalyse>.Filter.And(filter,
                    Builders<XHJConsumeAIAnalyse>.Filter.Where(e => e.ShopID == request.ShopID));
            }
            if (request.ConsumeOrigin.HasValue)
            {
                filter = Builders<XHJConsumeAIAnalyse>.Filter.And(filter,
                    Builders<XHJConsumeAIAnalyse>.Filter.Where(e => e.ConsumeOrigin == request.ConsumeOrigin));
            }
            if (request.StartTime.HasValue)
            {
                filter = Builders<XHJConsumeAIAnalyse>.Filter.And(filter,
                    Builders<XHJConsumeAIAnalyse>.Filter.Where(e => e.CreateTime >= request.StartTime));
            }
            if (request.EndTime.HasValue)
            {
                filter = Builders<XHJConsumeAIAnalyse>.Filter.And(filter,
                    Builders<XHJConsumeAIAnalyse>.Filter.Where(e => e.CreateTime < request.EndTime));
            }
            // 新增逻辑指定商户的数据查询
            var spShop = await MallExtentionConfigService.GetMallExtentionConfigHasCache(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest { 
                MallID  = request.MallID,
                ConfigKey = "SpecificMerchant"
            });
            if(spShop.Code == 1 && spShop.Data!=null)
            {
                var shopIds = spShop.Data.ConfigValue.DefaultVal("").Split(',').
                    Select(e=>long.Parse(e)).ToList();
                if (shopIds.Count > 0)
                {
                    filter = Builders<XHJConsumeAIAnalyse>.Filter.And(filter,
                        Builders<XHJConsumeAIAnalyse>.Filter.Where(e => e.ShopID.HasValue && shopIds.Contains(e.ShopID.Value)));
                }
            }

            var count = await xHJConsumeAIAnalyseRepo.CountAsync(filter);
            // 排序调整 2023年8月14日
            var consumeList = await xHJConsumeAIAnalyseRepo.GetListAsync(filter, 
                    sort: Builders<XHJConsumeAIAnalyse>.Sort.Ascending(e => e.CreateTime),
                    limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            return new PageResponseModel<List<MemberConsumeModel>>
            {
                Data = consumeList.Select(e => new MemberConsumeModel
                {
                    CardNo = e.CardNo,
                    CardTypeID = e.CardTypeID,
                    CardTypeName = e.CardTypeName,
                    ConsumeOrigin = e.ConsumeOrigin,
                    Mobile = e.Mobile,
                    PosID = e.PosID,
                    ShopCode = e.ShopCode,
                    ShopID = e.ShopID,
                    ShopName = e.ShopName,
                    TradeAmount = e.TradeAmount,
                    TradeSerialNo = e.TradeSerialNo,
                    TradeTime = e.TradeTime,
                    UID = e.UID,
                    Photos = e.Photos?.Select(f=>new PhotoDtoModel { 
                        FileName = f.FileName,
                        Url = f.Url
                    }).ToList(),
                    CreateTime = e.CreateTime,
                    Birthday = e.Birthday,
                    OpenCardTime = e.OpenCardTime,
                    UserName = e.UserName,
                    Gender = e.Gender,
                    TradeID = e.TradeID
                }).ToList(),
                Count = count
            };
        }
        #endregion


        #region 会员权益列表
        /// <summary>
        /// 获取会员权益列表
        /// </summary>
        /// <returns></returns>

        public static async Task<MemberRightsResponse> GetMemberRightsByMallID(MemberRightsRequest request)
        {
            var result = new MemberRightsResponse();

            var rights = await xhjCardRightsRepostory.GetListAsync(x => x.IsDel == false && x.MallID == request.Mallid, null, x => x.Rank, MongoDB.Repository.SortType.Descending);

            if (rights == null && rights.Count <= 0)
            {
                result.Code = 0;
                result.Message = "暂无数据";
                return result;
            }

            try
            {
                var levels = rights.Select(o => o.CardLevel).ToList();

                levels = levels.Distinct().ToList();//List<int> 去重

                var data = new List<MemberCardRightsModel>();
                foreach (var level in levels)
                {
                    var rightsModel = new MemberCardRightsModel();
                    rightsModel.RightsList = new List<CardRightsModel>();

                    foreach (var right in rights)
                    {
                        if (right.CardLevel == level)
                        {
                            rightsModel.CardID = right.CardID;
                            rightsModel.CardLevel = right.CardLevel;
                            rightsModel.CardTitle = right.CardTitle;
                            rightsModel.CardPhoto = right.CardPhoto;
                            var rightsList = new CardRightsModel()
                            {
                                Title = right.Title,
                                SubTitle = right.SubTitle,
                                Describe = right.Describe,
                                Image = right.Image,
                                IsShop = right.IsShop
                            };
                            rightsModel.RightsList.Add(rightsList);
                        }
                    }
                    data.Add(rightsModel);
                }
                if (data.Count > 0)
                {
                    result.Data = data.OrderBy(x => x.CardLevel).ToList();

                }

                return result;
            }
            catch (Exception ex)
            {
                result.Code = 0;
                result.Message = ex.Message;
                return result;
            }

        }

        /// <summary>
        /// 获取商户礼遇可用商户
        /// </summary>
        /// <returns></returns>
        public static async Task<ShopCategoryResponse> GetShopListByCardLevel(MemberRightsRequest request)
        {
            var result = new ShopCategoryResponse();
            if (request.CardLevel <= 0)
            {
                result.Code = 0;
                result.Message = "参数错误";
                return result;
            }


            var shops = await xhjCardShopRepostory.GetListAsync(x => x.IsDel == false && x.MallID == request.Mallid && x.CardLevelDiscounts.Any(o => o.CardLevel == request.CardLevel), null, x => x.Rank, MongoDB.Repository.SortType.Descending);







            if (shops == null && shops.Count <= 0)
            {
                result.Code = 0;
                result.Message = "暂无数据";
                return result;
            }

            try
            {
                var categoryIDs = shops.Select(o => o.CategoryID).ToList();
                categoryIDs = categoryIDs.Distinct().ToList();//List<int> 去重


                var data = new List<ShopCategoryModel>();
                foreach (var categoryID in categoryIDs)
                {
                    var categoryModel = new ShopCategoryModel();
                    categoryModel.ShopList = new List<ShopModel>();

                    foreach (var shop in shops)
                    {
                        if (shop.CategoryID == categoryID)
                        {
                            categoryModel.CategoryCode = shop.CategoryID;
                            categoryModel.CategoryTitle = shop.CategoryTitle;
                            categoryModel.CategoryIcon = "";
                            var shopModel = new ShopModel()
                            {
                                ShopID = shop.ShopID,
                                ShopIcon = shop.ShopIcon,
                                ShopName = shop.ShopName,
                                AddressExt = shop.AddressExt
                            };
                            var discount = shop.CardLevelDiscounts.Where(x => x.CardLevel == request.CardLevel).FirstOrDefault();

                            if (discount != null && !string.IsNullOrWhiteSpace(discount.DiscountDescribe))
                            {
                                shopModel.Describe = discount.DiscountDescribe;
                            }

                            categoryModel.ShopList.Add(shopModel);
                        }
                    }
                    data.Add(categoryModel);
                }
                if (data.Count > 0)
                {
                    result.Data = data;
                }

                return result;


            }
            catch (Exception ex)
            {
                result.Code = 0;
                result.Message = ex.Message;
                return result;
            }

        }

        #endregion

        #region 新鸿基 查询 指定标签
        /// <summary>
        /// 任意两笔内消费自动升级标签
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel<bool>> GetMemberUpgradeTag(MemberRightsRequest request)
        {
            #region 获取会员信息
            var resCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest() { MallID = request.Mallid, UserID = request.UID });
            if (resCard.Code != 1)
            {
                return new ResponseModel<bool>()
                {
                    Code = resCard.Code,
                    Message = resCard.Message,
                };
            }
            #endregion
            #region  查线上符合两笔两万的数据
            var resExistforFiscalYearTime = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {

                MallID = request.Mallid,
                Method = "ExistforFiscalYearTime",
                Args = new List<string>()
                {
                    resCard.Data.RefID,
                }
            });
            if (resExistforFiscalYearTime.Code != 1)
            {
                return new ResponseModel<bool>()
                {
                    Code = resExistforFiscalYearTime.Code,
                    Message = resExistforFiscalYearTime.Message,
                };
            }
            //处理返回值
            var dataObj = Newtonsoft.Json.JsonConvert.DeserializeObject<MemberAuditResModel>(resExistforFiscalYearTime.Data);
            if (dataObj.bizCode != 1 || !dataObj.data)
            {
                return new ResponseModel<bool>()
                {
                    Code = 0,
                    Message = dataObj.msg,
                };
            }
            #endregion
            //var tagConfig = await Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            //{
            //    MallID = request.Mallid,
            //    ConfigKey = ExMallConfig_XHJ_MemberUpgradeTag_PlanIds
            //});
            //if (tagConfig.Code != 1 || tagConfig.Data == null || string.IsNullOrEmpty(tagConfig.Data.ConfigKey))
            //{
            //    return new ResponseModel<bool>
            //    {
            //        Code = 0,
            //        Message = tagConfig.Message
            //    };
            //}

            //var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberTagByUserIDAsync(new ClientUser.Service.ContractModel.GetMemberTagByUserIDRequest
            //{
            //    MallID = request.Mallid,
            //    UserID = request.UID
            //});
            //if (cardRes.Code != 1)
            //{
            //    return new ResponseModel<bool>
            //    {
            //        Code = cardRes.Code,
            //        Message = cardRes.Message
            //    };
            //}

            //if (cardRes.Data == null || cardRes.Data.MemberTagList == null || cardRes.Data.MemberTagList.Count <= 0)
            //{
            //    return new ResponseModel<bool>
            //    {
            //        Code = 0,
            //        Message = "该用户没有相应标签"
            //    };
            //}

            //var configObj = Newtonsoft.Json.JsonConvert.DeserializeObject(tagConfig.Data.ConfigValue) as JObject;
            //var tagID = configObj.Value<string>("TagID");
            //var tagModel = cardRes.Data.MemberTagList.Where(x => x.ID == int.Parse(tagID));
            //if (tagModel == null)
            //{
            //    return new ResponseModel<bool>
            //    {
            //        Code = 0,
            //        Message = "该用户没有升级标签"
            //    };
            //}

            //return new ResponseModel<bool>
            //{
            //    Code = 1,
            //    Data = true
            //};
            return new ResponseModel<bool>
            {
                Code = 1,
                Data = true
            };

        }
        #endregion

        #region IMS 任意两笔内消费自动升级

        /// <summary>
        /// 新鸿基 IMS 任意两笔内消费自动升级 打标签
        /// </summary>
        /// <param name="requestData"></param>
        /// <returns></returns>
        public async static Task<MQNoResultResponse> MQIMSAddMemberTag(ContractModel.MQ.MQMarketingRuleActiveModel requestData)
        {
            var tagConfig = await Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = requestData.MallID,
                ConfigKey = ExMallConfig_XHJ_MemberUpgradeTag_PlanIds
            });
            if (tagConfig.Code != 1 || tagConfig.Data == null || string.IsNullOrEmpty(tagConfig.Data.ConfigKey))
            {
                return MQNoResultResponse.MQNoResultResponseFail("未配置IMS的PlanID");
            };

            var configObj = Newtonsoft.Json.JsonConvert.DeserializeObject(tagConfig.Data.ConfigValue) as JObject;
            var tagID = configObj.Value<string>("TagID");
            var planID = configObj.Value<string>("PlanID");
            var afterGradeID = configObj.Value<string>("AfterGradeID");

            if (requestData.PlanID == long.Parse(planID))
            {
                //IMS 规则一致 打标签
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    UserID = requestData.UserID,
                    MallID = requestData.MallID,
                });
                if (cardRes.Code != 1)
                {
                    return MQNoResultResponse.MQNoResultResponseFail("UID 获取手机号失败");
                }
                if (cardRes.Data != null && cardRes.Data.CardLevel == ClientUser.Enum.CardLevel.Level3)
                {
                    //卡等级为 绿卡3，则升级为银卡
                    var updateResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(new ClientUser.Service.ContractModel.UpdateMallCardRequest()
                    {
                        MallID = requestData.MallID,
                        UID = requestData.UserID,
                        Desc = $"新鸿基定制IMS规则{planID}，触发升级",
                        UpdateDic = new Dictionary<string, string>() { { "MemberCardConfigID", afterGradeID.ToString() } }
                    });
                    //if (!string.IsNullOrEmpty(cardRes.Data.RefID))
                    //{
                    //    //卡等级为 绿卡3，则升级为银卡
                    //    var updateCardResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateOnlineMallCardAsync(new ClientUser.Service.ContractModel.UpdateOnlineMallCardRequest()
                    //    {
                    //        MallID = requestData.MallID,
                    //        RefID_get = cardRes.Data.RefID,
                    //        BeforeGradeID = cardRes.Data.CardTypeID.ToString(),
                    //        AfterGradeID = afterGradeID.ToString(),
                    //        GradeChangeType = ClientUser.Enum.GradeChangeType.ManualAdjust,
                    //        GradeType = ClientUser.Enum.GradeType.Upgrade,
                    //        GradeChangeTime = DateTime.Now,
                    //        Desc = $"新鸿基定制IMS规则{planID}，触发升级",
                    //    });
                    //}

                }

                var addMemberTag = await Mc.ClientUser.Service.Client.APIClient.GetInstance.AddMemberTagAsync(new ClientUser.Service.ContractModel.AddMemberTagRequest
                {
                    MallID = requestData.MallID,
                    Mobile = cardRes.Data.Mobile,
                    MemberTagIDList = new List<long> { long.Parse(tagID) }
                });
                if (addMemberTag.Code != 1)
                {
                    return MQNoResultResponse.MQNoResultResponseFail("通过手机号给用户打标签失败");
                }

                return MQNoResultResponse.MQNoResultResponseSuccess();

            }
            else
            {
                return MQNoResultResponse.MQNoResultResponseFail("配置IMS的PlanID与 当前ID不一致");
            }


        }
        #endregion

        public static async Task<ContractModel.ResponseModel> bushengrijifen(MQConsumeRequest<SubMQConsumeBonus> request)
        {
            return await SpecialBonusRule.Execute2(request);
        }

        #region 新鸿基任意消费从微信会员升级到绿卡未审核
        /// <summary>
        /// 新鸿基任意消费从微信会员升级到绿卡未审核
        /// </summary>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> ConsumeUpgrade(SubMQConsumeBonus request)
        {
            var tagConfig = await Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = request.MallID,
                ConfigKey = "XHJConsumeUpgrade"
            });
            if (tagConfig.Code != 1 || tagConfig.Data == null || string.IsNullOrEmpty(tagConfig.Data.ConfigValue))
            {
                return MQNoResultResponse.MQNoResultResponseFail("未配置任意消费升级");
            };

            var configObj = Newtonsoft.Json.JsonConvert.DeserializeObject(tagConfig.Data.ConfigValue) as JObject;
            var currentMccId = configObj.Value<long>("currentMccId");
            var currentMccName = configObj.Value<string>("currentMccName");
            var positionMccId = configObj.Value<long>("positionMccId");
            var positionMccName = configObj.Value<string>("positionMccName");
            var conditionValue = configObj.Value<double>("conditionValue");
            if (request.Amount >= conditionValue)
            {
                //获取用户信息
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    UserID = request.UserID,
                    MallID = request.MallID,
                    ISRealBonus = true
                });
                if (cardRes.Code != 1)
                {
                    return MQNoResultResponse.MQNoResultResponseFail("获取用户失败");
                }
                if (cardRes.Data != null && cardRes.Data.CardTypeID == currentMccId)
                {
                    //卡等级为 绿卡3，则升级为银卡
                    var updateResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(new ClientUser.Service.ContractModel.UpdateMallCardRequest()
                    {
                        MallID = request.MallID,
                        UID = request.UserID,
                        Desc = $"{currentMccName}任意消费{conditionValue}元升级到{positionMccName}",
                        UpdateDic = new Dictionary<string, string>() {
                            { "MemberCardConfigID", positionMccId.ToString() },
                            { "GraderecordRemark", $"{currentMccName}任意消费{conditionValue}元升级到{positionMccName}" }
                        }
                    });
                }

            }
            return MQNoResultResponse.MQNoResultResponseSuccess();
        }

        #endregion
    }
}

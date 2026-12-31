using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.YouFang;
using Mc.Custom.Entity.YouFang;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class YouFangService
    {
        public static async Task<ResponseModel<GrowthInfoModel>> QueryMemberGrowthInfo(QueryMemberGrowthRequest request)
        {
            ResponseModel<GrowthInfoModel> response = new ResponseModel<GrowthInfoModel>();
            try
            {
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    MallID = request.MallID,
                    UserID = request.UserID
                });
                if (cardRes.Code != 1 || cardRes.Data == null)
                {
                    response.Code = 0;
                    response.Message = cardRes.Message;
                    return response;
                }
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "QueryMemberInfo",
                    Args = new List<string> { request.QueryType, request.Query }
                })).ConfigureAwait(false);
                if (result.Code != 1)
                {
                    response.Code = result.Code;
                    response.Message = result.Message;
                    return response;
                }
                var growth = result.Data.ToJsonObject<GrowthInfoModel>();
                if (growth != null)
                {
                    response.Code = 1;
                    response.Data = growth;
                    return response;
                }
                response.Code = 0;
                response.Data = null;
                response.Message = "返回数据异常";
                return response;

            }
            catch (Exception ex)
            {
                response.Code = 1;
                response.Message = ex.Message;
                return response;
            }
        }

        private static MLong_CustomRepostory<YFConsumeBonusConfigure> YFConsumeBonusConfigureRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<YFConsumeBonusConfigure>>();
        private static MLong_CustomRepostory<YFConsumeBonusActivityConfigure> YFConsumeBonusActivityConfigureRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<YFConsumeBonusActivityConfigure>>();

        public static async Task<ResponseModel<YFConsumeBonusModel>> CustomConsumeBonusCheck(ConsumeBonusRequest request)
        {
            var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                ISRealBonus = false
            });
            if (mallCard.Code != 1)
            {
                return new ResponseModel<YFConsumeBonusModel>()
                {
                    Code = mallCard.Code,
                    Message = mallCard.Message
                };
            }
            var userInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.MallID,
                UID = mallCard.Data.UID
            });
            if (userInfo.Code != 1)
            {
                return new ResponseModel<YFConsumeBonusModel>()
                {
                    Code = userInfo.Code,
                    Message = userInfo.Message
                };
            }
            var cardTypeID = mallCard.Data.CardTypeID;
            var birthday = userInfo.Data.Birthday;
            YFConsumeBonusModel bonusModel = new YFConsumeBonusModel()
            {
                UserID = mallCard.Data.UID
            };
            if (!cardTypeID.HasValue)
            {
                var cardConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
                {
                    MallID = request.MallID
                });
                if (cardConfig.Code == 1 && cardConfig.Data != null)
                {
                    cardTypeID = cardConfig.Data.FirstOrDefault(s => s.CardLevel == mallCard.Data.CardLevel)?.ID;
                }
            }
            if (!cardTypeID.HasValue)
            {
                return new ResponseModel<YFConsumeBonusModel>()
                {
                    Code = 0,
                    Message = "未查到当前会员卡等级"
                };
            }
            var shop = await CheckShop(request);
            if (shop.Code != 1)
            {
                return new ResponseModel<YFConsumeBonusModel>()
                {
                    Code = 0,
                    Message = shop.Message
                };
            }
            var consumeBonusConfigures = await YFConsumeBonusConfigureRepostory.GetListAsync(s => s.MallID == request.MallID && s.EnableTime <= request.TranslateTime && s.CardConfigures.Any(x => x.ID == cardTypeID) && s.Status == Enum.Common.Status.Normal);

            var consumeBonusActivityConfigures = await YFConsumeBonusActivityConfigureRepostory.GetListAsync(s => s.MallID == request.MallID && s.StartTime <= request.TranslateTime && request.TranslateTime <= s.EndTime && s.CardConfigures.Any(x => x.ID == cardTypeID) && s.Status == Enum.Common.Status.Normal);

            if (consumeBonusConfigures == null || !consumeBonusConfigures.Any())
            {
                return new ResponseModel<YFConsumeBonusModel>
                {
                    Code = 0,
                    Message = "未配置积分规则"
                };
            }
            decimal bonus = 0;
            var mallConfigureType = consumeBonusConfigures.Where(s => s.ConfigureType == Enum.YouFang.ConfigureTypeEnum.Mall);
            var commercialConfigureType = consumeBonusConfigures.Where(s => s.ConfigureType == Enum.YouFang.ConfigureTypeEnum.Commercial);
            var merchantConfigureType = consumeBonusConfigures.Where(s => s.ConfigureType == Enum.YouFang.ConfigureTypeEnum.Merchant);
            if (merchantConfigureType != null && merchantConfigureType.Any())
            {
                var merchant = ConsumeBonusMerchant(merchantConfigureType, request, cardTypeID.Value);
                if (merchant.Code == 0)
                {
                    var commercial = ConsumeBonusCommercial(commercialConfigureType, request, cardTypeID.Value, shop.Data);
                    if (commercial.Code == 0)
                    {
                        var mall = ConsumeBonusMall(mallConfigureType, request, cardTypeID.Value);
                        if (mall.Code == 0)
                        {
                            return new ResponseModel<YFConsumeBonusModel>
                            {
                                Code = 0,
                                Message = "该商户未配置积分规则"
                            };
                        }
                        else
                        {
                            bonus = mall.Data;
                        }
                    }
                    else
                    {
                        bonus = commercial.Data;
                    }
                }
                else
                {
                    bonus = merchant.Data;
                }
            }
            else if (commercialConfigureType != null && commercialConfigureType.Any())
            {
                var commercial = ConsumeBonusCommercial(commercialConfigureType, request, cardTypeID.Value, shop.Data);
                if (commercial.Code == 0)
                {
                    var mall = ConsumeBonusMall(mallConfigureType, request, cardTypeID.Value);
                    if (mall.Code == 0)
                    {
                        return new ResponseModel<YFConsumeBonusModel>
                        {
                            Code = 0,
                            Message = "该商户未配置积分规则"
                        };
                    }
                    else
                    {
                        bonus = mall.Data;
                    }
                }
                else
                {
                    bonus = commercial.Data;
                }
            }
            else if (mallConfigureType != null && mallConfigureType.Any())
            {
                var mall = ConsumeBonusMall(mallConfigureType, request, cardTypeID.Value);
                if (mall.Code == 0)
                {
                    return new ResponseModel<YFConsumeBonusModel>
                    {
                        Code = 0,
                        Message = "该商户未配置积分规则"
                    };
                }
                else
                {
                    bonus = mall.Data;
                }
            }

            var mallActivityConfigureType = consumeBonusActivityConfigures.Where(s => s.ConfigureType == Enum.YouFang.ConfigureTypeEnum.Mall);
            var commercialActivityConfigureType = consumeBonusActivityConfigures.Where(s => s.ConfigureType == Enum.YouFang.ConfigureTypeEnum.Commercial);
            var merchantActivityConfigureType = consumeBonusActivityConfigures.Where(s => s.ConfigureType == Enum.YouFang.ConfigureTypeEnum.Merchant);
            if (merchantActivityConfigureType != null && merchantActivityConfigureType.Any())
            {
                var merchant = ConsumeBonusActivityMerchant(merchantActivityConfigureType, request, birthday, bonus);
                if (merchant.Code == 0)
                {
                    var commercial = await ConsumeBonusActivityCommercial(commercialActivityConfigureType, request, birthday, bonus);
                    if (commercial.Code == 0)
                    {
                        var mall = ConsumeBonusActivityMall(mallActivityConfigureType, request, birthday, bonus);
                        if (mall.Code != 0)
                        {
                            bonus = mall.Data;
                        }
                    }
                    else
                    {
                        bonus = commercial.Data;
                    }
                }
                else
                {
                    bonus = merchant.Data;
                }
            }
            else if (commercialActivityConfigureType != null && commercialActivityConfigureType.Any())
            {
                var commercial = await ConsumeBonusActivityCommercial(commercialActivityConfigureType, request, birthday, bonus);
                if (commercial.Code == 0)
                {
                    var mall = ConsumeBonusActivityMall(mallActivityConfigureType, request, birthday, bonus);
                    if (mall.Code != 0)
                    {
                        bonus = mall.Data;
                    }
                }
                else
                {
                    bonus = commercial.Data;
                }
            }
            else if (mallActivityConfigureType != null && mallActivityConfigureType.Any())
            {
                var mall = ConsumeBonusActivityMall(mallActivityConfigureType, request, birthday, bonus);
                if (mall.Code != 0)
                {
                    bonus = mall.Data;
                }
            }
            bonusModel.Bonus = bonus;
            return new ResponseModel<YFConsumeBonusModel>()
            {
                Code = 1,
                Data = bonusModel
            };
        }

        public static async Task<ResponseModel> CustomConsumeBonus(ConsumeBonusRequest request)
        {
            ResponseModel res = new ResponseModel();
            var result = await Mc.MallCardHelper.MallCardOutSideHelper.ModifyUserBonusAsync(new MVip.Contract.Param.ModifyBonusParam()
            {
                MallID = request.MallID,
                Amount = request.Amount,
                Bonus = request.Bonus,
                BonusAction = MVip.Code.Enum.BonusAction.Cost,
                Reason = request.Desc,
                BonusTime = request.TranslateTime,
                Query = request.CardNo,
                QueryType = MVip.Code.Enum.QueryType.CardNo,
                QueryMode = new MVip.Contract.Param.QueryMode()
                {
                    Mobile = request.Mobile,
                    CardNo = request.CardNo
                },
                TradeSerialNo = $"{request.MallID}{request.UserID}{request.RefID}{request.Amount}{request.ShopID}"
            });
            double currentBonus = 0;
            var getBonus = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = request.MallID,
                Method = "GetBonus",
                Args = new List<string>() { request.CardNo }
            });
            if (getBonus.Code == 1)
            {
                currentBonus = getBonus.Data.ToDouble();
            }
            if (result.Code == 1)
            {
                var bonusVerify = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CRMBonusVerifyCallBackAsync(new ClientUser.Service.ContractModel.CRMBonusVerifyCallBackRequest()
                {
                    MallID = request.MallID,
                    Bonus = request.Bonus,
                    BonusAction = ClientUser.Enum.BonusAction.Cost,
                    BonusVerifyStatus = ClientUser.Enum.BonusVerifyStatus.Verified,
                    BonusVerifyTime = DateTime.Now,
                    RefID = request.RefID,
                    CurrentBonus = currentBonus
                });
                res.Code = bonusVerify.Code;
                res.Message = bonusVerify.Message;
                return res;
            }
            else
            {
                res.Code = result.Code;
                res.Message = result.Message;
                return res;
            }
        }

        /// <summary>
        /// 商户层
        /// </summary>
        /// <param name="configures"></param>
        /// <param name="shopID"></param>
        /// <param name="cardTypeID"></param>
        /// <param name="amount"></param>
        /// <returns></returns>
        private static ResponseModel<decimal> ConsumeBonusMerchant(IEnumerable<YFConsumeBonusConfigure> configures, ConsumeBonusRequest request, long cardTypeID)
        {
            ResponseModel<decimal> response = new ResponseModel<decimal>();
            var configure = configures.FirstOrDefault(s => s.Shops.Any(x => x.ShopID == request.ShopID));
            if (configure != null)
            {
                var bonus = ((decimal)request.Amount / configure.ConsumeUnit).ToInt32() * configure.BonusUnit;
                var lastBonus = bonus * configure.CardConfigures.FirstOrDefault(s => s.ID == cardTypeID).Mulity;
                response.Code = 1;
                response.Data = lastBonus;
                return response;
            }
            response.Code = 0;
            return response;
        }

        private static async Task<ResponseModel<decimal>> CheckShop(ConsumeBonusRequest request)
        {
            ResponseModel<decimal> response = new ResponseModel<decimal>();
            var getShop = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
            {
                MallID = request.MallID,
                ShopID = request.ShopID,
                ShopCode = request.ShopCode
            });
            if (getShop.Code == 1)
            {
                if (getShop.Data.Status != Mall.Service.ContractModel.ShopStatus.Normal)
                {
                    response.Code = 0;
                    response.Message = getShop.Data.ShopName + "已" + getShop.Data.Status.GetDesc();
                    return response;
                }
                else
                {
                    response.Data = getShop.Data.CommercialTypeID;
                    return response;
                }
            }
            else
            {
                response.Code = getShop.Code;
                response.Message = getShop.Message;
                return response;
            }
        }

        /// <summary>
        /// 业态层
        /// </summary>
        /// <param name="configures"></param>
        /// <param name="shopID"></param>
        /// <param name="cardTypeID"></param>
        /// <param name="amount"></param>
        /// <returns></returns>
        private static ResponseModel<decimal> ConsumeBonusCommercial(IEnumerable<YFConsumeBonusConfigure> configures, ConsumeBonusRequest request, long cardTypeID, decimal commercialTypeID)
        {
            ResponseModel<decimal> response = new ResponseModel<decimal>();
            var configure = configures.FirstOrDefault(s => s.Commercials.Any(x => x.ID == commercialTypeID));
            if (configure != null)
            {
                var bonus = ((decimal)request.Amount / configure.ConsumeUnit).ToInt32() * configure.BonusUnit;
                var lastBonus = bonus * configure.CardConfigures.FirstOrDefault(s => s.ID == cardTypeID).Mulity;
                response.Code = 1;
                response.Data = lastBonus;
                return response;
            }
            response.Code = 0;
            return response;
        }

        /// <summary>
        /// 商户层
        /// </summary>
        /// <param name="configures"></param>
        /// <param name="request"></param>
        /// <param name="cardTypeID"></param>
        /// <returns></returns>
        private static ResponseModel<decimal> ConsumeBonusMall(IEnumerable<YFConsumeBonusConfigure> configures, ConsumeBonusRequest request, long cardTypeID)
        {
            ResponseModel<decimal> response = new ResponseModel<decimal>();
            var configure = configures.FirstOrDefault();
            if (configure != null)
            {
                var bonus = ((decimal)request.Amount / configure.ConsumeUnit).ToInt32() * configure.BonusUnit;
                var lastBonus = bonus * configure.CardConfigures.FirstOrDefault(s => s.ID == cardTypeID).Mulity;
                response.Code = 1;
                response.Data = lastBonus;
                return response;
            }
            response.Code = 0;
            return response;
        }

        private static ResponseModel<decimal> ConsumeBonusActivityMerchant(IEnumerable<YFConsumeBonusActivityConfigure> configures, ConsumeBonusRequest request, DateTime? birthday, decimal bonus)
        {
            ResponseModel<decimal> response = new ResponseModel<decimal>() { Code = 1 };
            var configure = configures.FirstOrDefault(s => s.Shops.Any(x => x.ShopID == request.ShopID));
            if (configure != null)
            {
                return ISBirthDay(configure, request, birthday, bonus);
            }
            response.Code = 0;
            return response;
        }

        private static ResponseModel<decimal> ISBirthDay(YFConsumeBonusActivityConfigure configure, ConsumeBonusRequest request, DateTime? birthday, decimal bonus)
        {
            ResponseModel<decimal> response = new ResponseModel<decimal>() { Code = 1 };
            if (configure.ISBirthDay)
            {
                if (!birthday.HasValue)
                {
                    return new ResponseModel<decimal>()
                    {
                        Code = 0,
                        Message = "未查询到生日信息"
                    };
                }
                if (configure.ActivityModel == Enum.YouFang.ActivityModelEnum.AnyWhen)
                {
                    if (configure.BirthDayType == Enum.YouFang.BirthDayTypeEnum.SameDay)
                    {
                        if (request.TranslateTime.Month == birthday.Value.Month && request.TranslateTime.Day == birthday.Value.Day)
                        {
                            response.Data = (configure.Mulity * bonus);
                        }
                        else
                        {
                            response.Code = 0;
                        }
                    }
                    else if (configure.BirthDayType == Enum.YouFang.BirthDayTypeEnum.SameMonth)
                    {
                        if (request.TranslateTime.Month == birthday.Value.Month)
                        {
                            response.Data = (configure.Mulity * bonus);
                        }
                        else
                        {
                            response.Code = 0;
                        }
                    }
                }
                else if (configure.ActivityModel == Enum.YouFang.ActivityModelEnum.Monthly)
                {
                    if (configure.ActivityTime.Contains(request.TranslateTime.Day))
                    {
                        if (configure.BirthDayType == Enum.YouFang.BirthDayTypeEnum.SameDay)
                        {
                            if (request.TranslateTime.Month == birthday.Value.Month && request.TranslateTime.Day == birthday.Value.Day)
                            {
                                response.Data = (configure.Mulity * bonus);
                            }
                            else
                            {
                                response.Code = 0;
                            }
                        }
                        else if (configure.BirthDayType == Enum.YouFang.BirthDayTypeEnum.SameMonth)
                        {
                            if (request.TranslateTime.Month == birthday.Value.Month)
                            {
                                response.Data = (configure.Mulity * bonus);
                            }
                            else
                            {
                                response.Code = 0;
                            }
                        }
                    }
                    else
                    {
                        response.Code = 0;
                    }
                }
                else if (configure.ActivityModel == Enum.YouFang.ActivityModelEnum.Weekly)
                {
                    if (configure.ActivityTime.Contains((int)request.TranslateTime.DayOfWeek))
                    {
                        if (configure.BirthDayType == Enum.YouFang.BirthDayTypeEnum.SameDay)
                        {
                            if (request.TranslateTime.Month == birthday.Value.Month && request.TranslateTime.Day == birthday.Value.Day)
                            {
                                response.Data = (configure.Mulity * bonus);
                            }
                            else
                            {
                                response.Code = 0;
                            }
                        }
                        else if (configure.BirthDayType == Enum.YouFang.BirthDayTypeEnum.SameMonth)
                        {
                            if (request.TranslateTime.Month == birthday.Value.Month)
                            {
                                response.Data = (configure.Mulity * bonus);
                            }
                            else
                            {
                                response.Code = 0;
                            }
                        }
                    }
                    else
                    {
                        response.Code = 0;
                    }
                }
            }
            else
            {
                if (configure.ActivityModel == Enum.YouFang.ActivityModelEnum.AnyWhen)
                {
                    response.Data = (configure.Mulity * bonus);
                }
                else if (configure.ActivityModel == Enum.YouFang.ActivityModelEnum.Monthly)
                {
                    if (configure.ActivityTime.Contains(request.TranslateTime.Day))
                    {
                        response.Data = (configure.Mulity * bonus);
                    }
                    else
                    {
                        response.Code = 0;
                    }
                }
                else if (configure.ActivityModel == Enum.YouFang.ActivityModelEnum.Weekly)
                {
                    if (configure.ActivityTime.Contains((int)request.TranslateTime.DayOfWeek))
                    {
                        response.Data = (configure.Mulity * bonus);
                    }
                    else
                    {
                        response.Code = 0;
                    }
                }
            }
            return response;
        }

        private static async Task<ResponseModel<decimal>> ConsumeBonusActivityCommercial(IEnumerable<YFConsumeBonusActivityConfigure> configures, ConsumeBonusRequest request, DateTime? birthday, decimal bonus)
        {
            ResponseModel<decimal> response = new ResponseModel<decimal>() { Code = 1 };
            var getShop = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
            {
                MallID = request.MallID,
                ShopID = request.ShopID,
                ShopCode = request.ShopCode
            });
            if (getShop.Code == 1)
            {
                var configure = configures.FirstOrDefault(s => s.Commercials.Any(x => x.ID == getShop.Data.CommercialTypeID));

                if (configure != null)
                {
                    return ISBirthDay(configure, request, birthday, bonus);
                }
            }
            response.Code = 0;
            return response;
        }

        private static ResponseModel<decimal> ConsumeBonusActivityMall(IEnumerable<YFConsumeBonusActivityConfigure> configures, ConsumeBonusRequest request, DateTime? birthday, decimal bonus)
        {
            ResponseModel<decimal> response = new ResponseModel<decimal>() { Code = 1 };
            var configure = configures.FirstOrDefault();
            if (configure != null)
            {
                return ISBirthDay(configure, request, birthday, bonus);
            }
            response.Code = 0;
            return response;
        }

    }
}

using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.OpenAPI.ContractModel.YS;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.OpenAPI.Service
{
    /// <summary>
    /// 悦商
    /// </summary>
    public class YueShangService
    {

        /// <summary>
        /// 查询会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<QueryUserResponse> QueryUser(QueryUserRequest request)
        {
            var preCheckRes = await PreCheck(request.Bid,request.UserPhone,request.CardNumber);
           
            if(!string.IsNullOrEmpty(preCheckRes.Item1))
            {
                return new QueryUserResponse {
                    Code = 1,
                    Message = preCheckRes.Item1
                };
            }

            var card = preCheckRes.Item2;
            var mallid = card.MallID;

            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest {
                MallID = mallid,
                UID = card.UID
            });
            if(userRes.Code  != 1)
            {
                return new QueryUserResponse
                {
                    Code = 1,
                    Message = userRes.Message
                };
            }

            var user = userRes.Data;

            return new QueryUserResponse {
                bid = request.Bid,
                id = (int)card.ID,
                cardLeve =((int)card.CardLevel).ToString(),
                cardLeveName = card.CardLevel.GetDesc(),
                userTrueName = user.UserName,
                userPhone = card.Mobile,
                integral = card.Bonus.ToString("F2"),
                openId = card.RefID,
                cardType = card.CardTypeID?.ToString(),
                cardId = user.IDNum,
                belongStore = mallid.ToString(),
                sex = (int)user.Gender_New,
                status = card.Status == Mall.Enum.Status.Normal?1:2,
                indate = card.CreateTime,
                intime = (long)(card.CreateTime.ToUniversalTime() - new DateTime(1970, 1, 1)).TotalMilliseconds,
                cardList = new List<YSCardModel> {
                    new YSCardModel {
                        openDate = card.CreateTime,
                        cardName = card.CardTitle,
                        cardNumber = card.CardNo,
                        cardType = card.CardTypeID?.ToString(),
                        cardTypeName = card.CardTitle,
                        cardState = card.Status == Mall.Enum.Status.Normal?1:2,
                    }
                }
            };
        }

        public static async Task<UpdateCardResponse> UpdateCard(UpdateCardRequest request)
        {
            var preCheckRes = await PreCheck(request.Bid, request.userPhone, request.cardNumber);

            if (!string.IsNullOrEmpty(preCheckRes.Item1))
            {
                return new UpdateCardResponse
                {
                    Code = 1,
                    Message = preCheckRes.Item1
                };
            }

            var card = preCheckRes.Item2;
            var mallid = card.MallID;
            if(!string.IsNullOrEmpty(request.cardLeve))
            {
                // 更新会员信息
               var updateRes =  await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(new UpdateMallCardRequest
                {
                    MallID = mallid,
                    Mobile = request.userPhone,
                    UID = card.UID,
                    UpdterID = card.UID,
                    // 第三方CRM关联ID:RefID,卡号:CardNO,积分:Bonus,第三方卡等级:VipGrade，mallcoo会员等级ID:MemberCardConfigID
                    UpdateDic = new Dictionary<string, string> {
                        { "RefID",card.RefID},
                        { "CardNO",request.cardNumber},
                        { "MemberCardConfigID",request.cardLeve},
                    }
                });
                if(updateRes.Code != 1)
                {
                    return new UpdateCardResponse
                    {
                        Code = 1,
                        Message = updateRes.Message
                    };
                }
            }

            var updateModel = new {
                UserName = request.userTrueName,
                Birthday=request.birthDay,
                IDNum = request.cardId
            };

            var updateUserRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(new UserPostRequestV2 {
                UserPostCModel = new UserPostCModel {
                    ID = card.UID,
                    MallID = mallid,
                    NickName = request.nickname
                },
                UserInfo = Newtonsoft.Json.JsonConvert.SerializeObject(updateModel)
            });
            if (updateUserRes.Code != 1)
            {
                return new UpdateCardResponse
                {
                    Code = 1,
                    Message = updateUserRes.Message
                };
            }

            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest
            {
                MallID = mallid,
                UID = card.UID
            });
            if (userRes.Code != 1)
            {
                return new UpdateCardResponse
                {
                    Code = 1,
                    Message = userRes.Message
                };
            }

            var user = userRes.Data;

            return new UpdateCardResponse
             {
                bid = request.Bid,
                id = (int)card.ID,
                cardLeve = ((int)card.CardLevel).ToString(),
                cardLeveName = card.CardLevel.GetDesc(),
                userTrueName = user.UserName,
                userPhone = card.Mobile,
                integral = card.Bonus.ToString("F2"),
                openId = card.RefID,
                cardType = card.CardTypeID?.ToString(),
                cardId = user.IDNum,
                birthDay = request.birthDay,
                belongStore = mallid.ToString(),
                sex = (int)user.Gender_New,
                status = card.Status == Mall.Enum.Status.Normal ? 1 : 2,
                indate = card.CreateTime,
                intime = (long)(card.CreateTime.ToUniversalTime() - new DateTime(1970, 1, 1)).TotalMilliseconds,
                cardList = new List<YSCardModel> {
                    new YSCardModel {
                        openDate = card.CreateTime,
                        cardName = card.CardTitle,
                        cardNumber = card.CardNo,
                        cardType = card.CardTypeID?.ToString(),
                        cardTypeName = card.CardTitle,
                        cardState = card.Status == Mall.Enum.Status.Normal?1:2,
                    }
                }
            };
        }



        /// <summary>
        /// 消费积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ConsumeBonusResponse> ConsumeBonus(ConsumeBonusRequest request)
        {
            var preCheckRes = await PreCheck(request.Bid, request.UserPhone, "");

            if (!string.IsNullOrEmpty(preCheckRes.Item1))
            {
                return new ConsumeBonusResponse
                {
                    Code = 1,
                    Message = preCheckRes.Item1
                };
            }

            var card = preCheckRes.Item2;
            var mallid = card.MallID;

            // 扫码积分（用户中心）
            var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new Consume.Service.ContractModel.ConsumeRequest
            {
                Amount = request.Amount,
                MallID = mallid,
                OpreateUserID = card.UID,
                UserID = card.UID,
                TradeTime = request.PayTime,
                TradeSerialNo = request.OrderNo,
                TradeNO = request.OrderNo,
                ShopCode = request.StoreNo,
                Channel = 4,
                BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos,
                Desc = request.Remark,
                DeviceID = request.TerminalId,
            });
            
            if (bonusRel.Code == 3 || bonusRel.Code == 8)
            {
                return new ConsumeBonusResponse {
                    Code = 1,
                    Message = "该比消费已经被积分"
                };
            }
            else if (bonusRel.Code != 1)
            {
                return new ConsumeBonusResponse
                {
                    Code = 1,
                    Message = bonusRel.Message
                };
            }
            return new ConsumeBonusResponse {

                currScore = bonusRel.Data.Bonus,
                totalScore = bonusRel.Data.CurBonus,
                cardList = new List<YSCardModel> {
                    new YSCardModel {
                        openDate = card.CreateTime,
                        cardName = card.CardTitle,
                        cardNumber = card.CardNo,
                        cardType = card.CardTypeID?.ToString(),
                        cardTypeName = card.CardTitle,
                        cardState = card.Status == Mall.Enum.Status.Normal?1:2,
                    }
                }
            };
        }

        /// <summary>
        /// 退还积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ConsumeBonusResponse> BackConsumeBonus(ConsumeBonusRequest request)
        {
            var preCheckRes = await PreCheck(request.Bid, request.UserPhone, "");

            if (!string.IsNullOrEmpty(preCheckRes.Item1))
            {
                return new ConsumeBonusResponse
                {
                    Code = 1,
                    Message = preCheckRes.Item1
                };
            }

            var card = preCheckRes.Item2;
            var mallid = card.MallID;

            // 扫码积分（用户中心）
            var returnRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ReturnConsumeForOpenAsync(new ClientUser.Service.ContractModel.ReturnConsumeForOpenRequest {
                Channel = ClientUser.Enum.ReturnChannelType.Backstage,
                UID = card.UID,
                ReturnAmount = request.Amount,
                UpdatorID = card.UID,
                SerialNumberStrong = new ClientUser.Service.ContractModel.SerialNumberStrong {
                    MallID = mallid,
                    ShopCode = request.StoreNo,
                    TradeNo = request.OrderNo,
                },
            });

            if (returnRes.Code != 1)
            {
                return new ConsumeBonusResponse
                {
                    Code = 1,
                    Message = returnRes.Message
                };
            }
            return new ConsumeBonusResponse
            {

                currScore = returnRes.Data.RealBonus,
                totalScore = card.Bonus - returnRes.Data.RealBonus,
                cardList = new List<YSCardModel> {
                    new YSCardModel {
                        openDate = card.CreateTime,
                        cardName = card.CardTitle,
                        cardNumber = card.CardNo,
                        cardType = card.CardTypeID?.ToString(),
                        cardTypeName = card.CardTitle,
                        cardState = card.Status == Mall.Enum.Status.Normal?1:2,
                    }
                }
            };
        }

        public static async Task<Tuple<string,MallCardCModel>> PreCheck(int bid,string mobile,string cardNo)
        {
            var mallid = (long)bid;
            // 查询会员信息
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = mallid,
                Mobile = mobile,
                CardNO = cardNo,
                ISRealBonus = true
            });

            if (cardRes.Code != 1)
            {
                return new Tuple<string, MallCardCModel>(cardRes.Message, null);
            }
            return new Tuple<string, MallCardCModel>("", cardRes.Data);
        }
    }
}

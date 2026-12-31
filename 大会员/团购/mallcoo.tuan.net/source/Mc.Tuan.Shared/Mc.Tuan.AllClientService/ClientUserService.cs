using Mc.ClientUser.Service.ContractModel;
using Mc.Tuan.AllClientService.Entity;

namespace Mc.Tuan.AllClientService
{
    public class ClientUserService
    {
        /// <summary>
        /// 查询用户积分
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="getReal"></param>
        /// <returns></returns>
        public async Task<UserClientBaseResponse<MallCardGetResponse>> GetMallCard(long mallId, long userId, bool getReal)
        {
            UserClientBaseResponse<MallCardGetResponse> result = new UserClientBaseResponse<MallCardGetResponse>();
            var reqMCard = new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = mallId,
                UserID = userId,
                ISRealBonus = getReal,
                IsDynamicCode = false
            };
            var resMCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(reqMCard);
            result.Code = resMCard.Code;
            result.Message = resMCard.Message;
            if (resMCard != null && resMCard.Data != null)
            {
                result.Data = new MallCardGetResponse()
                {
                    Bonus = resMCard.Data.Bonus,
                    CardLevel = (int)resMCard.Data.CardLevel,
                    CardTypeID = resMCard.Data.CardTypeID
                };
            }
            return result;
        }


        /// <summary>
        /// 查询用户会员信息
        /// </summary>
        /// <returns></returns>
        public static async Task<List<MallCardTypeEntity>> GetMemberCardList(long mallID)
        {
            List<MallCardTypeEntity> mallCards = new List<MallCardTypeEntity>();
            MemberCardConfigRequest request = new MemberCardConfigRequest { MallID = mallID };
            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(request);
            if (res.Code == 1)
            {
                if (res.Data != null)
                {
                    foreach (var mcc in res.Data)
                    {
                        MallCardTypeEntity mallCard = new MallCardTypeEntity
                        {
                            Id = mcc.ID,
                            Name = mcc.Title,
                        };
                        mallCards.Add(mallCard);
                    }
                }
            }
            return mallCards;
        }
    }
}

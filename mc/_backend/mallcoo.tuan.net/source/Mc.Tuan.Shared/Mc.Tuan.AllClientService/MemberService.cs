using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Mc.Tuan.AllClientService.Entity;
using Mc.Tuan.Util;

namespace Mc.Tuan.AllClientService
{
    /// <summary>
    /// 会员RPC
    /// </summary>
    public class MemberService
    {
        static Log _log = new Log("MemberService");
       
        /// <summary>
        /// 获取用户在某个商场是否开通过了会员专享服务
        /// </summary>
        public static async Task<bool> GetPaidMembersOnlyByUIDAsync(long mallId, long userId)
        {
            try
            {
                var request = new GetInfoByUIDRequest()
                {
                    MallID = mallId,
                    UserID = userId
                };
                var response = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(request);
                return response == null ? false : response.Data.MemberPlusStatus == MemberPro.Code.Common.MemberPlusStatusC.Take_Effect;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// 获取某个商场设置的付费会员名称
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static async Task<string> GetPaidMembersNameByUIDAsync(long mallId)
        {
            try
            {
                var request = new GetConfigByMallIDRequest()
                {
                    MallID = mallId
                };
                var response = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallIDAsync(request);
                return response == null ? "" : response.Data.Name;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return "";
            }
        }

        //验证付费会员等级
        public static async Task<bool> CheckFitPaidMembersOnlyByUID(long mallId, long userId, List<long> cardLevelIDs)
        {
            bool flag = false;
            try
            {
                var request = new GetInfoByUIDRequest()
                {
                    MallID = mallId,
                    UserID = userId
                };
                var response = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(request);


                if (response != null && response.Data.MemberPlusStatus == MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                {
                    if (cardLevelIDs != null && cardLevelIDs.Count > 0)
                    {
                        if (cardLevelIDs.Contains(response.Data.CardLevelID))
                        {
                            flag = true;
                        }
                    }
                    else
                    {
                        flag = true;
                    }
                }
                return flag;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return false;
            }
        }



        /// <summary>
        /// 查询付费会员等级
        /// </summary>
        /// <returns></returns>
        public static async Task<List<MallCardTypeEntity>> GetPaidMembersCardLevelList(long mallID)
        {
            List<MallCardTypeEntity> mallCardsLevel = new List<MallCardTypeEntity>();
            var request = new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest { MallID = mallID };
            var res = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallIDAsync(request);
            if (res.Code == 1)
            {
                if (res.Data != null)
                {
                    //付费会员名称
                    string paidMembersName = string.IsNullOrEmpty(res.Data.Name) ? "" : "(" + res.Data.Name + ")";
                    foreach (var mcl in res.Data.CardLevelList)
                    {
                        MallCardTypeEntity mallCard = new MallCardTypeEntity
                        {
                            Id = mcl.ID,
                            Name = mcl.CardLevelName + paidMembersName,
                        };
                        mallCardsLevel.Add(mallCard);
                    }
                }
            }
            return mallCardsLevel;
        }
    }
}

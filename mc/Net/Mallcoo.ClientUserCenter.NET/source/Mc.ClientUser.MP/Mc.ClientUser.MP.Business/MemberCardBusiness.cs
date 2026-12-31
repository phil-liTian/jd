using Mc.ClientUser.BaseRepository;
using Mc.ClientUser.Cache;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.Mall.Entity;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MP.Business
{
    public class MemberCardBusiness
    {
        #region 会员卡
        /// <summary>
        /// 查询用户会员信息
        /// </summary>
        /// <returns></returns>
        public static async Task<List<MemberCardTypeObj>> GetMemberCardList(long mallID)
        {
            List<MemberCardTypeObj> memberCards = new List<MemberCardTypeObj>();
            Service.ContractModel.MemberCardConfigRequest request = new Service.ContractModel.MemberCardConfigRequest { MallID = mallID };
            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(request);
            if (res.Code == 1)
            {
                if (res.Data != null)
                {
                    foreach (var mcc in res.Data)
                    {
                        MemberCardTypeObj mallCard = new MemberCardTypeObj
                        {
                            ID = mcc.ID,
                            Name = mcc.Title,
                        };
                        memberCards.Add(mallCard);
                    }
                }
            }
            return memberCards;
        }

        /// <summary>
        /// 会员卡号转换 (根据动态会员码)
        /// </summary>
        /// <param name="dynamicMemberNo"></param>
        /// <returns></returns>
        public static async Task<string> GetMallCardNoByDynamicMemberNo(string dynamicMemberNo)
        {
            if (string.IsNullOrWhiteSpace(dynamicMemberNo))
            {
                return string.Empty;
            }
            //动态会员码判断(暂时固定写"95801"前缀)
            if (dynamicMemberNo.Length >= 15 && dynamicMemberNo.StartsWith("95801"))
            {
                //根据传入的动态会员码匹配会员卡号返回
                return await CardNoDynamicMemberNoCache.Instance.GetAsync(dynamicMemberNo);
            }
            //返回正常的会员卡号
            return dynamicMemberNo;
        }
        #endregion

        #region 付费会员
        /// <summary>
        /// 查询付费会员等级
        /// </summary>
        /// <returns></returns>
        public static async Task<List<MemberCardTypeObj>> GetMemberProCardLevelList(long mallID)
        {
            List<MemberCardTypeObj> memberCards = new List<MemberCardTypeObj>();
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
                        MemberCardTypeObj mallCard = new MemberCardTypeObj
                        {
                            ID = mcl.ID,
                            Name = mcl.CardLevelName + paidMembersName,
                        };
                        memberCards.Add(mallCard);
                    }
                }
            }
            return memberCards;
        }
        #endregion
    }
}

using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Inner;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Service.Gift
{
    public class CommonService : BaseService
    {
        /// <summary>
        /// 获取会员卡配置（包含付费会员）
        /// </summary>
        public async Task<BaseResponse<MemberCardConfigModel>> GetMemberCardConfig(BaseMallIDRequest request)
        {
            MemberCardConfigModel result = new MemberCardConfigModel();
            var memberCardConfigList = new List<MemberCardModel>();
            var vipConfig = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest
            {
                MallID = request.MallID
            });

            if (vipConfig.Code == 1)
            {
                result.IsOpenVipCard = vipConfig.Data.IsGranted;
                if (vipConfig.Data.CardLevelList != null)
                {
                    memberCardConfigList = vipConfig.Data.CardLevelList.Select(e => new MemberCardModel
                    {
                        ID = e.ID,
                        IsVipCard = true,
                        MallID = request.MallID,
                        Icon = vipConfig.Data.LableUrl,
                        Title = $"{e.CardLevelName}({vipConfig.Data.Name})"
                    }).ToList();
                }
            }

            var cardConfigRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest
            {
                MallID = request.MallID
            });
            if (cardConfigRes.Code == 1)
            {
                memberCardConfigList.AddRange(cardConfigRes.Data.Select(e => new MemberCardModel
                {
                    ID = e.ID,
                    MallID = request.MallID,
                    Title = e.Title
                }).ToList());
            }
            result.MemberCards = memberCardConfigList;
            return new BaseResponse<MemberCardConfigModel>()
            {
                Data=result
            };
        }
    }
}

using Mallcoo.PMS.Code;
using Mc.Tuan.Util;
using System.Configuration;

namespace Mc.Tuan.AllClientService
{
    /// <summary>
    /// 维保服务
    /// </summary>
    public class PmsService
    {
        static Log _log = new Log("PmsService");


        /// <summary>
        /// 是否开通维保拼团
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static async Task<bool> GetIsOpenPaiedGroupServiceAsync(long mallId)
        {
            try
            {
                var request = new Mallcoo.PMS.Contract.Request.GetMaintRequest()
                {
                    MallID = mallId,
                    ProdCode = GlobalConfigContainerUtil.Instance().PaiedGroupMarketCode
                };
                Mallcoo.PMS.Contract.Response.ResultVO<object> resultForMallPlugin = await Mallcoo.PMS.Client.APIClient.GetInstance.CheckAsync(request);
                return resultForMallPlugin.Code == CodeEnum.Success && resultForMallPlugin.Data != null && resultForMallPlugin.Data.BizCode == CodeEnum.Success;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// 是否开通付费会员
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static async Task<bool> GetIsOpenMembershipOnlyServiceAsync(long mallId)
        {
            try
            {
                var request =  new Mallcoo.PMS.Contract.Request.GetMaintRequest()
                {
                    MallID = mallId,
                    ProdCode = GlobalConfigContainerUtil.Instance().PaiedMembersOnlyMarketCode
                };
                Mallcoo.PMS.Contract.Response.ResultVO<object> resultForMallPlugin = await Mallcoo.PMS.Client.APIClient.GetInstance.CheckAsync(request);
                return resultForMallPlugin.Code == CodeEnum.Success && resultForMallPlugin.Data != null && resultForMallPlugin.Data.BizCode == CodeEnum.Success;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return false;
            }
        }

    }
}

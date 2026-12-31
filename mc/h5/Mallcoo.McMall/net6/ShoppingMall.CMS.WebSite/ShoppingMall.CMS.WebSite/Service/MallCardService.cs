using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.CMS.BusinessModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite.Service
{
    public class MallCardService
    {
        #region GetInstance
        private static Lazy<MallCardService> _lazy = new Lazy<MallCardService>(() => { return new MallCardService(); });
        public static MallCardService GetInstance => _lazy.Value;
        private MallCardService() { }
        #endregion

        #region 获取所有的会员卡等级配置（包括付费会员等级）
        /// <summary>
        /// 获取所有的会员卡等级配置（包括付费会员等级）
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public CardLevelModel GetCardLevelByMallID(long mallID)
        {
            CardLevelModel cardLevelModel = new CardLevelModel();

            #region 获取商场会员卡配置
            var getMemberCardConfigRequest = new Mc.ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallID
            };

            var getMemberCardConfigResponse = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfig(getMemberCardConfigRequest);
            if (getMemberCardConfigResponse.Code == (int)CodeEnum.Success || getMemberCardConfigResponse.Data != null)
            {
                cardLevelModel.MallCardLevelList = getMemberCardConfigResponse.Data;
            }
            #endregion

            //#region 获取付费会员卡配置
            //var getConfigByMallIDRequest = new Mc.MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest()
            //{
            //    MallID = mallID
            //};

            //try
            //{
            //    var getConfigByMallIDResponse = Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallID(getConfigByMallIDRequest);

            //    if (getConfigByMallIDResponse.Code == (int)CodeEnum.Success || getConfigByMallIDResponse.Data != null)
            //    {
            //        cardLevelModel.MemberCardConfig = getConfigByMallIDResponse.Data;
            //    }
            //}
            //catch (Exception e)
            //{
            //    cardLevelModel.MemberCardConfig = new Mc.MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDModel();
            //}
            //#endregion

            return cardLevelModel;
        }
        #endregion
    }
}
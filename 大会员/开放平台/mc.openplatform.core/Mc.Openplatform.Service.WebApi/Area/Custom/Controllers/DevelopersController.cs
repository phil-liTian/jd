using Mc.OpenPlatform.Service.ContractModel;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.Identity;
using Mc.OpenPlatform.Service.Identity;
using System.Threading.Tasks;
using System.Web.Http;
using Microsoft.AspNetCore.Mvc;
using Mc.OpenPlatform.Service.WebApi.Controllers;
using Mc.OpenPlatform.MP.ContractModel.DTO.Basic;
using Mc.OpenPlatform.MP.ContractModel;
using Mc.OpenPlatform.Entity;
using System.Collections.Generic;
using Mc.OpenPlatform.MP.Service.Basic;
using Mc.OpenPlatform.MP.ContractModel.DTO.ThirdParty;
using Mc.OpenPlatform.MP.Service.ThirdParty;
using System;
using Mc.OpenPlatform.MP.Code;
using Mallcoo.AspNetCore;

namespace Mc.Openplatform.Service.WebApi.Area.Custom.Controllers
{
    [Route("Developers")]
    public class DevelopersController : BaseController
    {
        /// <summary>
        /// 开发者服务
        /// </summary>
        private DeveloperService deveService = new DeveloperService();

        /// <summary>
        /// 第三方商户编号服务
        /// </summary>
        private ThirdPartyShopCodeService tscService = new ThirdPartyShopCodeService();

        /// <summary>
        /// APP服务
        /// </summary>
        private AppService appService = new AppService();


        #region 获取开发者接口

        /// <summary>
        /// 获取开发者接口
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetDeveloperInfoList")]
        public async Task<MPResponse<List<DeveloperInfo>>> GetDeveloperInfoList(GetDeveloperInfoParam param)
        {
            var developerInfoList = await deveService.GetDeveloperInfoPList(param.MallID);
            return developerInfoList;
        }

        #endregion

        #region 修改接口

        /// <summary>
        /// 修改接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateThirdPartyShopCode")]
        public Task<MPResponse> UpdateThirdPartyShopCode(GetThirdPartyShopCodeListParam param)
        {
            param.UpdateID = 1234;
            param.UpdateName = "定制站点";
            param.UpdateTime = DateTime.Now;
            return tscService.UpdateThirdParty(param);
        }

        #endregion


        #region 删除接口

        /// <summary>
        /// 删除接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteThirdPartyShopCode")]
        public Task<MPResponse> DeleteThirdPartyShopCode(GetThirdPartyShopCodeListParam param)
        {
            param.UpdateID = 1234;
            param.UpdateName = "定制站点";
            return tscService.DeleteThirdPartyShopCode(param);
        }
        #endregion
        #region 新增接口

        /// <summary>
        /// 新增接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("AddThirdPartyShopCode")]
        public Task<MPResponse> AddThirdPartyShopCode(GetThirdPartyShopCodeListParam param)
        {
            var entity = new ThirdPartyShopCode();
            entity.CreateID = 1234;
            entity.CreateName = "定制站点";
            entity.CreateTime = DateTime.Now;
            entity.DevID = param.DevID;
            entity.IsInline = param.IsInline == "1" ? true : false;
            entity.MallID = param.MallID;
            entity.ShopID = param.ShopID;
            entity.TPSTID = param.TPSTID;
            entity.ThirdPartyCode = param.ThirdPartyCode;

            return tscService.AddThirdPartyShopCode(entity);
        }

        #endregion

        #region 判断是否存在

        /// <summary>
        /// 新增接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetListExist")]
        public async Task<MPResponse<List<GetThirdPartyShopCodeListModel>>> GetListExist(GetThirdPartyShopCodeListParam param)
        {
            var result = new MPResponse<List<GetThirdPartyShopCodeListModel>>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();
            var data = await tscService.GetListExist(param);
            result.Data = data;
            return result;
        }

        #endregion

        #region 会员通相关接口
        /// <summary>
        /// 新增会员通的应用
        /// </summary>
        /// <param name="Name"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("AddApp")]
        public async Task<MPResponse<GetAppByAPPIDModel>> AddApp(string Name)
        {
            var param = new AddAppParam
            {
                Name = Name,
                DevID = long.Parse(ConfigurationManager.AppSettings["HuiYuanTong_Developer_ID"]),
                OrgType = 3,
                MallName = "",
                Logo = "",
                ProjectID = 0,
                MallGroupID = 0,
                MallGroupName = "",
                MallIDList = null,
                IsBaseType = true,
                AppTypeID = long.Parse(ConfigurationManager.AppSettings["HuiYuanTong_AppType_ID"]),
                Desc = Name,
                IsPerpetual = true,
                BeginTime = DateTime.Now,
                EndTime = DateTime.Now,
                ScopeList = null,
                PutInfoList = null
            };

            // 假设appService是AppService的一个实例，已经通过依赖注入或其他方式初始化
             var res = await appService.AddApp_HuiYuanTong(param);

            var param2 = new GetAppByAPPIDParam
            {
                APPID = res.Message
            };
            return await appService.GetAppByAPPID(param2);
        }


        /// <summary>
        /// 编辑app的Name
        /// </summary>
        /// <param name="Name"></param>
        /// <param name="Appid"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("EditApp")]
        public async Task<MPResponse> EditApp(string Name,string Appid)
        {
            MPResponse res = new MPResponse();
            
            if (string.IsNullOrEmpty(Name))
            {
                res.Code = MPCode.Fail;
                res.Message = "Name不能为空";
            }

            res = await appService.UpdateAppName(Appid, Name, 0, "huiyuantong");

            return res;
        }

        #endregion
    }
}

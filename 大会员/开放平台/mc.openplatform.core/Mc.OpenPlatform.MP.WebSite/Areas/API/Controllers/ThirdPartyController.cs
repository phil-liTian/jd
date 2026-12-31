using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.ThirdParty;
using Mc.OpenPlatform.MP.Code;
using Mc.OpenPlatform.MP.ContractModel;
using Mc.OpenPlatform.MP.ContractModel.DTO.Basic;
using Mc.OpenPlatform.MP.ContractModel.DTO.ThirdParty;
using Mc.OpenPlatform.MP.Service.Basic;
using Mc.OpenPlatform.MP.Service.Shared;
using Mc.OpenPlatform.MP.Service.ThirdParty;
using Mc.OpenPlatform.MP.WebSite.Core;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.MP.WebSite.Areas.API.Controllers
{
    public class ThirdPartyController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 第三方商户编号服务
        /// </summary>
        private ThirdPartyShopCodeService tscService = new ThirdPartyShopCodeService();

        /// <summary>
        /// 开发者服务
        /// </summary>
        private DeveloperService deveService = new DeveloperService();

        /// <summary>
        /// 第三方系统类型服务
        /// </summary>
        private ThirdPartySysTypeService tpsysService = new ThirdPartySysTypeService();

        /// <summary>
        /// 标准版公共查询服务
        /// </summary>
        private SPService spService = new SPService();

        /// <summary>
        /// 应用服务
        /// </summary>
        private AppService appService = new AppService();

        /// <summary>
        /// 文件存储根目录
        /// </summary>
        private string path = "upload";

        #endregion

        #region 后台分页查询 

        /// <summary>
        /// 开发者信息后台分页查询接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse<List<GetThirdPartyShopCodeListModel>>> GetThirdPartyShopCodePageList_MP(GetThirdPartyShopCodeListParam param)
        {
            // 列表查询用 McShopID，避免请求中的 ShopID 触发鉴权 Filter 对冻结/删除商户的拦截
            if (param != null && param.McShopID > 0 && param.ShopID <= 0)
            {
                param.ShopID = param.McShopID;
            }
            var result = await tscService.GetPageList_MP(param);
            result.Page = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, result.Count, "Index.PageSelect({0})");
            return result;
        }
        #endregion

        #region 新增接口

        /// <summary>
        /// 新增接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse> AddThirdPartyShopCode(GetThirdPartyShopCodeListParam param)
        {
            var entity = new ThirdPartyShopCode();
            entity.CreateID = Identity.CMSUser.ID;
            entity.CreateName = Identity.CMSUser.Name;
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

        #region 修改接口

        /// <summary>
        /// 修改接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse> UpdateThirdPartyShopCode(GetThirdPartyShopCodeListParam param)
        {
            param.UpdateID = Identity.CMSUser.ID;
            param.UpdateName = Identity.CMSUser.Name;
            param.UpdateTime = DateTime.Now;
            return tscService.UpdateThirdPartyShopCode(param);
        }

        #endregion

        #region 批量修改接口

        /// <summary>
        /// 修改接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse> UpdateAllThirdPartyShopCode(GetThirdPartyShopCodeListParam param)
        {
            param.UpdateID = Identity.CMSUser.ID;
            param.UpdateName = Identity.CMSUser.Name;
            param.UpdateTime = DateTime.Now;
            return tscService.UpdateAllThirdPartyShopCode(param);
        }

        #endregion

        #region 删除接口

        /// <summary>
        /// 删除接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse> DeleteThirdPartyShopCode(GetThirdPartyShopCodeListParam param)
        {
            param.UpdateID = Identity.CMSUser.ID;
            param.UpdateName = Identity.CMSUser.Name;
            return tscService.DeleteThirdPartyShopCode(param);
        }
        #endregion

        #region 批量删除接口

        /// <summary>
        /// 批量删除接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse> DeleteAllThirdPartyShopCode(GetThirdPartyShopCodeListParam param)
        {
            if (param != null && param.McShopID > 0 && param.ShopID <= 0)
            {
                param.ShopID = param.McShopID;
            }
            param.UpdateID = Identity.CMSUser.ID;
            param.UpdateName = Identity.CMSUser.Name;
            return tscService.DeleteAllThirdPartyShopCode(param);
        }

        #endregion

        #region 获取开发者接口

        /// <summary>
        /// 获取开发者接口
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse<List<DeveloperInfo>>> GetDeveloperInfoList(GetDeveloperInfoParam param)
        {
            var developerInfoList = await deveService.GetDeveloperInfoPList(param.MallID);
            return developerInfoList;
        }

        #endregion

        #region 获取第三方系统类型接口

        /// <summary>
        /// 获取第三方系统类型接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse<List<ThirdPartySysType>>> GetThirdPartySysType()
        {
            var thirdPartySysTypeList = await tpsysService.GetThirdPartySysTypeAll();

            return thirdPartySysTypeList;
        }

        #endregion
    }
}

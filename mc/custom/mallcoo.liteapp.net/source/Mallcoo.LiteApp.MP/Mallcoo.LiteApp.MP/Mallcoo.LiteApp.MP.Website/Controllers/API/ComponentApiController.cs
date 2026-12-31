using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Models;
using Mallcoo.LiteApp.MP.Models.Params.Component;
using Mallcoo.LiteApp.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers.API
{
    /// <summary>
    /// 后台提供的组件相关平台
    /// 小程序提供通用组件相关接口，相关接口都不依赖用户身份
    /// 里面数据尽量不涉及敏感信息
    /// </summary>
    //[CrossDomainApi]
    public class ComponentApiController : BasicApiController
    {
        private ComponentService componentService = new ComponentService();

        /// <summary>
        /// 得到通用码平台相关数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<ComponentBasicDataModel>> GetBusinessMiniAppData(ComponentBasicDataParams request)
        {
            ResponseModel<ComponentBasicDataModel> result = new ResponseModel<ComponentBasicDataModel>()
            {
                Code = 1,
                Data = new ComponentBasicDataModel()
                {
                    Business = new List<ComponentBasicDataBusinessEntity>(),
                    SelectedEnvironment = 1
                }
            };
            var config = await componentService.GetBusinessMiniAppData(request.MallId, request.CommonCodeBussiness);

            //获取枚举的数据
            var array = System.Enum.GetValues(typeof(CommonCodeBussiness)).Cast<CommonCodeBussiness>();
            result.Data.Business = array.Select(business => new ComponentBasicDataBusinessEntity()
            {
                BusinessKey = (int)business,
                BusinessValue = business.GetDesc()
            }).ToList();

            if (config != null)
            {
                result.Data.SelectedMiniId = config.MiniId;
                result.Data.SelectedEnvironment = (int)config.UseEnvironmentType;
            }
            return result;
        }


        /// <summary>
        /// 保存通用码平台数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SaveBusinessMiniAppData(SaveBusinessMiniAppDataParams request)
        {
            if (request.UseEnvironmentType == UseEnvironmentType.None)
            {
                throw new Exception("使用环境必填！");
            }

            BusinessMiniApp businessMiniApp = new BusinessMiniApp()
            {
                MiniId = request.MiniId,
                CommonCodeBussiness = request.CommonCodeBussiness,
                UseEnvironmentType = request.UseEnvironmentType,
                MallId = request.MallId,
                Updator = Identity.CMSUser.Name
            };
            await componentService.SaveBusinessMiniAppData(businessMiniApp);
            return new ResponseModel()
            {
                Code = 1
            };
        }

        /// <summary>
        /// 保存通用码平台数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SaveBusinessMiniAppDataList(SaveBusinessMiniAppDataListParams request)
        {
            if (request.UseEnvironmentType == UseEnvironmentType.None)
            {
                throw new Exception("使用环境必填！");
            }
            foreach (var mallId in request.MallIdList)
            {
                BusinessMiniApp businessMiniApp = new BusinessMiniApp()
                {
                    MiniId = request.MiniId,
                    CommonCodeBussiness = request.CommonCodeBussiness,
                    UseEnvironmentType = request.UseEnvironmentType,
                    MallId = mallId,
                    Updator = Identity.CMSUser.Name
                };
                await componentService.SaveBusinessMiniAppData(businessMiniApp);
            }
            return new ResponseModel()
            {
                Code = 1
            };
        }
    }
}
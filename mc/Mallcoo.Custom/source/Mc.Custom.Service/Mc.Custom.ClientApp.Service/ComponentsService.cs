using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.Coupon;
using Mc.Custom.ClientApp.Repository.Survey;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons;
using Mc.Custom.ClientApp.Service.ContractModel.FYZHLS;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.TGL;
using Mc.Custom.Entity.CommonModel;
using Mc.Custom.Entity.Survey;
using Mc.Custom.Entity.TGL;
using Mc.Custom.Enum.Common;
using Mc.Custom.Enum.Coupon;
using Mc.Custom.Util;
using Mc.MallCardHelper;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class ComponentsService : BaseBusiness
    {
        private static MLong_CustomRepostory<ComponentsConfig> componentsConfigRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<ComponentsConfig>>();


        #region 获取组件内容

        /// <summary>
        /// 获取组件内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<FYZHLSComponentsConfigModel>>> GetComponentsConfig(FYZHLSComponentsConfigRequest request)
        {
            var response = new ResponseModel<List<FYZHLSComponentsConfigModel>>();

            
            var filter = MLong_CustomRepostory<ComponentsConfig>.Filter.Where(o => o.MallID == request.MallID && !o.IsDel);
            if (request.Type == 1)
            {
                filter = MLong_CustomRepostory<ComponentsConfig>.Filter.And(filter, MLong_CustomRepostory<ComponentsConfig>.Filter.Where(o => o.ModelType == ComponentsModelType.BannerModelType));
            }
            if (request.Type == 2)
            {
                filter = MLong_CustomRepostory<ComponentsConfig>.Filter.And(filter, MLong_CustomRepostory<ComponentsConfig>.Filter.Where(o => o.ModelType == ComponentsModelType.LeftImageModelType || o.ModelType == ComponentsModelType.RightImageModelType));
            }
            var sort = MLong_CustomRepostory<ComponentsConfig>.Sort.Ascending(x => x.ModelType);

            var homeConfig = await componentsConfigRepostory.GetListAsync(filter, null, sort);

            if (homeConfig == null || homeConfig.Count <= 0)
            {
                response.Code = 0;
                response.Message = "未找到相关配置";
                return response;
            }

            var data = Mc.Util.ModelConverter.ConvertObject<List<ComponentsConfig>, List<FYZHLSComponentsConfigModel>>(homeConfig);
            response.Data = data;
            response.Code = 1;
            return response;
        }
        #endregion


    }
}

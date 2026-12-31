using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Content.Service.Code;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Repository.CDGHTD;
using Mc.Custom.ClientApp.Repository.FYZHLS;
using Mc.Custom.ClientApp.Repository.HJ;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.CDGHTD;
using Mc.Custom.ClientApp.Service.ContractModel.FYZHLS;
using Mc.Custom.ClientApp.Service.ContractModel.HJ;
using Mc.Custom.Entity.CDGHTD;
using Mc.Custom.Entity.HJ;
using Mc.Custom.Enum.CDGHTD;
using Mc.Mall.Enum;
using Mc.MallCardHelper;
using Mc.OpenPlatform.ClientApp.Code;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{

    public class HJController : BaseApiController
    {
        private static HJComponentsCustomRepo _ComponentRepo => RepositoryContainer.Resolve<HJComponentsCustomRepo>();

        /// <summary>
        /// 获取组件配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.ClientUser.Service.ContractModel.ResponseModel<HJComponentsConfigModel>> GetComponentsConfig(BaseMallIdRequest request)
        {
            if (request == null || request.Mallid == 0)
            {
                return new ClientUser.Service.ContractModel.ResponseModel<HJComponentsConfigModel>
                {
                    Code = 0,
                    Message = "参数异常"
                };
            }
            var entity = await _ComponentRepo.GetAsync(d => d.MallID == request.Mallid);
            var model = new HJComponentsConfigModel
            {
                WeekGoodChoiceList = entity.WeekGoodChoiceList,
                MemberActivityList = entity.MemberActivityList,
            };
            model.ID = entity.ID;
            model.MallId = entity.MallID;
            model.HJServiceList = new List<ContentModel> {entity.HJServiceModule1,entity.HJServiceModule2,
                entity.HJServiceModule3,entity.HJServiceModule4,entity.HJServiceModule5,entity.HJServiceModule6};
            return new Mc.ClientUser.Service.ContractModel.ResponseModel<HJComponentsConfigModel> { Code = (int)ClientCode.Success, Data = model };
        }
    }
}

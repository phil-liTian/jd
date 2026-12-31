using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.HLHA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class HLHAcontroller : BaseApiController
    {
        private HLHAService service => new HLHAService();

        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> OpenMallCard(OpenMallCardRequest request)
        {
            request.UID = UID;
            return await service.OpenMallCard(request);
        }

        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> OpenUserCheck(dynamic request)
        {
            return await service.OpenUserCheckPwd(request);
        }


        /// <summary>
        /// 车位查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<List<ParkingLotModel>>> ParkingLotList(BaseMallIdRequest request)
        {
            return await service.ParkingLotList(request);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.AppStore.ClientApp.Service;
using Mc.AppStore.ClientApp.Service.ContractModel;
using Mc.AppStore.Entity;

namespace Mc.AppStore.ClientApp.API.HostCore.Controllers
{
	public class ContactInfoController : BaseApiController
	{

        /// <summary>
        /// 新增联系人
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<bool>> AddContactInfo(ContactInfoRequest request)
        {
            return await ContactInfoService.AddContactInfo(request);

        }
    }
}

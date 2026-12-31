using Mc.Custom.ClientApp.Service;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class DLYYController : BaseApiController
    {
        [HttpPost]
        public async Task<Service.ContractModel.DLYY.DLYYCouponListReponse> GetCouponList(Service.ContractModel.DLYY.DLYYCouponListRequest request)
        {
            
            CouponService couponService = new CouponService();
            return await couponService.GetDLYYCouponList(request);
            //return new Service.ContractModel.DLYY.DLYYCouponListReponse()
            //{
            //    Data = JsonConvert.DeserializeObject<Service.ContractModel.DLYY.DLYYCouponModel>("{\"errCode\":1,\"errMsg\":\"OK\",\"data\":[{\"cardCode\":\"1805092024057D1\",\"amount\":\"100.0\",\"balance\":\"53.299999999999997\",\"startTime\":\"2018-05-09\",\"endTime\":\"2018-05-25\",\"type\":\"A\",\"userType\":\"重复使用\"}]}")
            //};
        }
    }
}


using Mc.ClientUser.Cache;
using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;


namespace Mc.ClientUser.API.HostCore.Controllers
{
    public class TestController : BaseApiController
    {
        private readonly UserTokenCache userTokenCache;

        public TestController(UserTokenCache userTokenCache)
        {
            this.userTokenCache = userTokenCache;
        }

        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }

        [HttpGet]
        public string Test2()
        {
            Mc.ClientUser.Service.ContractModel.RequestModel req = new Service.ContractModel.RequestModel();
            var res = Mc.ClientUser.Service.Client.APIClient.GetInstance.Test2(req);
            return res.Message;
        }

        [HttpPost]
        public async Task<Mc.CacheEntity.UserToken_CE> UserT2(string token, long? pt)
        {
            Mc.CacheEntity.UserToken_CE authToken = await userTokenCache.GetAsync(token);
            return authToken;
        }

        [HttpGet]
        public async Task<string> GetCache(long mallid)
        {
            var cache = await Mc.Common.Cache.CommonCache.Instance.GetAsync(mallid, Common.Cache.CommonCache.CommonCacheEnum.IsRegVerifiCode);
            if (cache != null)
            {
                return cache;
            }
            return "0";
        }

        [HttpPost]
        public async Task<CheckInResponse> Test_ClientIP([FromBody]CheckInRequest request)
        {
            CheckInResponse res = new CheckInResponse();
            res.Data = new CheckInCModel();
            request.UID = 19606815;//1265863;
            request.MallID = 10431;
            request.Ip = base.IP;
            //request.City = HttpContext.Current.Request.UserHostAddress;
            //request.Message = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CheckInAsync(request);
            return res;
        }

        [HttpPost]
        public async Task<CheckInResponse> Checkin_fl_1100([FromBody]CheckInRequest request)
        {
            CheckInResponse res = new CheckInResponse();
            res.Data = new CheckInCModel();

            request.UID = 20051246;
            request.MallID = 10431;

            res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CheckInAsync(request);
            return res;
        }

        [HttpPost]
        public async Task<CheckInResponse> Checkin_fl([FromBody]CheckInRequest request)
        {
            CheckInResponse res = new CheckInResponse();
            res.Data = new CheckInCModel();

            request.UID = 19606815;
            request.MallID = 10431;

            res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CheckInAsync(request);
            return res;
        }

        [HttpPost]
        public async Task<CheckInResponse> Checkin_ffl([FromBody]CheckInRequest request)
        {
            CheckInResponse res = new CheckInResponse();
            res.Data = new CheckInCModel();

            request.UID = 19605097;
            request.MallID = 10431;

            res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CheckInAsync(request);
            return res;
        }

        [HttpPost]
        public async Task<CheckInResponse> Checkin_jf([FromBody]CheckInRequest request)
        {
            CheckInResponse res = new CheckInResponse();
            res.Data = new CheckInCModel();

            request.UID = 22123795;
            request.MallID = 10431;

            res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CheckInAsync(request);
            return res;
        }

        [HttpPost]
        public async Task<CheckInResponse> Checkin_czs([FromBody]CheckInRequest request)
        {
            CheckInResponse res = new CheckInResponse();
            res.Data = new CheckInCModel();

            request.UID = 45286306;
            request.MallID = 10431;

            res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CheckInAsync(request);
            return res;
        }
    }
}

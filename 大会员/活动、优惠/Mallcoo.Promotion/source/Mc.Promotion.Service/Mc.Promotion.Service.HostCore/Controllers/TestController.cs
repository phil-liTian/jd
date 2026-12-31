using Mc.Promotion.Code;
using Mc.Promotion.Entity;
using Mc.Promotion.Service;
using Mc.Promotion.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Promotion.Service.HostCore.Controllers
{
    public class TestController : BaseController
    {
        private static TestService testService = new TestService();
        /// <summary>
        /// Test
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string F5()
        {
            return "OK";
        }

        /// <summary>
        /// Invoke
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }

        ///// <summary>
        ///// 获取Test数据测试
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<TestResponse> GetTest([FromBody]TestRequest request)
        //{
        //    TestResponse response = null;
        //    if (request == null || request.ID <= 0)
        //    {
        //        response = new TestResponse();
        //        response.Code = CodeEnum.ParamsError.GetValue();
        //        response.Message = CodeEnum.ParamsError.GetDesc();
        //        return response;
        //    }
        //    response = await testService.GetTest(request);
        //    return response;
        //}

        ///// <summary>
        ///// 保存Test数据测试
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<ResponseModel> SetTest([FromBody]TestRequest request)
        //{
        //    ResponseModel response = new ResponseModel();
        //    if (request == null || string.IsNullOrWhiteSpace(request.Name))
        //    {
        //        response.Code = CodeEnum.ParamsError.GetValue();
        //        response.Message = CodeEnum.ParamsError.GetDesc();
        //        return response;
        //    }
        //    await testService.InsertTest(request);
        //    return response;
        //}
    }
}

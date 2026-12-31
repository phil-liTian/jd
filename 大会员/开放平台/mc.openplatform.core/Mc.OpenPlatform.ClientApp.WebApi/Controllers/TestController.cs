using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.OpenPlatform.ClientApp.ContractModel.Test;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.Code;
using Microsoft.AspNetCore.Authorization;

namespace Mc.OpenPlatform.ClientApp.WebApi.Controllers
{
    [Route("Test")]

    public class TestController:Controller
    {
        [HttpGet]
        [HttpPost]
        [Route("Invoke")]
        [AllowAnonymous]
        public string Invoke()
        {
            return "OK";
        }

        [HttpGet]
        [HttpPost]
        public Task<APIResponse<string>> ATest()
        {
            var result = new APIResponse<string>();
            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();
            result.Data = "OK";

            return Task.FromResult(result);
        }

        #region 解析

        /// <summary>
        /// 解析
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<APIResponse<TestModel>> Analysis([FromBody]TestParam param)
        {
            var model = new APIResponse<TestModel>();
            model.Code = (int)ClientCode.Success;
            model.Message = ClientCode.Success.Description();
            model.Data = new TestModel() { Info = string.Format("姓名：{0}，性别：{1}，年龄：{2}，职业：{3}", param.name, (param.sex > 0 ? "男" : "女"), param.age, param.job) };

            return Task.FromResult(model);
        }

        #endregion

        #region 解析

        /// <summary>
        /// 解析
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<APIResponse<TestModel>> Analysis2(TestParam param)
        {
            var model = new APIResponse<TestModel>();
            model.Code = (int)ClientCode.Success;
            model.Message = ClientCode.Success.Description();
            model.Data = new TestModel() { Info = string.Format("姓名：{0}，性别：{1}，年龄：{2}，职业：{3}", param.name, (param.sex > 0 ? "男" : "女"), param.age, param.job) };

            return Task.FromResult(model);
        }

        #endregion
    }
}

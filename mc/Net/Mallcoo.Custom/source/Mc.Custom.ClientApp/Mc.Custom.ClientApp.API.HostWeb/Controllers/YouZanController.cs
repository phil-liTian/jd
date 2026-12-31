using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.YouZan;
using Mc.Custom.Entity;
using Mc.Custom.Util;
using Mc.Mall.Code;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class YouZanController : BaseApiController
    {
        static SecretRepo secretRepo = RepositoryContainer.Resolve<SecretRepo>();
        static readonly string YouZanLogInOut = System.Configuration.ConfigurationManager.AppSettings["YouZanLogInOut"];
        #region 有赞
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<LogInModel>> Login(LogInOutRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<LogInModel>();

            var secret = await secretRepo.GetAsync(m => m.MallID == request.MallID);
            if (secret == null)
            {
                res.Code = 0;
                res.Message = "未找到该商场的有赞client_id和client_secret";
                return res;
            }

            var login_res = await Task.Factory.StartNew(() =>
                Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = 900,
                    Method = "LoginOrRegister",
                    Args = new List<string> { secret.Client_id, request.UID.ToString() }
                })).ConfigureAwait(false);
            if (login_res.Code != 1)
            {
                res.Code = 0;
                res.Message = login_res.Message;
                return res;
            }
            var resMde = JsonConvert.DeserializeAnonymousType(login_res.Data, new { cookie_key = "", cookie_value = "", yz_open_id = "" });
            res.Data = new LogInModel { access_token = "", cookie_key = resMde.cookie_key, cookie_value = resMde.cookie_value };
            return res;
        }

        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> Logout(LogInOutRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel() { Code = 1 };

            var secret = await secretRepo.GetAsync(m => m.MallID == request.MallID);
            if (secret == null)
            {
                res.Code = 0;
                res.Message = "未找到该商场的有赞client_id和client_secret";
                return res;
            }

            var login_out_res = await Task.Factory.StartNew(() =>
                Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = 900,
                    Method = "LoginOut",
                    Args = new List<string> { secret.Client_id, request.UID.ToString() }
                })).ConfigureAwait(false);
            if (login_out_res.Code != 1)
            {
                res.Code = 0;
                res.Message = login_out_res.Message;
                return res;
            }
            return res;

        }

        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> AddSecret(SecretRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel() { Code = 1 };
            if (request == null)
            {
                res.Code = 0;
                res.Message = "参数错误";
                return res;
            }
            var secret = await secretRepo.GetAsync(m => m.MallID == request.MallID);
            if (secret == null)
            {
                // 新增
                await secretRepo.InsertAsync(new Entity.YouZan.YouZanSecret { Client_id = request.Client_Id, Client_secret = request.Client_Secret, MallID = request.MallID });
            }
            else
            {
                // 更新
                secret.Client_secret = request.Client_Secret;
                secret.Client_id = request.Client_Id;
                if (!string.IsNullOrEmpty(request.ShopID))
                {
                    secret.Shop_id = request.ShopID;
                }
                await secretRepo.UpdateOneAsync(e => e.ID == secret.ID, secret);
            }
            return res;
        }


        /// <summary>
        /// 获取商场参数配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<YZConfigModel>> YZConfig(CommonRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<YZConfigModel>() { Code = 1 };
            if (request == null)
            {
                res.Code = 0;
                res.Message = "参数错误";
                return res;
            }
            var secret = await secretRepo.GetAsync(m => m.MallID == request.MallID);
            if (secret == null)
            {
                res.Code = 0;
                res.Message = "暂无有赞商户配置信息";
                return res;
            }
            res.Data = new YZConfigModel
            {
                ClientId = secret.Client_id
            };
            return res;
        }
        #endregion
    }
}

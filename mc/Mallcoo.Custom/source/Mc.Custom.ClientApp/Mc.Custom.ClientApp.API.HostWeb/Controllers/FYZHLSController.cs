using Mc.Content.Service.Code;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Repository.FYZHLS;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.FYZHLS;
using Mc.MallCardHelper;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 【复豫智慧零售】
    /// </summary>
    public class FYZHLSController : BaseApiController
    {
        private static FYZHLSMedalRepo _FYZHLSMedalRepo => RepositoryContainer.Resolve<FYZHLSMedalRepo>();
        /// <summary>
        /// 个人中心头部定制勋章展示及勋章配置后端 / 【MP后台+API 接口】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<FYZHLSMedalResponse> GetMedals(FYZHLSMedalRequest request)
        {
            // var isgroup = request.ISRealBonus ? "1" : "0";
            var medals = await _FYZHLSMedalRepo.GetListAsync(d => d.MallID == request.MallID && d.Status != Enum.Common.Status.Delete);
            if (medals == null || medals.Count == 0)
                return new FYZHLSMedalResponse { Code = (int)CodeEnum.Fail, Message = "do not config medal" };
            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(1, "GetUserTags", new List<string> { request.MallID.ToString(), UID.ToString(), "0" })).ConfigureAwait(false);
            if (member.m != 1 || !member.d.IsSuccess)
            {
                var message = member._e;
                if (member.d != null)
                {
                    message = !string.IsNullOrWhiteSpace(member._e) ? member._e : member.d.ExceptionMessage;
                }
                return new FYZHLSMedalResponse { Code = (int)CodeEnum.Error, Message = message };
            }
            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<FYZHLSUserTag>(member.d.Response);
            if (bindResObj.status == 1)
            {
                var tags = bindResObj.tags;
                var tagNames = tags.Select(t => t.tag_name);
                var brights = medals.Where(m => tagNames.Contains(m.Tag.Name)).OrderByDescending(d => d.Rank);
                var greys = medals.Except(brights).OrderByDescending(d => d.Rank);
                var list = new List<FYZHLSMedalModel>();
                list.AddRange(brights.Select(d => new FYZHLSMedalModel
                {
                    ID = d.ID,
                    Name = d.Tag.Name,
                    ImageUrl = d.BrightImageUrl
                }).ToList());
                list.AddRange(greys.Select(d => new FYZHLSMedalModel
                {
                    ID = d.ID,
                    Name = d.Tag.Name,
                    ImageUrl = d.GreyImageUrl
                }).ToList());
                return new FYZHLSMedalResponse { Code = 1, Data = list, Message = bindResObj.msg };
            }
            var models = medals.OrderByDescending(r => r.Rank).Select(d => new FYZHLSMedalModel
            {
                ID = d.ID,
                Name = d.Tag.Name,
                ImageUrl = d.GreyImageUrl
            }).ToList();
            return new FYZHLSMedalResponse { Code = 1, Data = models, Message = bindResObj.msg };
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<FYZHLSMedalDetailResponse> GetMedalByID(FYZHLSMedalRequest request)
        {

            var result = await _FYZHLSMedalRepo.GetAsync(d => d.ID == request.ID);
            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(1, "GetUserTags", new List<string> { request.MallID.ToString(), UID.ToString(), "0" })).ConfigureAwait(false);
            if (member.m != 1 || !member.d.IsSuccess)
            {
                var message = member._e;
                if (member.d != null)
                {
                    message = !string.IsNullOrWhiteSpace(member._e) ? member._e : member.d.ExceptionMessage;
                }
                return new FYZHLSMedalDetailResponse { Code = (int)CodeEnum.Error, Message = message };
            }
            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<FYZHLSUserTag>(member.d.Response);
            var model = new FYZHLSMedalModel();
            model.Name = result.Tag.Name;
            model.ID = result.ID;
            model.Content = result.Content;
            if (bindResObj.status == 1)
            {
                var tags = bindResObj.tags;
                var tagNames = tags.Select(t => t.tag_name);
                var flag = tagNames.Any(t => t == result.Tag.Name);
                if (flag)
                    model.ImageUrl = result.BrightImageUrl;
                else
                    model.ImageUrl = result.GreyImageUrl;
                return new FYZHLSMedalDetailResponse { Code = (int)CodeEnum.Success, Data = model };
            }
            else if (bindResObj.status == 2)
            {
                model.ImageUrl = result.GreyImageUrl;
                return new FYZHLSMedalDetailResponse { Code = (int)CodeEnum.Success, Data = model };
            }
            return new FYZHLSMedalDetailResponse { Code = bindResObj.status, Message = bindResObj.msg };
        }


    }
}

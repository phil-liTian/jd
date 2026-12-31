using Mc.Custom.ClientApp.Service.ContractModel.BFC;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Mc.Mall.Code;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Home;
using Mc.Custom.ClientApp.Repository.Home;
using MongoDB.Repository;
using Mc.Custom.Entity.DYC;
using Mc.Custom.Enum.DYC;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 朝北小程序定制首页相关接口
    /// </summary>
    public class HomeService
    {
        #region 初始化
        public static InterestTagRepo interestTagRepo => RepositoryContainer.Resolve<InterestTagRepo>();


        private static ModuleConfigRepo moduleConfigRepo =>
                 RepositoryContainer.Resolve<ModuleConfigRepo>();

        private static ModuleContentRepo moduleContentRepo =>
           RepositoryContainer.Resolve<ModuleContentRepo>();

        #endregion
        #region 兴趣标签相关
        public static async Task<InterestTagResponse> GetInterestTag(TagRequest request)
        {
            var response = new InterestTagResponse();
            var tags = await interestTagRepo.GetInterestTag(request.MallID);
            if (tags != null)
            {
                var tagData = Mc.Util.ModelConverter.ConvertObject<InterestTag, InterestTagModel>(tags);
                response.Data = tagData;
                response.Code = 1;
                return response;
            }
            response.Code = 0;
            response.Message = "暂无数据";
            return response;
        }
        /// <summary>
        ///获取个人标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<InterestTagResponse> GetPersonalTag(TagRequest request)
        {
            var response = new InterestTagResponse();
            var tags = await interestTagRepo.GetInterestTag(request.MallID, request.UID);
            if (tags != null)
            {
                var tagData = Mc.Util.ModelConverter.ConvertObject<InterestTag, InterestTagModel>(tags);
                response.Data = tagData;
                response.Code = 1;
                return response;
            }
            response.Code = 1;
            response.Data = new InterestTagModel() { };
            return response;
        }
        /// <summary>
        /// 保存兴趣标签
        /// </summary>
        public static async Task<ResponseModel> SavePersonalTag(SaveTagRequest request)
        {
            var tag = new InterestTag()
            {
                MallID= request.MallID,
                UID=request.UID,
                TagList= Mc.Util.ModelConverter.ConvertObject< List <Mc.Custom.ClientApp.Service.ContractModel.Home.TagModel> ,List <Mc.Custom.Entity.DYC.TagModel> >(request.TagList),
                CreatorID=request.UID,
                CreateTime=DateTime.Now,
            };
            await interestTagRepo.InsertTag(tag);
            #region 给会员打标签
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID,
            });
            if (cardRes.Code == 1)
            {

                var addMemberRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.AddMemberTagAsync(new ClientUser.Service.ContractModel.AddMemberTagRequest
                {
                    MallID = request.MallID,
                    Mobile = cardRes.Data.Mobile,
                    MemberTagIDList = request.TagList.Select(x => Int64.Parse(x.ID)).ToList()
                });
                if (addMemberRes.Code!=1) {
                    return new ResponseModel { Code = addMemberRes.Code, Message = addMemberRes.Message };
                }
            }
            else {
                return new ResponseModel { Code = cardRes.Code,Message=cardRes.Message };
            }
            #endregion
            return new ResponseModel {Code=1};

        }
        #endregion
        /// <summary>
        /// 根据兴趣标签获取数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<HomeControlResponse> GetContentListByTag(HomeControlRequest request)
        {
            var Tags = new List<string>();
            if (request.UID>0)
            {
                var memberBI = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam() { MallID = 1, Method = "GetUserTags", Args = new List<string> { request.MallID.ToString(), request.UID.ToString(), false.ToString() } })).ConfigureAwait(false);
                if (memberBI.Code == 1 && memberBI.Data.IsSuccess)
                {
                    var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<UserTagModel>(memberBI.Data.Response);

                    if (bindResObj.status == 1)
                    {
                        Tags.AddRange(bindResObj.tags.Select(x => x.tag_name).ToList());
                    }
                }
                var memberRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberTagByUserIDAsync(new ClientUser.Service.ContractModel.GetMemberTagByUserIDRequest
                {
                    MallID = request.MallID,
                    UserID = request.UID,
                });
                if (memberRes.Code==1) {
                    Tags.AddRange(memberRes.Data.MemberTagList.Select(x => x.ID.ToString()).ToList());
                }
            }
            if (Tags.Count <= 0)
            {
                Tags = request.TagList == null ? new List<string>() : request.TagList.Select(x => x.ID).ToList();
            }
            else
            {
                var requestTag = request.TagList == null ? new List<string>() : request.TagList.Select(x => x.ID).ToList();
                Tags.AddRange(requestTag);
            }
            var response = new HomeControlResponse();
            //var UserTags = request.TagList.Select(x => x.ID).ToList();
            var moduleConfig = await moduleConfigRepo.GetModuleConfigByMode(request.MallID, request.Mode);//获取分类
            if (moduleConfig == null)
            {
                response.Code = 0;
                response.Message = "暂无数据";
                return response;
            }
            var result= new ModuleModel()
            {
                DisplayMode = moduleConfig.DisplayMode,
                TitleDesc = moduleConfig.TitleDesc,
                MoreUrl = moduleConfig.MoreUrl
            };
            var data = new List<ModuleContent>();
            if (request.Mode == DisplayMode.one)//第一种模式不存在分页不存在喜好
            {
                data = await moduleContentRepo.GetContentList(request.MallID, null, cID: moduleConfig.ID);
            }
            else {
                data = await moduleContentRepo.GetContentList(request.MallID, Tags, 1, 3, moduleConfig.ID);
            }
            if (request.Mode != DisplayMode.one&& data.Count<=0&& Tags.Count>0)//不是模式一，且没有获取到数据且有兴趣标签的情况下
            {
                data = await moduleContentRepo.GetContentList(request.MallID, null, 1, 3, moduleConfig.ID);
            }
            else if (request.Mode == DisplayMode.four && data.Count <= 3 && Tags.Count > 0)
            {
                var allData = await moduleContentRepo.GetContentList(request.MallID, null, 1, 3- data.Count, moduleConfig.ID, data.Select(x=>x.ID).ToList());
                data = data.Concat(allData).ToList();
            }
            result.Contents = Mc.Util.ModelConverter.ConvertObject<List<ModuleContent>, List<ModuleContentModel>>(data);
            response.Data = result;
            response.Code = 1;
            return response;
        }
      
    }
}

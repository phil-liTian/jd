
using Mc.Custom.ClientApp.Repository.Article;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.MallCardHelper;
using Mc.Mall.Code;
using Mallcoo.Core.Util;
using Mc.Custom.Code;
using Mc.Custom.Enum;
using Mc.Tuan.API.ContractModel.Order;
using MongoDB.Repository;
using Mc.Custom.ClientApp.Service.ContractModel.CustomMemberRights;
using EmitMapper;
using Mc.Custom.Entity.Article;

namespace Mc.Custom.ClientApp.Service
{
    public class CustomMemberRightsService
    {
        CustomMemberRightsRepo focusPhotosRepo => RepositoryContainer.Resolve<CustomMemberRightsRepo>();


        /// <summary>
        /// 获取文章
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// 
        public async Task<CustomMemberRightsDetailResponse> GetCustomMemberRightsByID(CustomMemberRightsRequest request)
        {
            var res = new CustomMemberRightsDetailResponse();

            // 数据
            var data = await focusPhotosRepo.GetCustomMemberRightsByID(request.MallID, request.ArticleId);
            if (data == null)
            {
                res.Code = 0;
                res.Message = "服务异常,请重试";
                return res;
            }
            res.Data = ObjectMapperManager.DefaultInstance.GetMapper<CustomMemberRights, CustomMemberRightsModel>().Map(data);
            res.Code = 1;
            res.Message = "";
            return res;
        }

        /// <summary>
        /// 文章列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// 
        public async Task<CustomMemberRightsResponse> GetCustomMemberRights(CustomMemberRightsRequest request)
        {
            var res = new CustomMemberRightsResponse();

            // 数据
            var data = await focusPhotosRepo.GetList(request.MallID,request.CategoryID);
            if (data == null)
            {
                res.Code = 0;
                res.Message = "服务异常,请重试";
                return res;
            }
            res.Data = ObjectMapperManager.DefaultInstance.GetMapper<List<CustomMemberRights>, List<CustomMemberRightsModel>>().Map(data);
            res.Code = 1;
            res.Message = "";
            return res;
        }

        /// <summary>
        /// 文章列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// 
        public async Task<CustomMemberRightsResponse> GetCustomMemberRightsBySubID(CustomMemberRightsRequest request)
        {
            var res = new CustomMemberRightsResponse();

            // 数据
            var data = await focusPhotosRepo.GetListBySubCID(request.MallID, request.CategoryID, request.SubID);
            if (data == null)
            {
                res.Code = 0;
                res.Message = "服务异常,请重试";
                return res;
            }
            res.Data = ObjectMapperManager.DefaultInstance.GetMapper<List<CustomMemberRights>, List<CustomMemberRightsModel>>().Map(data);
            res.Code = 1;
            res.Message = "";
            return res;
        }
    }
}

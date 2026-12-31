using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using Mc.Mall.Service.ContractModel.News;

namespace Mc.Mall.Service.News
{
    /// <summary>
    /// 公告
    /// </summary>
    public class NewsService
    {
        #region 仓储
        private static NewsRepo newsRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<NewsRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 获取公告入参
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<NewsResponse> GetList(GetNewsRequest request)
        {

            var result = new NewsResponse();
            result.Data = new List<GetNews>();
            var list= await newsRepo.GetList(request.PlatformID, request.startTime, request.endTime);
            if (list != null && list.Count>0) {
                list.ForEach(t => result.Data.Add(new GetNews()
                {
                    ID = t.ID,
                    Title = t.Title,
                    Category = t.Category,
                    CategoryID = t.CategoryID,
                    PlatformID = t.PlatformID,
                    Platform = t.Platform,
                    Content = t.Content,
                    PubDateStart = t.PubDateStart,
                    Status = t.Status,
                    IP = t.IP,
                    Creator = t.Creator,
                    CreatorID = t.CreatorID,
                    Createtime = t.Createtime,
                    UpdateUser = t.UpdateUser,
                    UpdateUserID = t.UpdateUserID,
                    UpdateTime = t.UpdateTime

                }));
            }

            return result;
        }
    }
}

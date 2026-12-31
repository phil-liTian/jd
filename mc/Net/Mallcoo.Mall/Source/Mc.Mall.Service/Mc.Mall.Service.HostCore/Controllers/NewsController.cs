using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.ContractModel.News;
using Mc.Mall.Service.HostCore.Filter;
using Mc.Mall.Service.News;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.Service.HostCore.Controllers
{
    [TracingLog]
    public class NewsController : BaseApiController
    {
        /// <summary>
        /// 获取公告信息
        /// </summary>
        [HttpPost]
        public Task<NewsResponse> GetNewsList(GetNewsRequest request)
        {
            return NewsService.GetList(request);

        }

    }
}

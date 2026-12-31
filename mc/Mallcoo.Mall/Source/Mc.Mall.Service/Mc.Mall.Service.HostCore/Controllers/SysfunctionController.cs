using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.HostCore.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.Service.HostCore.Controllers
{
    [TracingLog]
    public class SysfunctionController : BaseApiController
    {
        /// <summary>
        /// 从xml文件中获取系统功能列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<List<SysFuncOptionVM>> GetSysFuncOptionList(GetSysFuncOptionListRequest request)
        {
            //结果与mall无关，请求中的mallID仅为了记录是哪个场子的请求
            var res = new ResponseModel<List<SysFuncOptionVM>>();
            res.Data = SysfunctionService.GetSysFuncOptionList();
            return res;
        }

        /// <summary>
        /// 解析系统功能组件url或js事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetSysfunctionUrlResponse> GetSysfunctionUrl(GetSysfunctionUrlRequest request)
        {
            return SysfunctionService.GetSysfunctionUrl(request);
        }

        /// <summary>
        /// 批量解析系统功能url或js事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetSysfunctionUrlListResponse> GetSysfunctionUrlList(GetSysfunctionUrlListRequest request)
        {
            return SysfunctionService.GetSysfunctionUrlList(request);
        }

        /// <summary>
        /// 保存系统功能资源
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<UpdateSysfunctionResResponse> UpdateSysfunctionRes(UpdateSysfunctionResRequest request)
        {
            return SysfunctionService.UpdateSysfunctionRes(request);
        }

        /// <summary>
        /// 获取系统功能资源
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetSysfunctionResListResponse> GetSysfunctionResList(GetSysfunctionResListRequest request)
        {
            return SysfunctionService.GetSysfunctionResList(request);
        }

    }
}

using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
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
    public class BasicDataController : BaseApiController
    {
        #region 基础数据仓储
        private static BasicDataRepo basicDataRepo = new BasicDataRepo();
        #endregion

        /// <summary>
        /// 根据Code获取详情(下拉html)
        /// </summary>
        [HttpPost]
        public Task<BasicDataResponse> GetBasicData(GetBasicDataRequest param)
        {
            return BasicDataService.GetBasicDictOptions(param.code);

        }

        /// <summary>
        /// 根据分类code查列表
        /// </summary>
        [HttpPost]
        public Task<BasicDataListResponse> GetBasicDataList(GetBasicDataListRequest param)
        {
            return BasicDataService.GetBasicDataList(((int)param.code).ToString());

        }


    }
}

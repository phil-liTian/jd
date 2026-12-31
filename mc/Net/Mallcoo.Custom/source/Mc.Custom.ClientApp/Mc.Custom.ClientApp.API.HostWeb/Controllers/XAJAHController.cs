using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 西安 静安荟
    /// </summary>
    public class XAJAHController : BaseApiController
    {

        #region 电商销售数据同步
        /// <summary>
        /// 电商销售数据同步（每日拉取已完成订单） 暂时没用到
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ECSalesCompletedDataSync()
        {

            await XAJAHService.SalesOrderfPaySuccessNotify(null);

            var mallExtRes = await MallExtentionConfigService.GetMallExtentionConfigByKey(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                ConfigKey = "XAJAH_ECSalesCompletedDataSync"
            });
            if (mallExtRes.Code == 1)
            {
                var mallids = mallExtRes.Data.ConfigValue.Split(',');
                foreach (var mallid in mallids)
                {
                    //await XAJAHService.ECSalesDataSync(long.Parse(mallid));
                }
            }
            else
            {
                //await XAJAHService.ECSalesDataSync();
            }
            return new ResponseModel { };
        }

        #endregion

    }
}

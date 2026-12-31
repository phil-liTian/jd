using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.EC;
using Mc.Custom.ClientApp.Service.ContractModel.YYWL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 北京远洋未来
    /// </summary>
    public class YYWLController : BaseApiController
    {

        #region 实名认证
        [HttpPost]
        [CheckUserToken]
        public async Task<RealNameResponse> GetIdCheck(RealNameRequest request)
        {
            request.UID = UID;
            var res = await YYWLService.GetIdCheck(request);
            return res;
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<RealNameResponse> IdCheckPass(RealNameRequest request)
        {
            request.UID = UID;
            return await YYWLService.IdCheckPass(request);
        }
        #endregion


        #region 电商销售数据同步
        /// <summary>
        /// 电商销售数据同步（每日拉取已完成订单）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ECSalesCompletedDataSync()
        {
            var mallExtRes = await MallExtentionConfigService.GetMallExtentionConfigByKey(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                ConfigKey = "YYWL_ECSalesCompletedDataSync"
            });
            if (mallExtRes.Code == 1)
            {
                var mallids = mallExtRes.Data.ConfigValue.Split(',');
                foreach (var mallid in mallids)
                {
                    await YYWLService.ECSalesDataSync(long.Parse(mallid));
                }
            }
            else
            {
                await YYWLService.ECSalesDataSync();
            }
            return new ResponseModel { };
        }


        /// <summary>
        /// MQ-电商销售数据同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel ECSalesDataSync(SalesDataSyncRequest request)
        {
            switch (request.MallType)
            {
                default:
                    return new ResponseModel()
                    {
                        Code = 0,
                        Message = $"不支持【{request.MallType}】类型"
                    };
            }
        }

        /// <summary>
        /// MQ-电商销售数据退款同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel ECSalesReturnDataSync(SalesDataReturnSyncRequest request)
        {
            switch (request.MallType)
            {
                default:
                    return new ResponseModel()
                    {
                        Code = 0,
                        Message = $"不支持【{request.MallType}】类型"
                    };
            }
        }
        #endregion


        /// <summary>
        /// 获取清零积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> GetUserExpiredBonus(BaseMallIdRequest request)
        {
            return await YYWLService.GetUserExpiredBonus(UID,request);
        }
    }
}

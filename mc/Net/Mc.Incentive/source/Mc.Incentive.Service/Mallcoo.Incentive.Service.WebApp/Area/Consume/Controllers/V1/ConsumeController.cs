using Mc.Incentive.Service.Consume;
using Mc.Incentive.Service.ContractModel.DTO.V1;
using Mc.Incentive.Service.ContractModel.DTO.V1.Consume;
using Mc.Incentive.Service.HostCore.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.Service.HostCore.Area.Consume.Controllers.V1
{
    /// <summary>
    /// 满赠消费单相关
    /// </summary>
    public class ConsumeController : BaseController
    {
        #region 上传消费单及对应关系保存（表示已参与满赠）
        /// <summary>
        /// 上传消费单及对应关系保存（表示已参与满赠）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SaveForRelation(SaveForRelationParam request)
        {
            return await ConsumeRelationService.GetInstance.SaveForRelation(request);
        }
        #endregion

        #region 查询消费单是否在线上、线下已参与满赠
        /// <summary>
        /// 查询消费单是否在线上、线下已参与满赠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<bool>> GetForRelation(GetForRelationParam request)
        {
            return await ConsumeRelationService.GetInstance.GetForRelation(request);
        }
        #endregion
    }
}

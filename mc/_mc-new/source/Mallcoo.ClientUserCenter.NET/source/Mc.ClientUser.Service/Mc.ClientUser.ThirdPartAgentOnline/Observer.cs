using Mc.ClientUser.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    /// <summary>
    /// 抽象订阅类
    /// </summary>
    public abstract class Observer
    {
        /// <summary>
        /// 卡样更新
        /// </summary>
        /// <param name="memberconfigID">卡样ID</param>
        /// <param name="act">动作：1,新增，2,修改</param>
        public abstract Task MemberCardConfigUpdate(MemberCardConfigNotifyRequest request);
        /// <summary>
        /// 会员更新
        /// </summary>
        /// <param name="MallCardID"></param>
        /// <param name="act">动作：1,新增，2,修改</param>
        public abstract Task<ResponseModel> MallCardUpdate(MallCardNotifyRequest request);
        /// <summary>
        /// 生成开卡中状态会员卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public abstract Task OpenCardin(OpenCardInNotifyRequest request);
        /// <summary>
        /// 查询口碑卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public abstract Task<ResponseModel> GetUserCard(GetUserCardRequest request);
        /// <summary>
        /// 删除sns会员卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public abstract Task<ResponseModel> DeleteUserCard(DeleteUserCardRequest request);
        /// <summary>
        /// 外部权益推送
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public abstract Task MemberBenefit(AliPayMemberBenefitRequest request);
    }
}

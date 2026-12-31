using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository.Abstract
{
    /// <summary>
    /// 用户风险等级的功能
    /// 本方法后面在想办法增加用户风险等级的功能，暂时只提供行或者不行
    /// </summary>
    public interface IUserRiskRepository
    {
        /// <summary>
        /// 查询用户会员等级是否满足
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        bool CheckUserRisk(long mallId, long userId, UserRiskLevel userRiskLevel);

        /// <summary>
        /// 设置用户的风险等级
        /// 这个逻辑有很多的问题
        /// todo:这个逻辑不支持覆盖和提升等级
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="timeSpan"></param>
        /// <param name="userRiskLevel"></param>
        void SetUserRisk(long mallId, long userId, TimeSpan timeSpan, UserRiskLevel userRiskLevel);

    }
}
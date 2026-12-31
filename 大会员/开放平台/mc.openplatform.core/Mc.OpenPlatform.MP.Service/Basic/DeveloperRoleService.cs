using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Service.Basic
{
    public class DeveloperRoleService
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        public const string TableName = nameof(DeveloperRole);
        
        /// <summary>
        /// 开发者角色-异步仓储
        /// </summary>
        private DeveloperRoleRepositoryAsync mroleRepAsync
        {
            get { return RepositoryContainer.Resolve<DeveloperRoleRepositoryAsync>(); }
        }

        /// <summary>
        /// 后台日志记录-异步仓储
        /// </summary>
        private MPOperatingLogRepositoryAsync mplogRepAsync
        {
            get { return RepositoryContainer.Resolve<MPOperatingLogRepositoryAsync>(); }
        }

        #endregion
    }
}

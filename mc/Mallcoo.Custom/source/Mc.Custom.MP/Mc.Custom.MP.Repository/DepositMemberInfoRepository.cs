using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Deposit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class DepositMemberInfoRepository : CustomBaseRepository_Mongo<DepositMember, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public DepositMemberInfoRepository() : base()
        {

        }
        #endregion

    }
}

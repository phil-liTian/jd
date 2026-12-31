using Mc.Mall.Entity;
using Mc.Mall.SharedRepository;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.AuthService
{
    public class MallGroupService
    {
        #region 仓储
        /// <summary>
        /// 集团
        /// </summary>
        MallGroupRepo mallgroupRepo
        {
            get { return RepositoryContainer.Resolve<MallGroupRepo>(); }
        }
        /// <summary>
        /// 子集团
        /// </summary>
        MallSubGroupRepo mallsubgroupRepo
        {
            get { return RepositoryContainer.Resolve<MallSubGroupRepo>(); }
        }
        #endregion
        /// <summary>
        /// ID集合查询集团列表
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public List<MallGroup> GetMallGroupByIdList(List<long> idList)
        {
            return mallgroupRepo.GetListByIds(idList);
        }
        /// <summary>
        /// ID集合查询子集团列表
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        //public List<MallSubGroup> GetMallSubGroupByIdList(List<long> idList)
        //{
        //    return mallsubgroupRepo.GetListByIds(idList);
        //}
    }
}

using Mc.Mall.Entity;
using Mc.Mall.SharedRepository;
using Mc.MPUserIdentity.Repository;

namespace Mc.MPUserIdentity.AuthService
{
    /// <summary>
    /// 维保信息
    /// </summary>
    public class MaintenanceService
    {
        #region 仓储
        /// <summary>
        /// 维保仓储
        /// </summary>
        MaintenanceRepo mallRepo
        {
            get { return RepositoryContainer.Resolve<MaintenanceRepo>(); }
        }
        #endregion


        #region 根据MallID查询维保信息
        /// <summary>
        /// 根据MallID查询维保信息
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public Maintenance GetByMallID(long mallId)
        {
            return mallRepo.GetByMallID(mallId: mallId);
        }

        #endregion

    }
}

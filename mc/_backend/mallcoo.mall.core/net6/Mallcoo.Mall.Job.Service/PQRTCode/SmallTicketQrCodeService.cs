using Mallcoo.Mall.BaseRepository;
using Mallcoo.Mall.Repository;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Mall.Job.Service
{
    /// <summary>
    /// 小票二维码主表
    /// </summary>
    public class SmallTicketQrCodeService
    {
        #region 仓储
        /// <summary>
        /// 同步
        /// </summary>
        private SmallTicketQrCodeRepositorySync stqcRep_Sync
        {
            get
            {
                return RepositoryContainer.Resolve<SmallTicketQrCodeRepositorySync>();
            }
        }
        #endregion

        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public SmallTicketQrCode GetByID_Sync(long id)
        {
            return stqcRep_Sync.Get(id: id);
        }


    }
}

using Mc.Mall.Entity.PQRTCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    /// <summary>
    /// 扫描记录
    /// </summary>
    public class ScanCodeRepositoryAsync : MallSPBaseRepository_Mongo<ScanCode, string>
    {
        #region 新增扫码信息

        /// <summary>
        /// 新增扫码信息
        /// </summary>
        /// <param name="sc">扫码信息</param>
        /// <returns></returns>
        public System.Threading.Tasks.Task Add(ScanCode sc)
        {
            return this.InsertAsync(sc);
        }

        #endregion
    }
}

using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Service.Repository.Privilege
{
    /// <summary>
    /// 权益发放记录 - 异步仓储
    /// </summary>
    public class PrivilegeRecordRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<PrivilegeRecord, long>
    {
        #region 新增权益发放记录
        /// <summary>
        /// 新增权益发放记录（防止重复增加）
        /// </summary>
        /// <param name="privilegeRecord"></param>
        /// <returns></returns>
        public async Task Add(PrivilegeRecord privilegeRecord)
        {
            await base.InsertAsync(privilegeRecord, MongoDB.Driver.WriteConcern.Acknowledged);
        }
        #endregion

        /// <summary>
        /// 根据唯一ID，获取是否已存在该条数据
        /// </summary>
        /// <param name="traceID">唯一ID</param>
        /// <returns></returns>
        public async Task<PrivilegeRecord> GetExistByTraceID(string traceID)
        {
            return await base.GetAsync(x => x.TraceID == traceID,x => new { x.ID });
        }
    }
}

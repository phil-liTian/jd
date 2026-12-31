using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Repository
{
    /// <summary>
    /// 消息授权记录异步仓储
    /// </summary>
    public class MsgAuthRecordRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<MsgAuthRecord, string>
    {
        /// <summary>
        /// 根据关联ID集合，批量获取对应的授权记录
        /// </summary>
        /// <param name="refIDs">关联ID集合</param>
        /// <returns></returns>
        public async Task<List<MsgAuthRecord>> ListByRefIDs(IEnumerable<string> refIDs)
        {
            return await GetListAsync(x => refIDs.Contains(x.RefID));
        }
    }
}

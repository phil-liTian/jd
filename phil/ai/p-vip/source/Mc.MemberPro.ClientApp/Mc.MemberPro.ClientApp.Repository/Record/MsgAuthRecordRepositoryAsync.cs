using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Repository
{
    /// <summary>
    /// 消息授权记录异步仓储
    /// </summary>
    public class MsgAuthRecordRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<MsgAuthRecord, string>
    {
        /// <summary>
        /// 新增单条数据
        /// </summary>
        /// <param name="refID">关联ID</param>
        /// <param name="authID">授权ID</param>
        /// <returns></returns>
        public async Task Insert(string refID, string authID)
        {
            DateTime nowTime = new DateTime();
            MsgAuthRecord entity = new MsgAuthRecord()
            {
                RefID = refID,
                AuthID = authID,
                CreateTime = nowTime,
                UpdateTime = nowTime
            };

            await InsertAsync(entity);
        }
    }
}

using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Repository
{
    /// <summary>
    /// 
    /// </summary>
    public class JsLogRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<JsLog, string>
    {
        /// <summary>
        /// 新增数据
        /// </summary>
        /// <param name="jsLog"></param>
        /// <returns></returns>
        public async Task Add(JsLog jsLog)
        {
            await InsertAsync(jsLog);
        }
    }
}

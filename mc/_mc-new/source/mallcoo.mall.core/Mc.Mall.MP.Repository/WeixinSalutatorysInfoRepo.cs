using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class WeixinSalutatorysInfoRepo : MallBase_OPLog_Repository_Mongo<WeixinSalutatorysInfo, long>
    {
        /// <summary>
        /// 根据商场ID获取微信欢迎词信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public Task<WeixinSalutatorysInfo> GetSalutatorysByMallID(long mallID)
        {
            return GetAsync(t => t.MallID == mallID);
        }

        public Task<WeixinSalutatorysInfo> Get(long ID)
        {
            return GetAsync(ID);
        }

    }
}

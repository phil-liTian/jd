using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.XTD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.XTD
{
    public class XTDComponentsRepo : CustomBaseRepository_Mongo<XTDComponents, long>
    {
        /// <summary>
        ///获取单个组件
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<XTDComponents> GetComponents(long  mallId, string code)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallId && x.ComponentCode == code&&x.IsDel==false));
        }
        /// <summary>
        /// 获取多个组件
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<List<XTDComponents>> GetComponentsList(long mallId, List<string> codes)
        {
            if (codes!=null && codes.Count > 0)
            {
                return await base.GetListAsync(Filter.Where(x => x.MallID == mallId && codes.Contains(x.ComponentCode) && x.IsDel == false));

            }
            else {

                return await base.GetListAsync(Filter.Where(x => x.MallID == mallId  && x.IsDel == false));
            }
           
        }
    }
}

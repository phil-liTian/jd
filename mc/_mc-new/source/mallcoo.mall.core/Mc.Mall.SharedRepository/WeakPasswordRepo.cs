using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.SharedRepository
{
    public class WeakPasswordRepo : MallBaseRepository_Mongo<GeneralEntity.WeakPassword, long>
    {
        /// <summary>
        /// 弱口令
        /// </summary>
        /// <returns></returns>
        public List<GeneralEntity.WeakPassword> GetList()
        {
            return base.GetList(x => x.ID != 0).ToList();
        }
    }
}

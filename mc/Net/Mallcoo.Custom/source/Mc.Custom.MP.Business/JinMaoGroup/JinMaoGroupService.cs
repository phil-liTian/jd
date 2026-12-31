using Mc.Custom.Entity.QDJinMao;
using Mc.Custom.MP.Repository.QDJinMao;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.JinMaoGroup
{
    public class JinMaoGroupService : BaseBusiness
    {
        private static JMConsumeBonuSupperLimitRepository jMConsumeBonuSupper => RepositoryContainer.Resolve<JMConsumeBonuSupperLimitRepository>();

        public async Task CreateBonuSupperLimit(JMConsumeBonuSupperLimit limit)
        {
            await jMConsumeBonuSupper.CreateBonuSupperLimit(limit);
        }

        public async Task UpdateBonuSupperLimit(JMConsumeBonuSupperLimit limit)
        {
            await jMConsumeBonuSupper.UpdateBonuSupperLimit(limit);
        }


        public async Task<JMConsumeBonuSupperLimit> GetConsumeBonuSupperLimit(long Id)
        {
            return await jMConsumeBonuSupper.GetConsumeBonuSupperLimit(Id);
        }

        public async Task<Tuple<List<JMConsumeBonuSupperLimit>, long>> GetJMConsumeBonuSupperLimit(long mallID, int pageindex, int pagesize)
        {
            return await jMConsumeBonuSupper.GetJMConsumeBonuSupperLimit(mallID, pageindex, pagesize);
        }
    }
}

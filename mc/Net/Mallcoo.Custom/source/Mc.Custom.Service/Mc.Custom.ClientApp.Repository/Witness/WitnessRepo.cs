using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Witness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository
{
    public class WitnessRepo : CustomBaseRepository_Mongo<Witness, long>
    {
        public async Task<Witness> FindOne(long mallID, long uid)
        {
            var filter = Filter.Where(w => w.MallID == mallID && w.UID == uid);
            return await GetAsync(filter);
        }

        public async Task Add(long mallID, long uid, long id)
        {
            await InsertAsync(new Witness { MallID = mallID, UID = uid, ID = id });
        }
    }
}

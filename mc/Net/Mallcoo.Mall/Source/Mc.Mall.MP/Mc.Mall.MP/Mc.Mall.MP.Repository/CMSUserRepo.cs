using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class CMSUserRepo : MallBaseRepository_Mongo<Mc.Mall.Entity.CMSUser, long>
    {
        public async Task<bool> BoolCMSUserExist(string name)
        {
            var user=await GetAsync(x => x.Name == name);
            return user != null;
        }
    }
}

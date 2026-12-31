using Mc.ClientUser.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;

namespace Mc.ClientUser.Business
{
    public  class SwatMallCard
    {
        public static async Task SwatMallCardAll()
        {
            var mallcardrepo = MongoDB.Repository.RepositoryContainer.Resolve<MallCardRepo>();
            await mallcardrepo.UpdateManyAsync(t => t.Status == Status.Normal,MallCardRepo.Update.Set("IsBindUser", true));
        }
    }
}

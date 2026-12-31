using Mc.ClientUser.BaseRepository;
using Mc.ClientUser.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business
{
    public class UnitOfWork
    {
        public static T Resolve<T>() where T : new()
        {
            return RepositoryContainer.Resolve<T>();
        }

        static UnitOfWork()
        {
           
        }
    }
}

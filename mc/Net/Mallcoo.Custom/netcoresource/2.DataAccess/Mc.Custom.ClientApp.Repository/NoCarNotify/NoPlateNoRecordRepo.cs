using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Lease;
using Mc.Custom.Entity.NoCarNotify;
using Mc.Custom.Util;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Custom.ClientApp.Repository.NoCarNotify
{
    public class NoPlateNoRecordRepo
    {
        private static CustomBaseRepository_Mongo<NoPlateNoRecord, string> noPlateNoRecordRepo
           = ServiceContainer.Resolve<CustomBaseRepository_Mongo<NoPlateNoRecord, string>>();

        public CustomBaseRepository_Mongo<NoPlateNoRecord, string> Repository()
        {
            return noPlateNoRecordRepo;
        }
    }
}

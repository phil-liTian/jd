using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.CDGHTD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.CDGHTD
{

    public class CDGHTDVisitorRepo : CustomBaseRepository_Mongo<CDGHTDVisitor, long>
    {
    }

    public class CDGHTDManageSongOrderRepo : CustomBaseRepository_Mongo<CDGHTDManageSongOrder, long>
    {
    }

    public class CDGHTDManageSongCouponRecordRepo : CustomBaseRepository_Mongo<CDGHTDManageSongCouponRecord, long>
    {
    }

    public class CDGHTDSongConfigRepo : CustomBaseRepository_Mongo<CDGHTDSongConfig, long>
    {
    }
    public class CDGHTDPlaySongRecordRepo : CustomBaseRepository_Mongo<CDGHTDPlaySongRecord, long>
    { 
    
    }
}

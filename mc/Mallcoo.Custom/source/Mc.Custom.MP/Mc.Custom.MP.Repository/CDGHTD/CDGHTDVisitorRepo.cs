using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.CDGHTD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.CDGHTD
{
 
    public class CDGHTDVisitorRepo : CustomBaseRepository_Mongo<CDGHTDVisitor, long>
    {

    }
    /// <summary>
    /// 点歌记录列表
    /// </summary>
    public class CDGHTDPlaySongRecordRepo : CustomBaseRepository_Mongo<CDGHTDPlaySongRecord, long>
    {

    }
    /// <summary>
    /// 歌曲全局配置
    /// </summary>
    public class CDGHTDSongConfigRepo : CustomBaseRepository_Mongo<CDGHTDSongConfig, long>
    {

    }
    /// <summary>
    /// 管理歌单
    /// </summary>
    public class CDGHTDManageSongOrderRepo : CustomBaseRepository_Mongo<CDGHTDManageSongOrder, long>
    {

    }

}

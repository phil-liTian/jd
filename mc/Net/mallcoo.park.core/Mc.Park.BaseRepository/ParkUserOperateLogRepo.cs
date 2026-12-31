using Mc.Park.BaseRepository.Model;
using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.BaseRepository
{
    /// <summary>
    /// 操作日志
    /// </summary>
    public class ParkUserOperateLogRepo : ExtParkBaseRepository_Backup_Mongo<ParkUserOperateLog, string>
    {
    }
}

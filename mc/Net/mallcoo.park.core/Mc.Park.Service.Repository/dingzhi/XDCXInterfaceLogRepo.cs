using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    /// 享道出行 接口日志
    /// </summary>
    public class XDCXInterfaceLogRepo : ExtParkBaseRepository_Mongo<XDCXInterfaceLog, string>
    {
    }
}

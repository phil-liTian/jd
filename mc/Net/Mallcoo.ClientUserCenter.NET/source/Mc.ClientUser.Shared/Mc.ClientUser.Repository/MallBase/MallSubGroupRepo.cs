
using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Repository;
using MongoDB.Driver;
using Mc.Mall.Enum;



namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 商场
    /// </summary>
    public class MallSubGroupRepo : MallSPBaseRepository_Mongo<Mc.Mall.Entity.MallSubGroup, long>
    {
       
    }
}

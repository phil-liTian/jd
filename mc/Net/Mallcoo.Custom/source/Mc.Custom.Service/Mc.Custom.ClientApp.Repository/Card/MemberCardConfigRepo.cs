using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using Mc.Mall.SharedRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Mall
{
    /// <summary>
    /// Mall
    /// </summary>
    public class MemberCardConfigRepo : ClientUserBaseRepository_Mongo<MemberCardConfig, long>
    {
    }
}

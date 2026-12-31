using Mc.PayCenter.Entity.PayChannels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys.PayChannels
{
    public interface IUrlRouteConfigRepository
    {
        Task<UrlRouteConfig> GetUrlRouteConfig(int channelEnum);
    }
}

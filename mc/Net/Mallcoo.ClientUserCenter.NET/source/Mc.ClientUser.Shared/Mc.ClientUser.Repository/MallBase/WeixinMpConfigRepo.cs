using Mc.ClientUser.BaseRepository.Mongo;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 微信公众平台配置
    /// </summary>
    public class WeixinMpConfigRepo : MallBaseRepository_Mongo<WeixinMpConfig, long>
    {
    }
}

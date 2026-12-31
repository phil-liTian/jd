using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.Job.Repository
{


    [DependencyIoc(typeof(ConfigRepository))]
    /// <summary>
    /// 配置文件
    /// </summary>
    public class ConfigRepository : LiteAppBaseRepository_Mongo<Config, long>
    {
      
    }
}

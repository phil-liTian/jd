using ShoppingMall.Entity.Custom.LaXin;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom.LaXin
{
    /// <summary>
    /// 拉新活动配置
    /// </summary>
    public class StaffLaXinActConfigRepository : ShoppingMallCustomBaseRep_Mongo<StaffLaXinActConfig, long>
    {
        public StaffLaXinActConfig GetOne(long mallID) {

            return Get(x => x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }
    }
}

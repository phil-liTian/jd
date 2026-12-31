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
    /// 拉新活动
    /// </summary>
    public class StaffLaXinActivityRepository : ShoppingMallCustomBaseRep_Mongo<StaffLaXinActivity, long>
    {

        public StaffLaXinActivity GetOne(long mallId, long uid)
        {
            return Get(x => x.MallID == mallId&&x.Status==Mallcoo.Lib.Enum.Status.Normal && x.UID == uid,readPreference:MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
    }
}

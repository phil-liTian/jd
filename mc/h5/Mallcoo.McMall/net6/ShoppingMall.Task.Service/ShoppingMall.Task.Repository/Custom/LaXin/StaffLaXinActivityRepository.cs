using ShoppingMall.Entity.Custom.LaXin;
using ShoppingMall.Repository.Mongo;
using Mc.Mall.Enum;

namespace ShoppingMall.Task.Repository.Custom.LaXin
{
    /// <summary>
    /// 拉新活动
    /// </summary>
    public class StaffLaXinActivityRepository : ShoppingMallCustomBaseRep_Mongo<StaffLaXinActivity, long>
    {

        public StaffLaXinActivity GetOne(long mallId, long uid)
        {
            return Get(x => x.MallID == mallId&&x.Status==Status.Normal && x.UID == uid,readPreference:MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
    }
}

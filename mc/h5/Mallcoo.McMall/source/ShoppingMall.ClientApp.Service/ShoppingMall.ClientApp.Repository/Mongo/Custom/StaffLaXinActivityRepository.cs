using ShoppingMall.Entity.Custom.LaXin;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{

    /// <summary>
    /// 员工拉新活动
    /// </summary>
    public class StaffLaXinActivityRepository : ShoppingMallCustomBaseRep_Mongo<StaffLaXinActivity, long>
    {
        /// <summary>
        /// 获取员工拉新活动
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public StaffLaXinActivity GetOne(long mallID, long uid) {

            return Get(x => x.MallID == mallID && x.UID == uid&&x.Status==Mallcoo.Lib.Enum.Status.Normal);
        }
    }
}

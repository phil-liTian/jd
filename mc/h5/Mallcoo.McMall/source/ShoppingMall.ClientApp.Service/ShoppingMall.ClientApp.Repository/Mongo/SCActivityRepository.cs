using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    public class SCActivityRepository : ShoppingMallBaseRepository_Mongo<SCActivity, long>
    {
        /// <summary>
        /// 获取当前有效的补差活动
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="refIDs"></param>
        /// <param name="currentTime"></param>
        /// <returns></returns>
        public Dictionary<string,SCActivity> GetActiveSCByRefIds(long mallID,List<long> refIDs, DateTime currentTime)
        {

            var allActiveSC = this.GetList(x => x.MallID==mallID && x.IsOnline && x.Status==Mallcoo.Lib.Enum.Status.Normal
                                    && x.ActivityStartTime <= currentTime && x.ActivityEndTime >= currentTime
                                    && refIDs.Contains(x.RefID));

            Dictionary<string, SCActivity> returnData = new Dictionary<string, SCActivity>();
            foreach (var activeSC in allActiveSC)
            {
                string key = (int)activeSC.RefType + "_" + activeSC.RefID;

                if (returnData.ContainsKey(key) == false)
                {
                    returnData.Add(key, activeSC);
                }
            }

            return returnData;
        }
    }
}

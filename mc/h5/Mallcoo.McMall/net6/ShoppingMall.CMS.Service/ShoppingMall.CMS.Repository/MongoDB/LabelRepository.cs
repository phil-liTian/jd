using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.CMS.Repository
{
    /// <summary>
    /// 标签表仓储
    /// </summary>
    public class LabelRepository : ShoppingMallBaseLogRepository_Mongo<Label, long>
    {
        /// <summary>
        /// 修改标签适用范围
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <param name="labelScope"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        public void UpdateLabelScope(long id, long groupID, long mallID, LabelScope labelScope, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mallID);
            if (groupID > 0) {
                filter &= Filter.Where(x => x.GroupID == groupID);
            }
            var update = Update.Set(x => x.LabelScope, labelScope)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }
    }
}

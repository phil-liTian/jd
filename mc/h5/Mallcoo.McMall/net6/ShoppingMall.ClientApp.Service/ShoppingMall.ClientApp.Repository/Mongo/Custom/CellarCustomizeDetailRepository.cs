using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 酒窖定制明细
    /// </summary>
    public class CellarCustomizeDetailRepository : ShoppingMallCustomBaseRep_Mongo<CellarCustomizeDetail, long>
    {
        public void UpdatePropertyInfo(CellarCustomizeDetail detail, long uid, string nickName)
        {
            var filter = Filter.Where(x => x.ID == detail.ID);
            UpdateOne(filter, GetPropertyUpdate(detail, uid, nickName));
        }

        /// <summary>
        /// 获取属性的修改对象
        /// </summary>
        /// <param name="detail"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        private UpdateDefinition<CellarCustomizeDetail> GetPropertyUpdate(CellarCustomizeDetail detail, long updateID, string updateName)
        {
            return Update.Set(x => x.Property1, detail.Property1).Set(x => x.Property2, detail.Property2).Set(x => x.Property3, detail.Property3)
                .Set(x => x.Photo1, detail.Photo1).Set(x => x.Photo2, detail.Photo2).Set(x => x.CustomConfigID, detail.CustomConfigID)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);
        }

        /// <summary>
        /// 变更定制的属性信息和字体信息
        /// </summary>
        /// <param name="wishesCustomize"></param>
        /// <param name="uid"></param>
        /// <param name="nickName"></param>
        public void UpdatePropertyAndFont(CellarCustomizeDetail detail, long uid, string nickName)
        {
            var filter = Filter.Where(x => x.ID == detail.ID);
            var update = GetPropertyUpdate(detail, uid, nickName);
            update = update.Set(x => x.FontAttr, detail.FontAttr);
            this.UpdateOne(filter, update);
        }
    }
}

using Mc.MPUserIdentity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Repository
{
    /// <summary>
    /// 后台用户发送短信
    /// </summary>
    public class SendUserVCodeRepo : BaseRepository_Mongo<SendUserVCode, long>
    {
        #region 新增数据
        /// <summary>
        /// 新增数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool SendVCodeInsert(SendUserVCode entity)
        {
            base.Insert(entity);
            if (entity.ID > 0)
                return true;
            else
                return false;
        }

        #endregion
        
        #region 验证码数据列表查询
        /// <summary>
        /// 验证码数据列表查询
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="mobile">手机号</param>
        /// <returns></returns>
        public Tuple<List<SendUserVCode>,long> GetList(long mallId,string mobile)
        {
            var filter = Filter.Empty;
            if(mallId>0)
            {
                filter = filter & Filter.Eq(nameof(SendUserVCode.MallID), mallId);
            }
            if(!string.IsNullOrEmpty(mobile))
            {
                filter = filter & Filter.Eq(nameof(SendUserVCode.Mobile), mobile);
            }
            var count = base.Count(filter);
            var list = base.GetList(filter: filter);
            return new Tuple<List<SendUserVCode>, long>(list, count);
        }

        #endregion

    }
}

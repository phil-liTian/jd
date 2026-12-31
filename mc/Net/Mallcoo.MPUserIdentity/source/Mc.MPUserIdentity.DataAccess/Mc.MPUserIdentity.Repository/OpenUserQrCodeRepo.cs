using Mc.MPUserIdentity.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Repository
{
    /// <summary>
    /// 生成二维码
    /// </summary>
    public class OpenUserQrCodeRepo : BaseRepository_Mongo<OpenUserQrCode, long>
    {
        /// <summary>
        /// 生成二维码信息
        /// </summary>
        /// <param name="entity"></param>
        public bool CodeInsert(OpenUserQrCode entity)
        {
            base.Insert(entity: entity);
            if (entity.ID > 0)
                return true;
            else
                return false;
        }

        /// <summary>
        /// 查询
        /// </summary>
        public OpenUserQrCode Get()
        {
            var list = base.GetList();
            if (list != null && list.Count > 0)
                return list[0];
            else
                return new OpenUserQrCode();
        }

        /// <summary>
        /// 修改二维码参数数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool ModifyQrCode(OpenUserQrCode entity)
        {
            var filter = Filter.Eq(nameof(OpenUserQrCode.ID), entity.ID);
            var update = Update.Set(nameof(OpenUserQrCode.MallID), entity.MallID).Set(nameof(OpenUserQrCode.QrID), entity.QrID).Set(nameof(OpenUserQrCode.QrString), entity.QrString);
            var findEn = base.FindOneAndUpdate(filter: filter, update: update);
            return findEn != null;
        }

    }
}

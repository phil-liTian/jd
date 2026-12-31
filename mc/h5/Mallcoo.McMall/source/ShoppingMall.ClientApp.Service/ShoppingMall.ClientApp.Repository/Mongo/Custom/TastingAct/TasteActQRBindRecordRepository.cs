using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom.TastingAct
{
    /// <summary>
    ///  活动二维码绑定记录
    /// </summary>
    public class TasteActQRBindRecordRepository: ShoppingMallCustomBaseRep_Mongo<TasteActQRBindRecord, long>
    {
        /// <summary>
        /// 获取绑定记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tacId"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public TasteActQRBindRecord GetOne(long mallId,string tacId,string code) {
            return Get(x => x.MallID == mallId && x.TacID == tacId && x.Code == code && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }
    }
}

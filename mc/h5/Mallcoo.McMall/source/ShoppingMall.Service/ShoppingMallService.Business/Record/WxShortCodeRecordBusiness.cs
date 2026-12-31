using MongoDB.Repository;
using ShoppingMall.Entity.Record;
using ShoppingMall.Service.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business.Record
{
    public class WxShortCodeRecordBusiness
    {
        #region GetInstance

        private static Lazy<WxShortCodeRecordBusiness> _instance = new Lazy<WxShortCodeRecordBusiness>(() => new WxShortCodeRecordBusiness());
        public static WxShortCodeRecordBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

       private WxShortCodeRecordRepository wxShortCodeRecordRep => RepositoryContainer.Resolve<WxShortCodeRecordRepository>();

        /// <summary>
        /// 根据uniqueId获取太阳码记录
        /// </summary>
        /// <param name="uniqueId"></param>
        /// <returns></returns>
        public WxShortCodeRecord GetByUniqueId(string uniqueId) {
            return wxShortCodeRecordRep.GetByUniqueId(uniqueId);
        }

        /// <summary>
        /// 添加获取微信太阳码记录
        /// </summary>
        /// <param name="record"></param>
        public void InsertRecord(WxShortCodeRecord record) {
            
            try
            {
                //UniqueId 添加了唯一索引
                wxShortCodeRecordRep.Insert(record);
            }
            catch (Exception ex)
            {

            }
        }



    }
}

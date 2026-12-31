using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    public class ShareRecordBusiness
    {
        #region GetInstance

        private static Lazy<ShareRecordBusiness> _instance = new Lazy<ShareRecordBusiness>(() => new ShareRecordBusiness());
        public static ShareRecordBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private ShareRecordBusiness() { }
        #endregion

        #region init
        private ShareRecordRepository shareRecordRep => RepositoryContainer.Resolve<ShareRecordRepository>();
        #endregion

        /// <summary>
        /// 插入分享记录
        /// </summary>
        /// <param name="record"></param>
        public void InsertRecord(ShareRecord record) {
            shareRecordRep.Insert(record);
        }

      
    }
}

using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    public class BrowseRecordBusiness
    {
        #region GetInstance

        private static Lazy<BrowseRecordBusiness> _instance = new Lazy<BrowseRecordBusiness>(() => new BrowseRecordBusiness());
        public static BrowseRecordBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private BrowseRecordBusiness() { }
        #endregion

        #region init
        private BrowseRecordRepository browseRecordRep => RepositoryContainer.Resolve<BrowseRecordRepository>();
        #endregion

        /// <summary>
        /// 插入浏览记录
        /// </summary>
        /// <param name="record"></param>
        public void InsertRecord(BrowseRecord record)
        {
            browseRecordRep.Insert(record);
        }

        /// <summary>
        /// 查找浏览记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="shareId"></param>
        /// <param name="targetId"></param>
        /// <param name="targetItemId"></param>
        /// <param name="browseType"></param>
        /// <returns></returns>
        public BrowseRecord GetRecord(long mallId,long uid,long shareId,long targetId,string targetItemId,BrowseTypeEnum browseType) {
            return browseRecordRep.Get(x => x.MallId == mallId && x.ShareUID == shareId && x.UID == uid && x.TargetId == targetId && x.TargetItemId == targetItemId && x.BrowseType == browseType);
        }
    }
}

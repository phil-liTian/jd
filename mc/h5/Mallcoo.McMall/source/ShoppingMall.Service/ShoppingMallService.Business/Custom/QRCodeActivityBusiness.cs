using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo.Custom;
using ShoppingMall.Service.Repository.Mongo.Custom.ERP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business.Custom
{
    /// <summary>
    /// 私定二维码活动
    /// </summary>
    public class QRCodeActivityBusiness
    {
        #region GetInstance
        private static Lazy<QRCodeActivityBusiness> _instance = new Lazy<QRCodeActivityBusiness>(() => new QRCodeActivityBusiness());

        public static QRCodeActivityBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion


        #region 仓储


        /// <summary>
        /// 私定二维码活动
        /// </summary>
        QRCodeActivityRepository qrCodeActivityRep => RepositoryContainer.Resolve<QRCodeActivityRepository>();

        /// <summary>
        /// 私定二维码活动 item 
        /// </summary>
        QRCodeActivityItemRepository qrCodeActivityItemRep => RepositoryContainer.Resolve<QRCodeActivityItemRepository>();

        #endregion


        /// <summary>
        /// 获取私定二维码活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public QRCodeActivity GetQRCodeActivity(long mallId)
        {
            var now = DateTime.Now;
            var filter = QRCodeActivityRepository.Filter.Where(x => x.MallID == mallId && x.StartTime <= now && now < x.EndTime && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.IsOnline);
            var project = QRCodeActivityRepository.Projection.Exclude(x => x.Status)
                .Exclude(x => x.Desc).Exclude(x => x.CreateTime).Exclude(x => x.CreatorID).Exclude(x => x.Creator)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID);
            return qrCodeActivityRep.Get(filter: filter,projection:project);
        }

        /// <summary>
        /// 获取私定二维码活动 券
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="actID"></param>
        /// <returns></returns>
        public QRCodeActivityItem GetQRCodeActivityItem(long mallId, long actID) {
            var filter = QRCodeActivityItemRepository.Filter.Where(x => x.MallID == mallId && x.QRCodeActivityID==actID&& x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var project = QRCodeActivityItemRepository.Projection.Exclude(x => x.Status)
                .Exclude(x => x.CreateTime).Exclude(x => x.CreatorID).Exclude(x => x.Creator)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID);
            return qrCodeActivityItemRep.Get(filter: filter, projection: project);
        }
    }
}

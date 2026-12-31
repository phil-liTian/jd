using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 品鉴会申请表仓储
    /// </summary>
    public class WineTasteActivityRepository : ShoppingMallCustomBaseRep_Mongo<WineTasteActivity, string>
    {

        #region 分页
        /// <summary>
        /// 分页获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="applicantMobile"></param>
        /// <param name="sponsor"></param>
        /// <param name="mobile"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public List<WineTasteActivity> GetList(long mallID, string id, string applicantMobile, string sponsor, string mobile
            , int pageSize, int pageIndex)
        {
            var filter = GetListFilter(mallID, id, applicantMobile, sponsor, mobile);
            var sort = Sort.Descending(x => x.CreateTime);
            var skipCount = (pageIndex - 1) * pageSize;

            return GetList(filter, sort: sort, limit: pageSize, skip: skipCount);
        }

        /// <summary>
        /// 获取列表分页总数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="applicantMobile"></param>
        /// <param name="sponsor"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public long GetTotalCount(long mallID, string id, string applicantMobile, string sponsor, string mobile)
        {
            var filter = GetListFilter(mallID, id, applicantMobile, sponsor, mobile);

            return Count(filter);
        }


        /// <summary>
        /// 获取查询对象
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="applicantMobile"></param>
        /// <param name="sponsor"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        private FilterDefinition<WineTasteActivity> GetListFilter(long mallID, string id, string applicantMobile
            , string sponsor, string mobile)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ActStatus != Enum.Custom.WineTasteActStatus.Delete && x.Status != Mallcoo.Lib.Enum.Status.Deleted);

            if (!string.IsNullOrWhiteSpace(id))
            {
                filter &= Filter.Where(x => x.ID == id);
            }
            if (!string.IsNullOrWhiteSpace(applicantMobile))
            {
                filter &= Filter.Where(x => x.ApplicantMobile.Contains(applicantMobile));
            }
            if (!string.IsNullOrWhiteSpace(sponsor))
            {
                filter &= Filter.Where(x => x.Sponsor.Contains(sponsor));
            }
            if (!string.IsNullOrWhiteSpace(mobile))
            {
                filter &= Filter.Where(x => x.Mobile.Contains(mobile));
            }

            return filter;
        }
        #endregion

        #region 创建品鉴会三五好友活动成功后记录
        /// <summary>
        /// 创建品鉴会三五好友活动成功后记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="wtaID"></param>
        /// <param name="tacID"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        public void SaveAddConfigSuccess(long mallID, string wtaID, string tacID, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == wtaID && x.MallID == mallID);
            var update = Update.Set(x => x.TacID, tacID).Set(x => x.IsAddTac, true).Set(x=>x.ActStatus,Enum.Custom.WineTasteActStatus.Created)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }
        #endregion
    }
}

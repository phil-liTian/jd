using MongoDB.Driver;
using ShoppingMall.CMS.Business.Utils;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class CommentBusiness
    {
        #region GetInstance

        private static Lazy<CommentBusiness> _instance = new Lazy<CommentBusiness>(() => new CommentBusiness());
        public static CommentBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        CommentRepository CommentRep
        {
            get { return RepositoryContainer.Resolve<CommentRepository>(); }
        }


        public Result<CommentDomain> Search(CommentSearch search, Mc.MPUserIdentity.ContractModel.CMSUserSModel currentCMSUser)
        {
            var result = new Result<CommentDomain>() { Data = new CommentDomain() };
            try
            {
                var filterList = new List<FilterDefinition<Comment>>();
                filterList.Add(CommentRepository.Filter.Where(r => r.IsReply == false && r.Status == Mc.Mall.Enum.Status.Normal));
                if (search.MallID > 0)
                {
                    filterList.Add(CommentRepository.Filter.Where(r => r.MallID == search.MallID));
                }
                if (search.ShopID > 0)
                {
                    filterList.Add(CommentRepository.Filter.Where(r => r.ShopID == search.ShopID));
                }
                if (search.StartTime.HasValue)
                {
                    filterList.Add(CommentRepository.Filter.Where(r => r.CommentTime >= search.StartTime.Value));
                }
                if (search.EndTime.HasValue)
                {
                    var time = search.EndTime.Value.AddDays(1).AddSeconds(-1);
                    filterList.Add(CommentRepository.Filter.Where(r => r.CommentTime <= time));
                }
                if (!string.IsNullOrWhiteSpace(search.ProductName))
                {
                    filterList.Add(CommentRepository.Filter.Where(r => r.RefName.Contains(search.ProductName)));
                }
                if (!string.IsNullOrWhiteSpace(search.OrderNo))
                {
                    filterList.Add(CommentRepository.Filter.Where(r => r.OrderNo.Contains(search.OrderNo)));
                }
                if (!string.IsNullOrWhiteSpace(search.Content))
                {
                    filterList.Add(CommentRepository.Filter.Where(r => r.Content.Contains(search.Content)));
                }
                var filter = CommentRepository.Filter.And(filterList);
                var sortBy = CommentRepository.Sort.Descending(r => r.CommentTime);
                int limit = search.PageSize;
                int skip = (search.PageIndex - 1) * search.PageSize;

                result.Data.Comments = this.CommentRep.GetList(filter, null, sortBy, limit, skip);
                result.Data.Count = this.CommentRep.GetList(filter).Count;
                if (result.Data.Count > 0)
                {
                    foreach (var comment in result.Data.Comments)
                    {
                        comment.DesensitizeFilter(currentCMSUser, isExport: false);
                    }
                    var rids = result.Data.Comments.Select(x => x.ID).ToList();
                    var photos = PhotoBusiness.GetInstance.GetListByIDs(rids, Enum.PhotoType.CommentPhoto);
                    result.Data.DictImg = photos.GroupBy(x => x.RID).ToDictionary(t => t.Key, t => t.Select(x => x.Url));
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        public Result Delete(long id, long mallId)
        {
            var result = new Result();
            try
            {
                this.CommentRep.UpdateOne(x => x.ID == id && x.MallID== mallId, u => u.Set(x => x.Status, Mc.Mall.Enum.Status.Deleted));
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }
    }
}

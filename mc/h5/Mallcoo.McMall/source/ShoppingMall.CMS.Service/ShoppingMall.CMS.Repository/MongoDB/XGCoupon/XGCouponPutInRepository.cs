using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Entity.XGCoupon;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 西瓜券投放
    /// </summary>
    public class XGCouponPutInRepository : ShoppingMallBaseRepository_Mongo<XGCouponPutIn, long>
    {
        /// <summary>
        /// 获取投放列表
        /// </summary>
        /// <param name="couponCode"></param>
        /// <param name="couponName"></param>
        /// <param name="putInCode"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Tuple<List<XGCouponPutIn>, long> GetDataList(string couponCode, string couponName, string putInCode, string brand, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(x => x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (!string.IsNullOrWhiteSpace(couponCode))
            {
                filter &= Filter.Where(x => x.CouponCode == couponCode);
            }
            if (!string.IsNullOrWhiteSpace(putInCode))
            {
                filter &= Filter.Where(x => x.PutInCode == putInCode);
            }
            if (!string.IsNullOrWhiteSpace(couponName))
            {
                filter &= Filter.Where(x => x.CouponName.Contains(couponName));
            }
            if (!string.IsNullOrWhiteSpace(brand))
            {
                filter &= Filter.Where(x => x.Brand.Contains(brand));
            }
            var sort = Sort.Descending(x => x.ID);
            var data = GetList(filter: filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            var count = Count(filter);
            return new Tuple<List<XGCouponPutIn>, long>(data, count);
        }

    }
}

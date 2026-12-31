using Mallcoo.Lib.Enum;
using Mc.Mall.Service.ContractModel;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.CMS.Business.Custom
{
    /// <summary>
    /// 定制转赠相关
    /// </summary>
    public class GiftRecordBusiness
    {
        #region GetInstance

        private static Lazy<GiftRecordBusiness> _instance = new Lazy<GiftRecordBusiness>(() => new GiftRecordBusiness());
        public static GiftRecordBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region repo

        /// <summary>
        /// 定制单
        /// </summary>
        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 定制单明细
        /// </summary>
        CustomOrderDetailRepository customOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();

        /// <summary>
        /// 转赠记录
        /// </summary>
        GiftRecordRepository giftRecordRep => RepositoryContainer.Resolve<GiftRecordRepository>();

        #endregion

        /// <summary>
        /// 后台 -  转赠历史列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<GetGiftListResponse> GetGiftList(GetGiftListRequest search)
        {
            Result<GetGiftListResponse> result = new Result<GetGiftListResponse>()
            {
                Data = new GetGiftListResponse()
            };

            try
            {
                var filter = GetSearchWhere(search);

                var sortBy = GiftRecordRepository.Sort.Descending(r => r.CreateTime);
                search.PageSize = search.PageSize <= 0 ? 10 : search.PageSize;
                int limit = search.PageSize;
                int skip = (search.PageIndex - 1) * search.PageSize;
                var giftRecordList = giftRecordRep.GetList(filter, null, sortBy, limit, skip);
                if (giftRecordList.Count == 0)
                {
                    return result;
                }

                result.Data.GiftRecords = giftRecordList;
                result.Data.TotalCount = giftRecordRep.Count(filter);
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            return result;
        }


        /// <summary>
        /// 查询条件
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        private FilterDefinition<GiftRecord> GetSearchWhere(GetGiftListRequest search)
        {
            var filterList = new List<FilterDefinition<GiftRecord>>();
            filterList.Add(GiftRecordRepository.Filter.Where(x => x.Status == Status.Normal));

            if (search.MallID > 0)
            {
                filterList.Add(GiftRecordRepository.Filter.Where(r => r.MallID == search.MallID));
            }


            if (search.CustomOrderID > 0)
            {
                filterList.Add(GiftRecordRepository.Filter.Where(r => r.COrderID == search.CustomOrderID));
            }

            var filter = GiftRecordRepository.Filter.And(filterList);
            return filter;
        }
    }
}

using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 新第三方接口日志
    /// </summary>
    public class ThirdApiLogBusiness
    {
        #region GetInstance

        private static Lazy<ThirdApiLogBusiness> _instance = new Lazy<ThirdApiLogBusiness>(() => new ThirdApiLogBusiness());
        public static ThirdApiLogBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        /// <summary>
        ///新第三方日志接口
        /// </summary>
        private ThirdApiLogRepository thirdApiLogRep => RepositoryContainer.Resolve<ThirdApiLogRepository>();
        #endregion

        /// <summary>
        /// 获取日志列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<ThirdApiLogDTO>> GetList(ThidApiLogRequest request)
        {
            var result = new PageResult<List<ThirdApiLogDTO>>();
            result.Data = new List<ThirdApiLogDTO>();
            var filter = ThirdApiLogRepository.Filter.Where(x => x.CreateTime >= request.SDate && x.CreateTime <= request.EDate && x.ApiType == request.ApiType);
            if (request.MallId.HasValue)
            {
                filter = ThirdApiLogRepository.Filter.And(filter, ThirdApiLogRepository.Filter.Where(x => x.MallID == request.MallId.Value));
            }
            if (!string.IsNullOrWhiteSpace(request.Method))
            {
                filter = ThirdApiLogRepository.Filter.And(filter, ThirdApiLogRepository.Filter.Where(x => x.Method == request.Method));
            }
            if (!string.IsNullOrWhiteSpace(request.SearchID))
            {
                filter = ThirdApiLogRepository.Filter.And(filter, ThirdApiLogRepository.Filter.Where(x => x.SearchID == request.SearchID));
            }
            if (!string.IsNullOrWhiteSpace(request.Code))
            {
                filter = ThirdApiLogRepository.Filter.And(filter, ThirdApiLogRepository.Filter.Where(x => x.Code == request.Code));
            }

            if (!string.IsNullOrWhiteSpace(request.TraceID))
            {
                filter = ThirdApiLogRepository.Filter.And(filter, ThirdApiLogRepository.Filter.Where(x => x.TraceID == request.TraceID));
            }
            if (request.IsError) {
                filter = ThirdApiLogRepository.Filter.And(filter, ThirdApiLogRepository.Filter.Where(x => x.IsError));
            }
            if (request.STime.HasValue) {
                filter = ThirdApiLogRepository.Filter.And(filter, ThirdApiLogRepository.Filter.Where(x => x.Time>=request.STime));
            }
            if (request.ETime.HasValue) {
                filter = ThirdApiLogRepository.Filter.And(filter, ThirdApiLogRepository.Filter.Where(x => x.Time <= request.ETime));
            }
            var sort = ThirdApiLogRepository.Sort.Descending(x => x.CreateTime);
            result.Count = (int)thirdApiLogRep.Count(filter);
            var data = thirdApiLogRep.GetList(filter: filter, sort: sort, limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            result.Data = ModelConverter.ConvertObject<List<ThirdApiLog>, List<ThirdApiLogDTO>>(data);
            return result;
        }

    }
}

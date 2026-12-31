using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Tuan.Enum;
using Mc.Mall.Enum;
using Mc.Tuan.Entity.TaskModel;

namespace Mc.Tuan.Repository.Abstract
{
    /// <summary>
    /// 团购仓储
    /// </summary>
    public interface ITuanRepository
    {
        /// <summary>
        /// 查询团购
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<TuanOffer> GetTuanAsync(long id);

        /// <summary>
        /// 扣团购库存
        /// </summary>
        /// <param name="id"></param>
        /// <param name="stock"></param>
        /// <returns></returns>
        Task<int> DecreStockAsync(long id, int stock);

        /// <summary>
        /// 增加团购库存
        /// </summary>
        /// <param name="id"></param>
        /// <param name="stock"></param>
        /// <returns></returns>
        Task IncreStockAsync(long id, int stock);

        void IncreStock(long id, int stock);

        /// <summary>
        /// 根据商场ID,团购分类ID获取团购列表 分页
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="categoryID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="Count"></param>
        /// <returns></returns>
        Task<List<TuanOffer>> GetTuanByCategoryID(long mallID, long categoryID, int pageIndex, int Count, TuanType? tuanType = null, int sortType = 0);

        /// <summary>
        /// 查询团购列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="categoryID">分类ID</param>
        /// <param name="tuanName">团购名称（支持模糊）</param>
        /// <param name="paging">是否分页（true：是，false：否）</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<Tuple<long, List<TuanOffer>>> GetTuan(List<long> mallIDList, long? categoryID, string tuanName, bool paging, int? pageIndex, int? pageSize, string tuanType = null, bool? showLimit = null, TuanSort tuanSort = TuanSort.Hot,bool?showHide=null);

        /// <summary>
        /// 通过团购ID查询团购信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="grouponIDs"></param>
        /// <returns></returns>
        Task<List<TuanOffer>> GetTuanListByTuanIDs(long mallID, List<long> grouponIDs);

        Task IncreSaledAsync(long id, int saled);

        Task<List<TuanOffer>> GetByIds(IEnumerable<long> tids);

        /// <summary>
        /// 通过分类ID查询团ID List
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="catrgoryId"></param>
        /// <returns></returns>
        Task<List<TuanOffer>> GetTuanList(long mallId, List<long> catrgoryId);

        /// <summary>
        /// 获取团购信息(同步方法)
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        TuanOffer GetTuanSync(long mallId, long tuanId);

        /// <summary>
        /// 通过团购ID列表查询团购信息
        /// </summary>
        /// <param name="tuanIds"></param>
        /// <returns></returns>
        Task<List<TuanOffer>> DoGetTuanListByTuanIDs(List<long> tuanIds
            , bool? showLimit
            , Status? status
            , ShelfStatusType? statusType
            , bool? isNotShow);

        /// <summary>
        /// 同步新增已售数量
        /// </summary>
        /// <param name="id"></param>
        /// <param name="saledNumber"></param>
        void IncreSaledNumberSync(long id, int saledNumber);

        /// <summary>
        /// 获取今日团购数量列表
        /// </summary>
        /// <returns></returns>
        Task<List<TuanOffer>> GetTodayTuanList();

        /// <summary>
        /// 查询促销列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopIdList"></param>
        /// <param name="sortType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<Tuple<List<TuanOffer>,long>> GetMarketList(long mallID, string name, List<long> shopIdList = null, int sortType = 0, int pageIndex = 1, int pageSize = 10);
        /// <summary>
        /// 判断是否存在促销活动
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopIdList"></param>
        /// <returns></returns>
        Task<bool> GetIsHasMarket(long mallID, List<long> shopIdList = null);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopIdList"></param>
        /// <param name="sortType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="isSearchWeight">查询权重【0、所有；1、权重大于0；2、权重等于0；】</param>
        /// <returns></returns>
        Task<List<TuanOffer>> GetConsumeCardList(long mallID, List<long> shopIdList = null, int sortType = 0, int pageIndex = 1, int pageSize = 10, int isSearchWeight = 0);

        /// <summary>
        ///  查询商场下包含了券规则的团购集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ruleID">券规则ID</param>
        /// <returns></returns>
        List<TuanOffer> GetListByCouponRuleID(long mallID, long ruleID);
        /// <summary>
        /// 同步修改团购券适用方数据数据
        /// </summary>
        /// <param name="tuanOffer"></param>
        void ModifyTuanCoupon(TuanOffer tuanOffer);
        /// <summary>
        /// 定制 -- 根据条件查询
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="categoryID">分类ID</param>
        /// <param name="searchType">查询类型【0、全部；1、即将开始；2、进行中；3、已结束】</param>
        /// <param name="name">团购名称</param>
        /// <param name="tuanType">团购类型</param>
        /// <param name="showType">0、所有；1、展示时间；</param>
        /// <param name="tuanSort">排序默认最热</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        Task<List<TuanOffer>> GetTuanOfferList(long mallID, int categoryID, int searchType, string name, TuanType? tuanType, int showType, TuanSort tuanSort, int pageIndex = 1, int pageSize = 10);

        Task<List<TuanOffer>> GetTuanListByModel(TuanListQueryModel model, int pageIndex, int limit);

        Task<List<TuanOffer>> GetTuanListByShop(long mallId, List<long> shopIdList);

        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<Tuple<List<TuanOffer>,long>> GetRecommendList(long mallID, string name, int type, int pageIndex = 1, int pageSize = 10);

        Task<List<TuanOffer>> GetListIdList(long mallID, int type, List<long> idList, int status);
    }
}

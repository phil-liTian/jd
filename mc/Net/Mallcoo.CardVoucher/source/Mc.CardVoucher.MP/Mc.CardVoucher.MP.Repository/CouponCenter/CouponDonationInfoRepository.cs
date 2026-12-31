using Mc.CardVoucher.ContractModel.DTO.MP.Donation;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 券转赠记录信息表 异步仓储
    /// </summary>
    public class CouponDonationInfoRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponDonationInfo, string>
    {
        #region 列表分页查询
        /// <summary>
        /// 列表分页查询
        /// </summary>
        /// <param name="param">查询入参对象</param>
        /// <returns></returns>
        public async Task<List<CouponDonationInfo>> GetPageList(DonationPageListView param)
        {
            var filter = GetSearchWhere(param);
            var sort = Sort.Descending(x => x.CreateTime);

            int skipCount = (param.PageIndex - 1) * param.PageSize;

            return await GetListAsync(filter: filter, sort: sort, limit: param.PageSize, skip: skipCount);
        }
        #endregion

        #region 列表数量查询
        /// <summary>
        /// 列表数量查询
        /// </summary>
        /// <param name="param">查询入参对象</param>
        /// <returns></returns>
        public async Task<long> GetPageCount(DonationPageListView param)
        {
            var filter = GetSearchWhere(param);
            return await CountAsync(filter);
        }
        #endregion

        #region 列表查询条件拼接
        /// <summary>
        /// 列表查询条件拼接
        /// </summary>
        /// <param name="param">查询入参对象</param>
        /// <returns></returns>
        private FilterDefinition<CouponDonationInfo> GetSearchWhere(DonationPageListView param)
        {
            var filter = Filter.Where(x => x.MallID == param.MallID && x.State == Enum.State.Normal);

            // -1 表示查询券但是没找到
            if (param.CouponID > 0 || param.CouponID == -1)
            {
                filter = filter & Filter.Where(x => x.CVIID == param.CouponID);
            }
            if (param.PlatformType > 0)
            {
                filter = filter & Filter.Where(x => x.PlatformType == param.PlatformType);
            }
            if (param.CVRID != 0)
            {
                filter = filter & Filter.Where(x => x.CVRID == param.CVRID);
            }
            if (param.Type != Enum.CardVoucherType.None)
            {
                filter = filter & Filter.Where(x => x.Type == param.Type);
            }

            #region 用户相关信息查询
            if (param.BestowUserID > 0)
            {
                filter = filter & Filter.Where(x => x.BestowUserID == param.BestowUserID);
            }
            if (!string.IsNullOrWhiteSpace(param.BestowMobile))
            {
                filter = filter & Filter.Where(x => x.BestowMobile == param.BestowMobile);
            }

            if (param.AcceptUserID > 0)
            {
                filter = filter & Filter.Where(x => x.AcceptUserID == param.AcceptUserID);
            }
            if (!string.IsNullOrWhiteSpace(param.AcceptMobile))
            {
                filter = filter & Filter.Where(x => x.AcceptMobile == param.AcceptMobile);
            }
            #endregion

            if (param.DonationState != Enum.DonationState.None)
            {
                filter = filter & Filter.Where(x => x.DonationState == param.DonationState);
            }

            #region 券所属方查询
            switch (param.BlevelType)
            {
                case ContractModel.BlevelType.Mall:  //商场券
                    filter = filter & Filter.Where(x => x.LevelType == Enum.LevelType.Mall && x.CreateLevelType == Enum.CreateLevelType.OneSelf);
                    break;
                case ContractModel.BlevelType.GroupToMall:  //集团分配至商场券
                    filter = filter & Filter.Where(x => x.LevelType == Enum.LevelType.Group && x.CreateLevelType == Enum.CreateLevelType.Distribution);
                    break;
            }
            #endregion

            return filter;
        }
        #endregion
    }
}

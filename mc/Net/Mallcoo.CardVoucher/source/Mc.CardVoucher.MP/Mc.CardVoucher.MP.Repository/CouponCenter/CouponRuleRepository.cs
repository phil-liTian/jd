using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 券中心 - 券模板配置映射表
    /// </summary>
    public class CouponRuleRepositoryAsync : CouponCenterRepositoryAsync_Mongo<CouponRule, long>
    {
        #region 券模板 编号/名称 自动补全
        /// <summary>
        /// 券模板 编号/名称 自动补全
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ruleNo">券模板编号</param>
        /// <param name="name">券模板</param>
        /// <param name="platformType">券渠道类别</param>
        /// <param name="groupID">集团ID</param>
        /// <param name="blevelType">所属方类别</param>
        /// <param name="shopID">商户ID查询（商户券）</param>
        /// <returns></returns>
        public async Task<List<CouponRule>> AutoCompleteSuggest(long mallID, string ruleNo, string name
            , int platformType = 0, long groupID = 0, BlevelType blevelType = BlevelType.Mall, long shopID = 0)
        {
            #region 集团ID和商场ID处理
            FilterDefinition<CouponRule> filter = null;

            if (mallID > 0)
            {
                filter = Filter.And(Filter.Where(x => x.MallID == mallID));
            }
            else
            {
                filter = Filter.And(Filter.Where(x => x.GroupID == groupID));
            }

            if (shopID > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.ShopID == shopID));
            }
            #endregion

            if (!string.IsNullOrEmpty(ruleNo))
            {
                Regex regexString = new Regex(StringBusiness.EscapeSpecialChars(ruleNo), RegexOptions.IgnoreCase);
                filter = Filter.And(filter, Filter.Regex(nameof(CouponRule.RuleNo), new BsonRegularExpression(regexString)));
            }

            if (!string.IsNullOrEmpty(name))
            {
                Regex regexString = new Regex(StringBusiness.EscapeSpecialChars(name), RegexOptions.IgnoreCase);
                filter = Filter.And(filter, Filter.Regex(nameof(CouponRule.Name), new BsonRegularExpression(regexString)));
            }

            if (platformType > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.PlatformType == platformType));
            }

            #region 所属方类别查询
            switch (blevelType)
            {
                case BlevelType.Group:  //集团
                    filter = Filter.And(filter, Filter.Where(x => x.LevelType == Enum.LevelType.Group && x.CreateLevelType == Enum.CreateLevelType.OneSelf));
                    break;
                case BlevelType.Mall:   //商场
                    filter = Filter.And(filter, Filter.Where(x => x.LevelType == Enum.LevelType.Mall && x.CreateLevelType == Enum.CreateLevelType.OneSelf));
                    break;
                case BlevelType.GroupToMall:    //集团分配至商场
                    filter = Filter.And(filter, Filter.Where(x => x.LevelType == Enum.LevelType.Group && x.CreateLevelType == Enum.CreateLevelType.Distribution));
                    break;
                case BlevelType.Mall_GroupToMall_ShopToMall:   //商场 和 集团分配至商场 和 商户赠与商场
                    filter = Filter.And(filter, Filter.Where(x => x.LevelType == Enum.LevelType.Mall || (x.LevelType == Enum.LevelType.Group && x.CreateLevelType == Enum.CreateLevelType.Distribution)));
                    break;
                case BlevelType.Shop:   //商家
                    filter = Filter.And(filter, Filter.Where(x => x.LevelType == Enum.LevelType.Shop && x.CreateLevelType == Enum.CreateLevelType.OneSelf));
                    break;
                case BlevelType.Mall_GroupToMall_Shop:  //商场 和 集团分配至商场 和 商户（包含商户赠与商场）
                    filter = Filter.And(filter, Filter.Where(x => (x.LevelType == Enum.LevelType.Mall || x.LevelType == Enum.LevelType.Shop)
                    || (x.LevelType == Enum.LevelType.Group && x.CreateLevelType == Enum.CreateLevelType.Distribution)));
                    break;
            }
            #endregion

            var projection = Projection.Include(x => x.ID).Include(x => x.RuleNo).Include(x => x.Name);

            return await GetListAsync(filter: filter, projection: projection, limit: 10);
        }
        #endregion

        #region 新增一条数据
        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(CouponRule entity)
        {
            await base.InsertAsync(entity);
        }
        #endregion

        #region 修改指定数据的冗余字段值
        /// <summary>
        /// 修改指定数据的冗余字段值
        /// </summary>
        /// <param name="platformID">渠道券模板ID</param>
        /// <param name="name">券模板名</param>
        /// <returns></returns>
        public async Task<CouponRule> UpdateRedundance(long platformID, string name)
        {
            var filter = Filter.Where(x => x.PlatformID == platformID && x.PlatformType == CouponBusiness.PLATFORMTYPE_VALUE);
            var update = Update.Set(x => x.Name, name);

            return await base.FindOneAndUpdateAsync(filter, update);
        }
        #endregion

        #region 根据platformID和固定platformType查询一条信息
        /// <summary>
        /// 根据platformID和固定platformType查询一条信息
        /// </summary>
        /// <param name="platformID">渠道券模板ID</param>
        /// <returns></returns>
        public async Task<CouponRule> GetByPlatformID(long platformID)
        {
            var filter = Filter.Where(x => x.PlatformID == platformID && x.PlatformType == CouponBusiness.PLATFORMTYPE_VALUE);
            return await GetAsync(filter);
        }
        #endregion

        #region 物理删除指定PlatformID的数据
        /// <summary>
        /// 物理删除指定PlatformID的数据
        /// </summary>
        /// <param name="platformID">渠道券模板ID</param>
        /// <returns></returns>
        public async Task DeleteByPlatformID(long platformID)
        {
            var filter = Filter.Where(x => x.PlatformID == platformID && x.PlatformType == CouponBusiness.PLATFORMTYPE_VALUE);
            await base.DeleteOneAsync(filter);
        }
        #endregion
    }
}

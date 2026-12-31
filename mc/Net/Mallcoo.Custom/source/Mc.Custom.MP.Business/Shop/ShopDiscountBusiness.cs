using Mc.Custom.Entity.Shop;
using Mc.Custom.Enum.Shop;
using Mc.Custom.MP.Repository.Shop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.Shop
{
    public class ShopDiscountBusiness
    {
        static ShopDiscountConfigRepository shopDiscountConfigRepository => MongoDB.Repository.RepositoryContainer.Resolve<ShopDiscountConfigRepository>();

        public static async Task<ShopDiscountConfig> GetAsync(long mallId, long ruleId, bool isDel = false)
        {
            return await shopDiscountConfigRepository.GetAsync(o => o.MallID == mallId && o.ID == ruleId && o.IsDel == isDel);
        }

        public static async Task<List<ShopDiscountConfig>> GetListAsync(long mallId, long? ruleId = null, string ruleName = null, ShopDiscountConfigStatus? status = null)
        {
            return await shopDiscountConfigRepository.GetListAsync(mallId, ruleId, ruleName, status);
        }

        public static async Task<Tuple<long, List<ShopDiscountConfig>>> GetListAsync(long mallId, long? ruleId, string ruleName, ShopDiscountConfigStatus? status, int pageIndex, int PageSize)
        {
            return await shopDiscountConfigRepository.GetPageListAsync(mallId, ruleId, ruleName, status, pageIndex: pageIndex, pageSize: PageSize);
        }

        public static async Task<Dictionary<long, List<long>>> ConflictCheck(ShopDiscountConfig entity)
        {
            Dictionary<long, List<long>> result = new Dictionary<long, List<long>>();
            var configs = await shopDiscountConfigRepository.GetListAsync(entity.MallID, null, status: ShopDiscountConfigStatus.Active, startTime: entity.StartTime, endTime: entity.EndTime);
            IEnumerable<long> sameShopIds = new List<long>();
            var mallcardTypes = entity.MallCardTypeDiscountList.Where(o => o.Discount > 0);
            foreach (var config in configs)
            {
                if (config.ID == entity.ID)
                {
                    continue;
                }
                if (config.Status != ShopDiscountConfigStatus.Active)
                {
                    continue;
                }

                //存在重复的会员等级
                var sameMallCardTypeIds = config.MallCardTypeDiscountList.Select(o => o.MallCardTypeID).Intersect(mallcardTypes.Select(o => o.MallCardTypeID));
                if (sameMallCardTypeIds.Count() > 0)
                {
                    //查找重复的商户ID
                    var tempList = config.ShopIDs.Intersect(entity.ShopIDs);
                    if (tempList != null && tempList.Count() > 0)
                    {
                        sameShopIds = sameShopIds.Concat(tempList);
                    }
                    if (sameShopIds != null && sameShopIds.Count() > 0)
                    {
                        foreach (var mallcardTypeId in sameMallCardTypeIds)
                        {
                            if (result.ContainsKey(mallcardTypeId))
                            {
                                result[mallcardTypeId] = result[mallcardTypeId].Union(sameShopIds).ToList();
                            }
                            else
                            {
                                result.Add(mallcardTypeId, sameShopIds.ToList());
                            }

                        }
                    }
                }
            }
            return result;
        }

        public static async Task Save(ShopDiscountConfig entity)
        {
            //编辑后的状态为冻结
            entity.Status = ShopDiscountConfigStatus.Freeze;
            if (entity.ID == 0)
            {
                entity.CreateTime = DateTime.Now;
                entity.UpdateTime = DateTime.Now;
                await shopDiscountConfigRepository.InsertAsync(entity);
            }
            else
            {
                entity.UpdateTime = DateTime.Now;
                entity.Updator = entity.Creator;
                entity.UpdatorID = entity.CreatorID;
                var old_entity = await shopDiscountConfigRepository.GetAsync(o => o.ID == entity.ID);
                entity.Status = old_entity.Status;
                entity.CreateTime = old_entity.CreateTime;
                entity.Creator = old_entity.Creator;
                entity.CreatorID = old_entity.CreatorID;
                await shopDiscountConfigRepository.UpdateOneAsync(o => o.ID == entity.ID, entity);
            }
        }
        public static async Task ChangeStatusAsync(ShopDiscountConfig entity)
        {
            await shopDiscountConfigRepository.ChangeStatusAsync(entity);
        }

        public static async Task Delete(ShopDiscountConfig entity)
        {
            await shopDiscountConfigRepository.Delete(entity);
        }
    }
}

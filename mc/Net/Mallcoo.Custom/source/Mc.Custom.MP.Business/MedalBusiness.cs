using Mc.Custom.Entity;
using Mc.Custom.Entity.YDYun;
using Mc.Custom.Enum;
using Mc.Custom.MP.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 勋章
    /// </summary>
    public class MedalBusiness
    {
        private static MedalRepository medalRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MedalRepository>(); }
        }


        public static async Task<Medal> GetMedalById(long id)
        {
            return await medalRepository.GetAsync(e => e.ID == id && !e.IsDel);
        }

        public static async Task Update(Medal model)
        {
            await medalRepository.UpdateOneAsync(e => e.ID == model.ID, model);
        }

        public static async Task Insert(Medal model)
        {
            await medalRepository.InsertAsync(model);
        }

        public static async Task<Tuple<long, List<Medal>>> GetMedalList(long mallId, Status? status, string name, int pageIndex, int pageSize)
        {
            try
            {
                var filter = MedalRepository.Filter.Where(e => e.MallID == mallId && !e.IsDel);
                if (status.HasValue)
                {
                    filter = MedalRepository.Filter.And(filter, MedalRepository.Filter.Where(e => e.Status == status));
                }
                if (!string.IsNullOrEmpty(name))
                {
                    filter = MedalRepository.Filter.And(filter, MedalRepository.Filter.Where(e => e.Name.Contains(name)));
                }

                var count = await medalRepository.CountAsync(filter);
                var list = await medalRepository.GetListAsync(filter, sort: MedalRepository.Sort.Descending(e => e.Order), limit: pageSize, skip: (pageIndex - 1) * pageSize);
                return new Tuple<long, List<Medal>>(count, list);
            }
            catch (Exception ex)
            {

            }

            return null;
        }

        public static async Task<bool> UpdateMedalStatus(Medal medal)
        {
            var filter = MedalRepository.Filter.Where(e => e.ID == medal.ID);
            var updator = Builders<Medal>.Update.Set(e => e.Status, medal.Status)
                .Set(e => e.IsSendCoupon, medal.IsSendCoupon).Set(e => e.SendCoupon, medal.SendCoupon)
                 .Set(e => e.IsSendBonus, medal.IsSendBonus).Set(e => e.SendBonus, medal.SendBonus)
                  .Set(e => e.IsSendGames, medal.IsSendGames).Set(e => e.SendGames, medal.SendGames)
                  .Set(e => e.IsDel, medal.IsDel).Set(e => e.UpdateTime, medal.UpdateTime)
                .Set(e => e.UpdatorID, medal.UpdatorID).Set(e => e.Updator, medal.Updator);
            return await medalRepository.FindOneAndUpdateAsync(filter, update: updator) != null;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="medal"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateVoucher(Medal medal)
        {
            var filter = MedalRepository.Filter.Where(e => e.ID == medal.ID);
            var updator = Builders<Medal>.Update.Set(e => e.IsDel, medal.IsDel)
                .Set(e => e.SendCoupon, medal.SendCoupon);
            return await medalRepository.FindOneAndUpdateAsync(filter, update: updator) != null;
        }
    }
}

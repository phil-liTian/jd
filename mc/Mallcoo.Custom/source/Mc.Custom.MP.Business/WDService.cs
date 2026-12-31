using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.JNWD;
using Mc.Custom.Entity.XC;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class WDService: BaseBusiness
    {
        private static MLong_CustomRepostory<WDShopMember> JNWDShopMemberRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<WDShopMember>>();
        private static MLong_CustomReportRepostory<WDMembershipAgreement> WDMembershipAgreementRepo = RepositoryContainer.Resolve<MLong_CustomReportRepostory<WDMembershipAgreement>>();
        public async Task<Tuple<List<WDShopMember>,long>> ShopMenberList(long Mallid,long? ShopId, string ShopName,string Mobile, string CardNo, int pageIndex = 0, int pageSize = 10)
        {

            Expression<Func<WDShopMember, bool>> filter = x => x.IsDel == false && x.MallID == Mallid;
            if (ShopId.HasValue && ShopId.Value > 0)
            {
                filter = filter.And(x => x.ShopId == ShopId.Value);
            }
            else if (!string.IsNullOrEmpty(ShopName))
            {
                filter = filter.And(x => x.ShopName.Contains(ShopName));
            }
            if (!string.IsNullOrEmpty(Mobile))
            {
                filter = filter.And(x => x.Mobile == Mobile);
            }
            if(!string.IsNullOrEmpty(CardNo))
            {
                filter = filter.And(x => x.CardNo.Contains(CardNo));
            }
            return await JNWDShopMemberRepo.TupleList(filter,null, x => x.JoinTime, SortType.Descending, pageIndex: pageIndex, pageSize: pageSize);
        }
        public async Task<WDMembershipAgreement> GetAgreement(long Mallid)
        {
            var entity = await WDMembershipAgreementRepo.GetAsync(x => x.MallID == Mallid && !x.IsDel);
            if (entity == null)
            {
                entity = new WDMembershipAgreement() { MallID = Mallid };
            }
            return entity;
        }
        public async Task<bool> SaveAgreement(long Mallid,string title,string content)
        {
            var entity = await WDMembershipAgreementRepo.GetAsync(x => x.MallID == Mallid && !x.IsDel);
            if (entity == null)
            {
                entity = new WDMembershipAgreement()
                {
                    Content = content,
                    IsDel = false,
                    MallID = Mallid,
                    Title = title
                };
                await WDMembershipAgreementRepo.InsertAsync(entity);
            }
            else
            {
                entity.Content = content;
                entity.Title = title;
                await WDMembershipAgreementRepo.UpdateOneAsync(x => x.MallID == entity.MallID, entity);
            }
            return true;
        }
    }
}

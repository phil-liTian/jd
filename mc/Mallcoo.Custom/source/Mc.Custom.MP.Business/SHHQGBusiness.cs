using Mc.Custom.Entity.SHHQG;
using Mc.Custom.MP.Repository.SHHQG;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class SHHQGBusiness
    {
        private static SHHQGVirtualCardsRepository VirtualCards
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<SHHQGVirtualCardsRepository>(); }
        }

        public static async Task<Tuple<long, List<SHHQGVirtualCards>>> GetCardList(long mallid, string CardNo, string Mobile, string CardCode, int pageIndex = 1, int pageSize = 10)
        {


            var filter = SHHQGVirtualCardsRepository.Filter.Where(e => e.MallID == mallid);

            if (!string.IsNullOrEmpty(CardNo))
            {
                filter = SHHQGVirtualCardsRepository.Filter.And(filter, SHHQGVirtualCardsRepository.Filter.Where(e => e.CardNo == CardNo));
            }
            if (!string.IsNullOrEmpty(CardCode))
            {
                filter = SHHQGVirtualCardsRepository.Filter.And(filter, SHHQGVirtualCardsRepository.Filter.Where(e => e.CardCode == CardCode));
            }
            if (!string.IsNullOrEmpty(Mobile))
            {
                filter = SHHQGVirtualCardsRepository.Filter.And(filter, SHHQGVirtualCardsRepository.Filter.Where(e => e.Mobile == Mobile));
            }


            var sort = SHHQGVirtualCardsRepository.Sort.Descending(e => e.ID);

            if (pageIndex == 0)
            {
                var allList = await VirtualCards.GetListAsync(filter, sort: sort);
                return new Tuple<long, List<SHHQGVirtualCards>>(0, allList);
            }

            var list = await VirtualCards.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            var count = await VirtualCards.CountAsync(filter);

            return new Tuple<long, List<SHHQGVirtualCards>>(count, list);
        }

        public static async void RefreshBalance(long mallid, string CardCode, long UserID, string Balance)
        {
            await VirtualCards.FindOneAndUpdateAsync(s => s.MallID == mallid && s.UserID == UserID && s.CardCode == CardCode && s.Status == 0, x => x.Set(u => u.Balance, Balance));
        }
    }
}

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
using Mc.Custom.Entity.XYTGH;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 关键字
    /// </summary>
    public class XYTGHMPCouponSettingLogBusiness
    {
        private static XYTGHMPCouponSettingLogRepository repo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<XYTGHMPCouponSettingLogRepository>(); }
        }


        public static async Task<XYTGHMPCouponSettingLog> GetAsync(long id)
        {
            return await repo.GetAsync(e => e.ID == id);
        }

        public static async Task Insert(XYTGHMPCouponSettingLog model)
        {
            await repo.InsertAsync(model);
        }

        public static async Task<Tuple<long, List<XYTGHMPCouponSettingLog>>> GetList(long mallId, int pageIndex, int pageSize)
        {
            var filter = XYTGHMPCouponSettingLogRepository.Filter.Where(e => e.MallID == mallId);

            //if (!string.IsNullOrEmpty(keyword))
            //{
            //    filter = XYTGHMPCouponSettingLogRepository.Filter.And(filter, XYTGHMPCouponSettingLogRepository.Filter.Where(e => e.Name.Contains(keyword)));
            //}
            //if (status.HasValue)
            //{
            //    filter = XYTGHMPCouponSettingLogRepository.Filter.And(filter, XYTGHMPCouponSettingLogRepository.Filter.Where(e => e.Status == status));
            //}

            var count = await repo.CountAsync(filter);
            var list = await repo.GetListAsync(filter, sort: XYTGHMPCouponSettingLogRepository.Sort.Descending(e => e.Time), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<XYTGHMPCouponSettingLog>>(count, list);
        }
    }
}

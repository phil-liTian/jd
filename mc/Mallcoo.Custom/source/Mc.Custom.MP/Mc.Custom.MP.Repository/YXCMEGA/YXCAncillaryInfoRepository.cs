using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.YXCMEGA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.YXCMEGA
{
    public class YXCAncillaryInfoRepository : CustomBaseRepository_Mongo<YXCAncillaryInfo, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public YXCAncillaryInfoRepository() : base()
        {

        }
        #endregion
        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.YXCMEGA.YXCAncillaryInfo")]
        public async Task UpdateSettingAsync(long id, YXCAncillaryInfo model)
        {
            await UpdateOneAsync(e => e.ID == id, model);
        }

        /// <summary>
        /// 获取列表分页数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<YXCAncillaryInfo>, long>> GetAncillaryInfoList(long mallID, int pageIndex, int pageSize, string cardNo, long? uid, string title, DateTime? TimeStart, DateTime? TimeEnd, int? Status, string Name, string Gender, string Birthday, string Age, string IDNum, string Email, string Education, string Occupation, string Mobile, string CorporateName, string Remark1, string Remark2, string Remark3, string Remark4, string Remark5)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.IsDel == false);
            if (!string.IsNullOrEmpty(title))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Title.Contains(title)));
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                filter = Filter.And(filter, Filter.Where(o => o.CardNo == cardNo));
            }
            if (uid.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.UID == uid.Value));
            }
            if (TimeStart.HasValue)
            {
                filter = Filter.And(filter, Filter.Gte(e => e.CreateTime, TimeStart.Value));
            }
            if (TimeEnd.HasValue)
            {
                var endtime = TimeEnd.Value.AddDays(1).AddSeconds(-1);
                filter = Filter.And(filter, Filter.Lte(e => e.CreateTime, endtime));
            }
            if (Status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.MemberTagState == Status || x.CRMTagState == Status));
            }
            if (!string.IsNullOrEmpty(Name))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Name.Contains(Name)));
            }
            if (!string.IsNullOrEmpty(Gender))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Gender == Gender));
            }
            if (!string.IsNullOrEmpty(Birthday))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Birthday == Birthday));
            }
            if (!string.IsNullOrEmpty(Age))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Age == Age));
            }
            if (!string.IsNullOrEmpty(IDNum))
            {
                filter = Filter.And(filter, Filter.Where(o => o.IDNum == IDNum));
            }
            if (!string.IsNullOrEmpty(Email))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Email == Email));
            }
            if (!string.IsNullOrEmpty(Education))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Education.Contains(Education)));
            }
            if (!string.IsNullOrEmpty(Occupation))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Occupation.Contains(Occupation)));
            }
            if (!string.IsNullOrEmpty(Mobile))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Mobile == Mobile));
            }
            if (!string.IsNullOrEmpty(CorporateName))
            {
                filter = Filter.And(filter, Filter.Where(o => o.CorporateName.Contains(CorporateName)));
            }
            if (!string.IsNullOrEmpty(Remark1))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Remark1 == Remark1));
            }
            if (!string.IsNullOrEmpty(Remark2))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Remark2 == Remark2));
            }
            if (!string.IsNullOrEmpty(Remark3))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Remark3 == Remark3));
            }
            if (!string.IsNullOrEmpty(Remark4))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Remark4 == Remark4));
            }
            if (!string.IsNullOrEmpty(Remark5))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Remark5 == Remark5));
            }

            var count = await base.CountAsync(filter);
            var sort = Sort.Descending(x => x.UpdateTime);

            if (pageIndex == 0)
            {
                var allList = await base.GetListAsync(filter, sort: sort);
                return new Tuple<List<YXCAncillaryInfo>, long>(allList, 0);
            }

            var list = await base.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<YXCAncillaryInfo>, long>(list, count);

        }


    }
}

using Mc.Custom.Entity.MemberQuest;
using Mc.Custom.MP.Repository.MemberPro;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class MemberProBusiness
    {
        private static MemberPlusPrivilegeRepository memberPlusPrivilegeRepository => RepositoryContainer.Resolve<MemberPlusPrivilegeRepository>();

        public async static Task<List<MemberPlusPrivilege>> GetPrivilegeList(long mallId, int status = 1, bool del = false)
        {
            return await memberPlusPrivilegeRepository.GetListAsync(o => o.MallID == mallId && o.Status == status && o.Del == del);
        }
    }
}

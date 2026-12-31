using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.Service.ContractModel.XTD;
using Mc.Custom.Entity.XTD;
using Mc.Custom.Enum.XTD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.XTD
{
    public class XTDMemberDayRepo : CustomBaseRepository_Mongo<XTDMemberDay, long>
    {
        public async Task<XTDMemberDay> GetXTDMemberDay(long maillID) 
        {
            return await base.GetAsync(o => o.MallID == maillID && o.Status== PublishStatus.Publish && o.IsDel == false);
        }
    }
}

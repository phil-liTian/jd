using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Tuan.API.ContractModel.Message;

namespace Mc.Tuan.Service.Abstract
{
    public interface IApplyMsgService
    {
        Task<ApplyTuanMsgV2Response> Apply(long uid, long tuanid);
        Task<ApplyTuanMsgV2Response> Canceled(long uid, long tuanid);
        Task<bool> Exists(long uid, long tuanid, int version = 0, long beginTime = 0L);
    }
}

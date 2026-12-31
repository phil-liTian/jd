using Mc.Custom.Entity.Logs;
using Mc.Custom.MP.Repository.Logs;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.Logs
{
    public class QRBonusErrorLogBusiness
    {
        private static QRBonusErrorLogRepository repository => RepositoryContainer.Resolve<QRBonusErrorLogRepository>();

        public static async Task<Tuple<List<QRBonusErrorLog>, long>> GetListAsync(long mallId, int? code, string money, string shopCode, bool codeNotEqual = false, int pageIndex = 1, int pageSize = 10)
        {
            return await repository.GetListAsync(mallId, code, money, shopCode, pageIndex, pageSize, codeNotEqual);
        }
    }
}

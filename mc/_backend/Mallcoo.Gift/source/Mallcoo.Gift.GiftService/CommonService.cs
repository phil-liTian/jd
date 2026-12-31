using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Gift.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Gift.GiftService
{
    public class CommonService
    {
        private static GiftOrderLogRepo giftOrderLogRepo = RepositoryContainer.Resolve<GiftOrderLogRepo>();

        public static async Task InsertLog(GiftOrder etLog, GiftOrderLogStatus status, string thirdLog, string desc,string serviceName)
        {
            var log = new GiftOrderLog
            {
                MallID = etLog.MallID,
                GiftID = etLog.GiftID,
                Mobile = etLog.Mobile,
                OrderID = etLog.ID,
                OrderNo = etLog.OrderNo,
                UID = 0,
                UserName = serviceName,
                CreateTime = DateTime.Now,
                OperationDesc = desc,
                ThirdLog = thirdLog,
                Status = status
            };

            await giftOrderLogRepo.InsertAsync(log);
        }
    }
}

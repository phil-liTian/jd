using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Gift.Repository;

namespace Mc.Gift.Service.API.Job
{
    public class CommonService
    {
        private GiftOrderLogRepo _giftOrderLogRepo;
        public CommonService(GiftOrderLogRepo giftOrderLogRepo) {
            this._giftOrderLogRepo = giftOrderLogRepo;
        }
    

        public  async Task InsertLog(GiftOrder etLog, GiftOrderLogStatus status, string thirdLog, string desc, string serviceName)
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

            await _giftOrderLogRepo.InsertAsync(log);
        }
    }
}

using Mallcoo;
using Mc.Mall.Code;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Entity.QualificationDiscount;
using Mc.Park.Service.Repository;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class BJHJServiceBase : BaseDiscountService
    {
        public virtual string SecretKey => "20231205112552";
        public virtual string UserName => "MK";
        public virtual string KcMallID => "000001";
        public virtual string Extend_Vipcode => "002301";

        protected List<string> CreatePublicData(string jsondata, string crmmethodname, string secretKey = "", string userName = "")
        {
            var timeNow = DateTime.Now;
            var SecretKeyMC = SecretKey;
            if (!string.IsNullOrWhiteSpace(secretKey))
            {
                SecretKeyMC = secretKey;
            }
            var userNameMC = UserName;
            if (!string.IsNullOrWhiteSpace(userName))
            {
                userNameMC = userName;
            }
            var sign = (crmmethodname + jsondata + timeNow.ToTimestamp() + SecretKeyMC).MD5EncryptBJHJ().ToLower();
            List<string> param = new List<string>()
            {
                timeNow.ToString("yyyyMMdd"),
                timeNow.ToString("HHmmss"),
                crmmethodname,
                userNameMC,
                timeNow.ToTimestamp(),
                sign,
                jsondata.Replace("\"","\\\""),
            };
            return param;
        }
        
        public async Task<DZCommonRightSet> GetModel(long mallId, long parkId)
        {
          return await dzCommonRightsSetRepo.GetAsync(x => x.MallID == mallId && x.ParkID == parkId);
        }

        /// <summary>
        /// 插入记录,注意订单号排重
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task InsertDiscountUseInfo(ParkFeeOrder order, string rightID, int type, string orderRecord, double amount)
        {
            DZDiscountUseInfo dzDiscountUseInfo = new DZDiscountUseInfo();
            dzDiscountUseInfo.MallID = order.MallID;
            dzDiscountUseInfo.ParkID = order.ParkID;
            dzDiscountUseInfo.PlateNo = !string.IsNullOrEmpty(order.PlateNo) ? order.PlateNo : order.Barcode;
            dzDiscountUseInfo.Type = type;
            dzDiscountUseInfo.OrderID = order.ID;
            dzDiscountUseInfo.UID = order.UID;
            dzDiscountUseInfo.OrderRecord = orderRecord;
            dzDiscountUseInfo.Identify = rightID;
            dzDiscountUseInfo.Amount = (int)amount;
            dzDiscountUseInfo.Minutes = 0;
            await dzDiscountUseInfoRepo.InsertAsync(dzDiscountUseInfo);
        }

        public async Task DeleteDiscountUseInfo(ParkFeeOrder order, int type)
        {
            await dzDiscountUseInfoRepo.DeleteOneAsync(x => x.MallID == order.MallID && x.ParkID == order.ParkID && x.OrderID == order.ID && x.UID == order.UID && x.Type == type);
        }

        /// <summary>
        /// 获取使用记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="parkId"></param>
        /// <param name="uid"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<List<DZDiscountUseInfo>> GetRecordList(long mallId, long parkId, long uid, int type)
        {
            return await dzDiscountUseInfoRepo.GetListAsync(x => x.MallID == mallId && x.ParkID == parkId && x.UID == uid && x.Type == type && x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date);
        }
    }
}

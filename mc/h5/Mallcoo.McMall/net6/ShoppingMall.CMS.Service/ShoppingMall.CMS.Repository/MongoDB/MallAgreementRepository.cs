using ShoppingMall.Entity.Agreement;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    public class MallAgreementRepository : ShoppingMallBaseRepository_Mongo<MallAgreement, long>
    {

        /// <summary>
        /// 获取对象
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public MallAgreement GetInfoByMallId(long mallId)
        {
            return base.Get(o => o.MallID == mallId);
        }
        /// <summary>
        /// 新增或修改协议
        /// </summary>
        /// <param name="m"></param>
        public long SaveModel(MallAgreement m)
        {
            if (m.ID == 0)
            {
                var info = base.Get(o => o.MallID == m.MallID);
                if (info != null)
                {
                    throw new Exception("参数错误");
                }
                base.Insert(m);
                return m.ID;
            }
            else
            {
                var info = base.Get(o => o.ID == m.ID && o.MallID == m.MallID);
                info.Title = m.Title;
                info.Content = m.Content;
                info.UpdateTime = m.UpdateTime;
                info.Updator = m.Updator;
                info.UpdatorID = m.UpdatorID;
                base.UpdateOne(o => o.ID == info.ID && o.MallID == m.MallID, info);
                return info.ID;
            }
        }

        /// <summary>
        /// 添加用户点击记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="sr"></param>
        public void SetRecord(long mallId, ShopRecord sr)
        {
            var info = base.Get(o => o.MallID == mallId);
            ShopRecord shopRecord = null;
            if (info.Records != null)
                shopRecord = info.Records.FirstOrDefault(o => o.ShopId == sr.ShopId);
            else
                info.Records = new List<ShopRecord>();
            if (shopRecord == null)
            {
                info.Records.Add(sr);
                base.UpdateOne(o => o.ID == info.ID && o.MallID == mallId, info);
            }
        }
    }
}

using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Community;
using Mc.Custom.Entity.Deposit;
using MongoDB.Driver;
using RabbitMQ.Client.Framing.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mc.Custom.MP.Repository
{
    public class DepositConfigRepository : CustomBaseRepository_Mongo<DepositConfig, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public DepositConfigRepository() : base()
        {

        }
        #endregion


        [BzLogAdviceAsync(
         BzType = 37,
         ConnName = "MongoDB_SP_Mall",
         DBName = "SP_Custom",
         EntityName = "Mc.Custom.Entity.Deposit.DepositConfig")]
        public async Task<bool> UpdateConfig(long id, DepositConfig entity)
        {
            if (id > 0)
            {
                UpdateDefinition<DepositConfig> update = Update.Set(x => x.UpdateTime, entity.UpdateTime).Set(x => x.Updator, entity.Updator).Set(x => x.UpdatorID, entity.UpdatorID)
                    .Set(x => x.TelType, entity.TelType).Set(x => x.Code, entity.Code).Set(x => x.CodeNumber, entity.CodeNumber).Set(x => x.PhoneNumber, entity.PhoneNumber).Set(x => x.Notes, entity.Notes)
                    .Set(x => x.CardImage, entity.CardImage).Set(x => x.Description, entity.Description).Set(x => x.Agreement, entity.Agreement);
                return await FindOneAndUpdateAsync(x => x.ID == id, entity) != null;
            }
            return await UpdateOneAsync(x => x.ID == id, entity) != null;
        }


    }
    public class DepositCouponOrderRepository : CustomBaseRepository_Mongo<DepositCouponOrder, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public DepositCouponOrderRepository() : base()
        {

        }
        #endregion

    }

    public class DepositShopRepository : CustomBaseRepository_Mongo<DepositShop, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public DepositShopRepository() : base()
        {

        }
        #endregion

    }


    public class DepositExchangeConfigRepository : CustomBaseRepository_Mongo<DepositExchangeConfig, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public DepositExchangeConfigRepository() : base()
        {

        }
        #endregion

        /// <summary>
        /// 编辑
        /// </summary>
        /// <returns></returns>
        [BzLogAdviceAsync(
          BzType = 37,
          ConnName = "MongoDB_SP_Mall",
          DBName = "SP_Custom",
          EntityName = "Mc.Custom.Entity.Deposit.DepositExchangeConfig")]
        public async Task<bool> UpdateExchangeConfig(long id, DepositExchangeConfig entity)
        {
            UpdateDefinition<DepositExchangeConfig> update = Update.Set(x => x.UpdateTime, entity.UpdateTime).Set(x => x.Updator, entity.Updator).Set(x => x.UpdatorID, entity.UpdatorID)
                              .Set(x => x.ShopID, entity.ShopID).Set(x => x.ShopName, entity.ShopName).Set(x => x.Bonus, entity.Bonus).Set(x => x.Amount, entity.Amount).Set(x => x.BonusExchangeDes, entity.BonusExchangeDes)
                              .Set(x => x.StartTime, entity.StartTime).Set(x => x.EndTime, entity.EndTime);
            return await FindOneAndUpdateAsync(x => x.ID == id, entity) != null;
        }
    }


    public class DepositExchangeOrderRepository : CustomBaseRepository_Mongo<DepositExchangeOrder, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public DepositExchangeOrderRepository() : base()
        {

        }
        #endregion

    }

}

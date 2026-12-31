using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 商场基础配置刷数据
    /// </summary>
    public class MallConfigFlushBusiness
    {
        #region GetInstance
        private static Lazy<MallConfigFlushBusiness> _lazy = new Lazy<MallConfigFlushBusiness>(() => { return new MallConfigFlushBusiness(); });
        public static MallConfigFlushBusiness GetInstance => _lazy.Value;
        private MallConfigFlushBusiness() { }
        #endregion

        #region Init
        /// <summary>
        /// 商场基础配置
        /// </summary>
        private MallConfigRepository MallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        ExpressRepository ExpressRep => RepositoryContainer.Resolve<ExpressRepository>();

        CellarDeliveryDetailRepository cellarDeliveryDetailRep => RepositoryContainer.Resolve<CellarDeliveryDetailRepository>();
        #endregion

        public void Flush()
        {
            //获取所有 积分商城中的商场
            List<MallConfig> mallConfigList = MallConfigRep.GetList(x => x.IsPointMall);
            if (mallConfigList == null || mallConfigList.Count == 0)
            {
                Console.WriteLine("未获取到 属于积分商城的商场");
                return;
            }
            Console.WriteLine("共获取到“{0}”个商场的基础配置，开始处理数据", mallConfigList.Count);

            foreach (var mallConfig in mallConfigList)
            {
                //防止重复刷数据
                if (mallConfig.ProductMoney >= 1) { continue; }

                mallConfig.ProductMoney = mallConfig.ProductMoney * 100;
                mallConfig.ProductBonus = mallConfig.ProductBonus * 100;

                MallConfigRep.UpdateOne(x => x.ID == mallConfig.ID, mallConfig);
            }

            Console.WriteLine("恭喜，全部流程处理完成");
        }


        public string Express(long expressId)
        {
            var expressList = ExpressRep.GetList(x => x.MallID == 12317 && x.SourceType == Enum.Express.SourceType.WineCellar && x.CompanyCode == "shunfeng" && x.ID != 55401);
            if (expressList.Count == 0)
            {
                throw new Exception("数据不存在");
            }
            foreach (var express in expressList)
            {
                var detail = cellarDeliveryDetailRep.Get(x => x.ID == express.OrderID);
                if (detail == null) { continue; }
                Helper.SubscribeKuaidi100(express, detail.ReceiverPhone);
            }
            return expressList.Count + "";
        }

        public void UpdAllowThirdProductTypeList(long mallId, ProductSource3TP productSource3TP)
        {
            var mallConfig = MallConfigRep.Get(x => x.MallID == mallId);
            if (mallConfig == null)
            {
                throw new Exception("商场未配置");
            }
            if (mallConfig.AllowThirdProductTypeList == null)
            {
                mallConfig.AllowThirdProductTypeList = new List<ProductSource3TP>();
            }
            if (mallConfig.AllowThirdProductTypeList.Contains(productSource3TP))
            {
                throw new Exception("已配置");
            }
            mallConfig.AllowThirdProductTypeList.Add(productSource3TP);
            MallConfigRep.UpdateOne(x => x.MallID == mallId, x => x.Set(t => t.AllowThirdProductTypeList, mallConfig.AllowThirdProductTypeList));
        }
    }
}

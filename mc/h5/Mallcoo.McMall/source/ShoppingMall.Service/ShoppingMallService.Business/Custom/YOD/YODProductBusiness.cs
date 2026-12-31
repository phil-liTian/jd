using Mallcoo.Lib.Enum;
using ShoppingMall.ContractModel.Custom.YOD.VO;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo.Custom;
using ShoppingMall.Service.Repository.Mongo.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMallService.Business.Custom.YOD
{
    /// <summary>
    /// 酉无忌分销 商品相关
    /// </summary>
    public class YODProductBusiness
    {
        #region GetInstance
        private static Lazy<YODProductBusiness> _instance = new Lazy<YODProductBusiness>(() => new YODProductBusiness());

        public static YODProductBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 定制单
        /// </summary>
        CustomActivityRepository customActivityRep => RepositoryContainer.Resolve<CustomActivityRepository>();


   
        #endregion


        /// <summary>
        /// 获取活动商品列表
        /// </summary>
        /// <param name="mallID"></param>
        public List<YODGetProductNewArrivalVO> GetProductList(long mallID) {
            var data = new List<YODGetProductNewArrivalVO>();
            //暂时只能私定版商品可以分销
            var actList= customActivityRep.GetList(x => x.MallID == mallID && x.Status == Status.Normal && x.IsOnline);
            var productIds = actList.Select(x => x.ProductID).ToList();
            using (UnitOfWork work=new UnitOfWork())
            {
                data = work.ProductRep.GetList(x => x.MallID == mallID && productIds.Contains(x.ID) && x.Status == Status.Normal).Select(x => new YODGetProductNewArrivalVO
                {
                    ProductID=x.ID,
                    ProductName=x.Name
                }).ToList();
            }
            return data;
        }

     
    }
}

using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.HeYue.Request;
using ShoppingMall.ContractModel.HeYue.Response;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Service.JDWorldwide;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Service.Repository.Mongo.HaiGuan;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service
{
    /// <summary>
    /// 秒杀相关
    /// </summary>
    public class SeckillService
    {
        #region GetInstance
        private static Lazy<SeckillService> lazy = new Lazy<SeckillService>(() => { return new SeckillService(); });
        private SeckillService() { }
        public static SeckillService GetInstance => lazy.Value;
        #endregion


        #region 仓储

        private SeckillRepository seckillRep => RepositoryContainer.Resolve<SeckillRepository>();

     

        #endregion

        /// <summary>
        /// 和悦获取秒杀下拉选择
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<GetHYSeckillSelectModel>> GetSeckillForSelect(GetHYSeckillSelectRequest request)
        {
            var list = seckillRep.GetList(request.MallID, request.ShopID);
            List<GetHYSeckillSelectModel> data = (from a in list
                                                    select new GetHYSeckillSelectModel
                                                    {
                                                        ID = a.ID,
                                                        Name = a.Name,
                                                        Sort = a.Rank
                                                    }).ToList();
            return ResponseModel<List<GetHYSeckillSelectModel>>.Success(data);
        }

        /// <summary>
        /// 和悦获取秒杀详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetHYSeckillDetailModel> GetDetail(GetHYSeckillDetailRequest request)
        {
            var seckill = seckillRep.Get(x=>x.ID==request.SeckillID&&x.MallID==request.MallID&&x.ShopID==request.ShopID&&x.Status==Mallcoo.Lib.Enum.Status.Normal);
            if (seckill == null) {
                return ResponseModel<GetHYSeckillDetailModel>.Fail("参数错误，未查询到指定活动");
            }
            return ResponseModel<GetHYSeckillDetailModel>.Success(ModelConverter.ConvertObject<Seckill, GetHYSeckillDetailModel>(seckill));
        }
    }
}

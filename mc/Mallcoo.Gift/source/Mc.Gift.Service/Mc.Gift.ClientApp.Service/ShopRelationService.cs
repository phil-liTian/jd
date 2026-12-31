using Mc.Gift.ClientApp.Service.ContractModel;
using Mc.Gift.Entity;
using Mc.Gift.MP.Repository;
using MongoDB.Repository;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service
{
    public class ShopRelationService
    {
        #region 商户和礼品的中间表
        private ShopGiftRelationRepo shopGiftRelationRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopGiftRelationRepo>();
            }
        }

        private GiftInfoRepo giftInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GiftInfoRepo>();
            }
        }

        private MallShopRelationRepo mallShopRelationRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallShopRelationRepo>();
            }
        }

        private GiftCategoryRepo categoryRepo = new GiftCategoryRepo();

        public async Task<ResponseModel> UpdateRelation(ShopRelationMqRequest request)
        {
            if (request.PutInChannelID != 10)
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = $"渠道ID{request.PutInChannelID}不为10"
                };
            }
            //先删除之前的老数据
            await DeleteShopGift(request);
            await UpdateShopGift(request);
            return new ResponseModel() { };
        }
        /// <summary>
        /// 更新中间表
        /// </summary>
        /// <param name="cvrInfo">券模板信息</param>
        /// <param name="promotionID">优惠ID</param>
        /// <param name="picmID">投放ID</param>
        /// <returns></returns>
        public async Task UpdateShopGift(ShopRelationMqRequest request)
        {
            if (request.ShopIDList == null || request.ShopIDList.Count < 1) { return; }
            if (request.OperateType == 1)
            {
                return;
            }
            #region 批量新增商户与优惠的关系数据

            List<ShopGiftRelation> spList = new List<ShopGiftRelation>();
            ShopGiftRelation sp;
            foreach (var shopId in request.ShopIDList)
            {
                await mallShopRelationRepo.FindOneAndUpdateAsync(x => x.MallID == request.MallID & x.ShopID == shopId, new MallShopRelation()
                {
                    MallID = request.MallID,
                    ShopID = shopId
                }, isUpsert: true);
                sp = new ShopGiftRelation();
                sp.CVRID = request.CVRID;
                sp.MallID = request.MallID;
                sp.GiftID = long.Parse(request.ThirdPartyID);
                sp.ShopID = shopId;
                sp.PICMID = request.PICMID;
                spList.Add(sp);
            }
            await shopGiftRelationRepo.InsertBatchAsync(spList);
            #endregion
        }
        /// <summary>
        /// 删除关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task DeleteShopGift(ShopRelationMqRequest request)
        {
            await shopGiftRelationRepo.DeleteManyAsync(x => x.MallID == request.MallID && x.PICMID == request.PICMID);
        }
        #endregion

        #region  更新商户信息
        /// <summary>
        /// 定时刷新商户是否含有礼品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel shopJob(RequestModel request)
        {
            var _ = Task.Run(async () =>
            {
                int count = 0, pageIndex = 1, pageSize = 100;
                do
                {
                    var shoplist = await mallShopRelationRepo.getList(pageIndex, pageSize);
                    if (shoplist == null)
                    {
                        count = 0;
                    }
                    else
                    {
                        count = shoplist.Count;
                        pageIndex++;
                        foreach (var item in shoplist)
                        {
                            var glist = await shopGiftRelationRepo.GetSGList(item.MallID, item.ShopID);
                            if (glist != null && glist.Count > 0)
                            {
                                var listGiftCategory = (await categoryRepo.GetListAsync(x => x.MallID == item.MallID && x.NoShowInList)).Select(x => x.ID).ToList();
                                var gIdlist = await giftInfoRepo.GetGIDList(item.MallID, glist.Select(x=>x.GiftID).ToList().Distinct().ToList(), listGiftCategory);
                                UpdateShopHasGift(item.MallID, new List<long>() { item.ShopID }, gIdlist != null && gIdlist.Count > 0);
                            }
                            else {
                                UpdateShopHasGift(item.MallID, new List<long>() { item.ShopID },false);
                            }
                            
                        }
                    }
                } while (count == pageSize);
            });
            return new ResponseModel() { 
               Code=1
            };
        }

        /// <summary>
        /// 更新商户是否含有礼品
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopIDList"></param>
        /// <param name="hasGift"></param>
        public void UpdateShopHasGift(long mallId, List<long> shopIDList, bool hasGift)
        {
            try
            {

                Mc.MallService.Client.APIClient.GetInstance.UpdateShopGift(new MallService.ContractModel.Request.UpdateShopGiftRequest()
                {
                    MallID = mallId,
                    ShopIDList = shopIDList,
                    HasGift = hasGift
                });
            }
            catch (Exception ex) { 
            
            }
            
        }
        #endregion
    }
}

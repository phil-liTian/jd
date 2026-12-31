using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.WanDa;
using Mc.Custom.Entity.JNWD;
using Mc.MallCardHelper;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.WebSockets;

namespace Mc.Custom.ClientApp.Service
{
    public class WanDaService:BaseBusiness
    {

        private static MallExtentionConfigRepo mallExtentionConfigRepo => RepositoryContainer.Resolve<MallExtentionConfigRepo>();
        private static MLong_CustomRepostory<WDShopMember> JNWDShopMemberRepo=> RepositoryContainer.Resolve<MLong_CustomRepostory<WDShopMember>>();
        private static MLong_CustomReportRepostory<WDMembershipAgreement> WDMembershipAgreementRepo = RepositoryContainer.Resolve<MLong_CustomReportRepostory<WDMembershipAgreement>>();


        /// <summary>
        /// 查询电子价签商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<QueryGoodsResponse> QueryGoods(QueryGoodsRequest request)
        {
            var goods_res = await Task.Factory.StartNew(() =>
                MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "GetGoodsList",
                    Args = new List<string> { request.Cid, (request.PageIndex - 1).ToString(), request.PageSize.ToString() }
                })).ConfigureAwait(false);
            if (goods_res.Data.IsSuccess)
            {
                var data_res = JsonConvert.DeserializeAnonymousType(goods_res.Data.Response,
                    new { totalRows = 0, list = new List<GoodOriginModel>() });
                // 预约地址
                var configUrl = await mallExtentionConfigRepo.GetConfigByMallIDAndKey(request.MallID, "WD_Goods_Detail_URL");
                var url = "";
                if(configUrl != null)
                {
                    url = configUrl.ConfigValue;
                }
                return new QueryGoodsResponse
                {
                    Data = data_res.list.Select(e=>new GoodModel {
                        goodsImg = e.goodsImg,
                        goodsName = e.goodsName,
                        url = url,
                        MemberPrice = e.MemberPrice,
                        Price = e.Price,
                        storeName = e.storeName
                    }).ToList(),
                    Count = data_res.totalRows
                };
            }
            return new QueryGoodsResponse
            {
                Data = new List<GoodModel>(),
                Count = 0
            };
        }

        /// <summary>
        /// 商户端查询当前商户的会员列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PageResponseModel<List<QueryShopMenber_UResponse>>> QueryUserByShop(QueryShopMenber_U request)
        {
            PageResponseModel<List<QueryShopMenber_UResponse>> result = new PageResponseModel<List<QueryShopMenber_UResponse>>();
            var list = await JNWDShopMemberRepo.TupleList(x => x.IsDel == false && x.MallID == request.Mallid && x.ShopId == request.ShopId, null, x => x.JoinTime, SortType.Descending, pageIndex: request.PageInfo.PageIndex, pageSize: request.PageInfo.PageSize);
            result.Data = list.Item1.Select(x => new QueryShopMenber_UResponse()
            {
                CardName = x.CardName,
                CardNo = x.CardNo,
                Mobile = x.Mobile
            }).ToList();
            result.Count = list.Item2;
            result.pageModel = request.PageInfo;
            return result;
        }

        /// <summary>
        /// 根据会员卡号，绑定该用户成功本店会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> BindShopMenber(BindShopMenberRequest request)
        {
           var shop= await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest() { MallID = request.Mallid, ShopID = request.ShopId });
            if (shop.Code != 1)
            {
                throw new Exception(shop.Message);
            }
            var userCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest() { MallID = request.Mallid, CardNO=request.CardNo });
            if (userCard.Code != 1)
            {
                throw new Exception(userCard.Message);
            }
            //var userInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest() { MallID = request.Mallid, UID = userCard.Data.UID }); 
            //if (userInfo.Code != 1)
            //{
            //    throw new Exception(userInfo.Message);
            //}
            try
            {
                var shopMenber =await JNWDShopMemberRepo.GetAsync(x => !x.IsDel && x.UserId == userCard.Data.UID && x.MallID == request.Mallid&&x.ShopId==request.ShopId);
                if (shopMenber != null)
                {
                    throw new Exception("当前用户已是该商户会员！");
                }

                await JNWDShopMemberRepo.InsertAsync(new WDShopMember()
                {
                    CardId = userCard.Data.CardTypeID.HasValue ? userCard.Data.CardTypeID.Value : 0,
                    CardName = userCard.Data.CardTitle,
                    CardNo = userCard.Data.CardNo,
                    IsDel = false,
                    MallID = request.Mallid,
                    MallName = shop.Data.MallName,
                    Mobile = userCard.Data.Mobile,
                    ShopId = request.ShopId,
                    ShopLogo = shop.Data.Logo,
                    ShopName = shop.Data.ShopName,
                    UserId = userCard.Data.UID,
                    //UserName = userInfo.Data.UserName,
                    JoinTime = DateTime.Now
                });
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 根据用户卡号，获取当前用户已授权商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<QueryShopMenber_SResponse>> QueryShopByUser(BaseMallIdUIDRequest request)
        {
            var list = await JNWDShopMemberRepo.GetListAsync(x => !x.IsDel && x.MallID == request.Mallid && x.UserId == request.UID);
            return list.Select(x => new QueryShopMenber_SResponse()
            {
                ShopId = x.ShopId,
                ShopLogo = x.ShopLogo,
                ShopName = x.ShopName
            }).ToList();
        }

        /// <summary>
        /// 获取当前商场配置的协议信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WDAgreementResponse> GetWDAgreement(BaseMallIdRequest request)
        {
          var entity=await  WDMembershipAgreementRepo.GetAsync(x => x.MallID == request.Mallid && !x.IsDel);
            if (entity == null)
            {
                throw new Exception("未配置协议");
            }
            return new WDAgreementResponse()
            {
                Content = entity.Content,
                Title = entity.Title
            };
        }
    }
}

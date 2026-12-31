using Mall.Entity;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Enum;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 公共方案
    /// </summary>
    public class CommonBusiness
    {
        #region GetInstance
        private static Lazy<CommonBusiness> _instance = new Lazy<CommonBusiness>(() => new CommonBusiness());

        public static CommonBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region Mall 相关

        /// <summary>
        /// 根据商场Id获取商场实体
        /// </summary>
        /// <param name="mallId">MallID</param>
        /// <returns></returns>
        public Mc.Mall.Entity.Mall Get(long mallId)
        {
            var request = new Mc.Common.Service.ContractModel.GetMallInfoRequest()
            {
                MallID = mallId
            };
            var response = Mc.Common.Service.Client.CommonServiceClient.GetInstance.GetMallInfo(request);
            Mc.Mall.Entity.Mall mallInfo = null;
            if (response.Code == 1)
            {
                mallInfo = new Mc.Mall.Entity.Mall()
                {
                    ID = response.Data.ID,
                    Name = response.Data.Name,
                    GroupID = response.Data.GroupID
                };
            }
            return mallInfo;
        }

        /// <summary>
        /// 获取商场的卡等级配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Mc.ClientUser.Service.ContractModel.MemberCardConfigResponse GetMemberCardConfig(long mallId)
        {
            var request = new Mc.ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallId,
            };
            var response = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfig(request);
            return response;
        }

        #endregion

        #region Shop 相关

        /// <summary>
        /// 获取商户详情
        /// </summary>
        /// <param name="id">shopID</param>
        /// <returns></returns>
        public Mall.Entity.Shop GetShop(long id)
        {
            #region 兼容虚拟商户
            if (id == RepositoryConfig.VirtulShopID)
            {
                return new Mall.Entity.Shop() { ID = RepositoryConfig.VirtulShopID, Name = RepositoryConfig.VirtulShopName };
            }
            #endregion

            var request = new Mc.Common.Service.ContractModel.GetShopInfoRequest() { ShopID = id };
            var response = Mc.Common.Service.Client.CommonServiceClient.GetInstance.GetShopInfo(request);
            Mall.Entity.Shop shopInfo = null;
            if (response.Code == 1)
            {
                shopInfo = ShopConvert(response.Data);
            }
            return shopInfo;
        }

        /// <summary>
        /// 获取商户详情集合
        /// </summary>
        /// <param name="ids">shopIDList</param>
        /// <param name="mallId">MallID</param>
        /// <returns></returns>
        public List<Mall.Entity.Shop> GetShopList(List<long> ids, long mallId)
        {
            var request = new Mc.Common.Service.ContractModel.GetShopInfoListRequest() { ShopIDs = ids, MallID = mallId };
            var response = Mc.Common.Service.Client.CommonServiceClient.GetInstance.GetShopInfoList(request);
            List<Mall.Entity.Shop> shopList = new List<Mall.Entity.Shop>();
            if (response.Code == 1)
            {
                foreach (var shopInfo in response.Data)
                {
                    var shop = ShopConvert(shopInfo);
                    shopList.Add(shop);
                }
            }

            return shopList;
        }

        /// <summary>
        /// 获取该商场下所有可用的商户信息
        /// </summary>
        /// <param name="mallID">MallID</param>
        /// <returns></returns>
        public List<Mall.Entity.Shop> GetShopListByMid(long mallID, Status status = Status.Normal)
        {
            Mc.Mall.Enum.Status st = (Mc.Mall.Enum.Status)status;
            var request = new Mc.Common.Service.ContractModel.GetShopInfoListRequest() { MallID = mallID, Status = st };
            var response = Mc.Common.Service.Client.CommonServiceClient.GetInstance.GetShopInfoList(request);
            List<Mall.Entity.Shop> shopList = new List<Mall.Entity.Shop>();
            if (response.Code == 1)
            {
                foreach (var shopInfo in response.Data)
                {
                    var shop = ShopConvert(shopInfo);
                    shopList.Add(shop);
                }
            }
            //#region 兼容虚拟商户
            //shopList.Insert(0, new Shop() { ID = RepositoryConfig.VirtulShopID, Name = RepositoryConfig.VirtulShopName });
            //#endregion
            return shopList;
        }

        /// <summary>
        /// Shop对象转换
        /// </summary>
        /// <param name="shopInfo">CommonService的Shop对象</param>
        /// <returns></returns>
        private Mall.Entity.Shop ShopConvert(Mc.Common.Service.ContractModel.ShopInfoModel shopInfo)
        {
            Mall.Entity.Shop shop = new Mall.Entity.Shop()
            {
                Address = shopInfo.Address,
                ID = shopInfo.ID,
                MallID = shopInfo.MallID,
                Name = shopInfo.Name,
                SecondaryName = shopInfo.SecondaryName,
                PinYin = shopInfo.PinYin,
                Status = Mc.Mall.Enum.Status.Normal,
                Telphone = shopInfo.Telphone,
                Logo = ImageUtility.GetPhotoUrl(shopInfo.Logo),
                Photo = ImageUtility.GetPhotoUrl(shopInfo.Photo),
                ShopCode = shopInfo.ShopCode
            };
            if (shopInfo.Location != null)
            {
                shop.Location = new Location()
                {
                    longitude = shopInfo.Location.longitude,
                    latitude = shopInfo.Location.latitude
                };
            }
            if (shopInfo.ShopFloorList != null)
            {
                shop.ShopFloorList = new List<ShopFloorModel>();
                foreach (var sf in shopInfo.ShopFloorList)
                {
                    var sfm = new ShopFloorModel()
                    {
                        DelLoc = sf.DelLoc,
                        DoorNo = sf.DoorNo,
                        FloorID = sf.FloorID,
                        FloorName = sf.FloorName,
                        InnerLocationX = sf.InnerLocationX,
                        InnerLocationY = sf.InnerLocationY,
                        MapAreaID = sf.MapAreaID
                    };
                    shop.ShopFloorList.Add(sfm);
                }
            }
            return shop;
        }

        #endregion

        #region 用户信息

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Mall.Entity.User GetUser(long uid, long mallId)
        {
            var request = new Mc.ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = mallId,
                UID = uid
            };
            var response = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUser(request);
            Mall.Entity.User user = null;
            if (response.Code == 1)
            {
                user = UserConvert(response.Data);
            }
            return user;
        }

        /// <summary>
        /// 根据用户uid集合获取对应的用户信息集合
        /// </summary>
        /// <param name="uids"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<Mall.Entity.User> GetUserListByUids(IEnumerable<long> uids, long mallId)
        {
            List<Mall.Entity.User> list = new List<Mall.Entity.User>();
            foreach (var uid in uids)
            {
                var request = new Mc.ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = mallId,
                    UID = uid
                };
                var response = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUser(request);
                Mall.Entity.User user = null;
                if (response.Code == 1)
                {
                    user = UserConvert(response.Data);
                    list.Add(user);
                }
            }
            return list;
        }

        /// <summary>
        /// 获取用户的积分明细
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<BonusHistoryCModel> GetBonusHistoryList(long mallId, long uid, int pageIndex = 1, int pageSize = 10)
        {
            var request = new Mc.ClientUser.Service.ContractModel.BonusHistoryCModelRequest()
            {
                MallID = mallId,
                PageIndex = pageIndex,
                PageSize = pageSize,
                UserID = uid
            };
            var response = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBonusHistoryList(request);
            if (response.Code == 1)
            {
                return response.Data;
            }
            return null;
        }

        /// <summary>
        /// User对象转换
        /// </summary>
        /// <param name="userC">ClientUser的User对象</param>
        /// <returns></returns>
        private Mall.Entity.User UserConvert(Mc.ClientUser.Service.ContractModel.UserCModel userC)
        {
            var user = new Mall.Entity.User()
            {
                Avatar = userC.Avatar,
                ID = userC.ID,
                IDNum = userC.IDNum,
                Mobile = userC.Mobile,
                Name = userC.UserName,
                NickName = userC.NickName,
                OpenID = userC.OpenID,
                Status = (Mc.Mall.Enum.Status)userC.Status
            };
            return user;
        }

        #endregion

        #region 会员信息

        /// <summary>
        /// 获取用户会员信息
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <param name="iSRealBonus">是否获取实时积分（默认False：不获取实时积分）</param>
        /// <returns></returns>
        public Mc.ClientUser.Service.ContractModel.MallCardGetResponse GetMallCard(long uid, long mallId, bool iSRealBonus = false)
        {
            var request = new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                UserID = uid,
                MallID = mallId,
                ISRealBonus = iSRealBonus
            };
            var response = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCard(request);
            return response;
        }
        /// <summary>
        /// 会员实体信息转换
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public Mall.Entity.MallCard MallCardConvert(Mc.ClientUser.Service.ContractModel.MallCardGetResponse response)
        {
            Mall.Entity.MallCard mallCard = null;
            if (response.Code == 1)
            {
                mallCard = new Mall.Entity.MallCard()
                {
                    ID = response.Data.ID,
                    CardNo = response.Data.CardNo,
                    MallID = response.Data.MallID,
                    Mobile = response.Data.Mobile,
                    SyncState = (int)response.Data.SyncState,
                    Status = (Mc.Mall.Enum.Status)response.Data.Status,
                    UID = response.Data.UID,
                    Bonus = decimal.Parse(response.Data.Bonus.ToString())
                };
            }
            return mallCard;
        }

        /// <summary>
        /// 获取用户当前积分（非实时积分）
        /// </summary>
        /// <param name="uid">UID</param>
        /// <param name="mallId">MallID</param>
        /// <returns></returns>
        public double GetUserBonus(long uid, long mallId)
        {
            var request = new Mc.ClientUser.Service.ContractModel.BonusGetRequest()
            {
                MallID = mallId,
                UserID = uid
            };
            var response = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBonus(request);
            double totalBonus = 0;
            if (response.Code == 1)
            {
                totalBonus = response.Data.TotleBonus;
            }
            return totalBonus;
        }

        /// <summary>
        /// 获取用户当前积分（实时）
        /// </summary>
        /// <param name="uid">UID</param>
        /// <param name="mallId">MallID</param>
        /// <returns></returns>
        public double GetUserBonus_Real(long uid, long mallId)
        {
            var response = GetMallCard(uid, mallId, true);
            double bonus = 0;
            if (response.Code == 1)
            {
                bonus = response.Data.Bonus;
            }
            return bonus;
        }

        /// <summary>
        /// 会员积分抵扣商品
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <param name="bonus">当前需要操作的积分（扣除填负数，增加填正数）</param>
        /// <param name="refID">关联的单据号</param>
        public BonusPost ModifyVIPBonus(long uid, long mallId, decimal bonus, string refID, bool isCustom = false)
        {
            var request = new Mc.ClientUser.Service.ContractModel.BonusPostRequest()
            {
                Bonus = (double)bonus,
                BonusAction = Mc.ClientUser.Enum.BonusAction.Product_Redu,
                BonusTime = DateTime.Now,
                MallID = mallId,
                UserID = uid,
                RefID = refID,
                Reason = isCustom ? "酒币抵扣商品" : "积分抵扣商品"
            };
            var response = Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonus(request);
            BonusPost bpModel = new BonusPost()
            {
                Message = response.Data.Message,
                ModifyOK = ((response.Code == 1 || response.Code == 3) ? true : false),
                UserBonus = (decimal)response.Data.GetBonus
            };
            return bpModel;
        }

        /// <summary>
        /// 开/绑卡
        /// </summary>
        /// <param name="uid">用户标示</param>
        /// <param name="mallId"></param>
        /// <param name="mobile">用户手机号</param>
        /// <param name="refID">关联卡ID（有值是绑卡，没值是开卡）</param>
        /// <returns></returns>
        public bool PostMallCard(long uid, long mallId, string mobile, string refID)
        {
            bool result = false;
            var request = new Mc.ClientUser.Service.ContractModel.MallCardPostRequestV2()
            {
                MallCardPostCModel = new MallCardPostCModel()
                {
                    UID = uid,
                    Mobile = mobile,
                    RefID = refID,
                    MallID = mallId
                }
            };
            var response = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostMallCard(request);
            if (response.Code == 1)
            {
                result = true;
            }
            return result;
        }

        #region 获取第三方会员开卡列表相关
        /// <summary>
        /// 获取该用户对应的第三方会员开卡列表
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="mallId"></param>
        /// <param name="mobile">用户手机</param>
        /// <returns></returns>
        public Mc.ClientUser.Service.ContractModel.MallCardThirdGetResponse GetUserCardThirdList(long uid, long mallId, string mobile)
        {
            var request = new Mc.ClientUser.Service.ContractModel.MallCardThirdGetRequest()
            {
                MallID = mallId,
                Mobile = mobile,
                UserID = uid
            };
            var response = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserCardThirdList(request);
            return response;
        }

        /// <summary>
        /// 获取该用户对应的第三方会员卡列表默认的第一个卡等级代码
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="mallId"></param>
        /// <param name="mobile">用户手机</param>
        /// <returns>默认第一个卡等级代码，没有则标示该用户没有开卡过，需要开卡，否则要绑卡</returns>
        public string GetUserCardCode(long uid, long mallId, string mobile)
        {
            string cardCode = string.Empty;
            var response = GetUserCardThirdList(uid, mallId, mobile);
            if (response.Code == 1 && response.Data != null && response.Data.Count > 0)
            {
                cardCode = response.Data[0].CardNO;
            }
            return cardCode;
        }

        #endregion

        #endregion

        /// <summary>
        /// 获取用户信息以及会员卡号信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="isRealBonus"></param>
        /// <returns></returns>
        public UserCModelForOpen GetMemberUser(long mallId, long uid, bool isRealBonus)
        {
            var request = new GetUserForOpenRequest()
            {
                MallID = mallId,
                UID = uid,
                ISRealBonus = isRealBonus,
            };
            var response = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpen(request);
            return response.Data ?? new UserCModelForOpen();
        }

        /// <summary>
        /// 获取商户详情
        /// </summary>
        /// <param name="id">shopID</param>
        /// <returns></returns>
        public Mall.Entity.Shop GetInfo(long id)
        {
            #region 兼容虚拟商户
            if (id == RepositoryConfig.VirtulShopID)
            {
                return new Mall.Entity.Shop() { ID = RepositoryConfig.VirtulShopID, Name = RepositoryConfig.VirtulShopName };
            }
            #endregion

            var request = new Mc.Common.Service.ContractModel.GetShopInfoRequest() { ShopID = id };
            var response = Mc.Common.Service.Client.CommonServiceClient.GetInstance.GetShopInfo(request);
            Mall.Entity.Shop shopInfo = null;
            if (response.Code == 1)
            {
                shopInfo = ModelConverter.ConvertObject<Mc.Common.Service.ContractModel.ShopInfoModel, Mall.Entity.Shop>(response.Data);
            }
            return shopInfo;
        }



    }
}

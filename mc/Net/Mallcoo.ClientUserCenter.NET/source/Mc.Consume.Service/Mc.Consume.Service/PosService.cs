using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using Mc.ClientUser.Business;
using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.EBService;
using Mc.ClientUser.Entity.Consumes;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Util;
using Mc.Consume.Service.ContractModel;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using MongoDB.Repository;
using Nest;
using Org.BouncyCastle.Asn1.Ocsp;

namespace Mc.Consume.Service
{
    /// <summary>
    /// 拍照积分业务
    /// </summary>
    public static class PosService
    {
        #region 仓储
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }

        private static ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        #endregion

        public static async Task<GetPosTicketListResponseForOpen> GetPocTicketListForOpen(GetPosTicketListRequestForOpen request)
        {
            GetPosTicketListResponseForOpen res = new GetPosTicketListResponseForOpen();
            res.Data = new PosTicketCModelForOpen();
            res.Data.List = new List<PosTicketModelForOpen>();
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            request.PageSize = request.PageSize == 0 ? 10 : request.PageSize;//默认十条

            //分页数据单页获取最大量不超过50条
            if (request.PageSize > 50)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = "单页获取最大量不超过50条";
                return res;
            }

            if (request.ShopID == 0 && string.IsNullOrEmpty(request.ShopCode) == false)
            {
                var shop = await shopRepo.GetAsync(x => x.MallID == request.MallID && x.ShopCode == request.ShopCode && x.Status == Mall.Enum.Status.Normal);
                if (shop == null)
                {
                    //优先查正常状态的商户，如果查不到时，其它状态的商户也支持查询
                    shop = await shopRepo.GetAsync(x => x.MallID == request.MallID && x.ShopCode == request.ShopCode);
                }

                request.ShopID = shop.ID;
            }

            long? id = null;
            if (request.PagingID > 0)
                id = request.PagingID;

            var list = await posTicketBonusRepo.GetListWebForOpen(request.MallID, request.ShopID, request.UserID, request.Mobile, request.CreateStartTime, request.CreateEndTime,  request.StatusList, id, request.PageSize);
            res.Data.Count = await posTicketBonusRepo.GetCountWebForOpen(request.MallID, request.ShopID, request.UserID, request.Mobile, request.CreateStartTime, request.CreateEndTime, request.StatusList, id);
            if (list == null || list.Count == 0)
            {
                return res;
            }
            res.Data.PagingID = list[list.Count - 1].ID;

          
            foreach (var item in list)
            {
                var PosTicketPhotoList = new List<string>();
                if (item.PosTicketPhotoList?.Count > 0)
                {
                    foreach (var posPhoto in item.PosTicketPhotoList)
                    {
                        var imgFolder = ConfigurationManager.AppSettings["DynamicImgFolder"];
                        var photo = imgFolder + "/" + posPhoto;
                        photo = ImageUtility.GetPhotoByUrl(photo);
                        PosTicketPhotoList.Add(photo);
                    }
                }

                res.Data.List.Add(new PosTicketModelForOpen()
                {
                    ID = item.ID,
                    MallID = item.MallID,
                   
                    UserID = item.UID,
                    CardNo = item.CardNo,
                    Mobile = item.Mobile,
                    PosTicketPhotoList = PosTicketPhotoList,
                    CreateTime = item.CreateTime,
                    ApprovedTime = item.ApprovedTime,
                    VerifyTime = item.VerifyTime,
                    TradeTime = item.TradeTime,
                    Status = (int)item.Status,
                });
            }

            return res;

        }

    }
}

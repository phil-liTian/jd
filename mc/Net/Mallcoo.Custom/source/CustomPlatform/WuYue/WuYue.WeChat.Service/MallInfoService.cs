using Mc.MPUserIdentity.ContractModel;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.ContractModel;
using WuYue.WeChat.ContractModel.MP;
using WuYue.WeChat.Entity;
using WuYue.WeChat.Repository.Custom;

namespace WuYue.WeChat.Service
{
    public class MallInfoService
    {
        private static MallInfoRepo mallInfoRepo => RepositoryContainer.Resolve<MallInfoRepo>();

        public static async Task<MallInfoResponse> GetMall(MallInfoRequest request)
        {
            var res = await mallInfoRepo.GetAsync(o => o.MallID == request.MallID);
            if (res == null)
            {
                return new MallInfoResponse { Code = 0, Message = "找不到此商场信息" };
            }
            return new MallInfoResponse()
            {
                Data = new MallInfoModel()
                {
                    ID = res.ID,
                    MallID = res.MallID,
                    MallName = res.MallName,
                    PinYin = res.PinYin,
                    HasSub = res.HasSub,
                    SubAppID = res.SubAppID,
                    SubAppSecret = res.SubAppSecret,
                    Creator = res.Creator,
                    Updator = res.Updator,
                }
            };
        }

        public static async Task<MallListResponse> GetMallList(MallInfoListRequest request)
        {
            var list = (await mallInfoRepo.GetListAsync() ?? new List<Entity.MallInfo>()).Select(o => new MallListItemModel()
            {
                MallID = o.MallID,
                MallName = o.MallName,
                HasSub = o.HasSub,
                SubAppID = o.SubAppID,
                Creator = o.Creator,
                Updator = o.Updator,
                PinYin = o.PinYin,
                CreateTime = o.CreateTime,

                UpdateTime = o.UpdateTime
            }).Where(x => request.MallIDs.Contains(x.MallID)).ToList();
            var dataList = list.Skip((request.PageIndex - 1) * request.PageSize).Take(request.PageSize).ToList();
            return new MallListResponse() { Data = new PageResponseDataModel<MallListItemModel>() { Items = dataList, Count = list.Count } };
        }

        public static async Task<List<MallInfo>> GetMallInfoList()
        {
            return await mallInfoRepo.GetListAsync() ?? new List<Entity.MallInfo>();
        }

        public static async Task<List<MallInfo>> GetSubMallInfoList()
        {
            return await mallInfoRepo.GetListAsync(o => !string.IsNullOrEmpty(o.SubAppID)) ?? new List<Entity.MallInfo>();
        }

        public static async Task<WYMallListResponse> GetWYMallList()
        {
            var list = (await mallInfoRepo.GetListAsync() ?? new List<Entity.MallInfo>()).Select(o => new MallListItemModel() { MallID = o.MallID, MallName = o.MallName, PinYin = o.PinYin }).OrderBy(o => o.PinYin).ToList();
            return new WYMallListResponse() { Data = list };
        }

        public static async Task SaveMall(MallInfoRequest request, CMSUserSModel CMSUser)
        {
            var entity = new MallInfo()
            {
                ID = request.ID,
                MallID = request.MallID,
                MallName = request.MallName,
                PinYin = request.PinYin,
                HasSub = request.HasSub,
                SubAppID = request.SubAppID,
                SubAppSecret = request.SubAppSecret,
                Creator = CMSUser.Name,
                CreatorID = CMSUser.ID,
            };
            await mallInfoRepo.Save(entity);
        }
    }
}

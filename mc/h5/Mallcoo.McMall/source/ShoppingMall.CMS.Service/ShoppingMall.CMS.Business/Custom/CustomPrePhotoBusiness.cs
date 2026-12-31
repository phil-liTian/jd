using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.CMS.Repository.Redis;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Custom
{
    /// <summary>
    /// 酒瓶、酒标与酒标背景合成缩略图
    /// </summary>
    public class CustomPrePhotoBusiness
    {
        #region GetInstance

        private static Lazy<CustomPrePhotoBusiness> _instance = new Lazy<CustomPrePhotoBusiness>(() => new CustomPrePhotoBusiness());
        public static CustomPrePhotoBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        /// <summary>
        /// 定制商品活动配置仓储
        /// </summary>
        CustomConfigRepository customConfigRep => RepositoryContainer.Resolve<CustomConfigRepository>();

        /// <summary>
        /// 定制商品配置缩略图
        /// </summary>
        CustomPrePhotoRepository customPrePhotoRep => RepositoryContainer.Resolve<CustomPrePhotoRepository>();


        /// <summary>
        /// redis仓储
        /// </summary>
        ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        #endregion

        /// <summary>
        /// 获取酒瓶、酒标与酒标背景合成缩略图
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="actID"></param>
        /// <returns></returns>
        public Result<List<GetCustomPrePhotoDto>> GetCustomPrePhoto(long mallID, long actID)
        {
            var result = new Result<List<GetCustomPrePhotoDto>>();

            var configs = customConfigRep.GetList(x => x.MallID == mallID && x.ActID == actID && (x.Type == Enum.Custom.CustomConfigType.WineLabel || x.Type == Enum.Custom.CustomConfigType.WineLabelBack) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var labelConfigs = configs.Where(x => x.Type == Enum.Custom.CustomConfigType.WineLabel).OrderBy(x => x.Sort).ToList();
            var labelBackCofigs = configs.Where(x => x.Type == Enum.Custom.CustomConfigType.WineLabelBack).OrderBy(x => x.Sort).ToList();
            var labelIds = labelConfigs.Select(x => x.ID).ToList();
            var labelBackIds = labelBackCofigs.Select(x => x.ID).ToList();
            var customPhotos = customPrePhotoRep.GetList(x => x.MallID == mallID && labelIds.Contains(x.WineLabelID) && labelBackIds.Contains(x.WineLabelBackID));
            var query = from a in labelConfigs
                        join b in labelBackCofigs on a.ActID equals b.ActID
                        join c in customPhotos on
                        new { WineLabelID = a.ID, WineLabelBackID = b.ID } equals new { c.WineLabelID, c.WineLabelBackID } into d
                        from e in d.DefaultIfEmpty()
                        select new GetCustomPrePhotoDto
                        {
                            WineLabelID = a.ID,
                            WineLabel = a.Property2,
                            WineLabelUrl = a.Photo1,
                            WineLabelBackID = b.ID,
                            WineLabelBack = b.Property2,
                            WineLabelBackUrl = b.Photo1,
                            WineUrl = e == null ? "" : e.Url
                        };
            result.Data = query.ToList();
            return result;
        }

        /// <summary>
        /// 获取酒瓶、酒标与酒标背景合成缩略图  -  公共素材库
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="actID"></param>
        /// <returns></returns>
        public PageResult<List<GetCustomPrePhotoDto>> GetCustomPrePhoto_Pub(PubPrePhotoGetListRequest request)
        {
            var result = new PageResult<List<GetCustomPrePhotoDto>>();

            var excludeActIds = CustomActivityBusiness.GetInstance.GetExcludeIds(request.MallID);
            var configs = customConfigRep.GetList(x => x.MallID == request.MallID && !excludeActIds.Contains(x.ActID) && (x.Type == Enum.Custom.CustomConfigType.WineLabel || x.Type == Enum.Custom.CustomConfigType.WineLabelBack) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var labelConfigs = configs.Where(x => x.Type == Enum.Custom.CustomConfigType.WineLabel).OrderBy(x => x.Sort).ToList();
            var labelBackCofigs = configs.Where(x => x.Type == Enum.Custom.CustomConfigType.WineLabelBack).OrderBy(x => x.Sort).ToList();
            var labelIds = labelConfigs.Select(x => x.ID).ToList();
            var labelBackIds = labelBackCofigs.Select(x => x.ID).ToList();
            var customPhotos = customPrePhotoRep.GetList(x => x.MallID == request.MallID && labelIds.Contains(x.WineLabelID) && labelBackIds.Contains(x.WineLabelBackID));

            var query = (from a in labelConfigs
                         join b in labelBackCofigs on a.MallID equals b.MallID
                         join c in customPhotos on
                         new { WineLabelID = a.ID, WineLabelBackID = b.ID } equals new { c.WineLabelID, c.WineLabelBackID } into d
                         from e in d.DefaultIfEmpty()

                         select new GetCustomPrePhotoDto
                         {
                             WineLabelID = a.ID,
                             WineLabel = a.Property2,
                             WineLabelUrl = a.Photo1,
                             WineLabelBackID = b.ID,
                             WineLabelBack = b.Property2,
                             WineLabelBackUrl = b.Photo1,
                             WineUrl = e == null ? "" : e.Url,
                             WineSpecUrl = e == null ? "" : e.SpecUrl
                         });
            var totalCount = query.Count();

            result.Data = query.OrderByDescending(x => x.WineLabelID).ThenByDescending(x => x.WineLabelBackID).Skip((request.PageIndex - 1) * request.PageSize).Take(request.PageSize).ToList();
            result.Count = totalCount;
            return result;
        }

        /// <summary>
        /// 保存合成图片
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result SaveCustomPrePhoto(SaveCustomPrePhotoRequest request, CMSUserSModel user)
        {
            Result result = new Result();
            var locked = rep_Redis.LockeTake($"{request.WineLabelID}_{request.WineLabelBackID}", "prephoto");
            if (!locked)
            {
                return result;
            }
            if (2 > customConfigRep.Count(x => x.MallID == request.MallID && (x.ActID == request.ActID || request.ActID == 0) && (x.Type == Enum.Custom.CustomConfigType.WineLabel || x.Type == Enum.Custom.CustomConfigType.WineLabelBack) && (x.ID == request.WineLabelID || x.ID == request.WineLabelBackID) && x.Status == Mallcoo.Lib.Enum.Status.Normal))
            {
                result.SetError("参数错误");
                rep_Redis.LockRelease($"{request.WineLabelID}_{request.WineLabelBackID}", "prephoto");
                return result;
            }
            if (string.IsNullOrWhiteSpace(request.WineUrl))
            {
                result.SetError("请上传合成图");
                rep_Redis.LockRelease($"{request.WineLabelID}_{request.WineLabelBackID}", "prephoto");
                return result;
            }
            var info = customPrePhotoRep.Get(x => x.MallID == request.MallID && x.ActID == request.ActID && x.WineLabelID == request.WineLabelID && x.WineLabelBackID == request.WineLabelBackID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (info == null)
            {
                info = new CustomPrePhoto();
                info.Creator = user.Name;
                info.CreatorID = user.CreatorID;
                info.Updator = user.Name;
                info.UpdatorID = user.CreatorID;
                info.MallID = request.MallID;
                info.ActID = request.ActID;
                info.WineLabelID = request.WineLabelID;
                info.WineLabelBackID = request.WineLabelBackID;
                info.Url = request.WineUrl;
                if (request.Type == 2)
                {
                    info.Url = "";
                    info.SpecUrl = request.WineUrl;
                }
                customPrePhotoRep.Insert(info);
            }
            else
            {
                var update = CustomPrePhotoRepository.Update
                        .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID);
                if (request.Type == 2)
                {
                    update = update.Set(t => t.SpecUrl, request.WineUrl);
                }
                else
                {
                    update = update.Set(t => t.Url, request.WineUrl);
                }
                customPrePhotoRep.UpdateOne(x => x.ID == info.ID, update);
            }
            rep_Redis.LockRelease($"{request.WineLabelID}_{request.WineLabelBackID}", "prephoto");
            return result;

        }


        public Dictionary<string, Tuple<string, string>> GetPhotos(long mallID, List<OrderCustomizeDetail> customizeDetailList)
        {
            List<long> wineLabelIds = customizeDetailList.Where(x => x.Type == CustomConfigType.WineLabel).Select(x => x.CustomConfigID).Distinct().ToList();
            List<long> wineLabelBackIds = customizeDetailList.Where(x => x.Type == CustomConfigType.WineLabelBack).Select(x => x.CustomConfigID).Distinct().ToList();
            var list = customPrePhotoRep.GetList(x => x.MallID == mallID && wineLabelIds.Contains(x.WineLabelID) && wineLabelBackIds.Contains(x.WineLabelBackID) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            return list.Distinct().ToDictionary(x => x.WineLabelID + "_" + x.WineLabelBackID, x => new Tuple<string, string>(x.Url, x.SpecUrl));
        }

        public Dictionary<string, Tuple<string, string>> GetPhotos(long mallId, List<long> wineLabelIds, List<long> wineLabelBackIds)
        {
            var list = customPrePhotoRep.GetList(x => x.MallID == mallId && wineLabelIds.Contains(x.WineLabelID) && wineLabelBackIds.Contains(x.WineLabelBackID) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            return list.Distinct().ToDictionary(x => x.WineLabelID + "_" + x.WineLabelBackID, x => new Tuple<string, string>(x.Url, x.SpecUrl));
        }
    }
}

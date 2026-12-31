using MallCoo.Framework.MongoDB;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Label;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class LabelBusiness
    {

        #region GetInstance

        private static Lazy<LabelBusiness> _instance = new Lazy<LabelBusiness>(() => new LabelBusiness());
        public static LabelBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private LabelBusiness()
        { }

        #region Init
        /// <summary>
        /// 标签配置
        /// </summary>
        LabelRepository labelRep => RepositoryContainer.Resolve<LabelRepository>();

        /// <summary>
        /// 商场基础配置
        /// </summary>
        MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        /// <summary>
        /// 图库
        /// </summary>
        PhotoRepository photoRep => RepositoryContainer.Resolve<PhotoRepository>();

        #endregion

        #region 素材库

        /// <summary>
        /// 获取商场标签素材库
        /// </summary>
        /// <returns></returns>
        public List<PhotoDto> GetLabelSources(long mallID)
        {
            var project = PhotoRepository.Projection.Include(x => x.ID).Include(x => x.RID).Include(x => x.Url).Include(x => x.IsDefault);
            var query = PhotoRepository.Filter.Where(x => x.Status == Mc.Mall.Enum.Status.Normal && (x.RID == mallID || x.RID == 0) && x.Type == Enum.PhotoType.ProductLabel);
            var list = photoRep.GetList(query, project);
            var _list = ModelConverter.ConvertObject<List<Photo>, List<PhotoDto>>(list);
            foreach (var item in _list)
            {
                item.Url = ShoppingMall.Web.Util.ImageUtility.GetPhotoByUrl(item.Url);
            }
            return _list;
        }

        /// <summary>
        /// 添加素材
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="imgUrl"></param>
        /// <returns></returns>
        public PhotoDto AddSource(long mallId, string imgUrl)
        {
            var photo = new Photo();
            photo.Type = Enum.PhotoType.ProductLabel;
            photo.Url = imgUrl;
            photo.IsDefault = false;
            photo.RID = mallId;
            photoRep.Insert(photo);
            var info = ModelConverter.ConvertObject<Photo, PhotoDto>(photo);
            info.Url = ShoppingMall.Web.Util.ImageUtility.GetPhotoByUrl(info.Url);
            return info;
        }

        /// <summary>
        /// 标签素材库删除
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="photoId"></param>
        public void DelLabelSource(long mallID, List<long> photoIds)
        {
            photoRep.UpdateMany(x => x.RID == mallID && photoIds.Contains(x.ID) && !x.IsDefault, x => x.Set(t => t.Status, Mc.Mall.Enum.Status.Deleted));
        }

        #endregion


        /// <summary>
        /// 平台默认标签图标 
        /// </summary>
        private Dictionary<string, List<string>> defaultDict = new Dictionary<string, List<string>> {
            {"爆款", new List<string> { "mc/64/t0/ke/c9-c843-4a07-9b5b-108d8bd30fa0.png", "mc/69/td/k7/cc-ec1a-406c-8070-9d7ec1234b87.png" } },
            {"清仓", new List<string> { "mc/67/t8/k2/a4-b008-4927-873f-6ea9142bfeb7.png", "mc/6f/t1/kf/5d-e13d-4e26-a7aa-2fa4d1c53fbf.png" } },
            {"热卖", new List<string> { "mc/67/t3/ka/85-317c-48f3-8824-74b9394de6d0.png", "mc/65/t5/k0/ea-bcb1-4e80-9d12-73ffc06a2183.png" } },
            {"新品", new List<string> { "mc/68/t6/k3/4c-d366-4817-a16d-cb1ccefbc068.png", "mc/6e/tf/k1/97-1d5a-455b-9532-a22541b26234.png" } },
            {"折扣", new List<string> { "mc/69/t8/k6/f1-2247-4319-8724-c636196884fb.png", "mc/63/td/kc/92-f0b1-4256-afc2-811a433e4c4d.png" } },
        };


        /// <summary>
        /// 获取商场的标签图片 Model
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public List<LabelModel> GetLabelModels(long mallId, LabelType type, long groupId = 0)
        {
            List<Label> labelList = GetLabels(mallId, type, groupId);
            List<LabelModel> labelModels = new List<LabelModel>();
            foreach (Label label in labelList)
            {
                LabelModel model = ModelConverter.ConvertObject<Label, LabelModel>(label);
                model.LabelScopeDesc = label.LabelScope.GetDescription();
                labelModels.Add(model);
            }
            return labelModels;
        }


        /// <summary>
        /// 获取商场的标签图片  
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private List<Label> GetLabels(long mallId, LabelType type, long groupId)
        {
            if (groupId > 0)
            {
                return labelRep.GetList(x => x.MallID == mallId && x.GroupID == groupId && x.LabelType == type && x.Status != Mc.Mall.Enum.Status.Deleted, sortExp: x => x.CreateTime, sortType: SortType.Descending);
            }
            var config = mallConfigRep.Get(x => x.MallID == mallId);
            if (config == null)
            {
                return new List<Label>();
            }
            //if (config.IsSettedLabel || type != LabelType.Product)
            //{
            //}
            return labelRep.GetList(x => x.MallID == mallId && x.LabelType == type && x.Status != Mc.Mall.Enum.Status.Deleted, sortExp: x => x.CreateTime, sortType: SortType.Descending);
            //var labels = new List<Label>();
            //foreach (var item in defaultDict)
            //{
            //    var label = GetItem(mallId, item.Key, item.Value);
            //    if (label != null)
            //    {
            //        labels.Add(label);
            //    }
            //}
            //if (labels.Count > 0)
            //{
            //    labelRep.InsertBatch(labels);
            //    mallConfigRep.UpdateOne(x => x.ID == config.ID, x => x.Set(t => t.IsSettedLabel, true));
            //}

            //return labels;

        }

        /// <summary>
        /// 获取单个标签的图库  
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="labelId"></param>
        /// <returns></returns>
        public List<PhotoDto> GetLabelPhotos(long mallId, long labelId)
        {
            var label = labelRep.Get(x => x.MallID == mallId && x.ID == labelId);
            if (label == null)
            {
                return new List<PhotoDto>();
            }
            var photoIds = label.Photos ?? new List<long>();
            var project = PhotoRepository.Projection.Include(x => x.ID).Include(x => x.RID).Include(x => x.Url).Include(x => x.IsDefault);
            var query = PhotoRepository.Filter.Where(x => x.Status == Mc.Mall.Enum.Status.Normal && photoIds.Contains(x.ID) && x.Type == Enum.PhotoType.ProductLabel);
            var list = photoRep.GetList(query, project);
            foreach (var photo in list)
            {
                photo.Url = ImageUtility.GetPhotoByUrl(photo.Url, photo.Width, photo.Height, PhotoResizeTypeEnum.Scaling);
            }
            var data = ModelConverter.ConvertObject<List<Photo>, List<PhotoDto>>(list);
            return data;
        }

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <param name="urls"></param>
        /// <returns></returns>
        public Label GetItem(long mallID, string name, List<string> urls)
        {
            var photos = photoRep.GetList(x => urls.Contains(x.Url) && x.Type == Enum.PhotoType.ProductLabel && x.Status == Mc.Mall.Enum.Status.Normal);
            if (photos.Count > 0)
            {
                var label = new Label();
                label.MallID = mallID;
                label.Name = name;
                label.Photos = photos.Select(x => x.ID).ToList();
                label.Creator = label.Updator = "system";

                //labelRep.Insert(label);
                return label;
            }

            return null;
        }

        /// <summary>
        /// 新增或者编辑标签
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="label"></param>
        /// <param name="user"></param>
        public void AddOrUpdate(AddOrUpdateModel m, CMSUserSModel user)
        {
            Label label = ModelConverter.ConvertObject<AddOrUpdateModel, Label>(m);
            if (label.ID == 0)
            {
                label.Creator = user.Name;
                label.CreatorID = user.ID;
                label.Updator = user.Name;
                label.UpdatorID = user.ID;
                label.CreateTime = label.UpdateTime = DateTime.Now;
                label.LabelType = m.Type;
                label.LabelScope = m.LabelScope;
                label.Desc = m.Desc;
                label.Status = Mc.Mall.Enum.Status.Normal;
                label.Sort = m.Sort;
                labelRep.Insert(label);
            }
            else
            {
                labelRep.UpdateOne(x => x.ID == label.ID,
                x => x.Set(t => t.Name, label.Name)
                .Set(t => t.Photos, label.Photos)
                .Set(t => t.LabelScope, label.LabelScope)
                .Set(t => t.Sort, label.Sort)
                .Set(t => t.Desc, m.Desc)
                .Set(t => t.UpdateTime, DateTime.Now)
                .Set(t => t.Updator, user.Name)
                .Set(t => t.UpdatorID, user.ID));
            }

        }

        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        public Result CheckData(AddOrUpdateModel m)
        {
            var result = new Result();
            if (m.MallID <= 0 && m.GroupID == 0)
            {
                result.SetErrorMsg("参数错误");
                return result;
            }
            if (string.IsNullOrEmpty(m.Name))
            {
                result.SetErrorMsg("请填写标签名称");
                return result;
            }
            if (m.Type == LabelType.Product && (m.Photos == null || m.Photos.Count == 0))
            {
                result.SetErrorMsg("请选择标签图标");
                return result;
            }
            if (m.Type == LabelType.Product && m.Photos.Count > 5)
            {
                result.SetErrorMsg("最多选择5个素材");
                return result;
            }
            if (m.Type == LabelType.Service_Product && string.IsNullOrWhiteSpace(m.Desc))
            {
                result.SetErrorMsg("请输入标签描述");
                return result;
            }
            if (m.Type == LabelType.Product)
            {
                List<Label> list = new List<Label>();
                if (m.GroupID > 0)
                {
                    list = labelRep.GetList(x => x.GroupID == m.GroupID && x.LabelType == LabelType.Product && x.Status != Mc.Mall.Enum.Status.Deleted);
                }
                else
                {
                    list = labelRep.GetList(x => x.MallID == m.MallID && x.LabelType == LabelType.Product && x.Status != Mc.Mall.Enum.Status.Deleted);
                }
                if (list != null && list.Count > 0)
                {
                    var count = m.ID == 0 ? list.Count + 1 : list.Count;
                    if (count > 20)
                    {
                        result.SetErrorMsg("最多只能创建20个商品标签");
                        return result;
                    }

                }
            }
            return result;
        }


        /// <summary>
        /// 标签状态更新
        /// </summary>
        /// <param name="Id"></param>
        public void UpdateLabelStatus(long Id, Mc.Mall.Enum.Status status, CMSUserSModel user)
        {
            labelRep.UpdateOne(x => x.ID == Id,
                   x => x.Set(t => t.Status, status)
                   .Set(t => t.UpdateTime, DateTime.Now)
                   .Set(t => t.Updator, user.Name)
                   .Set(t => t.UpdatorID, user.ID));
        }

        /// <summary>
        /// 标签适用范围更新
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        public Result UpdateLabelScope(UpdateLabelScopeRequest request, CMSUserSModel user)
        {
            if ((request == null || request.MallID <= 0 || request.ID <= 0 || request.LabelScope <= 0) && request.GroupID == 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }

            labelRep.UpdateLabelScope(request.ID, request.GroupID, request.MallID, request.LabelScope, user.ID, user.Name);

            return Result.Success();
        }

        /// <summary>
        /// 更新标签关联素材
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="photoIds"></param>
        /// <param name="user"></param>
        public void UpdateLablePhoto(long Id, List<long> photoIds, CMSUserSModel user)
        {
            labelRep.UpdateOne(x => x.ID == Id,
                      x => x.Set(t => t.Photos, photoIds)
                      .Set(t => t.UpdateTime, DateTime.Now)
                      .Set(t => t.Updator, user.Name)
                      .Set(t => t.UpdatorID, user.ID));
        }


        /// <summary>
        /// 标签下拉选择控件 数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="labelType"></param>
        /// <returns></returns>
        public List<SelectModel> GetLabelsForSelect(long mallId, LabelType labelType = LabelType.Product)
        {
            var filter = LabelRepository.Filter.Where(x => x.MallID == mallId && x.Status == Mc.Mall.Enum.Status.Normal && x.LabelType == labelType);
            var project = LabelRepository.Projection.Include(x => x.ID).Include(x => x.Name);
            var sort = LabelRepository.Sort.Descending(x => x.CreateTime);
            var labels = labelRep.GetList(filter, project, sort);
            var list = new List<SelectModel>();
            foreach (var item in labels)
            {
                list.Add(new SelectModel
                {
                    Text = item.Name,
                    Value = item.ID
                });
            }
            return list;
        }

        /// <summary>
        /// 添加标签默认 图标
        /// </summary>
        public void AddDefaultLabeImage()
        {
            var photoList = new List<Photo>();
            var photoUrls = defaultDict.SelectMany(x => x.Value).ToList();
            var photos = photoRep.GetList(x => photoUrls.Contains(x.Url) && x.Type == Enum.PhotoType.ProductLabel && x.Status == Mc.Mall.Enum.Status.Normal);
            foreach (var item in defaultDict)
            {
                var photo = photos.FirstOrDefault(x => item.Value.Contains(x.Url));
                if (photo != null) continue;
                item.Value.ForEach(url =>
                {
                    photoList.Add(new Photo
                    {
                        CreateTime = DateTime.Now,
                        Type = PhotoType.ProductLabel,
                        Url = url,
                        Status = Mc.Mall.Enum.Status.Normal,
                        IsDefault = true,
                        RID = 0
                    });

                });

            }
            if (photoList.Count > 0)
            {
                photoRep.InsertBatch(photoList);
            }
        }
    }
}

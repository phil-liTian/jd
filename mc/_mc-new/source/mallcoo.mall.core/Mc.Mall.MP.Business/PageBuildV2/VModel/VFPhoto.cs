using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public class VFPhoto : VPageItem
    {
        public VFPhoto(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo, long mallID, long userID, string userName, bool isPubModel) 
            :base(pageItem, sysResList, repo, mallID, userID, userName, isPubModel)
        {
        }
        protected override void ConvertPubModel()
        {
            PageItem = JsonConvert.DeserializeObject<FocusPhotos>(JsonConvert.SerializeObject(PageItem));
        }
        protected override IPageItem SetData(IPageItem orgPageItem)
        {
            var orginModel = orgPageItem as FocusPhotos;
            var model = PageItem as FocusPhotos;

            orginModel.FocusPhotoStyle = model.FocusPhotoStyle;
            orginModel.IsBow = model.IsBow;
            orginModel.PhotoInfoList = model.PhotoInfoList;
            orginModel.DisplayWidth = model.DisplayWidth;
            orginModel.DisplayHeight = model.DisplayHeight;
            orginModel.FocusVideo = model.FocusVideo;
            orginModel.VideoCover = model.VideoCover;
            orginModel.VideoType = model.VideoType;
            orginModel.Attributes = model.Attributes;

            return orginModel;
        }

        protected override List<ISysfunctionRes> GetResList()
        {
            var model = PageItem as FocusPhotos;
            var itemList = model.PhotoInfoList;
            var iResList = itemList != null ? itemList.Select(t => t as ISysfunctionRes).ToList() : null;
            return iResList;
        }

        protected override List<long> GetOrgResIDList(IPageItem orgPageItem)
        {
            var model = orgPageItem as FocusPhotos;
            if (model == null)
            {
                return null;
            }
            var itemList = model.PhotoInfoList;
            var orgResIDList = itemList != null ? itemList.Select(t => t.SysfunctionResID).ToList() : null;
            return orgResIDList;
        }
    }
}

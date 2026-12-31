using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ActEntity = Mc.Promotion.ActivityEntity.Promotion;

namespace Mc.Promotion.MP.WebSite.Util
{
    /// <summary>
    /// 活动头图保存兼容：区分缺少字段与明确清空，统一维护单图封面。
    /// </summary>
    public static class ActivityHeadPhotoHelper
    {
        public static string Prepare(ActEntity model, ActEntity original, bool photosSubmitted,
            bool carouselSubmitted, bool frequencySubmitted)
        {
            if (photosSubmitted)
            {
                if (model.Photos == null || model.Photos.Count == 0)
                    return "请至少上传一张活动头图";
                if (model.Photos.Count > 10)
                    return "活动头图最多上传10张";
                if (model.Photos.Any(x => !IsImagePath(x)))
                    return "活动头图仅支持 png/jpg/jpeg/gif 格式，图片地址不能为空";
                model.Photos = model.Photos.ToList();
            }
            else
            {
                model.Photos = original?.Photos?.ToList();
                // 旧调用仍可修改单图封面，但不能丢失后续头图。
                if (model.Photos != null && model.Photos.Count > 0
                    && !string.IsNullOrWhiteSpace(model.Photo) && model.Photo != original.Photo)
                    model.Photos[0] = model.Photo;
            }

            if (model.Photos != null && model.Photos.Count > 0)
                model.Photo = model.Photos[0];
            if (!carouselSubmitted)
                model.IsSupportCarousel = original?.IsSupportCarousel ?? false;
            if (!frequencySubmitted)
                model.CarouselFrequency = original?.CarouselFrequency ?? 3;
            if (model.CarouselFrequency != 1 && model.CarouselFrequency != 3
                && model.CarouselFrequency != 5 && model.CarouselFrequency != 10)
                return "头图轮播间隔仅支持1、3、5、10秒";
            return null;
        }

        private static bool IsImagePath(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            var extension = Path.GetExtension(value.Split('?', '#')[0]);
            return new[] { ".png", ".jpg", ".jpeg", ".gif" }
                .Contains(extension, StringComparer.OrdinalIgnoreCase);
        }
    }
}

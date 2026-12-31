var imageUtility = {
    /**
    * 模拟C# ImageUtility.GetPhotoByUrl方法
    * 根据图片路径生成自定义分辨率URL
    * @param {string} photoUrl - 图片保存路径，如 "mc/35/ca/b8/7c-dd16-4cca-8890-1d3f12ccd7f8.png"
    * @param {number} width - 图片宽度，如 750
    * @param {number} height - 图片高度，默认1
    * @param {number} type - 缩放类型：3=Cut裁剪, 4=FillUp填充, 5=Scaling缩放，默认3(WidthBase)
    * @returns {string} 图片完整URL
    */
    getPhotoByUrl: function (photoUrl, width, height, type) {
        var photoResizePath = App.ImgBaseURL;
        var result = '';
    
        width = width || 0;
        height = height || 1;
        type = type || 3; 
        // PhotoResizeTypeEnum.WidthBase = 3
        // PhotoResizeTypeEnum.Scaling => 5,
        // PhotoResizeTypeEnum.FillUp => 4,
        // PhotoResizeTypeEnum.Cut => 3,
    
        if (photoUrl && photoResizePath) {
            try {
                var hasSize = width > 0 && height > 0;
                var extension = photoUrl.substring(photoUrl.lastIndexOf('.'));
                var slashIndex = photoUrl.indexOf('/');
                if (slashIndex > 0) {
                    var folder = photoUrl.substring(0, slashIndex);
                    var fileName = photoUrl.substring(slashIndex + 1);
                    fileName = fileName.replace(/\//g, '').replace(extension, '');
    
                    if (hasSize) {
                        result = photoResizePath + folder + '/' + fileName + '_' + width + 'x' + height + '_' + type + '_7_0' + extension;
                    } else {
                        result = photoResizePath + folder + '/' + fileName + '_7' + extension;
                    }
                }
            } catch (e) {
                console.error('getPhotoByUrl error:', e);
            }
    
            // 兜底：如果结果为空，使用默认i1路径
            if (!result) {
                result = App.ImgBaseURL + photoUrl.replace(/\//g, '') + '_' + width + 'x' + height + '_' + type + '_0_0.jpg';
            }
        }
    
        return result;
    }
}
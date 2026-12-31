package com.jd.mallcoo.custom.mp.contract.response.henglong;

import io.swagger.annotations.ApiModelProperty;

public class GetRewardDetailImage {

        /**
         * 图片名称
         *
         * @required
         */
        @ApiModelProperty(value = "图片名称")
        private String imageName;

        /**
         * 适用平台
         * 图片适用的平台。值100000000为PC端，值100000001为移动端
         *
         * @required
         */
        @ApiModelProperty(value = "适用平台")
        private Integer usePlatform;

        /**
         * 图片类型
         * 图片类型。值100000000为列表页面图片，值100000001为内容页面图片
         *
         * @required
         */
        @ApiModelProperty(value = "图片类型")
        private Integer imageType;

        /**
         * 图片数据
         * 图片转成的Base64字符串。调用方将奖赏上传的图片文件直接传给CRM系统时用此参数。
         */
        @ApiModelProperty(value = "图片数据")
        private String imageData;

        /**
         * 图片Url
         * 图片文件的Url。调用方将奖赏上传的图片文件先保存在本地服务器上，再传给CRM系统时用此参数。
         */
        @ApiModelProperty(value = "图片Url")
        private String imageUrl;

    public String getImageName() {
        return imageName;
    }

    public void setImageName(String imageName) {
        this.imageName = imageName;
    }

    public Integer getUsePlatform() {
        return usePlatform;
    }

    public void setUsePlatform(Integer usePlatform) {
        this.usePlatform = usePlatform;
    }

    public Integer getImageType() {
        return imageType;
    }

    public void setImageType(Integer imageType) {
        this.imageType = imageType;
    }

    public String getImageData() {
        return imageData;
    }

    public void setImageData(String imageData) {
        this.imageData = imageData;
    }

    public String getImageUrl() {
        return imageUrl;
    }

    public void setImageUrl(String imageUrl) {
        this.imageUrl = imageUrl;
    }
}

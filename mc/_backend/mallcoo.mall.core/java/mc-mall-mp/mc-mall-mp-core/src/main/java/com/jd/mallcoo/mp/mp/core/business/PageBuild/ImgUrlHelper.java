package com.jd.mallcoo.mp.mp.core.business.PageBuild;

import org.springframework.stereotype.Component;

/**
 * 图片URL帮助类
 */
@Component
public class ImgUrlHelper {

    private static final String NO_IMAGE = "//res.mallcoo.net/img/noimage1.png";

    /**
     * 格式化图片
     *
     * @param imageDomain 图片域名
     * @param photoUrl    图片地址：sp_mall/5b/0e/ba/dd-ffa6-4b30-8645-0153739431e9.png
     * @param width       宽（展示图片的2倍）
     * @param height      高（展示图片的2倍）
     * @param type        图片自定义类型（0：等比缩放；1：裁剪；2：补白；3：以宽度为准进行等比缩放；4、以高度为准进行等比缩放
     * @return 格式化后的图片URL
     */
    public String formatImgUrl(String imageDomain, String photoUrl, double width, double height, int type) {
        return formatImgUrl(imageDomain, photoUrl, width, height, type, 0, 80);
    }

    /**
     * 格式化图片
     *
     * @param imageDomain 图片域名
     * @param photoUrl    图片地址
     * @param width       宽
     * @param height      高
     * @param type        图片自定义类型
     * @param quality     质量
     * @return 格式化后的图片URL
     */
    public String formatImgUrl(String imageDomain, String photoUrl, double width, double height, int type, int quality) {
        return formatImgUrl(imageDomain, photoUrl, width, height, type, 0, quality);
    }

    /**
     * 格式化图片
     *
     * @param imageDomain 图片域名
     * @param photoUrl    图片地址
     * @param width       宽
     * @param height      高
     * @param type        图片自定义类型
     * @param interlace   是否交错
     * @param quality     质量
     * @return 格式化后的图片URL
     */
    public String formatImgUrl(String imageDomain, String photoUrl, double width, double height, int type, int interlace, int quality) {
        String newUrl = NO_IMAGE;
        
        if (photoUrl == null || photoUrl.isEmpty() || imageDomain == null || imageDomain.isEmpty()) {
            return NO_IMAGE;
        }

        boolean resize = width > 0 && height > 0;
        String extName = "";
        int lastDotIndex = photoUrl.lastIndexOf('.');
        if (lastDotIndex > 0) {
            extName = photoUrl.substring(lastDotIndex);
        }
        
        int index = photoUrl.indexOf("/");
        if (index > 0) {
            String headUrl = photoUrl.substring(0, index);
            String footUrl = photoUrl.substring(index).replace("/", "").replace(extName, "");

            if (resize) {
                newUrl = String.format("%s%s/%s_%dx%d_%d_%d_%d%s", 
                    imageDomain, headUrl, footUrl, (int)width, (int)height, type, interlace, quality, extName);
            } else {
                newUrl = String.format("%s%s/%s_%d%s", 
                    imageDomain, headUrl, footUrl, 0, extName);
            }
        }
        return newUrl;
    }
}

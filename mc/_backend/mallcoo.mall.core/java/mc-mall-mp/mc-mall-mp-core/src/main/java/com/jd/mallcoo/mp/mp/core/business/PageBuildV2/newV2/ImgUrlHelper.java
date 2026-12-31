package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2;

import java.nio.file.Paths;

/**
 * 图片URL帮助类
 */
public class ImgUrlHelper {

    private static final String NO_IMAGE = "https://i1-midend-t.mallcoo.net/";

    /**
     * C# FormatImgUrl 完整转Java版本
     * @param imageDomain 图片域名
     * @param photoUrl 原图路径
     * @param width 宽度 默认0
     * @param height 高度 默认0
     * @param type 类型 默认0
     * @return 拼接后的图片地址
     */
    public static String formatImgUrl(String imageDomain, String photoUrl, double width, double height, int type) {
        String newUrl = NO_IMAGE;
        String photoResizePath = imageDomain;

        // 等价 C# string.IsNullOrEmpty
        if (photoUrl == null || photoUrl.isEmpty() || photoResizePath == null || photoResizePath.isEmpty()) {
            return NO_IMAGE;
        }

        boolean resize = width > 0 && height > 0;
        // 等价 System.IO.Path.GetExtension
        String fileName = Paths.get(photoUrl).getFileName().toString();
        String extName = fileName.substring(fileName.lastIndexOf("."));

        int index = photoUrl.indexOf("/");
        if (index > 0) {
            String headUrl = photoUrl.substring(0, index);
            String footUrl = photoUrl.substring(index);
            footUrl = footUrl.replace("/", "");
            footUrl = footUrl.replace(extName, "");

            if (resize) {
                newUrl = String.format("%s%s/%s_%sx%s_%d_0_80%s",
                        photoResizePath, headUrl, footUrl, (int)width, (int)height, type, extName);
            } else {
                newUrl = String.format("%s%s/%s_0%s",
                        photoResizePath, headUrl, footUrl, extName);
            }
        }
        return newUrl;
    }

    // 重载，实现C#默认参数效果
    public static String formatImgUrl(String imageDomain, String photoUrl) {
        return formatImgUrl(imageDomain, photoUrl, 0, 0, 0);
    }

    public static String formatImgUrl(String imageDomain, String photoUrl, double width, double height) {
        return formatImgUrl(imageDomain, photoUrl, width, height, 0);
    }
}

package com.jd.mallcoo.open.common.utils;

import java.text.MessageFormat;

public class ImgUtil {

    private static final String Prefix = "sp_mall";

    /**
     * 图片路径转换
     * 输入：sp_mall/66/q6/y2/cb-846a-454d-b4a0-fa47551dc29b.png
     * 输出：https://i1.mallcoo.cn/sp_mall/66q6y2cb-846a-454d-b4a0-fa47551dc29b_0.png
     */
    public static String convertPhotoUrl(String photoUrl, String prefix) {

        if(!photoUrl.startsWith(Prefix)){
            return photoUrl;
        }

        int index = photoUrl.indexOf("/");
        int lastIndexOf = photoUrl.lastIndexOf(".");

        if (index > 0 && lastIndexOf > 0) {
            // 获取文件的后缀名 .png
            var extName = photoUrl.substring(lastIndexOf);
            // sp_mall
            var headUrl = photoUrl.substring(0, index);
            // 66q6y2cb-846a-454d-b4a0-fa47551dc29b
            var footUrl = photoUrl.substring(index).replace(extName, "").replaceAll("/", "");
            var newUrl = MessageFormat.format("{0}{1}/{2}_{3}{4}", prefix, headUrl, footUrl, 0, extName);
            return newUrl;
        }

        return photoUrl;
    }

//    public static void main(String[] args) {
//        convertPhotoUrl("sp_mall/66/q6/y2/cb-846a-454d-b4a0-fa47551dc29b.png");
//    }
}

package com.jd.mallcoo.common.utils;

import java.io.ByteArrayOutputStream;
import java.io.InputStream;
import java.net.URL;

/**
 *
 * @author zhangzhiyang
 * @date 05 8月 2026
 */
public class ImageUtil {

    public static byte[] ConvertToByteByUrl(String imageUrl) {
        try {
            if (imageUrl == null) {
                return null;
            }
            String newImageUrl = imageUrl;
            if (imageUrl.contains(".mallcoo.cn")) {
                newImageUrl = imageUrl.replace(".mallcoo.cn", ".mallcoo.cn/origin");
            }
            // 创建URL对象
            URL url = new URL(newImageUrl);
            // 打开连接
            InputStream in = url.openStream();
            ByteArrayOutputStream out = new ByteArrayOutputStream();

            // 创建一个缓冲区用于存储读取的数据
            byte[] buffer = new byte[4096];
            int n = -1;

            // 循环读取数据
            while ((n = in.read(buffer)) != -1) {
                // 将数据写入输出流
                out.write(buffer, 0, n);
            }
            // 关闭输入流
            in.close();

            // 输出流转换为字节数组
            byte[] imageBytes = out.toByteArray();
            // 关闭输出流
            out.close();
            return imageBytes;
        } catch (Exception ex) {
            return null;
        }
    }
}

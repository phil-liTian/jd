package com.jd.mallcoo.common.utils;

import okhttp3.MediaType;
import okhttp3.MultipartBody;
import okhttp3.RequestBody;

import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;
import java.util.Objects;

public class MultipartUtil {

    /**
     * 获取图片请求参数
     *
     * @param imageBytes 图片字节流
     * @return 返回MultipartBody.Part
     */
    public static MultipartBody.Part getImagePart(byte[] imageBytes) {
        return getFilePart(imageBytes, "image");
    }

    /**
     * 提交form表单二进制文件
     *
     * @param file      文件字节流
     * @param paramName 参数名称
     * @return 返回MultipartBody.Part
     */
    public static MultipartBody.Part getFilePart(byte[] file, String paramName) {
        // 对文件名使用URLEncoder进行编码
        var fileName = URLEncoder.encode(Objects.requireNonNull(String.valueOf(System.currentTimeMillis())), StandardCharsets.UTF_8);
        var requestBody = okhttp3.RequestBody.create(MediaType.parse("multipart/form-data"), file);
        return MultipartBody.Part.createFormData(paramName, fileName, requestBody);
    }

    public static RequestBody getMultipartTextPart(String paramValue) {
        okhttp3.RequestBody requestBody = null;
        try {
            requestBody = okhttp3.RequestBody.create(MediaType.parse("text/plain"), paramValue);
        } catch (Exception exception) {
        }
        return requestBody;
    }


}

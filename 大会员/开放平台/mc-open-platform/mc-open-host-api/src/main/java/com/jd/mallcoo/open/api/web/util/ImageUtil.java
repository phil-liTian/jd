package com.jd.mallcoo.open.api.web.util;

import com.fasterxml.jackson.databind.ObjectMapper;
import lombok.Data;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.http.*;
import org.springframework.stereotype.Component;
import org.springframework.util.LinkedMultiValueMap;
import org.springframework.util.MultiValueMap;
import org.springframework.web.client.RestTemplate;

import javax.annotation.Resource;

/**
 * 图片工具类
 */
@Slf4j
@Component
public class ImageUtil {

    @Resource
    private RestTemplate restTemplate;

    @Resource
    private ObjectMapper objectMapper;

    @Value("${image.upload.url:http://upload2.mallcoo.cn/Upload/UploadFile/}")
    private String uploadUrl;

    @Value("${image.base.url:http://img.mallcoo.cn/}")
    private String imageBaseUrl;

    private static final String DEFAULT_FOLDER = "sp_mall";

    /**
     * 根据URL获取完整图片路径
     */
    public static String getPhotoByUrl(String imageUrl) {
        if (imageUrl == null || imageUrl.isEmpty()) {
            return "";
        }

        // 如果已经是完整URL，直接返回
        if (imageUrl.startsWith("http://") || imageUrl.startsWith("https://")) {
            return imageUrl;
        }

        // 否则拼接基础URL
        return "http://img.mallcoo.cn/" + imageUrl;
    }

    /**
     * 上传图片（通过URL）
     * 对应C#的Upload2方法
     */
    public Upload2Result upload2(String imageUrl) {
        try {
            HttpHeaders headers = new HttpHeaders();
            headers.setContentType(MediaType.APPLICATION_FORM_URLENCODED);
            headers.add("Accept", "text/plain");

            MultiValueMap<String, String> params = new LinkedMultiValueMap<>();
            params.add("pid", imageUrl);
            params.add("type", "2");

            HttpEntity<MultiValueMap<String, String>> request = new HttpEntity<>(params, headers);

            ResponseEntity<String> response = restTemplate.exchange(
                uploadUrl,
                HttpMethod.POST,
                request,
                String.class
            );

            if (response.getStatusCode() == HttpStatus.OK && response.getBody() != null) {
                return objectMapper.readValue(response.getBody(), Upload2Result.class);
            } else {
                Upload2Result errorResult = new Upload2Result();
                errorResult.setErr("上传失败");
                return errorResult;
            }
        } catch (Exception ex) {
            log.error("图片上传失败: imageUrl={}, error={}", imageUrl, ex.getMessage(), ex);
            Upload2Result errorResult = new Upload2Result();
            errorResult.setErr("图片上传异常: " + ex.getMessage());
            return errorResult;
        }
    }

    /**
     * 获取图片完整路径
     */
    public String getImageFullPath(String filePath) {
        String imagePath = DEFAULT_FOLDER + "/" + filePath;
        return getPhotoByUrl(imagePath);
    }

    /**
     * 上传结果模型
     */
    @Data
    public static class Upload2Result {
        private String err;
        private String filePath;
    }
}

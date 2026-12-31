package com.jd.mallcoo.tuan.common.upload;

import com.jd.mallcoo.tuan.common.enums.AuthTypeEnum;
import org.springframework.core.io.FileSystemResource;
import org.springframework.http.HttpEntity;
import org.springframework.http.HttpHeaders;
import org.springframework.http.MediaType;
import org.springframework.http.client.SimpleClientHttpRequestFactory;
import org.springframework.stereotype.Component;
import org.springframework.util.LinkedMultiValueMap;
import org.springframework.util.MultiValueMap;
import org.springframework.util.StringUtils;
import org.springframework.web.client.RestTemplate;

@Component
public class UploadUtil {
    private static final String SECRET = "ec051478-0f40-41fb-8377-6c013baba427";
    private static final RestTemplate restTemplate = restTemplate(200000);
    private static final String BASE64_ROUTE = "/UpLoad/UpLoadBase64";

    private static RestTemplate restTemplate(Integer readTimeout) {

        SimpleClientHttpRequestFactory factory = new SimpleClientHttpRequestFactory();

        factory.setConnectTimeout(600000);

        if (readTimeout != null && readTimeout > 0) {
            factory.setReadTimeout(readTimeout);
        } else {
            factory.setReadTimeout(200000);
        }

        return new RestTemplate(factory);

    }

    /**
     * 上传普通文件
     *
     * @param uploadUrl
     * @param folder
     * @param filePath
     * @param authType
     * @return
     */
    public FileRes uploadFile(String uploadUrl, String folder, String filePath, AuthTypeEnum authType) {
        FileRes res = new FileRes();

        try {
            HttpHeaders headers = new HttpHeaders();
            headers.setContentType(MediaType.MULTIPART_FORM_DATA);
            if (AuthTypeEnum.SECRET.equals(authType)) {
                headers.set("SSOCookie", SECRET);
            } else {
                // 添加Cookie
                String cookie = CookieUtil.getCookieValue(authType);
                if (StringUtils.isEmpty(cookie)) {
                    res.setErr("请先登录！");
                    return res;
                }

                headers.set("Cookie", cookie);
            }

            FileSystemResource fileSystemResource = new FileSystemResource(filePath);
            MultiValueMap<String, Object> form = new LinkedMultiValueMap();
            form.add("Filedata", fileSystemResource);
            form.add("filename", fileSystemResource.getFilename());
            form.add("folder", folder);
            form.add("AuthType", authType.getCode());
            HttpEntity<MultiValueMap<String, Object>> files = new HttpEntity(form, headers);
            res = (FileRes) restTemplate.postForObject(uploadUrl, files, FileRes.class, new Object[0]);
            String fileExtension = res.getFileType();
            String fileUrl = folder + "/" + res.getFileGuid() + "." + fileExtension;
            res.setFilePath(fileUrl);
        } catch (Exception var12) {
            res.setErr(var12.getMessage());
        }

        return res;
    }

    public FileRes uploadBase64(String uploadUrl, String folder, String data, String fileName, AuthTypeEnum authType) {
        FileRes res = new FileRes();
        try {
            if (uploadUrl.contains(BASE64_ROUTE)) {
                uploadUrl.replace(BASE64_ROUTE, "");
            }
            //设置请求头
            HttpHeaders headers = new HttpHeaders();
            headers.setContentType(MediaType.MULTIPART_FORM_DATA);
            //设置Cookie
            if (AuthTypeEnum.SECRET.equals(authType)) {
                headers.set("SSOCookie", SECRET);
            } else {
                // 添加Cookie
                String cookie = CookieUtil.getCookieValue(authType);
                if (!StringUtils.isEmpty(cookie)) {
                    headers.set("Cookie", cookie);
                } else {
                    res.setErr("请先登录！");
                    return res;
                }
            }
            //设置请求体，注意是LinkedMultiValueMap
            MultiValueMap<String, Object> form = new LinkedMultiValueMap<>();
            if (!StringUtils.isEmpty(fileName)) {
                form.add("fileName", fileName);
            }
            form.add("data", data);
            form.add("folder", folder);
            form.add("AuthType", authType.getCode());
            HttpEntity<MultiValueMap<String, Object>> files = new HttpEntity<>(form, headers);

            res = restTemplate.postForObject(uploadUrl + BASE64_ROUTE, files, FileRes.class);
            String fileExtension = res.getFileType();
            String fileUrl = folder + "/" + res.getFileGuid() + "." + fileExtension;
            res.setFilePath(fileUrl);
        } catch (Exception e) {
            res.setErr(e.getMessage());
        }
        return res;
    }
}

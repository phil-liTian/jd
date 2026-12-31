package com.jd.mallcoo.data.exportservice.controllers;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.pojo.DownloadRecord;
import com.jd.mallcoo.crm.pojo.ExportTask;
import com.jd.mallcoo.data.exportservice.service.ExportTaskService;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.multimedia.upload.client.util.CookieUtil;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiOperation;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.http.HttpHeaders;
import org.springframework.http.HttpMethod;
import org.springframework.http.MediaType;
import org.springframework.http.client.SimpleClientHttpRequestFactory;
import org.springframework.util.StreamUtils;
import org.springframework.util.StringUtils;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;
import org.springframework.web.client.RequestCallback;
import org.springframework.web.client.RestTemplate;
import org.springframework.web.util.UriComponents;
import org.springframework.web.util.UriComponentsBuilder;

import javax.annotation.Resource;
import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import java.io.*;
import java.net.URLDecoder;
import java.net.URLEncoder;
import java.nio.charset.Charset;
import java.nio.charset.StandardCharsets;
import java.util.Arrays;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/**
 * 下载中心
 *
 * @author GYH
 * @date 2020-11-09
 */
@RestController
@Api(tags = "下载中心")
public class DownloadController {

    private static final Logger LOGGER = LoggerFactory.getLogger(DownloadController.class);

    private static final String ZIP_CONTENT_TYPE = "application/x-zip-compressed";

    private static final Charset UTF8 = StandardCharsets.UTF_8;
    private static final String CONTENT_LENGTH = "Content-Length";
    private static final String SECRET = "ec051478-0f40-41fb-8377-6c013baba427";

    @Resource
    private ExportTaskService exportTaskService;

    @Value("${cloud.deploy:false}")
    private boolean cloud;

    /**
     * 是否使用OSS文件存储
     */
    @Value("${useOss:false}")
    private boolean useOss;

    @GetMapping("/export")
    @ApiOperation("下载导出文件")
    @ApiImplicitParam(dataType = "query", name = "taskId", value = "任务id", required = true)
    public void downloadExport(@RequestParam @Validated Long taskId, HttpServletResponse response, HttpServletRequest request) throws IOException {
        if (!useOss) {
            File downloadFile = exportTaskService.getDownloadFile(taskId);
            if (downloadFile == null) {
                throw new BizException(MpBizCodeEnum.DOWNLOAD_EXPORT_NOTFOUND);
            }
            writeFile(response, ZIP_CONTENT_TYPE, downloadFile);
            saveDownloadRecord(request, taskId);
        } else {
            ExportTask task = exportTaskService.getExportTaskDetail(taskId);
            if (task == null) {
                throw new BizException(MpBizCodeEnum.DOWNLOAD_EXPORT_NOTFOUND);
            }

            try {
                this.download(task.getDownloadUrl(), AuthTypeEnum.SECRET, null, response);
                saveDownloadRecord(request, taskId);
            } catch (Exception e) {
                LOGGER.error("download error", e);
                throw new BizException(0, "文件下载失败");
            }
        }
    }

    private void writeFile(HttpServletResponse response, String contentType, File file) throws IOException {
        // 配置文件下载
        response.setHeader("content-type", contentType);
        response.setContentType(contentType);
        // 下载文件能正常显示中文
        response.setHeader("Content-Disposition", "attachment;filename=" + URLEncoder.encode(file.getName(), "UTF-8"));
        // 实现文件下载
        FileInputStream fis = new FileInputStream(file);
        write(response, fis);
    }

    private void write(HttpServletResponse response, FileInputStream fis) {
        byte[] buffer = new byte[1024];
        BufferedInputStream bis = null;
        try {
            bis = new BufferedInputStream(fis);
            OutputStream os = response.getOutputStream();
            int i = bis.read(buffer);
            while (i != -1) {
                os.write(buffer, 0, i);
                i = bis.read(buffer);
            }
        } catch (Exception e) {
            LOGGER.error("downloadExportError", e);
            throw new BizException(MpBizCodeEnum.DOWNLOAD_EXPORT_FAILED);
        } finally {
            if (bis != null) {
                try {
                    bis.close();
                } catch (IOException e) {
                    e.printStackTrace();
                }
            }
            if (fis != null) {
                try {
                    fis.close();
                } catch (IOException e) {
                    e.printStackTrace();
                }
            }
        }
    }

    private void saveDownloadRecord(HttpServletRequest request, Long taskId) {
        try {
            String remoteAddr = getDeviceIp(request);
            String deviceName = getDeviceInfo(request.getHeader("User-Agent"));
            DownloadRecord downloadRecord = new DownloadRecord();
            downloadRecord.setBizStatus(BizStatusEnum.NORMAL.getCode());
            downloadRecord.setExportTaskId(taskId);
            downloadRecord.setDownloadIp(remoteAddr);
            downloadRecord.setDownloadDevice(deviceName);
            exportTaskService.insertDownloadRecord(downloadRecord);
        } catch (Exception ex) {
            LOGGER.error("downloadRecordError", ex);
        }
    }

    private static String getDeviceIp(HttpServletRequest request) {
        String ip = request.getHeader("X-Forwarded-For");
        if (ip == null || ip.length() == 0 || "unknown".equalsIgnoreCase(ip)) {
            ip = request.getHeader("Proxy-Client-IP");
        }
        if (ip == null || ip.length() == 0 || "unknown".equalsIgnoreCase(ip)) {
            ip = request.getHeader("WL-Proxy-Client-IP");
        }
        if (ip == null || ip.length() == 0 || "unknown".equalsIgnoreCase(ip)) {
            ip = request.getRemoteAddr();
        }
        return ip;
    }

    private static String pattern = "^Mozilla/\\d\\.\\d\\s+\\(+.+?\\)";
    private static String pattern2 = "\\(+.+?\\)";
    private static Pattern r = Pattern.compile(pattern);
    private static Pattern r2 = Pattern.compile(pattern2);

    private static String getDeviceInfo(String userAgent) {
        Matcher m = r.matcher(userAgent);
        String result = null;
        if (m.find()) {
            result = m.group(0);
        }
        if (result == null) {
            return null;
        }
        Matcher m2 = r2.matcher(result);
        if (m2.find()) {
            result = m2.group(0);
        }
        result = result.replace("(", "");
        result = result.replace(")", "");
        return filterDeviceInfo(result);
    }

    private static String filterDeviceInfo(String result) {
//        if (StrKit.isBlank(result)) {
//            return null;
//        }
        result = result.replace(" U;", "");
        result = result.replace(" zh-cn;", "");
        return result;
    }

    private void download(String downloadUrl, AuthTypeEnum authType, Integer timeout, HttpServletResponse response) {

        try {
            RestTemplate restTemplate = restTemplate(timeout);
            UriComponents uriComponents = UriComponentsBuilder.fromHttpUrl(downloadUrl).build();
            //region 获取文件名文件类型
            String[] segments = uriComponents.getPath().split("/");
            String fileName = segments[segments.length - 1];
            String alias = uriComponents.getQueryParams().getFirst("alias");
            if (StringUtils.hasLength(alias)) {
                fileName = URLDecoder.decode(alias, UTF8);
            }
            final String finalFileName = URLEncoder.encode(fileName, UTF8);
            //endregion
            Map map = new HashMap();
            map.put("authType", authType.getCode());
            downloadUrl = appendUrl(downloadUrl, map);
            //设置Cookie
            HttpHeaders headers = new HttpHeaders();
            if (AuthTypeEnum.SECRET.equals(authType)) {
                headers.set("SSOCookie", SECRET);
            } else {
                // 添加Cookie
                String cookie = CookieUtil.getCookieValue(authType);
                if (StringUtils.hasLength(cookie)) {
                    headers.set("Cookie", cookie);
                } else {
                    return;
                }
            }
            RequestCallback requestCallback = restRequest -> {
                restRequest.getHeaders()
                        .setAccept(Arrays.asList(MediaType.APPLICATION_OCTET_STREAM, MediaType.ALL));
                restRequest.getHeaders().addAll(headers);
            };
            //对响应进行流式处理而不是将其全部加载到内存中
            restTemplate.execute(downloadUrl, HttpMethod.GET, requestCallback, clientHttpResponse -> {
                //设置HTTP响应头
                response.reset();//重置 响应头
                response.setContentType("application/octet-stream");//告知浏览器下载文件，而不是直接打开，浏览器默认为打开
                response.addHeader("Content-Disposition", "attachment;filename=\"" + finalFileName + "\"");//下载文件的名称
                List<String> responseContentLength = clientHttpResponse.getHeaders().get(CONTENT_LENGTH);
                if (responseContentLength != null && responseContentLength.size() > 0) {
                    response.addHeader(CONTENT_LENGTH, responseContentLength.get(0));
                }
                StreamUtils.copy(clientHttpResponse.getBody(), response.getOutputStream());
                return null;
            });
        } catch (Exception ex) {
            throw ex;
        }
    }

    private RestTemplate restTemplate(Integer readTimeout) {
        SimpleClientHttpRequestFactory factory = new SimpleClientHttpRequestFactory();
        factory.setConnectTimeout(600000);
        if (readTimeout != null && readTimeout > 0) {
            factory.setReadTimeout(readTimeout);
        } else {
            factory.setReadTimeout(600000);
        }
        return new RestTemplate(factory);
    }

    private static String appendUrl(String url, Map map) {

        String newUrl = url;
        if (map != null && map.size() > 0) {
            StringBuilder param = new StringBuilder();
            map.forEach((key, value) -> {
                param.append(key + "=" + value + "&");
            });
            String paramStr = param.toString();
            paramStr = paramStr.substring(0, paramStr.length() - 1);
            if (newUrl.indexOf("?") >= 0) {
                newUrl += "&" + paramStr;
            } else {
                newUrl += "?" + paramStr;
            }
        }
        return newUrl;
    }
}

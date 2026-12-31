package com.jd.mallcoo.invoicecenter.service.core.service;

import com.jd.mallcoo.invoicecenter.common.utils.JsonUtil;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceConfig;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrder;
import com.jd.mallcoo.invoicecenter.service.contract.base.BaseResult;
import com.jd.mallcoo.invoicecenter.service.contract.base.BaseResultUtil;
import com.jd.mallcoo.invoicecenter.service.contract.base.BaseWXResponse;
import com.jd.mallcoo.invoicecenter.service.contract.response.UploadPdfResponse;
import com.jd.mallcoo.multimedia.upload.client.UploadUtil;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.multimedia.upload.client.model.FileRes;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.core.io.FileSystemResource;
import org.springframework.http.*;
import org.springframework.stereotype.Service;
import org.springframework.util.Base64Utils;
import org.springframework.util.LinkedMultiValueMap;
import org.springframework.util.MultiValueMap;
import org.springframework.util.StreamUtils;
import org.springframework.web.client.RequestCallback;
import org.springframework.web.client.ResponseExtractor;
import org.springframework.web.client.RestTemplate;

import java.io.File;
import java.io.FileOutputStream;
import java.io.OutputStream;
import java.net.URI;
import java.net.URLDecoder;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.AbstractMap;
import java.util.ArrayList;
import java.util.UUID;

/**
 * @author : penghaiqing3
 * @date : 2023/10/20 14:45
 * @desc : 文件描述
 */
@Service
public class FileUploadService {
    @Value("${upload.service.url}")
    private String uploadServiceUrl;
    @Value("${tempFile.dir}")
    private String tempFilePath;
    @Value("${oss.visitUrl}")
    private String ossVisitUrl;
    @Autowired
    private RestTemplate restTemplate;

    @Autowired
    @Qualifier("SSLRestTemplate")
    private RestTemplate SSLRestTemplate;


    public AbstractMap.SimpleEntry<Boolean, String> getPdfLocalPath(String pdfPath) {
        var fileName = UUID.randomUUID().toString();
        if(pdfPath.toLowerCase().endsWith(".png")||pdfPath.toLowerCase().endsWith(".jpg")){
            fileName += ".png";
        }
        else
            fileName +=  ".pdf";
        var filePath = tempFilePath + "/invoice/" + fileName;
        File file = new File(filePath);
        // 如果路径不存在，则创建路径
        if (!file.getParentFile().exists()) {
            file.getParentFile().mkdirs();
        }
        if (!pdfPath.startsWith("http")) {
            pdfPath = "http://" + pdfPath;
        }
        try (OutputStream outputStream = new FileOutputStream(filePath)) {
            byte[] pdfFileBytes = null;
            try {
                pdfFileBytes = getPDFFileBytes(pdfPath);
            } catch (Exception e) {
                try {
                    pdfFileBytes = getPDFFileBytesByUri(pdfPath);
                } catch (Exception ex) {
                    pdfFileBytes = getSSLPDFFileBytesByUri(pdfPath);
                }
            }
            if (pdfFileBytes == null || pdfFileBytes.length == 0) {
                return new AbstractMap.SimpleEntry<>(false, "发票文件异常");
            }
            StreamUtils.copy(pdfFileBytes, outputStream);
        } catch (Exception e) {
            return new AbstractMap.SimpleEntry<>(false, "发票文件异常,"+e.getMessage());
        }
        return new AbstractMap.SimpleEntry<>(true, filePath);
    }


    public AbstractMap.SimpleEntry<Boolean, String> uploadPdfToOss(InvoiceOrder order) {

        AbstractMap.SimpleEntry<Boolean, String> pdfLocalPath
                = getPdfLocalPath(order.getInvoiceUrl());
        if (!pdfLocalPath.getKey()) {
            return pdfLocalPath;
        }
        var pdfPath = pdfLocalPath.getValue();
        UploadUtil uploadUtil = new UploadUtil();
        FileRes fileRes = uploadUtil.uploadFile(uploadServiceUrl, "public", pdfPath, AuthTypeEnum.SECRET);
        try {
            Files.delete(Path.of(pdfPath));
        } catch (Exception ex) {
        }
        if (!StringUtils.isEmpty(fileRes.getErr())) {
            return new AbstractMap.SimpleEntry<>(false, fileRes.getErr());
        } else {
            var downLoadUrl = ossVisitUrl+"public/"+fileRes.getFilePath().replaceAll("/","")
                    + "?alias=" + new File(pdfPath).getName();
            // var downLoadUrl = fileRes.getFullPath() + "?alias=" + new File(pdfPath).getName();
            return new AbstractMap.SimpleEntry<>(true, downLoadUrl);
        }
    }

    public AbstractMap.SimpleEntry<Boolean, String> uploadBase64PdfToOss(InvoiceOrder order) {
        var fileName = UUID.randomUUID().toString() + ".pdf";
        var filePath = tempFilePath + "/invoice/" + fileName;
        File file = new File(filePath);
        // 如果路径不存在，则创建路径
        if (!file.getParentFile().exists()) {
            file.getParentFile().mkdirs();
        }

        byte[] pdfFileBytes = null;
        try {
            pdfFileBytes = Base64Utils.decodeFromString(order.getInvoiceUrl());
        }
        catch(Exception ex){
            pdfFileBytes = Base64Utils.decodeFromUrlSafeString(order.getInvoiceUrl());
        }

        if (pdfFileBytes == null || pdfFileBytes.length == 0) {
            return new AbstractMap.SimpleEntry<>(false, "发票文件异常");
        }
        try (OutputStream outputStream = new FileOutputStream(filePath)) {
            StreamUtils.copy(pdfFileBytes, outputStream);
        } catch (Exception e) {
            return new AbstractMap.SimpleEntry<>(false, "发票文件异常");
        }

        var pdfPath = filePath;
        UploadUtil uploadUtil = new UploadUtil();
        FileRes fileRes = uploadUtil.uploadFile(uploadServiceUrl, "public", pdfPath, AuthTypeEnum.SECRET);
        try {
            Files.delete(Path.of(pdfPath));
        } catch (Exception ex) {
        }
        if (!StringUtils.isEmpty(fileRes.getErr())) {
            return new AbstractMap.SimpleEntry<>(false, fileRes.getErr());
        } else {
            var downLoadUrl = ossVisitUrl+"public/"+fileRes.getFilePath().replaceAll("/","")
                    + "?alias=" + new File(pdfPath).getName();
            // var downLoadUrl = fileRes.getFullPath() + "?alias=" + new File(pdfPath).getName();
            return new AbstractMap.SimpleEntry<>(true, downLoadUrl);
        }

    }


    public byte[] getPDFFileBytes(String pdfPath) {
        RequestCallback requestCallback = request -> {
            var headers = request.getHeaders();
            headers.setAccept(new ArrayList<>() {{
                        add(MediaType.APPLICATION_PDF);
                    }});

            headers.set("User-Agent","Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
        };
        ResponseExtractor<ResponseEntity<byte[]>> responseExtractor
                = restTemplate.responseEntityExtractor(byte[].class);
        ResponseEntity<byte[]> responseEntity = null;

        try {
            // 解码url
            pdfPath = URLDecoder.decode(pdfPath, "UTF-8");

            responseEntity = restTemplate.execute(pdfPath,
                    HttpMethod.POST, requestCallback, responseExtractor);
            if (responseEntity.getStatusCode().is2xxSuccessful()) {
                return responseEntity.getBody();
            }
        } catch (Exception ex) {
            responseEntity = restTemplate.execute(pdfPath,
                    HttpMethod.GET, requestCallback, responseExtractor);
            if (responseEntity.getStatusCode().is2xxSuccessful()) {
                return responseEntity.getBody();
            }
        }

        return null;
    }

    public byte[] getPDFFileBytesByUri(String pdfPath) {
        RequestCallback requestCallback = request -> {
            var headers = request.getHeaders();
            headers.setAccept(new ArrayList<>() {{
                add(MediaType.APPLICATION_PDF);
            }});

            headers.set("User-Agent","Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
        };
        ResponseExtractor<ResponseEntity<byte[]>> responseExtractor
                = restTemplate.responseEntityExtractor(byte[].class);
        ResponseEntity<byte[]> responseEntity = null;
        URI url = URI.create(pdfPath);
        try {
            responseEntity = restTemplate.execute(url,
                    HttpMethod.POST, requestCallback, responseExtractor);
            if (responseEntity.getStatusCode().is2xxSuccessful()) {
                return responseEntity.getBody();
            }
        } catch (Exception ex) {
            responseEntity = restTemplate.execute(url,
                    HttpMethod.GET, requestCallback, responseExtractor);
            if (responseEntity.getStatusCode().is2xxSuccessful()) {
                return responseEntity.getBody();
            }
        }

        return null;
    }

    public byte[] getSSLPDFFileBytesByUri(String pdfPath) {
        RequestCallback requestCallback = request -> {
            var headers = request.getHeaders();
            headers.setAccept(new ArrayList<>() {{
                add(MediaType.APPLICATION_PDF);
            }});

            headers.set("User-Agent","Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
        };
        ResponseExtractor<ResponseEntity<byte[]>> responseExtractor
                = SSLRestTemplate.responseEntityExtractor(byte[].class);
        ResponseEntity<byte[]> responseEntity = null;
        URI url = URI.create(pdfPath);
        try {
            responseEntity = SSLRestTemplate.execute(url,
                    HttpMethod.POST, requestCallback, responseExtractor);
            if (responseEntity.getStatusCode().is2xxSuccessful()) {
                return responseEntity.getBody();
            }
        } catch (Exception ex) {
            responseEntity = SSLRestTemplate.execute(url,
                    HttpMethod.GET, requestCallback, responseExtractor);
            if (responseEntity.getStatusCode().is2xxSuccessful()) {
                return responseEntity.getBody();
            }
        }

        return null;
    }

    /**
     * 上传文件至微信
     * @param wxUrl
     * @param pdfPath
     * @param contentType
     * @param fileType
     * @return
     */
    public <T extends BaseWXResponse> T uploadMediaToWx(String wxUrl, String pdfPath,
                                                        String contentType, String fileType,
                                                        Class<T> clazz) {
        AbstractMap.SimpleEntry<Boolean, String> pdfLocalPath
                = getPdfLocalPath(pdfPath);
        if (!pdfLocalPath.getKey()) {
            var res =  new BaseWXResponse();
            res.errcode = -1;
            res.errmsg = pdfLocalPath.getValue();
            return (T) res;
        }
        var localPath = pdfLocalPath.getValue();
        File file = new File(localPath);
        // 构建请求体
        MultiValueMap<String, Object> body = new LinkedMultiValueMap<>();
        // Disposition
        String boundary = "----WebKitFormBoundary" + System.currentTimeMillis();
        String content = "--" + boundary + "\r\n" +
                "Content-Disposition: form-data; name=\""+fileType+"\"; filename=\"" + file.getName() + "\"\r\n" +
                "Content-Type: "+contentType+" \r\n\r\n";
        body.add(fileType, content);
        body.add(fileType, new FileSystemResource(localPath));
        body.add(fileType, "\r\n--" + boundary + "--\r\n");

        // 设置请求头
        HttpHeaders headers = new HttpHeaders();
        headers.setContentType(MediaType.MULTIPART_FORM_DATA);
        HttpEntity<MultiValueMap<String, Object>> requestEntity = new HttpEntity<>(body, headers);
        ResponseEntity<String> response = restTemplate.postForEntity(wxUrl,
                requestEntity, String.class);
        return JsonUtil.string2Obj(response.getBody(),clazz);
    }
}

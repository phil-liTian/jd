package com.jd.mallcoo.invoicecenter.api.core.service;

import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrder;
import com.jd.mallcoo.multimedia.upload.client.UploadUtil;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.multimedia.upload.client.model.FileRes;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.http.HttpMethod;
import org.springframework.http.MediaType;
import org.springframework.http.ResponseEntity;
import org.springframework.stereotype.Service;
import org.springframework.util.StreamUtils;
import org.springframework.web.client.RequestCallback;
import org.springframework.web.client.ResponseExtractor;
import org.springframework.web.client.RestTemplate;

import java.io.*;
import java.net.URL;
import java.net.URLDecoder;
import java.util.AbstractMap;
import java.util.ArrayList;
import java.util.List;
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

    public AbstractMap.SimpleEntry<Boolean,String> uploadPdfToOss(InvoiceOrder order) {
        var fileName = UUID.randomUUID().toString()+".pdf";
        var filePath = tempFilePath+"/invoice/"+fileName;
        File file = new File(filePath);
        // 如果路径不存在，则创建路径
        if (!file.getParentFile().exists()) {
            file.getParentFile().mkdirs();
        }
        var pdfPath = order.getInvoiceUrl();
        if(!pdfPath.startsWith("http")){
            pdfPath = "http://"+pdfPath;
        }
        byte[] pdfFileBytes = getPDFFileBytes(pdfPath);
        if(pdfFileBytes == null || pdfFileBytes.length == 0)
        {
            return new AbstractMap.SimpleEntry<>(false, "发票文件异常");
        }
        try (OutputStream outputStream = new FileOutputStream(filePath)) {
            StreamUtils.copy(pdfFileBytes, outputStream);
        } catch (Exception e) {
            return new AbstractMap.SimpleEntry<>(false, "发票文件异常");
        }

        UploadUtil uploadUtil = new UploadUtil();
        FileRes fileRes =  uploadUtil.uploadFile(uploadServiceUrl, "public", filePath, AuthTypeEnum.SECRET);
        try {
            file.delete();
        } catch (Exception ex) {
        }
        if (!StringUtils.isEmpty(fileRes.getErr())) {
            return new AbstractMap.SimpleEntry<>(false, fileRes.getErr());
        } else {
            var downLoadUrl = ossVisitUrl+"public/"+fileRes.getFilePath().replaceAll("/","")
                    + "?alias=" + new File(filePath).getName();
            //var downLoadUrl = fileRes.getFullPath() + "?alias=" + new File(filePath).getName();
            return new AbstractMap.SimpleEntry<>(true, downLoadUrl);
        }
    }

    public byte[] getPDFFileBytes(String pdfPath)
    {
        RequestCallback requestCallback = request -> request.getHeaders()
                .setAccept(new ArrayList<>(){{
                    add(MediaType.APPLICATION_PDF);
                }});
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
        }catch (Exception ex){
            responseEntity = restTemplate.execute(pdfPath,
                    HttpMethod.GET, requestCallback, responseExtractor);
            if (responseEntity.getStatusCode().is2xxSuccessful()) {
                return responseEntity.getBody();
            }
        }

        return null;
    }
}

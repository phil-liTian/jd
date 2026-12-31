package com.phil.mall.service;

import com.phil.mall.dto.MultipartCompleteResult;
import com.phil.mall.dto.MultipartInitResult;
import com.phil.mall.dto.MultipartPart;
import com.phil.mall.dto.OssUploadResult;
import org.springframework.web.multipart.MultipartFile;

import java.io.InputStream;
import java.util.List;

public interface OssService {
    OssUploadResult upload(MultipartFile file);

    MultipartInitResult initMultipart(String fileName);

    MultipartPart uploadPart(String uploadId, int partNum, InputStream inputStream, long size);

    List<MultipartPart> listParts(String uploadId);

    MultipartCompleteResult completeMultipart(String uploadId, List<MultipartPart> parts);

    void abortMultipart(String uploadId);
}

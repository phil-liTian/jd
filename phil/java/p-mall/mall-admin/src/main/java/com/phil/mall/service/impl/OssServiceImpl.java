package com.phil.mall.service.impl;

import com.aliyun.oss.OSSClient;
import com.aliyun.oss.model.CompleteMultipartUploadRequest;
import com.aliyun.oss.model.InitiateMultipartUploadRequest;
import com.aliyun.oss.model.InitiateMultipartUploadResult;
import com.aliyun.oss.model.PartETag;
import com.aliyun.oss.model.PartListing;
import com.aliyun.oss.model.PartSummary;
import com.aliyun.oss.model.UploadPartRequest;
import com.aliyun.oss.model.UploadPartResult;
import com.phil.mall.common.api.CommonResult;
import com.phil.mall.dto.MultipartCompleteResult;
import com.phil.mall.dto.MultipartInitResult;
import com.phil.mall.dto.MultipartPart;
import com.phil.mall.dto.OssUploadResult;
import com.phil.mall.service.OssService;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.http.MediaType;
import org.springframework.http.MediaTypeFactory;
import org.springframework.stereotype.Service;
import org.springframework.web.multipart.MultipartFile;

import java.io.InputStream;
import java.time.LocalDate;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashSet;
import java.util.List;
import java.util.Set;
import java.util.UUID;
import java.util.concurrent.ConcurrentHashMap;

@Service
public class OssServiceImpl implements OssService {

    private static final Logger LOGGER = LoggerFactory.getLogger(OssServiceImpl.class);

    @Autowired
    private OSSClient ossClient;

    @Value("${aliyun.oss.bucketName}")
    private String bucketName;

    @Value("${aliyun.oss.endpoint}")
    private String endpoint;

    @Value("${aliyun.oss.dir.prefix}")
    private String dirPrefix;

    @Value("${aliyun.oss.allowed-extensions}")
    private String allowedExtensions;

    @Value("${aliyun.oss.domain:}")
    private String customDomain;

    private final ConcurrentHashMap<String, String> uploadObjectNames = new ConcurrentHashMap<>();

    @Override
    public OssUploadResult upload(MultipartFile file) {
        if (file == null || file.isEmpty()) {
            throw new IllegalArgumentException("上传文件不能为空");
        }

        String originalFilename = file.getOriginalFilename();
        int dotIdx = originalFilename == null ? -1 : originalFilename.lastIndexOf('.');
        String extension = dotIdx >= 0 ? originalFilename.substring(dotIdx + 1).toLowerCase() : "";
        if (!isAllowedExtension(extension)) {
            throw new IllegalArgumentException("不支持的图片类型: " + extension);
        }

        String objectName = buildObjectName(extension);
        String url = buildUrl(objectName);
        String contentType = resolveContentType(file, extension);

        try (InputStream inputStream = file.getInputStream()) {
            ossClient.putObject(bucketName, objectName, inputStream, buildObjectMetadata(file, contentType));
            LOGGER.info("OSS 上传成功: {}", url);
            return buildResult(originalFilename, url, file, contentType);
        } catch (Exception e) {
            LOGGER.error("OSS 上传失败", e);
            throw new RuntimeException("文件上传失败: " + e.getMessage(), e);
        }
    }

    private String resolveContentType(MultipartFile file, String extension) {
        String ct = file.getContentType();
        if (ct == null || ct.isEmpty() || "application/octet-stream".equals(ct)) {
            ct = MediaTypeFactory.getMediaType(file.getOriginalFilename())
                    .map(MediaType::toString)
                    .orElseGet(() -> fallbackContentType(extension));
        }
        return ct;
    }

    private String fallbackContentType(String extension) {
        if (extension == null || extension.isEmpty()) {
            return "application/octet-stream";
        }
        if ("jpg".equals(extension)) {
            return "image/jpeg";
        }
        return "image/" + extension;
    }

    private boolean isAllowedExtension(String extension) {
        Set<String> allowed = new HashSet<>(Arrays.asList(allowedExtensions.toLowerCase().split(",")));
        return allowed.contains(extension);
    }

    private String buildObjectName(String extension) {
        String datePath = LocalDate.now().format(DateTimeFormatter.ofPattern("yyyyMMdd"));
        String uuid = UUID.randomUUID().toString().replace("-", "");
        return dirPrefix + datePath + "/" + uuid + "." + extension;
    }

    private String buildUrl(String objectName) {
        String host = (customDomain != null && !customDomain.isEmpty()) ? customDomain : bucketName + "." + endpoint;
        if (!host.startsWith("http://") && !host.startsWith("https://")) {
            host = "https://" + host;
        }
        return host + "/" + objectName;
    }

    private com.aliyun.oss.model.ObjectMetadata buildObjectMetadata(MultipartFile file, String contentType) {
        com.aliyun.oss.model.ObjectMetadata metadata = new com.aliyun.oss.model.ObjectMetadata();
        metadata.setContentLength(file.getSize());
        metadata.setContentType(contentType);
        return metadata;
    }

    private OssUploadResult buildResult(String name, String url, MultipartFile file, String contentType) {
        OssUploadResult result = new OssUploadResult();
        result.setName(name);
        result.setUrl(url);
        result.setSize(file.getSize());
        result.setContentType(contentType);
        return result;
    }

    @Override
    public MultipartInitResult initMultipart(String fileName) {
        if (fileName == null || fileName.isEmpty()) {
            throw new IllegalArgumentException("文件名不能为空");
        }
        int dotIdx = fileName.lastIndexOf('.');
        String extension = dotIdx >= 0 ? fileName.substring(dotIdx + 1).toLowerCase() : "";
        String objectName = buildObjectName(extension);

        InitiateMultipartUploadRequest req = new InitiateMultipartUploadRequest(bucketName, objectName);
        InitiateMultipartUploadResult res = ossClient.initiateMultipartUpload(req);
        String uploadId = res.getUploadId();
        uploadObjectNames.put(uploadId, objectName);

        MultipartInitResult result = new MultipartInitResult();
        result.setUploadId(uploadId);
        result.setObjectName(objectName);
        result.setBucketName(bucketName);
        LOGGER.info("OSS 分片上传初始化: uploadId={}, objectName={}", uploadId, objectName);
        return result;
    }

    @Override
    public MultipartPart uploadPart(String uploadId, int partNum, InputStream inputStream, long size) {
        String objectName = requireObjectName(uploadId);
        if (partNum < 1 || partNum > 10000) {
            throw new IllegalArgumentException("分片序号必须在 1-10000 之间");
        }
        if (size <= 0) {
            throw new IllegalArgumentException("分片大小必须大于 0");
        }

        UploadPartRequest req = new UploadPartRequest();
        req.setBucketName(bucketName);
        req.setKey(objectName);
        req.setUploadId(uploadId);
        req.setPartNumber(partNum);
        req.setInputStream(inputStream);
        req.setPartSize(size);

        UploadPartResult res = ossClient.uploadPart(req);
        MultipartPart part = new MultipartPart();
        part.setPartNum(partNum);
        part.setETag(res.getETag());
        part.setSize(size);
        LOGGER.info("OSS 分片上传成功: uploadId={}, partNum={}, eTag={}", uploadId, partNum, res.getETag());
        return part;
    }

    @Override
    public List<MultipartPart> listParts(String uploadId) {
        String objectName = requireObjectName(uploadId);
        List<MultipartPart> result = new ArrayList<>();
        PartListing listing = ossClient.listParts(new com.aliyun.oss.model.ListPartsRequest(bucketName, objectName, uploadId));
        for (PartSummary s : listing.getParts()) {
            MultipartPart p = new MultipartPart();
            p.setPartNum(s.getPartNumber());
            p.setETag(s.getETag());
            p.setSize(s.getSize());
            result.add(p);
        }
        return result;
    }

    @Override
    public MultipartCompleteResult completeMultipart(String uploadId, List<MultipartPart> parts) {
        String objectName = requireObjectName(uploadId);
        if (parts == null || parts.isEmpty()) {
            throw new IllegalArgumentException("分片列表不能为空");
        }

        List<PartETag> etags = new ArrayList<>(parts.size());
        long totalSize = 0;
        for (MultipartPart p : parts) {
            etags.add(new PartETag(p.getPartNum(), p.getETag()));
            totalSize += p.getSize();
        }

        CompleteMultipartUploadRequest req = new CompleteMultipartUploadRequest(bucketName, objectName, uploadId, etags);
        ossClient.completeMultipartUpload(req);
        uploadObjectNames.remove(uploadId);

        MultipartCompleteResult result = new MultipartCompleteResult();
        result.setUrl(buildUrl(objectName));
        result.setObjectName(objectName);
        result.setSize(totalSize);
        result.setParts(parts);
        LOGGER.info("OSS 分片上传完成: uploadId={}, url={}, size={}", uploadId, result.getUrl(), totalSize);
        return result;
    }

    @Override
    public void abortMultipart(String uploadId) {
        String objectName = uploadObjectNames.remove(uploadId);
        if (objectName == null) {
            return;
        }
        ossClient.abortMultipartUpload(new com.aliyun.oss.model.AbortMultipartUploadRequest(bucketName, objectName, uploadId));
        LOGGER.info("OSS 分片上传取消: uploadId={}", uploadId);
    }

    private String requireObjectName(String uploadId) {
        String objectName = uploadObjectNames.get(uploadId);
        if (objectName == null) {
            throw new IllegalArgumentException("无效或过期的 uploadId: " + uploadId);
        }
        return objectName;
    }
}

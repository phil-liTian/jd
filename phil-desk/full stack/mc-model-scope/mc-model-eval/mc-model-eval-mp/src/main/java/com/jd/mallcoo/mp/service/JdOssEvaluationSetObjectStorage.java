package com.jd.mallcoo.mp.service;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;
import software.amazon.awssdk.auth.credentials.AwsBasicCredentials;
import software.amazon.awssdk.auth.credentials.StaticCredentialsProvider;
import software.amazon.awssdk.core.checksums.RequestChecksumCalculation;
import software.amazon.awssdk.core.sync.RequestBody;
import software.amazon.awssdk.regions.Region;
import software.amazon.awssdk.services.s3.S3Client;
import software.amazon.awssdk.services.s3.S3Configuration;
import software.amazon.awssdk.services.s3.model.GetObjectRequest;
import software.amazon.awssdk.services.s3.model.GetObjectResponse;
import software.amazon.awssdk.services.s3.model.PutObjectRequest;
import software.amazon.awssdk.core.ResponseInputStream;

import java.io.IOException;
import java.io.InputStream;
import java.net.URI;
import java.net.URLDecoder;
import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.Arrays;
import java.util.Locale;
import java.util.stream.Collectors;

/** 基于 S3 兼容协议访问京东云 OSS。 */
@Component
public class JdOssEvaluationSetObjectStorage implements EvaluationSetObjectStorage {

    private final String endpoint;
    private final String bucketName;
    private final String folder;
    private final S3Client s3Client;

    public JdOssEvaluationSetObjectStorage(
            @Value("${jd.oss.endpoint}") String endpoint,
            @Value("${jd.oss.key}") String accessKey,
            @Value("${jd.oss.secret}") String secretKey,
            @Value("${jd.oss.region}") String region,
            @Value("${jd.oss.bucket}") String bucketName,
            @Value("${jd.oss.folder}") String folder) {
        this.endpoint = stripTrailingSlash(endpoint);
        this.bucketName = bucketName;
        this.folder = stripSlashes(folder);
        this.s3Client = S3Client.builder()
                .endpointOverride(URI.create(this.endpoint))
                .region(Region.of(region))
                .credentialsProvider(StaticCredentialsProvider.create(
                        AwsBasicCredentials.create(accessKey, secretKey)))
                // JD OSS S3 兼容接口不支持 aws-chunked/x-amz-trailer。
                .requestChecksumCalculation(RequestChecksumCalculation.WHEN_REQUIRED)
                .serviceConfiguration(S3Configuration.builder()
                        .pathStyleAccessEnabled(true)
                        .chunkedEncodingEnabled(false)
                        .build())
                .build();
    }

    @Override
    public String upload(Path file, Long setId, String originalFileName) {
        var objectKey = folder + "/" + setId + "/" + safeFileName(originalFileName);
        long contentLength;
        try {
            contentLength = Files.size(file);
        } catch (IOException exception) {
            throw new IllegalStateException("读取评测集上传文件大小失败", exception);
        }
        var request = PutObjectRequest.builder()
                .bucket(bucketName)
                .key(objectKey)
                .contentType(contentType(originalFileName))
                .contentLength(contentLength)
                .build();
        s3Client.putObject(request, RequestBody.fromFile(file));
        return endpoint + "/" + bucketName + "/" + encodeObjectKey(objectKey);
    }

    @Override
    public StoredObject download(String objectUrl) {
        var objectKey = resolveObjectKey(objectUrl);
        ResponseInputStream<GetObjectResponse> inputStream = s3Client.getObject(
                GetObjectRequest.builder()
                        .bucket(bucketName)
                        .key(objectKey)
                        .build());
        var response = inputStream.response();
        var contentType = response.contentType() == null
                ? "application/octet-stream" : response.contentType();
        return new StoredObject(inputStream, response.contentLength(), contentType,
                Path.of(objectKey).getFileName().toString());
    }

    private String resolveObjectKey(String objectUrl) {
        var path = URI.create(objectUrl).getPath();
        var bucketPrefix = "/" + bucketName + "/";
        if (path == null || !path.startsWith(bucketPrefix)) {
            throw new IllegalArgumentException("评测集 OSS 地址不属于当前 bucket");
        }
        return URLDecoder.decode(path.substring(bucketPrefix.length()), StandardCharsets.UTF_8);
    }

    private String encodeObjectKey(String objectKey) {
        return Arrays.stream(objectKey.split("/", -1))
                .map(part -> URLEncoder.encode(part, StandardCharsets.UTF_8).replace("+", "%20"))
                .collect(Collectors.joining("/"));
    }

    private String contentType(String fileName) {
        return fileName != null && fileName.toLowerCase(Locale.ROOT).endsWith(".xls")
                ? "application/vnd.ms-excel"
                : "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    }

    private String safeFileName(String fileName) {
        if (fileName == null || fileName.isBlank()) {
            return "evaluation-set.xlsx";
        }
        return Path.of(fileName).getFileName().toString();
    }

    private String stripTrailingSlash(String value) {
        return value.endsWith("/") ? value.substring(0, value.length() - 1) : value;
    }

    private String stripSlashes(String value) {
        var result = value;
        while (result.startsWith("/")) {
            result = result.substring(1);
        }
        while (result.endsWith("/")) {
            result = result.substring(0, result.length() - 1);
        }
        return result;
    }
}

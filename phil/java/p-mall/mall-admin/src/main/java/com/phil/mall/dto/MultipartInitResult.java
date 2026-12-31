package com.phil.mall.dto;

import lombok.Data;

@Data
public class MultipartInitResult {
    private String uploadId;
    private String objectName;
    private String bucketName;
}

package com.phil.mall.dto;

import lombok.Data;

@Data
public class OssUploadResult {
    private String name;
    private String url;
    private long size;
    private String contentType;
}

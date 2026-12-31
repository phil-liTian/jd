package com.phil.mall.dto;

import lombok.Data;

import java.util.List;

@Data
public class MultipartCompleteResult {
    private String url;
    private String objectName;
    private long size;
    private List<MultipartPart> parts;
}

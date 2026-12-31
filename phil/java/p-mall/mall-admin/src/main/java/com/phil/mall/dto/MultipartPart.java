package com.phil.mall.dto;

import lombok.Data;

@Data
public class MultipartPart {
    private int partNum;
    private String eTag;
    private long size;
}

package com.jd.mallcoo.mp.pojo.dto;

import lombok.Data;

import java.time.LocalDateTime;

/**
 * PQRLocation DTO
 */
@Data
public class PQRLocationDto {

    private Long id;

    private String sceneId;

    private String locationName;

    private Long mallId;

    private Long shopId;

    private Integer status;

    private String statusDesc;

    private LocalDateTime createTime;

    private LocalDateTime updateTime;

    private String mallName;

    private Integer version;

    private String location;

    private String scene;

    private Integer businessType;

    private String businessTypeDesc;

    private String transferUrl;

    private Long creatorId;

    private String creator;

    private Long updatorId;

    private String updator;
}

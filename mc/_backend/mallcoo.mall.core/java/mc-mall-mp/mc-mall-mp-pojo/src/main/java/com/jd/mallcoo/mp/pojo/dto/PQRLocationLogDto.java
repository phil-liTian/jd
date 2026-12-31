package com.jd.mallcoo.mp.pojo.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * PQRLocationLog DTO
 */
@Data
public class PQRLocationLogDto {

    @JsonProperty("ID")
    private String id;

    @JsonProperty("SceneID")
    private String sceneID;

    @JsonProperty("Scene")
    private String scene;

    @JsonProperty("LocationID")
    private Long locationID;

    @JsonProperty("Location")
    private String location;

    @JsonProperty("LocationOld")
    private String locationOld;

    @JsonProperty("MallID")
    private Long mallID;

    @JsonProperty("MallName")
    private String mallName;

    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    @JsonProperty("UpdatorID")
    private Long updatorID;

    @JsonProperty("Updator")
    private String updator;
}
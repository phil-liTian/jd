package com.jd.mallcoo.mp.pojo.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 待处理事项 DTO
 */
@Data
public class TodoDTO {

    @JsonProperty("ID")
    private Long id;

    @JsonProperty("Code")
    private String code;

    @JsonProperty("Name")
    private String name;

    @JsonProperty("Desc")
    private String desc;

    @JsonProperty("Url")
    private String url;

    @JsonProperty("Status")
    private Integer status;

    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    @JsonProperty("CreaterID")
    private Long createrId;

    @JsonProperty("Creater")
    private String creater;

    @JsonProperty("UpdateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime updateTime;

    @JsonProperty("UpdatorID")
    private Long updatorId;

    @JsonProperty("Updator")
    private String updator;
}
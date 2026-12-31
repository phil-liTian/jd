package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 页面应用到平台
 * 对应C#: PageApplyPlatform
 */
@Data
public class PageApplyPlatform {

    /**
     * 唯一值
     */
    @Field("GUID")
    @JsonProperty("GUID")
    private String guid;

    /**
     * AppID
     */
    @Field("AppID")
    @JsonProperty("AppID")
    private String appID;

    /**
     * 平台
     */
    @Field("PlatForm")
    @JsonProperty("PlatForm")
    private Integer platForm;

    /**
     * 页面类型
     */
    @Field("PageType")
    @JsonProperty("PageType")
    private Integer pageType;

    /**
     * 页面状态【0、未上架；1、已上架;；2、删除；】
     */
    @Field("PageStatus")
    @JsonProperty("PageStatus")
    private Integer pageStatus;

    /**
     * 操作人ID
     */
    @Field("OperatorID")
    @JsonProperty("OperatorID")
    private Long operatorID;

    /**
     * 操作人
     */
    @Field("Operator")
    @JsonProperty("Operator")
    private String operator;

    /**
     * 操作时间
     */
    @Field("OperateTime")
    @JsonProperty("OperateTime")
    private LocalDateTime operateTime;
}

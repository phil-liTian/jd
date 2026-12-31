package com.jd.mallcoo.open.api.web.client.memberpro.request;

import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 权益发放记录上传请求
 */
@Data
public class UploadDataRequest {
    /**
     * 请求ID（做幂等验证）
     */
    private String requestID;

    /**
     * 营销规则ID
     */
    private String ruleID;

    /**
     * 权益ID
     */
    private Long privilegeID;

    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 用户ID
     */
    private Long userID;

    /**
     * 发放渠道 (1: API, 2: Platform)
     */
    private Integer grantChannel;

    /**
     * 权益类型
     */
    private Integer type;

    /**
     * 权益发放类型
     */
    private Integer grantType;

    /**
     * 本次权益发放对应的优惠价值
     */
    private Double cost;

    /**
     * 权益发放详情描述
     */
    private String grantContent;

    /**
     * 权益发放时间
     */
    private LocalDateTime grantTime;

    /**
     * 发放的营销资源内容
     */
    private List<ResourceContent> resourceContentList;

    @Data
    public static class ResourceContent {
        private String resourceType;
        private String resourceId;
        private Integer count;
    }
}
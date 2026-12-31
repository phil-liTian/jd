package com.jd.mallcoo.mp.mp.contract.response.agreement;

import lombok.Data;

import java.time.LocalDateTime;

/**
 * 集团自定义协议DTO
 * 用于API响应，JSON字段使用小驼峰命名
 */
@Data
public class GroupCustomAgreementDTO {

    private Long id;

    private Long groupId;

    private Long agreementVersionId;

    private String agreementName;

    private String agreementContent;

    private String tipsCopywritingPrefix;

    private Boolean isAgreementContent;

    private Boolean isForcedConfirmation;

    private Boolean isDefultChecked;

    private Boolean isPrivacy;

    private Integer weight;

    private String title;

    private String content;

    private Integer status;

    private String statusDesc;

    private Long creatorId;

    private String creator;

    private Long updatorId;

    private String updator;

    private LocalDateTime createTime;

    private LocalDateTime updateTime;
}
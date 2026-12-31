package com.jd.mallcoo.mp.mp.contract.response.agreement;

import lombok.Data;

import java.time.LocalDateTime;

/**
 * 集团用户协议配置DTO
 * 用于API响应，JSON字段使用小驼峰命名
 */
@Data
public class GroupUserAgreementConfigDTO {

    private Long id;

    private Long groupId;

    private Boolean isOpenUserAgreement;

    private Integer status;

    private String statusDesc;

    private Long creatorId;

    private String creator;

    private LocalDateTime createTime;

    private Long updatorId;

    private String updator;

    private LocalDateTime updateTime;
}
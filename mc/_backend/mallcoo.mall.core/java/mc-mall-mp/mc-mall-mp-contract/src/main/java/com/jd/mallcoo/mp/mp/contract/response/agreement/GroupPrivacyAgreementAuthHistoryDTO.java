package com.jd.mallcoo.mp.mp.contract.response.agreement;

import lombok.Data;

import java.time.LocalDateTime;

/**
 * 集团隐私协议授权历史DTO
 * 用于API响应，JSON字段使用小驼峰命名
 */
@Data
public class GroupPrivacyAgreementAuthHistoryDTO {

    private Long id;

    private Long groupId;

    private Long userId;

    private Long userAgreementId;

    private String lightUserId;

    private Integer dataSource;

    private String dataSourceDesc;

    private LocalDateTime createTime;
}
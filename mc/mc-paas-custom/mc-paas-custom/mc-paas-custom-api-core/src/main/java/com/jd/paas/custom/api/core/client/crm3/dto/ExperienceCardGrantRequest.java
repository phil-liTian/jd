package com.jd.paas.custom.api.core.client.crm3.dto;

import lombok.Data;

import java.time.LocalDate;

/**
 * 体验卡发放请求
 */
@Data
public class ExperienceCardGrantRequest {
    
    /**
     * CRM系统会员卡号【和手机号需要填写一个】
     */
    private String mallCardNo;
    
    /**
     * 手机号【和CRM系统会员卡号需要填写一个】
     */
    private String mobile;
    
    /**
     * 项目ID【必填】
     */
    private long projectId;
    
    /**
     * 体验卡卡样编码【必填】
     */
    private Long memberCardConfigId;
    
    /**
     * 业务来源【必填,没有填0】
     */
    private Long datsource;

    /**
     * 体验卡开始时间【必填】
     */
    private LocalDate startTime;
    
    /**
     * 体验卡结束时间【必填】
     */
    private LocalDate endTime;
    
    /**
     * 备注
     */
    private String remark;
    
    /**
     * 业务ID
     */
    private String businessSourceId;
    
    /**
     * 业务自定义参数
     */
    private String businessSourceData;
}
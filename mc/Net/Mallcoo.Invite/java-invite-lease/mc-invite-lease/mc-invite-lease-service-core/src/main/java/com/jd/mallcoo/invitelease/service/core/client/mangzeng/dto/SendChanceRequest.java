package com.jd.mallcoo.invitelease.service.core.client.mangzeng.dto;

/**
 * 发放额外参与机会入参DTO
 * @author liuxiaoqing45
 * @date 2025-12-24
 */
public class SendChanceRequest {
    
    /**
     * 发放渠道【必填】
     */
    public ChannelType Channel;
    
    /**
     * 发放额外参与机会信息【必填】
     */
    public SendChanceEntity SendChance;


}
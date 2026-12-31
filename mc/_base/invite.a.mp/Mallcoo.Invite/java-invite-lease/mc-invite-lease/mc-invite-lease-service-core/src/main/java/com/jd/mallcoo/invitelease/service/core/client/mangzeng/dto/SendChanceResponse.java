package com.jd.mallcoo.invitelease.service.core.client.mangzeng.dto;

/**
 * 单次发放用户额外参与机会接口回参DTO
 * @author liuxiaoqing45
 * @date 2025-12-24
 */
public class SendChanceResponse {
    
    /**
     * 商场ID
     */
    public long MallID;
    
    /**
     * 渠道追踪ID（渠道内唯一）
     */
    public String ChannelTraceID;
    
    /**
     * 结果Code
     */
    public ServiceCode Code;
    
    /**
     * 结果描述
     */
    public String CodeMsg;
    
    /**
     * 是否发放成功（true：成功，false：失败） 注：成功和重复提交数据都是true
     */
    public boolean Success;
}
package com.jd.mallcoo.invitelease.service.core.client.mangzeng.dto;

/**
 * 渠道类型
 * @author liuxiaoqing45
 * @date 2025-12-24
 */
public enum ChannelType {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错 | 0
     */
    None(0),
    
    /**
     * 开放平台 | 1
     */
    OpenPlatform(1),
    
    /**
     * IMS智能营销 | 2
     */
    IMS(2),
    
    /**
     * 抽奖 | 3
     */
    Lottery(3),
    
    /**
     * 勋章 | 4
     */
    Medal(4),
    
    /**
     * 邀请有礼 | 5
     */
    InvitingActivity(5);

    private final int value;

    ChannelType(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }
}
package com.jd.mallcoo.invitelease.service.core.client.mangzeng.dto;

/**
 * 状态类型
 * @author liuxiaoqing45
 * @date 2025-12-24
 */
public enum StateType {
    /**
     * 无效
     */
    Invalid(0),
    
    /**
     * 有效
     */
    Valid(1);

    private final int value;

    StateType(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }
}
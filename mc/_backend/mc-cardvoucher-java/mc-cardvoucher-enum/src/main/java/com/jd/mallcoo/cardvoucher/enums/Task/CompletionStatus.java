package com.jd.mallcoo.cardvoucher.enums.Task;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 完成状态
 */
public enum CompletionStatus implements CommonEnum {
    
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),
    
    /**
     * 已完成
     */
    Completion(1, "已完成"),
    
    /**
     * 未完成
     */
    NotCompletion(2, "未完成");
    
    private final int code;
    private final String desc;
    
    CompletionStatus(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }
    
    @Override
    public int getCode() {
        return code;
    }
    
    @Override
    public String getDesc() {
        return desc;
    }
}

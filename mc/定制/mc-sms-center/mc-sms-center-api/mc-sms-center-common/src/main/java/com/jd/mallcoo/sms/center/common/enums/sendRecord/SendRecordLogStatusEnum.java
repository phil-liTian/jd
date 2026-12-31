package com.jd.mallcoo.sms.center.common.enums.sendRecord;

import com.jd.mallcoo.sms.center.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2024-07-25
 */
public enum SendRecordLogStatusEnum  implements CommonEnum {
    /**
     * 创建记录
     */
    CREATE(1,"创建记录"),
    /**
     * 调用第三方接口
     */
    INVOKE_THIRD_API(2,"调用第三方接口"),

    /**
     * 更新发送状态
     */
    UPDATE_SEND_STATUS(3,"更新发送状态"),
    /**
     * 未找到
     */
    NOT_FOUND(4,"未找到"),
    /**
     * 推送mq消息
     */
    PULL_MQ(5,"推送mq消息"),
    /**
     * 调用TSP
     */
    INVOKE_TSP(6,"调用TSP")
    ;
    private final int code;
    private final String desc;

    SendRecordLogStatusEnum(int code, String desc) {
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

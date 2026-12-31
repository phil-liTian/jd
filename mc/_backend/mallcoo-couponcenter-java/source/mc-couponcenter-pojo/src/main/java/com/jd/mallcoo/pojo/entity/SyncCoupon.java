package com.jd.mallcoo.pojo.entity;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 同步券实体
 * @author gelian
 * @date 2025/2/10
 */
public class SyncCoupon {
    /**
     * 券ID（CardVoucherInfo.ID）
     */
    @Field("ID")
    private long id;

    /**
     * 同步成功
     */
    @Field("Success")
    private boolean success;

    /**
     * 描述
     */
    @Field("Msg")
    private String msg;

    // Getters and Setters

    public long getID() {
        return id;
    }

    public void setID(long id) {
        this.id = id;
    }

    public boolean getSuccess() {
        return success;
    }

    public void setSuccess(boolean success) {
        this.success = success;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }
}

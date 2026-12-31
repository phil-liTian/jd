package com.jd.mallcoo.custom.pojo.mongo.custom.emeixianxia;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-07-16
 * 峨眉仙侠云集
 */
@Document(collection = "EMeiXianXiaLocalMemberRecord")
public class LocalMemberRecord extends BaseIDEntity {
    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;
    /**
     * 用户id
     */
    @Field("UserId")
    private long userId;
    /**
     * 卡号
     */
    @Field("CardNo")
    private String cardNo;
    /**
     * 日志
     */
    @Field("Logs")
    private List<OperateLog> logs;

    /**
     * 身份证
     */
    @Field("IDNum")
    private String IDNum;

    public String getIDNum() {
        return IDNum;
    }

    public void setIDNum(String IDNum) {
        this.IDNum = IDNum;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }
}

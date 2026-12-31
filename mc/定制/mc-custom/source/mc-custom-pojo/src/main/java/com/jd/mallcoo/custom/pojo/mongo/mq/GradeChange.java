package com.jd.mallcoo.custom.pojo.mongo.mq;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-07-19
 */
@Document(collection = "GradeChange")
public class GradeChange  extends BaseIDEntity {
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


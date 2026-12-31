package com.jd.mallcoo.custom.pojo.mongo.custom.xadyc;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-08-18
 */
@Document(collection = "XAXDGFixedCar")
public class FixedCar extends BaseIDEntity {
    /**
     * 用户id
     */
    @Field("UserId")
    private long userId;
    /**
     * 会员卡等级ID
     */
    @Field("CardTypeId")
    private long cardTypeId;
    /**
     * 车牌号
     */
    @Field("PlateNo")
    private String plateNo;

    /**
     * 日志
     */
    @Field("Logs")
    private List<ConciseOperateLog> logs;
    /**
     *添加状态
     * -1：无需处理
     * 0:新增
     * 1:解绑
     * 2:变更卡等级
     */
    @Field("Status")
    private  int status;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public List<ConciseOperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<ConciseOperateLog> logs) {
        this.logs = logs;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}

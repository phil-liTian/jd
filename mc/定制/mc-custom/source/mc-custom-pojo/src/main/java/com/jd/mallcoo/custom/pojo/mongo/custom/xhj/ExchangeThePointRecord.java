package com.jd.mallcoo.custom.pojo.mongo.custom.xhj;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-06-19
 */
@Document(collection ="XHJExchangeThePointRecord")
public class ExchangeThePointRecord extends BaseIDEntity  {
    /**
     * 用户ID
     */
    @Field("UserId")
    private long userId;
    /**
     * 订单编号
     */
    @Field("OrderNo")
    private String orderNo;
    /**
     * 会员卡号
     */
    @Field("CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 用户名
     */
    @Field("UserName")
    private String userName;

    /**
     * 用户名
     */
    @Field("NickName")
    private String nickName;
    /**
     * 猫酷积分
     */
    @Field("Bonus")
    private long bonus;
    /**
     * ThePoint积分
     */
    @Field("ThePoint")
    private long thePoint;
    /**
     * 状态
     * 0:执行中
     * 1：兑换失败
     * 2：兑换成功
     */
    @Field("Status")
    private Integer status;
    /**
     * 说明
     */
    @Field("Remarks")
    private String  remarks;
    /**
     * 日志
     */
    @Field("Logs")
    private List<ConciseOperateLog> logs;

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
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

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getBonus() {
        return bonus;
    }

    public void setBonus(long bonus) {
        this.bonus = bonus;
    }

    public long getThePoint() {
        return thePoint;
    }

    public void setThePoint(long thePoint) {
        this.thePoint = thePoint;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public List<ConciseOperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<ConciseOperateLog> logs) {
        this.logs = logs;
    }
}

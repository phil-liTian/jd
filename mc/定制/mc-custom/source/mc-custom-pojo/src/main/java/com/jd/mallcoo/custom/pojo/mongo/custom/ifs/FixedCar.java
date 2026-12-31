package com.jd.mallcoo.custom.pojo.mongo.custom.ifs;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-02-17
 */
@Document(collection = "IFSFixedCar")
public class FixedCar extends BaseIDEntity {
    /**
     * 用户id
     */
    @Field("UserId")
    private long userId;

    /**
     * 充值第三方的订单号
     */
    @Field("OrderNo")
    private String orderNo;
    /**
     * 会员卡号
     */
    @Field("CardNo")
    private String cardNo;
    /**
     * 会员名称
     */
    @Field("UserName")
    private String userName;

    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;
    /**
     * 会员卡等级ID
     */
    @Field("CardTypeId")
    private long cardTypeId;

    /**
     * 车牌类型
     */
    @Field("CarType")
    private String carType;

    /**
     * 新增车牌返回的cardId
     */
    @Field("ThirdCardId")
    private String thirdCardId;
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
     * 0:新增
     * 1:解绑
     * 2:变更卡等级
     * 3：处理成功
     * 4:处理失败
     */
    @Field("Status")
    private  int status;
    /**
     * 充值状态
     * 0:待处理
     * 1:充值成功
     * 2:充值失败
     */
    @Field("PayStatus")
    private int payStatus;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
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

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }


    public String getCarType() {
        return carType;
    }

    public void setCarType(String carType) {
        this.carType = carType;
    }

    public String getThirdCardId() {
        return thirdCardId;
    }

    public void setThirdCardId(String thirdCardId) {
        this.thirdCardId = thirdCardId;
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

    public int getPayStatus() {
        return payStatus;
    }

    public void setPayStatus(int payStatus) {
        this.payStatus = payStatus;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}

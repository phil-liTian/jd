package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

@Document(collection = "TaikooLiOpenDoorRecord")
public class TaikooLiOpenDoorRecord extends BaseIDEntity {

    /// <summary>
    /// 记录单号
    /// </summary>
    @Field(value = "RecordNo")
    private String recordNo;


    /// <summary>
    /// 门配置ID
    /// </summary>
    @Field(value = "DoorConfigID")
    private long doorConfigID;

    /// <summary>
    /// 门ID
    /// </summary>
    @Field(value = "DoorID")
    private String doorID;

    /// <summary>
    /// 门名称
    /// </summary>
    @Field(value = "DoorName")
    private String doorName;

    /// <summary>
    /// 用户ID
    /// </summary>
    @Field(value = "UserID")
    private long userID;

    /// <summary>
    /// 用户昵称
    /// </summary>
    @Field(value = "NickName")
    private String nickName;

    /// <summary>
    /// 手机号
    /// </summary>
    @Field(value = "Mobile")
    private String mobile;

    /// <summary>
    /// 会员卡号
    /// </summary>
    @Field(value = "CardNo")
    private String cardNo;

    /// <summary>
    /// 会员卡等级ID
    /// </summary>
    @Field(value = "MallCardTypeID")
    private long mallCardTypeID;

    /// <summary>
    /// 会员卡名称
    /// </summary>
    @Field(value = "MallCardTitle")
    private String mallCardTitle;

    /// <summary>
    /// 消耗积分
    /// </summary>
    @Field(value = "UseBonus")
    private double useBonus;


    /**
     *   关联唯一单号
     */
    @Field(value = "RefID")
    private String refID ;

    /**
     * 记录状态
     * 0: 失败
     * 1: 开门成功
     * 2: 已取消
     */
    @Field(value = "Status")
    private int status;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;//创建订单记录

    public String getRefID() {
        return refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public long getDoorConfigID() {
        return doorConfigID;
    }

    public void setDoorConfigID(long doorConfigID) {
        this.doorConfigID = doorConfigID;
    }

    public String getDoorID() {
        return doorID;
    }

    public void setDoorID(String doorID) {
        this.doorID = doorID;
    }

    public String getDoorName() {
        return doorName;
    }

    public void setDoorName(String doorName) {
        this.doorName = doorName;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public long getMallCardTypeID() {
        return mallCardTypeID;
    }

    public void setMallCardTypeID(long mallCardTypeID) {
        this.mallCardTypeID = mallCardTypeID;
    }

    public String getMallCardTitle() {
        return mallCardTitle;
    }

    public void setMallCardTitle(String mallCardTitle) {
        this.mallCardTitle = mallCardTitle;
    }

    public double getUseBonus() {
        return useBonus;
    }

    public void setUseBonus(double useBonus) {
        this.useBonus = useBonus;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }
}


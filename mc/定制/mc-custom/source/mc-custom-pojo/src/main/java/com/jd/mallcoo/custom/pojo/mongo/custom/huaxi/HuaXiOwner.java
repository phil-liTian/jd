package com.jd.mallcoo.custom.pojo.mongo.custom.huaxi;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-05-28
 */
@Document(collection = "HuaXiOwner")
public class HuaXiOwner extends BaseMallIdEntity {
    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;
    /**
     * 姓名
     */
    @Field("UserName")
    private String userName;
    /**
     * 地址
     */
    @Field("Address")
    private String address;

    //region 卡等级相关
    /**
     * 卡等级id
     */
    @Field("CardTypeId")
    private Integer  cardTypeId;
    /**
     * 卡等级名称
     */
    @Field("CardTitle")
    private String cardTitle;

    /**
     * 变更之前的卡等级
     */
    @Field("BeforeCardTypeId")
    private Integer beforeCardTypeId;

    /**
     * 卡等级名称
     */
    @Field("BeforeCardTitle")
    private String beforeCardTitle;
    /**
     * 用户id
     */
    @Field("UserId")
    private Long userId;
    /**
     * 卡号
     */
    @Field("CardNo")
    private String cardNo;

    //region 兼容光环
    @Field("CardMobile")
    private  String cardMobile;

    /**
     * 数据来源
     * null和0：表示后台导入
     * 1：表示前端认证
     */
    @Field("Source")
    private  int source;

    /**
     * 认证时间
     */
    @Field("AuthTime")
    private LocalDateTime  authTime;

    public LocalDateTime getAuthTime() {
        return authTime;
    }

    public void setAuthTime(LocalDateTime authTime) {
        this.authTime = authTime;
    }

    public String getCardMobile() {
        return cardMobile;
    }

    public void setCardMobile(String cardMobile) {
        this.cardMobile = cardMobile;
    }

    public int getSource() {
        return source;
    }

    public void setSource(int source) {
        this.source = source;
    }
    //endregion

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    /**
     * 日志
     */
    @Field("Logs")
    private List<OperateLog> logs;
    /**
     * 状态
     * 1.启用
     * 2.禁用
     */
    @Field("Status")
    private int status;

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

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Integer cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public Integer getBeforeCardTypeId() {
        return beforeCardTypeId;
    }

    public void setBeforeCardTypeId(Integer beforeCardTypeId) {
        this.beforeCardTypeId = beforeCardTypeId;
    }

    public String getBeforeCardTitle() {
        return beforeCardTitle;
    }

    public void setBeforeCardTitle(String beforeCardTitle) {
        this.beforeCardTitle = beforeCardTitle;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }
}

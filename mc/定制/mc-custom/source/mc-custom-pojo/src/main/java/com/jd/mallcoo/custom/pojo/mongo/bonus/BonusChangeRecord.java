package com.jd.mallcoo.custom.pojo.mongo.bonus;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * @author : penghaiqing3
 * @date : 2024/6/3 10:45
 * @desc : 积分调整记录
 */
@Document(collection = "BonusChangeRecord")
public class BonusChangeRecord extends BaseMallIdEntity {

    /**
     * 批次ID
     */
    private Long batchId;

    /**
     * 批次号
     */
    private String batchNo;

    /**
     * 用户ID
     */
    private Long userId;

    /**
     * 用户名
     */
    private String userName;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 会员卡号
     */
    private String cardNo;

    /**
     * 积分值(正数为加积分，负数为减积分)
     */
    private Integer bonus;

    /**
     * 积分调整原因
     */
    private String reason;

    /**
     * 积分调整唯一ID
     */
    private String businessNo;

    /**
     * 执行状态
     * 0:未知
     * 1:执行成功
     * -1:执行失败
     */
    private Integer execStatus = 0;

    /**
     * 备注
     */
    private String remark;

    public Long getBatchId() {
        return batchId;
    }

    public void setBatchId(Long batchId) {
        this.batchId = batchId;
    }

    public String getBatchNo() {
        return batchNo;
    }

    public void setBatchNo(String batchNo) {
        this.batchNo = batchNo;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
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

    public Integer getBonus() {
        return bonus;
    }

    public void setBonus(Integer bonus) {
        this.bonus = bonus;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public String getBusinessNo() {
        return businessNo;
    }

    public void setBusinessNo(String businessNo) {
        this.businessNo = businessNo;
    }

    public Integer getExecStatus() {
        return execStatus;
    }

    public void setExecStatus(Integer execStatus) {
        this.execStatus = execStatus;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }


}

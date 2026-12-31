package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * <p>
 * 客服台积分 
 * </p>
 *
 * @author zzc
 * @since 2020-09-21
 * 查询索引：group_id + project_id + biz_status + mobile
 */
@TableName("cs_ticket_bonus")
public class CsTicketBonus implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 主键
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 集团ID
     */
    @TableField("group_id")
    private Long groupId;

    /**
     * 项目ID
     */
    @TableField("project_id")
    private Long projectId;

    /**
     * 会员池ID
     */
    @TableField("member_pool_id")
    private Long memberPoolId;

    /**
     * 积分池ID
     */
    @TableField("bonus_pool_id")
    private Long bonusPoolId;

    /**
     * 商户ID
     */
    @TableField("shop_id")
    private Long shopId;

    /**
     * 商户名称
     */
    @TableField("shop_name")
    private String shopName;

    /**
     * 用户ID
     */
    @TableField("user_id")
    private Long userId;

    /**
     * 用户名
     */
    @TableField("user_name")
    private String userName;

    /**
     * 会员ID
     */
    @TableField("member_id")
    private Long memberId;

    /**
     * 手机号
     */
    @TableField("mobile")
    private String mobile;

    /**
     * 会员卡号
     */
    @TableField("card_no")
    private String cardNo;

    /**
     * 客服台积分流水号
     */
    @TableField("cs_ticket_bonus_inc_no")
    private String csTicketBonusIncNo;

    /**
     * pos小票图片地址
     */
    @TableField("cs_ticket_photo")
    private String csTicketPhoto;

    /**
     * 设备ID
     */
    @TableField("device_id")
    private String deviceId;

    /**
     * 交易流水号
     */
    @TableField("serial_no")
    private String serialNo;

    /**
     * 消费金额
     */
    @TableField("amount")
    private BigDecimal amount;

    /**
     * 积分结果
     */
    @TableField("bonus")
    private BigDecimal bonus;

    /**
     * 积分状态 0：未设置，1：待审核，2：已审核，3：驳回
     */
    @TableField("pos_ticket_bonus_status")
    private Integer posTicketBonusStatus;

    /**
     * 审核时间
     */
    @TableField("approved_time")
    private LocalDateTime approvedTime;

    /**
     * 服务端处理时间
     */
    @TableField("verify_time")
    private LocalDateTime verifyTime;

    /**
     * 审核人ID
     */
    @TableField("approved_id")
    private Long approvedId;

    /**
     * 审核人
     */
    @TableField("approver")
    private String approver;

    /**
     * 审核结果
     */
    @TableField("verify_msg")
    private String verifyMsg;

    /**
     * 审核状态码
     */
    @TableField("verify_err_code")
    private Integer verifyErrCode;

    /**
     * 备注
     */
    @TableField("remark")
    private String remark;

    /**
     * 积分类型
     */
    @TableField("bonus_action")
    private Integer bonusAction;

    /**
     * 交易时间
     */
    @TableField("trade_time")
    private LocalDateTime tradeTime;

    /**
     * 支付方式
     */
    @TableField("pay_types")
    private String payTypes;

    /**
     * 创建人ID
     */
    @TableField("creater_id")
    private Long createrId;

    /**
     * 创建人
     */
    @TableField("creater")
    private String creater;

    /**
     * 创建时间
     */
    @TableField("create_time")
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    @TableField("updater_id")
    private Long updaterId;

    /**
     * 更新人
     */
    @TableField("updater")
    private String updater;

    /**
     * 更新时间
     */
    @TableField(value = "update_time", updateStrategy = FieldStrategy.NEVER)
    private LocalDateTime updateTime;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     */
    @TableField("biz_status")
    private Integer bizStatus;

    /**
     * 是否删除 0:否|1:是
     */
    @TableField("is_delete")
    private Integer isDelete;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }
    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }
    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }
    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }
    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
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
    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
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
    public String getCsTicketBonusIncNo() {
        return csTicketBonusIncNo;
    }

    public void setCsTicketBonusIncNo(String csTicketBonusIncNo) {
        this.csTicketBonusIncNo = csTicketBonusIncNo;
    }
    public String getCsTicketPhoto() {
        return csTicketPhoto;
    }

    public void setCsTicketPhoto(String csTicketPhoto) {
        this.csTicketPhoto = csTicketPhoto;
    }
    public String getDeviceId() {
        return deviceId;
    }

    public void setDeviceId(String deviceId) {
        this.deviceId = deviceId;
    }
    public String getSerialNo() {
        return serialNo;
    }

    public void setSerialNo(String serialNo) {
        this.serialNo = serialNo;
    }
    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }
    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }
    public Integer getPosTicketBonusStatus() {
        return posTicketBonusStatus;
    }

    public void setPosTicketBonusStatus(Integer posTicketBonusStatus) {
        this.posTicketBonusStatus = posTicketBonusStatus;
    }
    public LocalDateTime getApprovedTime() {
        return approvedTime;
    }

    public void setApprovedTime(LocalDateTime approvedTime) {
        this.approvedTime = approvedTime;
    }
    public LocalDateTime getVerifyTime() {
        return verifyTime;
    }

    public void setVerifyTime(LocalDateTime verifyTime) {
        this.verifyTime = verifyTime;
    }
    public Long getApprovedId() {
        return approvedId;
    }

    public void setApprovedId(Long approvedId) {
        this.approvedId = approvedId;
    }
    public String getApprover() {
        return approver;
    }

    public void setApprover(String approver) {
        this.approver = approver;
    }
    public String getVerifyMsg() {
        return verifyMsg;
    }

    public void setVerifyMsg(String verifyMsg) {
        this.verifyMsg = verifyMsg;
    }
    public Integer getVerifyErrCode() {
        return verifyErrCode;
    }

    public void setVerifyErrCode(Integer verifyErrCode) {
        this.verifyErrCode = verifyErrCode;
    }
    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
    public Integer getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        this.bonusAction = bonusAction;
    }
    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }
    public Long getCreaterId() {
        return createrId;
    }

    public void setCreaterId(Long createrId) {
        this.createrId = createrId;
    }
    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }
    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
    public Long getUpdaterId() {
        return updaterId;
    }

    public void setUpdaterId(Long updaterId) {
        this.updaterId = updaterId;
    }
    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }
    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }
    public Integer getIsDelete() {
        return isDelete;
    }

    public void setIsDelete(Integer isDelete) {
        this.isDelete = isDelete;
    }

    public String getPayTypes() {
        return this.payTypes;
    }

    public void setPayTypes(String payTypes) {
        this.payTypes = payTypes;
    }

    @Override
    public String toString() {
        return "CsTicketBonus{" +
            "id=" + id +
            ", groupId=" + groupId +
            ", projectId=" + projectId +
            ", memberPoolId=" + memberPoolId +
            ", bonusPoolId=" + bonusPoolId +
            ", shopId=" + shopId +
            ", shopName=" + shopName +
            ", userId=" + userId +
            ", userName=" + userName +
            ", memberId=" + memberId +
            ", mobile=" + mobile +
            ", cardNo=" + cardNo +
            ", csTicketBonusIncNo=" + csTicketBonusIncNo +
            ", csTicketPhoto=" + csTicketPhoto +
            ", deviceId=" + deviceId +
            ", serialNo=" + serialNo +
            ", amount=" + amount +
            ", bonus=" + bonus +
            ", posTicketBonusStatus=" + posTicketBonusStatus +
            ", approvedTime=" + approvedTime +
            ", verifyTime=" + verifyTime +
            ", approvedId=" + approvedId +
            ", approver=" + approver +
            ", verifyMsg=" + verifyMsg +
            ", verifyErrCode=" + verifyErrCode +
            ", remark=" + remark +
            ", bonusAction=" + bonusAction +
            ", tradeTime=" + tradeTime +
            ", payTypes=" + payTypes +
            ", createrId=" + createrId +
            ", creater=" + creater +
            ", createTime=" + createTime +
            ", updaterId=" + updaterId +
            ", updater=" + updater +
            ", updateTime=" + updateTime +
            ", bizStatus=" + bizStatus +
            ", isDelete=" + isDelete +
        "}";
    }
}

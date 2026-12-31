package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;
import com.jd.mallcoo.crm.enums.BizStatusEnum;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * <p>
 * 预降级计算任务表
 * </p>
 *
 * @author zzc
 * @since 2020-09-10
 * 查询索引：group_id + biz_status
 */
@TableName("member_pre_de_task")
public class MemberPreDeTask implements Serializable {

    public MemberPreDeTask() {
        this.setUpdateTime(LocalDateTime.now());
        this.setUpdateTime(LocalDateTime.now());
        this.setBizStatus(BizStatusEnum.NORMAL.getCode());
        this.setIsDelete(0);
    }

    private static final long serialVersionUID = 1L;

    /**
     * 主键
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 集团ID from group id
     */
    @TableField("group_id")
    private Long groupId;

    /**
     * 用户ID from user id
     */
    @TableField("user_id")
    private Long userId;

    /**
     * 会员池ID from business id
     */
    @TableField("member_pool_id")
    private Long memberPoolId;

    /**
     * 会员卡ID
     */
    @TableField("member_id")
    private Long memberId;

    /**
     * 积分
     */
    @TableField("bonus")
    private BigDecimal bonus;

    /**
     * 交易金额
     */
    @TableField("amount")
    private BigDecimal amount;

    /**
     * 手机号
     */
    @TableField("mobile")
    private String mobile;

    /**
     * 订单时间
     */
    @TableField("order_time")
    private LocalDateTime orderTime;

    /**
     * 计算时间
     */
    @TableField("calculate_time")
    private LocalDateTime calculateTime;

    /**
     * 处理消息
     */
    @TableField("messages")
    private String messages;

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

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public LocalDateTime getOrderTime() {
        return orderTime;
    }

    public void setOrderTime(LocalDateTime orderTime) {
        this.orderTime = orderTime;
    }

    public LocalDateTime getCalculateTime() {
        return calculateTime;
    }

    public void setCalculateTime(LocalDateTime calculateTime) {
        this.calculateTime = calculateTime;
    }

    public String getMessages() {
        return messages;
    }

    public void setMessages(String messages) {
        this.messages = messages;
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

    @Override
    public String toString() {
        return "MemberPreDeTask{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", userId=" + userId +
                ", memberPoolId=" + memberPoolId +
                ", memberId=" + memberId +
                ", bonus=" + bonus +
                ", amount=" + amount +
                ", mobile=" + mobile +
                ", orderTime=" + orderTime +
                ", calculateTime=" + calculateTime +
                ", messages=" + messages +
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

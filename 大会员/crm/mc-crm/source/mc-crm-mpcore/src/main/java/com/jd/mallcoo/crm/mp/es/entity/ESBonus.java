package com.jd.mallcoo.crm.mp.es.entity;

import org.springframework.data.annotation.Id;
import org.springframework.data.elasticsearch.annotations.Document;
import org.springframework.data.elasticsearch.annotations.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2023-01-03
 */
@Document(indexName = "crm_saas.bonus")
public class ESBonus {
    @Id
    @Field(name = "id")
    private Long id;
    /**
     * 集团ID from group id
     */
    @Field("group_id")
    private Long groupId;

    /**
     * 积分池ID
     */
    @Field("bonus_pool_id")
    private Long bonusPoolId;

    /**
     * 用户ID from user id
     */
    @Field("user_id")
    private Long userId;

    /**
     * 可用积分
     */
    @Field("bonus")
    private BigDecimal bonus;

    /**
     * 历史总积分
     */
    @Field("total_bonus")
    private BigDecimal totalBonus;

    /**
     * 创建人ID
     */
    @Field("creater_id")
    private Long createrId;

    /**
     * 创建人
     */
    @Field("creater")
    private String creater;

    /**
     * 创建时间
     */
    @Field("create_time")
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    @Field("updater_id")
    private Long updaterId;

    /**
     * 更新人
     */
    @Field("updater")
    private String updater;

    /**
     * 更新时间
     */
    @Field(value = "update_time")
    private LocalDateTime updateTime;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:删除
     */
    @Field("biz_status")
    private Integer bizStatus;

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

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public BigDecimal getTotalBonus() {
        return totalBonus;
    }

    public void setTotalBonus(BigDecimal totalBonus) {
        this.totalBonus = totalBonus;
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
}

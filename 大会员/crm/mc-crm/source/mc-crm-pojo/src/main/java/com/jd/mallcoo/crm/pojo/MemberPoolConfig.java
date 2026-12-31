package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * <p>
 * 会员池配置
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 * 查询索引：member_pool_id
 */
@TableName("member_pool_config")
public class MemberPoolConfig implements Serializable {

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
     * 会员池ID
     */
    @TableField("member_pool_id")
    private Long memberPoolId;

    /**
     * 是否默认卡号规则 0:否|1:是
     */
    @TableField("is_cardno_default")
    private Integer isCardnoDefault;

    /**
     * 自定义卡号前缀
     */
    @TableField("cardno_pre")
    private String cardnoPre;

    /**
     * 卡号长度
     */
    @TableField("cardno_length")
    private Integer cardnoLength;

    /**
     * 财年月份
     */
    @TableField("fiscal_start_month")
    private Integer fiscalStartMonth;

    /**
     * 是否开启自动升级 0:否|1:是
     */
    @TableField("is_auto_upgrade")
    private Integer isAutoUpgrade;

    /**
     * 是否开启自动降级 0:否|1:是
     */
    @TableField("is_auto_degrade")
    private Integer isAutoDegrade;

    /**
     * 是否开启降级计算 0:否|1:是
     */
    @TableField("is_degrade_calculate")
    private Integer isDegradeCalculate;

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

    /**
     * 是否开启定制升级规则开关
     */
    @TableField("is_customized_upgrade")
    private Integer isCustomizedUpgrade;

    /**
     * 定制规则地址
     */
    @TableField("customized_url")
    private String customizedUrl;

    /**
     * 是否开启降级白名单：0:否|1:是
     */
    @TableField("is_grade_white_list")
    private Integer isGradeWhiteList;

    /**
     * 是否开启升降级备注配置：0:否|1:是
     */
    @TableField("is_open_grade_comment")
    private Integer isOpenGradeComment;

    public Integer getIsCustomizedUpgrade() {
        return isCustomizedUpgrade;
    }

    public void setIsCustomizedUpgrade(Integer isCustomizedUpgrade) {
        this.isCustomizedUpgrade = isCustomizedUpgrade;
    }
    public String getCustomizedUrl() {
        return customizedUrl;
    }

    public void setCustomizedUrl(String customizedUrl) {
        this.customizedUrl = customizedUrl;
    }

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
    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }
    public Integer getIsCardnoDefault() {
        return isCardnoDefault;
    }

    public void setIsCardnoDefault(Integer isCardnoDefault) {
        this.isCardnoDefault = isCardnoDefault;
    }
    public String getCardnoPre() {
        return cardnoPre;
    }

    public void setCardnoPre(String cardnoPre) {
        this.cardnoPre = cardnoPre;
    }
    public Integer getCardnoLength() {
        return cardnoLength;
    }

    public void setCardnoLength(Integer cardnoLength) {
        this.cardnoLength = cardnoLength;
    }
    public Integer getFiscalStartMonth() {
        return fiscalStartMonth;
    }

    public void setFiscalStartMonth(Integer fiscalStartMonth) {
        this.fiscalStartMonth = fiscalStartMonth;
    }
    public Integer getIsAutoUpgrade() {
        return isAutoUpgrade;
    }

    public void setIsAutoUpgrade(Integer isAutoUpgrade) {
        this.isAutoUpgrade = isAutoUpgrade;
    }
    public Integer getIsAutoDegrade() {
        return isAutoDegrade;
    }

    public void setIsAutoDegrade(Integer isAutoDegrade) {
        this.isAutoDegrade = isAutoDegrade;
    }
    public Integer getIsDegradeCalculate() {
        return isDegradeCalculate;
    }

    public void setIsDegradeCalculate(Integer isDegradeCalculate) {
        this.isDegradeCalculate = isDegradeCalculate;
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

    public Integer getIsGradeWhiteList() {
        return isGradeWhiteList;
    }

    public void setIsGradeWhiteList(Integer isGradeWhiteList) {
        this.isGradeWhiteList = isGradeWhiteList;
    }

    public Integer getIsOpenGradeComment() {
        return isOpenGradeComment;
    }

    public void setIsOpenGradeComment(Integer isOpenGradeComment) {
        this.isOpenGradeComment = isOpenGradeComment;
    }

    @Override
    public String toString() {
        return "MemberPoolConfig{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", memberPoolId=" + memberPoolId +
                ", isCardnoDefault=" + isCardnoDefault +
                ", cardnoPre=" + cardnoPre +
                ", cardnoLength=" + cardnoLength +
                ", fiscalStartMonth=" + fiscalStartMonth +
                ", isAutoUpgrade=" + isAutoUpgrade +
                ", isAutoDegrade=" + isAutoDegrade +
                ", isDegradeCalculate=" + isDegradeCalculate +
                ", createrId=" + createrId +
                ", creater=" + creater +
                ", createTime=" + createTime +
                ", updaterId=" + updaterId +
                ", updater=" + updater +
                ", updateTime=" + updateTime +
                ", bizStatus=" + bizStatus +
                ", isDelete=" + isDelete +
                ", isCustomizedUpgrade=" + isCustomizedUpgrade +
                ", customizedUrl=" + customizedUrl +
                ", isGradeWhiteList=" + isGradeWhiteList +
                ", isOpenGradeComment=" + isOpenGradeComment +
                "}";
    }
}

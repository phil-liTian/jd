package com.jd.mallcoo.crm.mp.es.entity;

import org.springframework.data.annotation.Id;
import org.springframework.data.elasticsearch.annotations.Document;
import org.springframework.data.elasticsearch.annotations.Field;

import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2023-01-05
 */
@Document(indexName = "crm_saas.member")
public class ESMember {
    /**
     * 会员ID
     */
    @Id
    @Field(name = "id")
    private Long id;

    /**
     * 集团ID from group id
     */
    @Field("group_id")
    private Long groupId;

    /**
     * 会员池ID
     */
    @Field("member_pool_id")
    private Long memberPoolId;

    /**
     * 用户ID from user id
     */
    @Field("user_id")
    private Long userId;

    /**
     * 手机号
     */
    @Field(value = "mobile")
    private String mobile;

    /**
     * 项目ID from project id
     */
    @Field("project_id")
    private Long projectId;

    /**
     * 数据来源 from datadic biz_enum_value
     */
    @Field("datasource")
    private Long datasource;

    /**
     * 业务ID
     */
    @Field("business_source_id")
    private String businessSourceId;

    /**
     * 业务参数
     */
    @Field("business_source_data")
    private String businessSourceData;

    /**
     * 来源系统 from datadic biz_enum_value
     */
    @Field("origin_system")
    private Long originSystem;

    /**
     * 卡号
     */
    @Field("card_no")
    private String cardNo;

    /**
     * 卡等级ID
     */
    @Field("member_card_config_id")
    private Long memberCardConfigId;

    /**
     * 卡等级名称
     */
    @Field("title")
    private String title;

    /**
     * 卡级level
     */
    @Field("card_level")
    private Integer cardLevel;

    /**
     * 注销时间
     */
    @Field("login_off_time")
    private LocalDateTime loginOffTime;

    /**
     * 是否已注销 0:否,1:是
     */
    @Field("is_login_off")
    private Integer isLoginOff;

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

    /**
     * 是否删除 0:否|1:是
     */
    @Field("is_delete")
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

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getDatasource() {
        return datasource;
    }

    public void setDatasource(Long datasource) {
        this.datasource = datasource;
    }

    public String getBusinessSourceId() {
        return businessSourceId;
    }

    public void setBusinessSourceId(String businessSourceId) {
        this.businessSourceId = businessSourceId;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }

    public Long getOriginSystem() {
        return originSystem;
    }

    public void setOriginSystem(Long originSystem) {
        this.originSystem = originSystem;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Long getMemberCardConfigId() {
        return memberCardConfigId;
    }

    public void setMemberCardConfigId(Long memberCardConfigId) {
        this.memberCardConfigId = memberCardConfigId;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public LocalDateTime getLoginOffTime() {
        return loginOffTime;
    }

    public void setLoginOffTime(LocalDateTime loginOffTime) {
        this.loginOffTime = loginOffTime;
    }

    public Integer getIsLoginOff() {
        return isLoginOff;
    }

    public void setIsLoginOff(Integer isLoginOff) {
        this.isLoginOff = isLoginOff;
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
}

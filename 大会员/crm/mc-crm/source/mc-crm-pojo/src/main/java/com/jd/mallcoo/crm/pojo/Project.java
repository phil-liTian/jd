package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.List;

/**
 * <p>
 * 项目
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 * 查询索引：group_id + pj_name
 * pj_name
 * member_pool_id
 * bonus_pool_id
 */
@TableName("project")
public class Project implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 项目ID
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 集团ID from group id
     */
    @TableField("group_id")
    private Long groupId;

    /**
     * 会员池ID from business id
     */
    @TableField("member_pool_id")
    private Long memberPoolId;

    /**
     * 积分池ID from business id
     */
    @TableField("bonus_pool_id")
    private Long bonusPoolId;

    /**
     * 是否测试项目 0:否|1:是
     */
    @TableField("is_test")
    private Integer isTest;

    /**
     * 项目类型 0:未配置|1:购物中心|2:写字楼|3:住宅|4:酒店|5:其他|
     */
    @TableField("project_type")
    private Integer projectType;

    /**
     * 外部关联ID
     */
    @TableField("out_id")
    private String outId;

    /**
     * 项目名称
     */
    @TableField("pj_name")
    private String pjName;

    /**
     * 项目英文名称
     */
    @TableField("pj_name_en")
    private String pjNameEn;

    /**
     * 地址
     */
    @TableField("address")
    private String address;

    /**
     * 省ID
     */
    @TableField("province_id")
    private Long provinceId;

    /**
     * 省
     */
    @TableField("province")
    private String province;

    /**
     * 市ID
     */
    @TableField("city_id")
    private Long cityId;

    /**
     * 市
     */
    @TableField("city")
    private String city;

    /**
     * 区ID
     */
    @TableField("districts_id")
    private Long districtsId;

    /**
     * 区
     */
    @TableField("districts")
    private String districts;

    /**
     * 联系电话
     */
    @TableField("telphone")
    private String telphone;

    /**
     * logo
     */
    @TableField("logo")
    private String logo;

    /**
     * 简介
     */
    @TableField("pj_desc")
    private String pjDesc;

    /**
     * 是否支持国际手机号
     */
    @TableField("support_inter_mobile")
    private Boolean supportInterMobile;

    /**
     * 国际手机代码ID集合（多个用逗号隔开）
     */
    @TableField("inter_mobile_list")
    private String interMobileList ;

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
    @TableField(value = "create_time")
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
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:删除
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

    public Integer getIsTest() {
        return isTest;
    }

    public void setIsTest(Integer isTest) {
        this.isTest = isTest;
    }

    public Integer getProjectType() {
        return projectType;
    }

    public void setProjectType(Integer projectType) {
        this.projectType = projectType;
    }

    public String getOutId() {
        return outId;
    }

    public void setOutId(String outId) {
        this.outId = outId;
    }

    public String getPjName() {
        return pjName;
    }

    public void setPjName(String pjName) {
        this.pjName = pjName;
    }

    public String getPjNameEn() {
        return pjNameEn;
    }

    public void setPjNameEn(String pjNameEn) {
        this.pjNameEn = pjNameEn;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public Long getProvinceId() {
        return provinceId;
    }

    public void setProvinceId(Long provinceId) {
        this.provinceId = provinceId;
    }

    public String getProvince() {
        return province;
    }

    public void setProvince(String province) {
        this.province = province;
    }

    public Long getCityId() {
        return cityId;
    }

    public void setCityId(Long cityId) {
        this.cityId = cityId;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public Long getDistrictsId() {
        return districtsId;
    }

    public void setDistrictsId(Long districtsId) {
        this.districtsId = districtsId;
    }

    public String getDistricts() {
        return districts;
    }

    public void setDistricts(String districts) {
        this.districts = districts;
    }

    public String getTelphone() {
        return telphone;
    }

    public void setTelphone(String telphone) {
        this.telphone = telphone;
    }

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }

    public String getPjDesc() {
        return pjDesc;
    }

    public void setPjDesc(String pjDesc) {
        this.pjDesc = pjDesc;
    }

    public Boolean getSupportInterMobile() {
        return supportInterMobile;
    }

    public void setSupportInterMobile(Boolean supportInterMobile) {
        this.supportInterMobile = supportInterMobile;
    }

    public String getInterMobileList() {
        return interMobileList;
    }

    public void setInterMobileList(String interMobileList) {
        this.interMobileList = interMobileList;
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
        return "Project{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", memberPoolId=" + memberPoolId +
                ", bonusPoolId=" + bonusPoolId +
                ", isTest=" + isTest +
                ", projectType=" + projectType +
                ", outId='" + outId + '\'' +
                ", pjName='" + pjName + '\'' +
                ", pjNameEn='" + pjNameEn + '\'' +
                ", address='" + address + '\'' +
                ", provinceId=" + provinceId +
                ", province='" + province + '\'' +
                ", cityId=" + cityId +
                ", city='" + city + '\'' +
                ", districtsId=" + districtsId +
                ", districts='" + districts + '\'' +
                ", telphone='" + telphone + '\'' +
                ", logo='" + logo + '\'' +
                ", pjDesc='" + pjDesc + '\'' +
                ", createrId=" + createrId +
                ", creater='" + creater + '\'' +
                ", createTime=" + createTime +
                ", updaterId=" + updaterId +
                ", updater='" + updater + '\'' +
                ", updateTime=" + updateTime +
                ", bizStatus=" + bizStatus +
                ", isDelete=" + isDelete +
                '}';
    }
}

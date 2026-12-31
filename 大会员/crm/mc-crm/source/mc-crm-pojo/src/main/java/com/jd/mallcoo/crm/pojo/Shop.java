package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;
import com.jd.mallcoo.crm.pojo.json.TelPhone;
import com.jd.mallcoo.crm.pojo.typehandles.TelphoneTypeHandler;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.List;

/**
 * <p>
 * 商户
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 * 查询索引：group_id + project_id + sub_commercial_type_id
 *         group_id + project_id + search_num
 *         group_id + project_id + third_shop_id
 *         group_id + project_id + name
 */
@TableName(value = "shop",autoResultMap = true)
public class Shop implements Serializable {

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
     * 名称
     */
    @TableField("name")
    private String name;

    /**
     * 补充名称
     */
    @TableField("secondary_name")
    private String secondaryName;

    /**
     * 快速查询号
     */
    @TableField("search_num")
    private String searchNum;

    /**
     * 拼音
     */
    @TableField("pinyin")
    private String pinyin;

    /**
     * 商家编号
     */
    @TableField("shop_code")
    private String shopCode;

    /**
     * 业态ID 一级
     */
    @TableField("commercial_type_id")
    private Integer commercialTypeId;

    /**
     * 业态名称 一级
     */
    @TableField("commercial_type_name")
    private String commercialTypeName;

    /**
     * 业态ID 二级
     */
    @TableField("sub_commercial_type_id")
    private Integer subCommercialTypeId;

    /**
     * 业态名称 二级
     */
    @TableField("sub_commercial_type_name")
    private String subCommercialTypeName;

    /**
     * 商户类型
     */
    @TableField("shop_type")
    private Integer shopType;

    /**
     * 商户模式
     */
    @TableField("shop_mode")
    private Integer shopMode;

    /**
     * Logo
     */
    @TableField("logo")
    private String logo;

    /**
     * 商户、品牌宣传图片(头图)
     */
    @TableField("photo")
    private String photo;

    /**
     * 商户电话列表
     */
    @TableField(value = "tel_phone_list",typeHandler = TelphoneTypeHandler.class)
    private List<TelPhone> telPhoneList;

    /**
     * 简介
     */
    @TableField("biz_desc")
    private String bizDesc;

    /**
     * 排序字段、权重
     */
    @TableField("weight")
    private Integer weight;

    /**
     * 地址
     */
    @TableField("address")
    private String address;

    /**
     * 外部系统商户ID
     */
    @TableField("third_shop_id")
    private String thirdShopId;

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
    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
    public String getSecondaryName() {
        return secondaryName;
    }

    public void setSecondaryName(String secondaryName) {
        this.secondaryName = secondaryName;
    }
    public String getSearchNum() {
        return searchNum;
    }

    public void setSearchNum(String searchNum) {
        this.searchNum = searchNum;
    }
    public String getPinyin() {
        return pinyin;
    }

    public void setPinyin(String pinyin) {
        this.pinyin = pinyin;
    }
    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }
    public Integer getCommercialTypeId() {
        return commercialTypeId;
    }

    public void setCommercialTypeId(Integer commercialTypeId) {
        this.commercialTypeId = commercialTypeId;
    }
    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }
    public Integer getSubCommercialTypeId() {
        return subCommercialTypeId;
    }

    public void setSubCommercialTypeId(Integer subCommercialTypeId) {
        this.subCommercialTypeId = subCommercialTypeId;
    }
    public String getSubCommercialTypeName() {
        return subCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        this.subCommercialTypeName = subCommercialTypeName;
    }
    public Integer getShopType() {
        return shopType;
    }

    public void setShopType(Integer shopType) {
        this.shopType = shopType;
    }
    public Integer getShopMode() {
        return shopMode;
    }

    public void setShopMode(Integer shopMode) {
        this.shopMode = shopMode;
    }
    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }
    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public String getBizDesc() {
        return bizDesc;
    }

    public void setBizDesc(String bizDesc) {
        this.bizDesc = bizDesc;
    }
    public Integer getWeight() {
        return weight;
    }

    public void setWeight(Integer weight) {
        this.weight = weight;
    }
    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }
    public String getThirdShopId() {
        return thirdShopId;
    }

    public void setThirdShopId(String thirdShopId) {
        this.thirdShopId = thirdShopId;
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
        return "Shop{" +
            "id=" + id +
            ", groupId=" + groupId +
            ", projectId=" + projectId +
            ", name=" + name +
            ", secondaryName=" + secondaryName +
            ", searchNum=" + searchNum +
            ", pinyin=" + pinyin +
            ", shopCode=" + shopCode +
            ", commercialTypeId=" + commercialTypeId +
            ", commercialTypeName=" + commercialTypeName +
            ", subCommercialTypeId=" + subCommercialTypeId +
            ", subCommercialTypeName=" + subCommercialTypeName +
            ", shopType=" + shopType +
            ", shopMode=" + shopMode +
            ", logo=" + logo +
            ", photo=" + photo +
            ", telPhoneList=" + telPhoneList +
            ", bizDesc=" + bizDesc +
            ", rank=" + weight +
            ", address=" + address +
            ", thirdShopId=" + thirdShopId +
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

    public List<TelPhone> getTelPhoneList() {
        return this.telPhoneList;
    }

    public void setTelPhoneList(List<TelPhone> telPhoneList) {
        this.telPhoneList = telPhoneList;
    }
}

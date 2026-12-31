package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-28
 */
public class ShopPageQueryRequest extends PageBaseRequest {
    /**
     * 集团id
     */
    @NotNull
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;
    /**
     * 项目id
     */
    @NotNull
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;
    /**
     * 商户名称
     */
    @ApiModelProperty(value = "商户名称")
    private String name;
    /**
     * 商户类型
     */
    @InList(value = {1, 2, 3, 4, 5})
    @ApiModelProperty(value = "商户类型，1-普通，2-餐饮，3-影院，4-KTV，5-冰场")
    private Integer shopType;
    /**
     * 状态
     */
    @InList(value = {1, 2, 3})
    @ApiModelProperty(value = "状态，1-正常，2-冻结，3-删除")
    private Integer bizStatus;
    /**
     * 一级业态id
     */
    @ApiModelProperty(value = "一级业态id")
    private Integer commercialTypeId;
    /**
     * 二级业态id
     */
    @ApiModelProperty(value = "二级业态id")
    private Integer subCommercialTypeId;
    /**
     * 起始创建时间
     */
    @ApiModelProperty(value = "起始创建时间")
    private LocalDateTime createTimeStart;
    /**
     * 截止创建时间
     */
    @ApiModelProperty(value = "截止创建时间")
    private LocalDateTime createTimeEnd;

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

    public Integer getShopType() {
        return shopType;
    }

    public void setShopType(Integer shopType) {
        this.shopType = shopType;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Integer getCommercialTypeId() {
        return commercialTypeId;
    }

    public void setCommercialTypeId(Integer commercialTypeId) {
        this.commercialTypeId = commercialTypeId;
    }

    public Integer getSubCommercialTypeId() {
        return subCommercialTypeId;
    }

    public void setSubCommercialTypeId(Integer subCommercialTypeId) {
        this.subCommercialTypeId = subCommercialTypeId;
    }

    public LocalDateTime getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(LocalDateTime createTimeStart) {
        this.createTimeStart = createTimeStart;
    }

    public LocalDateTime getCreateTimeEnd() {
        return createTimeEnd;
    }

    public void setCreateTimeEnd(LocalDateTime createTimeEnd) {
        this.createTimeEnd = createTimeEnd;
    }
}

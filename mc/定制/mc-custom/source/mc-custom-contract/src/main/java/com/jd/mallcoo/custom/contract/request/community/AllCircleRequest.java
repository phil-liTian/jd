package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import retrofit2.http.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-09-17
 */
public class AllCircleRequest extends BasePageRequest {
    /**
     * 类型
     * 1：个人塘
     * 2：商家塘
     * 3：商家分塘
     */
    @JsonProperty(value = "Type")
    @ApiModelProperty(name = "Type",value = "类型（1：个人塘； 2：商家塘；3：商家分塘）")
    private Integer type;
    /**
     * 标签ID
     */
    @JsonProperty("TagId")
    @ApiModelProperty(name = "TagId",value = "标签ID")
    private Long tagId;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    /**
     * 塘名称
     */
    @JsonProperty("Name")
    @ApiModelProperty(name = "Name",value = "塘名称（模糊查询）")

    private String name;
    public Long getTagId() {
        return tagId;
    }

    public void setTagId(Long tagId) {
        this.tagId = tagId;
    }

    /**
     * 排序方式
     */
    @JsonProperty("SortType")
    @ApiModelProperty(name = "SortType",value = "排序方式（1：年度(红塘榜)；2：月度（白塘榜）,3:搜索页")
    private Integer sortType;

    /**
     *创建人UserId（可空）
     */
    @JsonProperty("UserId")
    @ApiModelProperty(name = "UserId",value = "创建人UserId（可空）")
    private Long userId;

    /**
     * 频道id
     */
    @JsonProperty(value = "ChannelId")
    @ApiModelProperty(name = "ChannelId",value = "频道id")
    private Long channelId;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Long getChannelId() {
        return channelId;
    }

    public void setChannelId(Long channelId) {
        this.channelId = channelId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Integer getSortType() {
        return sortType;
    }

    public void setSortType(Integer sortType) {
        this.sortType = sortType;
    }
}

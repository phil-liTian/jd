package com.jd.mallcoo.custom.mp.contract.request.henglong;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class UpdateStatusRequest extends BaseMallIDRequest {

    /*ID*/
    @ApiModelProperty(value = "ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    /**
     *      * 1：商户【主题】
     *      * 2：商户分类【标签】
     *      * 3：商户【图例】 比1/2 多了 image
     *      * 4：【二级分类】 比3多了 二级业态ID及名称
     *      * 5：【三级主题】 比3多了 二级业态ID及名称
     *
     *      type = null ;//商户列表
     */
    @ApiModelProperty(value = "类型： 1/商户主题名称  2/商户分类标签   3/商户图例  4/商户业态分类  5/商户业态主题")
    private Integer type;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    /**
     * 状态
     * -1：删除
     * 1：上架
     * 2：下架
     */
    @ApiModelProperty(value = "状态")
    private Integer status;

    /**
     * 状态
     * 0：上架
     * 1：下架
     */
    @ApiModelProperty(value = "上下架状态")
    private Integer hiddenStatus;

    public Integer getHiddenStatus() {
        return hiddenStatus;
    }

    public void setHiddenStatus(Integer hiddenStatus) {
        this.hiddenStatus = hiddenStatus;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    @ApiModelProperty(value = "权重")
    private Integer rank;

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }
}

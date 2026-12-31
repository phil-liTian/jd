package com.jd.mallcoo.custom.mp.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-23
 */
public class ExternalLinkInfoDto {
    /**
     * 0.第三方链接
     * 1.电商
     * 2.活动
     * 3.优惠
     * 4.团购
     */
    @JsonProperty(value = "Type")
    @ApiModelProperty(name = "Type",value = "类型（0.第三方链接；1.电商；2.活动；3.优惠；4.团购）")
    private int type;
    /**
     * 关联ID
     * 例如：活动ID,
     * 电商ID，
     * 优惠ID,
     * 团购ID,
     */
    @JsonProperty(value = "Id")
    @ApiModelProperty(name = "Id",value = "关联ID 例如：活动ID等")
    private String id;

    /**
     * 标题，
     *例如：
     * 类型是活动的时候，为活动名称
     * 其他优惠，团购类似活动
     */
    @JsonProperty(value = "Title")
    @ApiModelProperty(name = "Title",value = "标题（类型是活动的时候，为活动名称；" +
            "其他优惠，团购类似活动）")
    private String title;

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }
}

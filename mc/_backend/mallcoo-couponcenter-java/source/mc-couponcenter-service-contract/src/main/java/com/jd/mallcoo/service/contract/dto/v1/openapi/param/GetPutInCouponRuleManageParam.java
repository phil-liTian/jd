package com.jd.mallcoo.service.contract.dto.v1.openapi.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;
import java.util.ArrayList;

/**
 * [获取券模板与对应投放库存信息接口]参数
 */
@ApiModel("[获取券模板与对应投放库存信息接口]参数")
public class GetPutInCouponRuleManageParam {

    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID", required = true)
    private long MallID;

    /**
     * 投放ID集合
     */
    @ApiModelProperty(value = "投放ID集合", required = true)
    private List<String> PicmIDList;

    /**
     * 默认构造函数
     */
    public GetPutInCouponRuleManageParam() {
        this.PicmIDList = new ArrayList<>();
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public List<String> getPicmIDList() {
        return PicmIDList;
    }

    public void setPicmIDList(List<String> picmIDList) {
        PicmIDList = picmIDList;
    }
}

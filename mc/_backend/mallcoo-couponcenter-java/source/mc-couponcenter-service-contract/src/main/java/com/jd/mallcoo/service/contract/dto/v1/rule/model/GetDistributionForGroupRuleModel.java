package com.jd.mallcoo.service.contract.dto.v1.rule.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取指定集团券模板下分配到商场的券模板基础信息 接口回参
 */
@ApiModel("获取指定集团券模板下分配到商场的券模板基础信息 接口回参")
public class GetDistributionForGroupRuleModel {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "商场券模板编号", required = false)
    private String MallRuleNo;

    @ApiModelProperty(value = "库存总数", required = false)
    private int StoreCount;

    @ApiModelProperty(value = "剩余库存", required = false)
    private int StoreOverCount;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public String getMallRuleNo() {
        return MallRuleNo;
    }

    public void setMallRuleNo(String mallRuleNo) {
        MallRuleNo = mallRuleNo;
    }

    public int getStoreCount() {
        return StoreCount;
    }

    public void setStoreCount(int storeCount) {
        StoreCount = storeCount;
    }

    public int getStoreOverCount() {
        return StoreOverCount;
    }

    public void setStoreOverCount(int storeOverCount) {
        StoreOverCount = storeOverCount;
    }
}

package com.jd.mallcoo.service.contract.dto.v1.openapi.model;

import com.jd.mallcoo.service.contract.dto.v1.openapi.entity.GetAllPut_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 获取指定券模板下所有的投放信息 回参
 */
@ApiModel("获取指定券模板下所有的投放信息 回参")
public class GetAllPutByRuleModel {

    @ApiModelProperty(value = "券名称(标题)", required = false)
    private String Name;

    @ApiModelProperty(value = "券模板库存总数(大于等于0)", required = false)
    private int StoreCount;

    @ApiModelProperty(value = "券模板剩余库存", required = false)
    private int StoreOverCount;

    @ApiModelProperty(value = "全部投放信息集合", required = false)
    private List<GetAllPut_Out> PutList;

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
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

    public List<GetAllPut_Out> getPutList() {
        return PutList;
    }

    public void setPutList(List<GetAllPut_Out> putList) {
        PutList = putList;
    }
}

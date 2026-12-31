package com.jd.mallcoo.custom.mp.contract.dto.huiju;

import com.jd.mallcoo.custom.common.enums.hj.ServiceTypeEnum;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

public class ExportRecordDto extends BaseDto {
    /**
     * 荟聚服务 类型枚举
     */
    @ApiModelProperty(value = "荟聚服务 类型枚举")
    private Integer serviceType;
    /**
     * 搜索条件
     */
    @ApiModelProperty(value = "搜索条件")
    private String exportSearchData;

    private String serviceTypeName;

    public String getServiceTypeName() {
        return serviceTypeName;
    }

    public Integer getServiceType() {
        return serviceType;
    }

    public void setServiceType(Integer serviceType) {
        this.serviceType = serviceType;
        this.serviceTypeName= ServiceTypeEnum.getDesc(serviceType);
    }

    public String getExportSearchData() {
        return exportSearchData;
    }

    public void setExportSearchData(String exportSearchData) {
        this.exportSearchData = exportSearchData;
    }
}

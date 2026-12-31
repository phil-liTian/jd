package com.jd.paas.custom.mp.contract.request.page;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.paas.custom.mp.contract.base.GetByIdAndMallIdRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.util.Date;

@Data
@ApiModel(value = "上线请求参数")
public class TemplateOnlineRequest extends GetByIdAndMallIdRequest {
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @ApiModelProperty(value = "上线日期")
    private Date onlineDate;
}

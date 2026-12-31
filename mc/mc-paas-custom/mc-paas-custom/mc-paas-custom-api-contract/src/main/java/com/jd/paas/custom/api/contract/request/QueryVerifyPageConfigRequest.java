package com.jd.paas.custom.api.contract.request;

import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

@Data
@ApiModel(description = "查询认证页面配置请求")
public class QueryVerifyPageConfigRequest extends BaseMallIdRequest {

}

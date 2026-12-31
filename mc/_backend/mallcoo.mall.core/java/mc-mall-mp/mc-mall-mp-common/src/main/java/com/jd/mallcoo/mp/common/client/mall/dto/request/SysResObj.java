package com.jd.mallcoo.mp.common.client.mall.dto.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 系统资源对象
 * 对应 C#: Service.ContractModel.SysResObj
 */
@Data
public class SysResObj {

    /** 商场ID */
    @JsonProperty("MallID")
    private Long mallID;

    /** 资源ID */
    @JsonProperty("ResID")
    private Long resID;

    /** 资源代码 */
    @JsonProperty("ResCode")
    private String resCode;

    /** 参数1 */
    @JsonProperty("Param1")
    private String param1;

    /** 参数2 */
    @JsonProperty("Param2")
    private String param2;

    /** 参数3 */
    @JsonProperty("Param3")
    private String param3;
}

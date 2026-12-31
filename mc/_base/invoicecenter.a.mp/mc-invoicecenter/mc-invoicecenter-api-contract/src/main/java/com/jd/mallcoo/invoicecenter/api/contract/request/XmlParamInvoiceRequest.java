package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.annotation.JsonRawValue;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 16:56
 * @desc : 文件描述
 */
public class XmlParamInvoiceRequest {
    @ApiModelProperty(value = "xml报文")
    @JsonProperty("xmlParam")
    private String xmlParam;

    public String getXmlParam() {
        return xmlParam;
    }

    public void setXmlParam(String xmlParam) {
        this.xmlParam = xmlParam;
    }
}

package com.jd.paas.custom.service.contract.request;


import com.jd.paas.custom.service.contract.base.BaseMallIdRequest;
import lombok.Data;

@Data
public class ModulsByNameRequest extends BaseMallIdRequest {
    private String templateName;
    private String configNo;
}

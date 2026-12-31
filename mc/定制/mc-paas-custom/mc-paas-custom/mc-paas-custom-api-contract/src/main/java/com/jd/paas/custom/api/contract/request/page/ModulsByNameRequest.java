package com.jd.paas.custom.api.contract.request.page;

import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import lombok.Data;

@Data
public class ModulsByNameRequest extends BaseMallIdRequest {
    private String templateName;
    private String configNo;
}

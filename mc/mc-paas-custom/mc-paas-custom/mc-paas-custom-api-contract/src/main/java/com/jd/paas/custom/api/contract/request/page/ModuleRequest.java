package com.jd.paas.custom.api.contract.request.page;


import lombok.Data;

@Data
public class ModuleRequest extends ModulsByNameRequest {
    private String moduleId;
}

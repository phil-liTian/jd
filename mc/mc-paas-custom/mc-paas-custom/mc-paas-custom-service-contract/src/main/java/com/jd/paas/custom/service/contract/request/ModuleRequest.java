package com.jd.paas.custom.service.contract.request;


import lombok.Data;

@Data
public class ModuleRequest extends ModulsByNameRequest {
    private String moduleId;
}

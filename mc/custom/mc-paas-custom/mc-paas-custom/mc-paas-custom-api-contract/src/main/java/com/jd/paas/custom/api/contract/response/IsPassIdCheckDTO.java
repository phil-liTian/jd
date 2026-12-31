package com.jd.paas.custom.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/3/7 16:32
 * @Desc TODO
 */
@Data
public class IsPassIdCheckDTO {
    @JsonProperty("IsPass")
    public boolean IsPass ;
    @JsonProperty("Name")
    public String Name ;
    @JsonProperty("IdNo")
    public String IdNo ;
}

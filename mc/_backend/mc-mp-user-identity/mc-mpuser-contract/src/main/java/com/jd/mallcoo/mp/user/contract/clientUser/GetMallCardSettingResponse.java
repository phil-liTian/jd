package com.jd.mallcoo.mp.user.contract.clientUser;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class GetMallCardSettingResponse  {
    /**
     * 商场类型
     */
    @JsonProperty("CRMType")
    private int crmType;
}

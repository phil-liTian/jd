package com.jd.mallcoo.mp.user.contract.clientUser;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class GetMallCardSettingRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId;
}

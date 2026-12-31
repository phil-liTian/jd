package com.jd.mallcoo.open.api.web.model.mp;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 获取Token和用户信息参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetMpUserTokenParam {

    /**
     * Ticket
     */
    @JsonProperty("Ticket")
    private String ticket;
}

package com.jd.mallcoo.mp.host.mp.contract.response.test;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 测试响应DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "测试响应")
public class TestResponse {

    @Schema(description = "当前时间")
    private String currentTime;

}

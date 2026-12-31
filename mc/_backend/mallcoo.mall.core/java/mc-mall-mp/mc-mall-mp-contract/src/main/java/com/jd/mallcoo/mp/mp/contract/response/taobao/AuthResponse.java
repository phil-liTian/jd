package com.jd.mallcoo.mp.mp.contract.response.taobao;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 淘宝授权回调响应DTO
 * 对应 TaobaoController.auth() 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "淘宝授权回调响应")
public class AuthResponse {

    @Schema(description = "视图名称")
    private String view;

}

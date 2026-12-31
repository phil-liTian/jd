package com.jd.mallcoo.mp.mp.contract.pqr;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * PQR链接响应
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "PQR链接响应")
public class PRQLinkResponse extends ResponseModel<PQRLinkModel> {

    public PRQLinkResponse() {
        super();
    }
}

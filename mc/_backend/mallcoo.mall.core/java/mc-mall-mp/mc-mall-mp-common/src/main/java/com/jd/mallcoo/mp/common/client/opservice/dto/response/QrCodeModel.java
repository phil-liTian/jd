package com.jd.mallcoo.mp.common.client.opservice.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

@Data
@Accessors(chain = true)
public class QrCodeModel {

    private String qrCodeUrl;
}

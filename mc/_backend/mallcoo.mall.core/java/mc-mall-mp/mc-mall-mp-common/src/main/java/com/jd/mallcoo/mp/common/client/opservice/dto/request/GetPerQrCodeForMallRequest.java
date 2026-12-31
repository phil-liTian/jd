package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

@Data
@Accessors(chain = true)
public class GetPerQrCodeForMallRequest {

    private Long mallID;
}

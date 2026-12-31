package com.jd.paas.custom.mp.contract.request.longPicture;

import com.jd.paas.custom.mp.contract.base.GetByIdAndMallIdRequest;
import lombok.Data;

/**
 * @author liuxiaoqing45
 * @date 2025-03-27
 */
@Data
public class UpdateLongPictureStatusRequest extends GetByIdAndMallIdRequest {

    private int status;
}

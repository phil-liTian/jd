package com.jd.paas.custom.mp.contract.request.longPicture;

import com.jd.paas.custom.mp.contract.base.BasePageRequest;
import lombok.Data;

/**
 * @author liuxiaoqing45
 * @date 2025-03-27
 */
@Data
public class LongPicturePageListRequest extends BasePageRequest {

    /**
     * 商户名称
     */
    private String shopName;

    /**
     * 展示标题
     */
    private String title;

}

package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

public class UpdateExtendConfigRequest extends BaseMallIDRequest {
    /**
     * 是否检测文本
     */
    @JsonProperty(value = "HasScanText")
    private boolean hasScanText;
    /**
     * 是否检测图片
     */
    @JsonProperty(value = "HasScanImage")
    private boolean hasScanImage;

    public boolean isHasScanText() {
        return hasScanText;
    }

    public void setHasScanText(boolean hasScanText) {
        this.hasScanText = hasScanText;
    }

    public boolean isHasScanImage() {
        return hasScanImage;
    }

    public void setHasScanImage(boolean hasScanImage) {
        this.hasScanImage = hasScanImage;
    }
}

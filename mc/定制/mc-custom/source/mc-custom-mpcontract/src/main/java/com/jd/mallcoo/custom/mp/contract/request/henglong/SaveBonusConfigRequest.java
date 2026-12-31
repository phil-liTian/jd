package com.jd.mallcoo.custom.mp.contract.request.henglong;

import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import io.swagger.annotations.ApiModelProperty;



public class SaveBonusConfigRequest extends IdRequest {

    /**
     * 是否开启上传消费明细
     */
    @ApiModelProperty(value = "是否开启上传消费明细")
    private boolean isUploadConsumption;

    @ApiModelProperty(value = "拍照积分协议")
//    @NotBlank(message = "拍照积分协议不能为空")
    private String photoBonusConfig;

    public boolean getIsUploadConsumption() {
        return isUploadConsumption;
    }

    public void setIsUploadConsumption(boolean uploadConsumption) {
        isUploadConsumption = uploadConsumption;
    }

    public String getPhotoBonusConfig() {
        return photoBonusConfig;
    }

    public void setPhotoBonusConfig(String photoBonusConfig) {
        this.photoBonusConfig = photoBonusConfig;
    }
}

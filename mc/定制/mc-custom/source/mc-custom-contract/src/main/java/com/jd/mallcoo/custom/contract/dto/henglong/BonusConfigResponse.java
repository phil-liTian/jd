package com.jd.mallcoo.custom.contract.dto.henglong;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:15
 */
public class BonusConfigResponse {
    /**
     * 车牌号2
     */
    @ApiModelProperty(value = "拍照积分规则")
    private String photoBonusConfig;

    @ApiModelProperty(value = "是否上传消费明细")
    private boolean isUploadConsumption;


    /**积分档位区间*/
    @ApiModelProperty(value = "积分档位区间")
    private List<SearchBonusBand> searchBandList;


    public String getPhotoBonusConfig() {
        return photoBonusConfig;
    }

    public void setPhotoBonusConfig(String photoBonusConfig) {
        this.photoBonusConfig = photoBonusConfig;
    }

    public boolean getIsUploadConsumption() {
        return isUploadConsumption;
    }

    public void setIsUploadConsumption(boolean uploadConsumption) {
        isUploadConsumption = uploadConsumption;
    }

    public List<SearchBonusBand> getSearchBandList() {
        return searchBandList;
    }

    public void setSearchBandList(List<SearchBonusBand> searchBandList) {
        this.searchBandList = searchBandList;
    }
}

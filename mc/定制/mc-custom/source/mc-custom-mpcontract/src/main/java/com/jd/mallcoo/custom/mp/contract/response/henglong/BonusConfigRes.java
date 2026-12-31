package com.jd.mallcoo.custom.mp.contract.response.henglong;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.util.List;

public class BonusConfigRes extends BaseDto {

    /**
     * 是否开启 消费证明上传
     */
    private boolean isUploadConsumption;

    /**
     * 拍照积分规则
     */
    private String photoBonusConfig;


    /**设置积分档位区间*/
    private List<SearchBonusBand> searchBandList;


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

    public List<SearchBonusBand> getSearchBandList() {
        return searchBandList;
    }

    public void setSearchBandList(List<SearchBonusBand> searchBandList) {
        this.searchBandList = searchBandList;
    }
}

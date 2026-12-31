package com.jd.mallcoo.custom.pojo.mongo.custom.henglong;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 全局配置
 */
@Document(collection = "PhotoBonusConfig")
public class BonusConfig extends BaseMallIdEntity {

    /**
     * 是否开启上传消费明细
     */
    @Field(value = "IsUploadConsumption")
    private boolean isUploadConsumption ;

    /**
     * 拍照积分规则
     */
    @Field(value = "PhotoBonusConfig")
    private String photoBonusConfig;


    /**设置积分档位区间*/
    @Field(value = "SearchBandList")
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

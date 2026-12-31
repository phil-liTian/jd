package com.jd.mallcoo.custom.mp.contract.request.huiju.energy;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.ShopInfoDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class UpdateEnergyShopRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "拍照商户配置")
    private List<ShopInfoDto> photoShopList;

    @ApiModelProperty(value = "积分商户配置")
    private List<ShopInfoDto> bonusShopList;

    public List<ShopInfoDto> getPhotoShopList() {
        return photoShopList;
    }

    public void setPhotoShopList(List<ShopInfoDto> photoShopList) {
        this.photoShopList = photoShopList;
    }

    public List<ShopInfoDto> getBonusShopList() {
        return bonusShopList;
    }

    public void setBonusShopList(List<ShopInfoDto> bonusShopList) {
        this.bonusShopList = bonusShopList;
    }
}

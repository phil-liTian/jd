package com.jd.mallcoo.mp.common.client.gift.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;

/**
 * 礼品分类列表响应
 * 对应 C#: GiftCategoryResponse : ResponseModel<List<GiftCategoryModel>>
 * <p>以 ResultVO 为基类获取 Code/Data/Message，扩展礼品特有的聚合字段
 */
public class GiftCategoryResponse<T> extends ResultVO<T> {

    /**
     * 数量
     */
    @JsonProperty("c")
    private Long count;

    /**
     * 是否显示图片
     */
    @JsonProperty("isp")
    private Boolean isShowPic;

    /**
     * 币种名称
     */
    @JsonProperty("cn")
    private String coinName;

    public Long getCount() {
        return count;
    }

    public void setCount(Long count) {
        this.count = count;
    }

    public Boolean getShowPic() {
        return isShowPic;
    }

    public void setShowPic(Boolean showPic) {
        isShowPic = showPic;
    }

    public String getCoinName() {
        return coinName;
    }

    public void setCoinName(String coinName) {
        this.coinName = coinName;
    }
}

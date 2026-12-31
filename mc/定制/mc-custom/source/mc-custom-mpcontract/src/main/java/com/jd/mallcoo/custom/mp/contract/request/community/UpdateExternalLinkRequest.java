package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.dto.community.ShopInfoDto;
import io.swagger.annotations.ApiModelProperty;

public class UpdateExternalLinkRequest extends BaseMallIDRequest {
    /**
     * ID
     */
    @ApiModelProperty(value = "Id", name = "Id")
    @JsonProperty("ID")
    private Long id;
    /**
     * 类型
     * 1:商户跳转链接
     * 2:公共跳转链接
     */
    @JsonProperty(value = "Type")
    private int type;

    /**
     * 缩略图
     */
    @JsonProperty("Thumbnail")
    private String thumbnail;

    /**
     * 商户信息
     */
    @JsonProperty(value = "ShopInfo")
    private ShopInfoDto shopInfo;

    /**
     * url
     */
    @JsonProperty(value = "Url")
    private String url;
    /**
     * 标题
     */
    @JsonProperty(value = "Title")
    private String title;
    /**
     * 选择链接组件的ID
     */
    @JsonProperty(value = "SystemId")
    private String systemId;
    /**
     * 权重
     */
    @JsonProperty(value = "Rank")
    private  long rank;

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getThumbnail() {
        return thumbnail;
    }

    public void setThumbnail(String thumbnail) {
        this.thumbnail = thumbnail;
    }

    public ShopInfoDto getShopInfo() {
        return shopInfo;
    }

    public void setShopInfo(ShopInfoDto shopInfo) {
        this.shopInfo = shopInfo;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getSystemId() {
        return systemId;
    }

    public void setSystemId(String systemId) {
        this.systemId = systemId;
    }

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}

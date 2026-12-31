package com.jd.mallcoo.custom.pojo.mongo.custom.wuyue;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 渝北吾悦小程序潮物配置
 */
@Document(collection = "WYBestTrading")
public class WYBestTrading extends BaseMallIdEntity {

    /**
     * 列表图片
     */
    @Field(value = "Image")
    private String image;

    /**
     * 标题
     */
    @Field(value = "Title")
    private String title ;

    /**
     * 价格
     * */
    @Field(value = "Price")
    private Double price;

    /**
     * 详情图片
     * */
    @Field(value = "DetailImage")
    private String detailImage;

    /**
     * 交易地址
     * */
    @Field(value = "Address")
    private String address;

    /**
     * 潮物详情
     */
    @Field(value = "Detail")
    private String detail;

    /*权重*/
    @Field(value = "Rank")
    private int rank;

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Double getPrice() {
        return price;
    }

    public void setPrice(Double price) {
        this.price = price;
    }

    public String getDetailImage() {
        return detailImage;
    }

    public void setDetailImage(String detailImage) {
        this.detailImage = detailImage;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getDetail() {
        return detail;
    }

    public void setDetail(String detail) {
        this.detail = detail;
    }

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }
}

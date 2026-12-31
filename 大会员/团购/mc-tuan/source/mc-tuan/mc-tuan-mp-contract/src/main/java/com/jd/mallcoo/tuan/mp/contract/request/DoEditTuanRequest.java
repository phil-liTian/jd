package com.jd.mallcoo.tuan.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.jd.mallcoo.tuan.mp.contract.response.GoodsInfoDto;
import com.jd.mallcoo.tuan.mp.contract.response.TuanDetailDto;
import com.jd.mallcoo.tuan.mp.contract.response.TuanOfferDto;
import lombok.Data;

import java.util.List;

@Data
public class DoEditTuanRequest {

    String formData;
    String couponData;

    @JsonIgnore
    private TuanOfferDto tuanOffer;
    @JsonIgnore
    private TuanDetailDto tuanDetail;
    @JsonIgnore
    private List<GoodsInfoDto> goodsInfos;

    private String bigImageWH;
    private String smallImageWH;
    private String shareImageWH;
    private String hShareImageWH;
    private int initVersion;
    private long mallID;
}

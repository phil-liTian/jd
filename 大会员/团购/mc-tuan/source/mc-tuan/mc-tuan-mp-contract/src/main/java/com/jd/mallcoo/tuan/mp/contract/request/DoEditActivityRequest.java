package com.jd.mallcoo.tuan.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.jd.mallcoo.tuan.mp.contract.model.TuanGoodsStateSubmitModel;
import com.jd.mallcoo.tuan.mp.contract.response.TuanActivityDto;
import lombok.Data;

import java.util.List;

@Data
public class DoEditActivityRequest {

    private String formData;

    private String tuanData;

    @JsonIgnore
    private TuanActivityDto activity;
    @JsonIgnore
    private List<TuanGoodsStateSubmitModel> tuanGoodsStateSubmitModels;
    private int initVersion;
}

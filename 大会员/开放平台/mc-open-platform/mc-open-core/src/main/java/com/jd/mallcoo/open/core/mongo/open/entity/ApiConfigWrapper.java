package com.jd.mallcoo.open.core.mongo.open.entity;

import com.jd.mallcoo.open.contract.openapi.pojo.ApiParamSim;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiCode;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiConfig;

import java.util.List;

public class ApiConfigWrapper {

    // 接口配置基础参数
    private ApiConfig apiConfig;

    // 请求参数
    private List<ApiParamSim> reqApiParamList;

    // 返回参数
    private List<ApiParamSim> respApiParamList;

    // 返回码
    private List<ApiCode> returnCodeList;

    public ApiConfig getApiConfig() {
        return apiConfig;
    }

    public void setApiConfig(ApiConfig apiConfig) {
        this.apiConfig = apiConfig;
    }

    public List<ApiParamSim> getReqApiParamList() {
        return reqApiParamList;
    }

    public void setReqApiParamList(List<ApiParamSim> reqApiParamList) {
        this.reqApiParamList = reqApiParamList;
    }

    public List<ApiParamSim> getRespApiParamList() {
        return respApiParamList;
    }

    public void setRespApiParamList(List<ApiParamSim> respApiParamList) {
        this.respApiParamList = respApiParamList;
    }

    public List<ApiCode> getReturnCodeList() {
        return returnCodeList;
    }

    public void setReturnCodeList(List<ApiCode> returnCodeList) {
        this.returnCodeList = returnCodeList;
    }
}

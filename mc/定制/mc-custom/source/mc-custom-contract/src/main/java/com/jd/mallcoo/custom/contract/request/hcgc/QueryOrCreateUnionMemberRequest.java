package com.jd.mallcoo.custom.contract.request.hcgc;

import com.alibaba.fastjson.annotation.JSONField;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

public class QueryOrCreateUnionMemberRequest extends BaseMallIDRequest {
    /**
     * 令牌信息
     */
    @JsonProperty("Tokn_Inf_ID")
    private String Tokn_Inf_ID;

    /**
     * 合作方会员编号(第三方会员编号)
     */
    @JsonProperty("Prtn_Mbsh_ID")
    private String Prtn_Mbsh_ID;

    /**
     * 合作方渠道编号
     */
    @JsonProperty("Prtn_Chnl_ID")
    private String Prtn_Chnl_ID;

    /**
     * 登录编号
     */
    @JsonProperty("LgnID")
    private String LgnID;

    /**
     * 登录类型代码 DL001 手机号
     */
    @JsonProperty("Land_TpCd")
    private String Land_TpCd;

    public String getTokn_Inf_ID() {
        return Tokn_Inf_ID;
    }

    public void setTokn_Inf_ID(String tokn_Inf_ID) {
        Tokn_Inf_ID = tokn_Inf_ID;
    }

    public String getPrtn_Mbsh_ID() {
        return Prtn_Mbsh_ID;
    }

    public void setPrtn_Mbsh_ID(String prtn_Mbsh_ID) {
        Prtn_Mbsh_ID = prtn_Mbsh_ID;
    }

    public String getPrtn_Chnl_ID() {
        return Prtn_Chnl_ID;
    }

    public void setPrtn_Chnl_ID(String prtn_Chnl_ID) {
        Prtn_Chnl_ID = prtn_Chnl_ID;
    }

    public String getLgnID() {
        return LgnID;
    }

    public void setLgnID(String lgnID) {
        LgnID = lgnID;
    }

    public String getLand_TpCd() {
        return Land_TpCd;
    }

    public void setLand_TpCd(String land_TpCd) {
        Land_TpCd = land_TpCd;
    }
}

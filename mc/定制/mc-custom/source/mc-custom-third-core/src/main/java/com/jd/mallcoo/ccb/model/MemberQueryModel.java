package com.jd.mallcoo.ccb.model;

import com.alibaba.fastjson.annotation.JSONField;
import com.fasterxml.jackson.annotation.JsonProperty;

public class MemberQueryModel {
    /**
     * 令牌信息
     */
    @JsonProperty("Tokn_Inf_ID")
    private String Tokn_Inf_ID;

    /**
     * 客户识别方式代码
     */
    @JsonProperty("Cst_Id_MtdCd")
    private String Cst_Id_MtdCd;

    /**
     * 合作方会员编号(第三方会员编号)
     */
    @JsonProperty("Prtn_Mbsh_ID")
    private String Prtn_Mbsh_ID;

    /**
     * 识别区
     */
    @JsonProperty("TFT_ID")
    private TFT_IDModel TFT_ID;

    public static class TFT_IDModel{

        /**
         * 登录编号
         */
        @JsonProperty("LgnID")
        private String LgnID;

        /**
         *  登录类型代码 DL001 手机号
         */
        @JsonProperty("Land_TpCd")
        private String Land_TpCd;

        /**
         * 合作方渠道编号
         */
        @JsonProperty("Prtn_Chnl_ID")
        private String Prtn_Chnl_ID;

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

        public String getPrtn_Chnl_ID() {
            return Prtn_Chnl_ID;
        }

        public void setPrtn_Chnl_ID(String prtn_Chnl_ID) {
            Prtn_Chnl_ID = prtn_Chnl_ID;
        }
    }

    public String getTokn_Inf_ID() {
        return Tokn_Inf_ID;
    }

    public void setTokn_Inf_ID(String tokn_Inf_ID) {
        Tokn_Inf_ID = tokn_Inf_ID;
    }

    public String getCst_Id_MtdCd() {
        return Cst_Id_MtdCd;
    }

    public void setCst_Id_MtdCd(String cst_Id_MtdCd) {
        Cst_Id_MtdCd = cst_Id_MtdCd;
    }

    public String getPrtn_Mbsh_ID() {
        return Prtn_Mbsh_ID;
    }

    public void setPrtn_Mbsh_ID(String prtn_Mbsh_ID) {
        Prtn_Mbsh_ID = prtn_Mbsh_ID;
    }

    public TFT_IDModel getTFT_ID() {
        return TFT_ID;
    }

    public void setTFT_ID(TFT_IDModel TFT_ID) {
        this.TFT_ID = TFT_ID;
    }
}

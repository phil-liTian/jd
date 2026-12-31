package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/3 13:45
 * @desc : 文件描述
 */
public class ModifyVipBonusBatchResponse {
    @JsonProperty("ReturnList")
    private List<ModifyVipBonusBatchReturn> ReturnList;

    public  static  class  ModifyVipBonusBatchReturn{
        @JsonProperty("RefID")
        private String refID;
        @JsonProperty("Code")
        private Integer code;
        @JsonProperty("Msg")
        private String msg;
        @JsonProperty("MallID")
        private long mallID;

        public String getRefID() {
            return refID;
        }

        public void setRefID(String refID) {
            this.refID = refID;
        }

        public Integer getCode() {
            return code;
        }

        public void setCode(Integer code) {
            this.code = code;
        }

        public String getMsg() {
            return msg;
        }

        public void setMsg(String msg) {
            this.msg = msg;
        }

        public long getMallID() {
            return mallID;
        }

        public void setMallID(long mallID) {
            this.mallID = mallID;
        }
    }

    public List<ModifyVipBonusBatchReturn> getReturnList() {
        return ReturnList;
    }

    public void setReturnList(List<ModifyVipBonusBatchReturn> returnList) {
        ReturnList = returnList;
    }
}

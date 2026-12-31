package com.jd.mallcoo.custom.contract.dto.bfc;

import java.util.List;

public class Identity_checkResponse {
    private Identity_checkBody body;
    private Integer code;
    private String message;
    private Boolean succeed;

    public Identity_checkBody getBody() {
        return body;
    }

    public void setBody(Identity_checkBody body) {
        this.body = body;
    }

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public Boolean getSucceed() {
        return succeed;
    }

    public void setSucceed(Boolean succeed) {
        this.succeed = succeed;
    }
    public class  Identity_checkBody{
        private List<Integer> indentity;

        public List<Integer> getIndentity() {
            return indentity;
        }

        public void setIndentity(List<Integer> indentity) {
            this.indentity = indentity;
        }

        public Boolean isEMember(){
            if(indentity!=null){
                return indentity.contains(2);
            }
            return  false;
        }
    }
}

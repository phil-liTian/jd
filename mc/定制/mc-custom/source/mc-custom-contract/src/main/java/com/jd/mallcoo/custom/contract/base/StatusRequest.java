package com.jd.mallcoo.custom.contract.base;


    public class StatusRequest extends IdRequest {
        private Integer status;

        public Integer getStatus() {
            return status;
        }

        public void setStatus(Integer status) {
            this.status = status;
        }

        @Override
        public String validate() {
            return super.validate();
        }
    }


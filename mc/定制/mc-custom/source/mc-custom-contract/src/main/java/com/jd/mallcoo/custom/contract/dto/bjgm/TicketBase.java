package com.jd.mallcoo.custom.contract.dto.bjgm;

public class TicketBase<T> {
    public header Header;
    public Boolean success;
    public T Data;

    public static class header {
        private String errcode;
        private String errmsg;
        private String exbox;
        private Long count;

        public String getErrcode() {
            return errcode;
        }

        public void setErrcode(String errcode) {
            this.errcode = errcode;
        }

        public String getErrmsg() {
            return errmsg;
        }

        public void setErrmsg(String errmsg) {
            this.errmsg = errmsg;
        }

        public String getExbox() {
            return exbox;
        }

        public void setExbox(String exbox) {
            this.exbox = exbox;
        }

        public Long getCount() {
            return count;
        }

        public void setCount(Long count) {
            this.count = count;
        }
    }
}

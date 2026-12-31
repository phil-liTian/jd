package com.jd.mallcoo.ccb.model;

public class MemberCreateOrQueryResult {
    private HeadResult Head;

    private CreateResult Data;

    public static  class HeadResult{
        /**
         * 00 成功
         */
        private String SYS_TX_STATUS;

        /**
         * 错误信息
         */
        private String Txn_Rsp_Inf;

        public String getSYS_TX_STATUS() {
            return SYS_TX_STATUS;
        }

        public void setSYS_TX_STATUS(String SYS_TX_STATUS) {
            this.SYS_TX_STATUS = SYS_TX_STATUS;
        }

        public String getTxn_Rsp_Inf() {
            return Txn_Rsp_Inf;
        }

        public void setTxn_Rsp_Inf(String txn_Rsp_Inf) {
            Txn_Rsp_Inf = txn_Rsp_Inf;
        }
    }

    public  static class  CreateResult{
        /**
         * 联合会员ID
         */
        private String SvAr_ID;

        public String getSvAr_ID() {
            return SvAr_ID;
        }

        public void setSvAr_ID(String svAr_ID) {
            SvAr_ID = svAr_ID;
        }
    }

    public HeadResult getHead() {
        return Head;
    }

    public void setHead(HeadResult head) {
        Head = head;
    }

    public CreateResult getData() {
        return Data;
    }

    public void setData(CreateResult data) {
        Data = data;
    }
}

package com.jd.mallcoo.custom.mp.contract.request.yidigang;

public class AddCardRequest {
    private String userinfoId;
    private String operatorId;
    private String operatorLogin;
    private String startDt;
    private String endDt;

    public String getUserinfoId() {
        return userinfoId;
    }

    public void setUserinfoId(String userinfoId) {
        this.userinfoId = userinfoId;
    }

    public String getOperatorId() {
        return operatorId;
    }

    public void setOperatorId(String operatorId) {
        this.operatorId = operatorId;
    }

    public String getOperatorLogin() {
        return operatorLogin;
    }

    public void setOperatorLogin(String operatorLogin) {
        this.operatorLogin = operatorLogin;
    }

    public String getStartDt() {
        return startDt;
    }

    public void setStartDt(String startDt) {
        this.startDt = startDt;
    }

    public String getEndDt() {
        return endDt;
    }

    public void setEndDt(String endDt) {
        this.endDt = endDt;
    }

    public static  class  AddCardResponse extends TJDResponse{
        private String cardId;

        public String getCardId() {
            return cardId;
        }

        public void setCardId(String cardId) {
            this.cardId = cardId;
        }
    }

    public static  class  UpdateCardRequest{
        private String cardId;
        private String operatorId;
        private String operatorLogin;
        private String enableState;
        private String endDt;

        public String getCardId() {
            return cardId;
        }

        public void setCardId(String cardId) {
            this.cardId = cardId;
        }

        public String getOperatorId() {
            return operatorId;
        }

        public void setOperatorId(String operatorId) {
            this.operatorId = operatorId;
        }

        public String getOperatorLogin() {
            return operatorLogin;
        }

        public void setOperatorLogin(String operatorLogin) {
            this.operatorLogin = operatorLogin;
        }

        public String getEnableState() {
            return enableState;
        }

        public void setEnableState(String enableState) {
            this.enableState = enableState;
        }

        public String getEndDt() {
            return endDt;
        }

        public void setEndDt(String endDt) {
            this.endDt = endDt;
        }
    }
    public static  class  DeleteCardRequest{

        private String cardId;
        private String operatorId;
        private String operatorLogin;

        public String getCardId() {
            return cardId;
        }

        public void setCardId(String cardId) {
            this.cardId = cardId;
        }

        public String getOperatorId() {
            return operatorId;
        }

        public void setOperatorId(String operatorId) {
            this.operatorId = operatorId;
        }

        public String getOperatorLogin() {
            return operatorLogin;
        }

        public void setOperatorLogin(String operatorLogin) {
            this.operatorLogin = operatorLogin;
        }
    }
}

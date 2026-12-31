package com.jd.mallcoo.custom.contract.dto.zhonghai;

/**
 * @author liuxiaoqing45
 * @date 2024-10-22
 */
public class MemberUnionLoginRes {

    /**
     * 0：表示成功；
     *
     * 3：表示失败，具体失败原因参见msg字段；
     *
     * 其他：参见4.1 公共返回码
     */
    private String code;
    /**
     * 错误信息
     */
    private String msg;

    public String getData() {
        return data;
    }

    public void setData(String data) {
        this.data = data;
    }

    /**
     * 详细信息
     */
    private  String data;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }



    public static  class  MemberUnionLoginInfo{
        /**
         * 会员ID
         */
        private String customerId;
        /**
         * 后台用户ID
         */
        private String userId;
        /**
         * 机构ID
         */
        private  String orgId;
        /**
         * 会员登录token
         */
        private  String authToken;
        /**
         *
         * Token有效时间
         */
        private String expire;

        public String getCustomerId() {
            return customerId;
        }

        public void setCustomerId(String customerId) {
            this.customerId = customerId;
        }

        public String getUserId() {
            return userId;
        }

        public void setUserId(String userId) {
            this.userId = userId;
        }

        public String getOrgId() {
            return orgId;
        }

        public void setOrgId(String orgId) {
            this.orgId = orgId;
        }

        public String getAuthToken() {
            return authToken;
        }

        public void setAuthToken(String authToken) {
            this.authToken = authToken;
        }

        public String getExpire() {
            return expire;
        }

        public void setExpire(String expire) {
            this.expire = expire;
        }
    }
}

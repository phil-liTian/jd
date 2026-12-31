package com.jd.mallcoo.custom.common.enums;

/**
 * @Autor： ygm
 * @date： 2022/1/11
 * @description：吾悦月租车相关枚举
 */
public class WuYueEnum {

    /**
     * 支付状态枚举类
     */
    public enum WYPayStatusEnum{
        PAYING(0,"支付中"),
        PAY_SUCC(1,"支付成功"),
        PAY_FAIL(2,"支付失败"),
        CANCEL(3,"主动取消"),
        INVALID(4,"自动失效");

        private int type;
        private String value;

        public String getValue() {
            return this.value;
        }
        public int getType() {
            return type;
        }

        private WYPayStatusEnum(int type, String value) {
            this.type = type;
            this.value = value;
        }

        public static String getValue(int code) {
            WYPayStatusEnum[] prints = WYPayStatusEnum.values();
            for (WYPayStatusEnum or : prints) {
                if (or.getType() == code) {
                    return or.getValue();
                }
            }
            return null;
        }
    }

    /**
     * 推送状态
     */
    public enum WYPushStatusEnum{
        PUSH_SUCC(0,"推送成功"),
        PUSH_FAIL(1,"推送失败");

        private int type;
        private String value;

        public String getValue() {
            return this.value;
        }
        public int getType() {
            return type;
        }

        private WYPushStatusEnum(int type, String value) {
            this.type = type;
            this.value = value;
        }

        public static String getValue(int code) {
            WYPushStatusEnum[] prints = WYPushStatusEnum.values();
            for (WYPushStatusEnum or : prints) {
                if (or.getType() == code) {
                    return or.getValue();
                }
            }
            return null;
        }
    }

    /**
     * 申请单类型
     */
    public enum WYApplicationFormTypeEnum{
        RENEW(0,"续费"),
        NEW_APPLY(1,"新申请");

        private int type;
        private String value;

        public String getValue() {
            return this.value;
        }
        public int getType() {
            return type;
        }

        private WYApplicationFormTypeEnum(int type, String value) {
            this.type = type;
            this.value = value;
        }

        public static String getValue(int code) {
            WYApplicationFormTypeEnum[] prints = WYApplicationFormTypeEnum.values();
            for (WYApplicationFormTypeEnum or : prints) {
                if (or.getType() == code) {
                    return or.getValue();
                }
            }
            return null;
        }
    }

    /**
     * 车主类型
     */
    public enum WYCarOwnerTypeEnum{
        COMPANY_STAFF(1,"新城员工"),
        COMMUNITY_OWNER(2,"小区业主"),
        GOLDEN_STREET_OWNER(3,"金街业主"),
        TOWER_OWNER(4,"塔楼业主"),
        GOLDEN_STREET_TENANT(5,"塔楼租户"),
        LARGE_MERCHANT_TENANT(6,"大商业租户"),
        GOLDEN_TENANT_INCLUDE_CLERKS(7,"金街租户（含店员）"),
        LARGE_MERCHANT_CLERK(8,"大商业店员"),
        SURROUNDING_TENANTS(9,"周边租户年卡用户");

        private int type;
        private String value;

        public String getValue() {
            return this.value;
        }
        public int getType() {
            return type;
        }

        private WYCarOwnerTypeEnum(int type, String value) {
            this.type = type;
            this.value = value;
        }

        public static String getValue(int code) {
            WYCarOwnerTypeEnum[] prints = WYCarOwnerTypeEnum.values();
            for (WYCarOwnerTypeEnum or : prints) {
                if (or.getType() == code) {
                    return or.getValue();
                }
            }
            return null;
        }
    }

    /**
     * 审核状态
     */
    public enum WYExamineStatusEnum{
        STORAGE(-1,"暂存"),
        EXAMINING(0,"审核中"),
        CANCEL(1,"已撤销"),
        REJECT(2,"驳回"),
        EXAMINE_SUCC(3,"审核通过");

        private int type;
        private String value;

        public String getValue() {
            return this.value;
        }
        public int getType() {
            return type;
        }

        private WYExamineStatusEnum(int type, String value) {
            this.type = type;
            this.value = value;
        }

        public static String getValue(int code) {
            WYExamineStatusEnum[] prints = WYExamineStatusEnum.values();
            for (WYExamineStatusEnum or : prints) {
                if (or.getType() == code) {
                    return or.getValue();
                }
            }
            return null;
        }
    }

    /**
     * 申请单状态
     */
    public enum WYFormStatusEnum{
        STORAGE(-1,"暂存"),
        EXAMINING(0,"审核中"),
        CANCEL(1,"主动取消"),
        REJECT(2,"驳回"),
        CAN_PAY(3,"可缴费"),
        PAY_SUCC(4,"缴费成功"),
        PAYSUCC_NOPUSH(5,"缴费成功 推送失败"),
        AUTO_FAIL(6,"自动失效");

        private int type;
        private String value;

        public String getValue() {
            return this.value;
        }
        public int getType() {
            return type;
        }

        private WYFormStatusEnum(int type, String value) {
            this.type = type;
            this.value = value;
        }

        public static String getValue(int code) {
            WYFormStatusEnum[] prints = WYFormStatusEnum.values();
            for (WYFormStatusEnum or : prints) {
                if (or.getType() == code) {
                    return or.getValue();
                }
            }
            return null;
        }
    }

    /**
     * 车绑定状态
     */
    public enum WYCarBindStatusEnum{
        BINDER(0,"已绑定"),
        NO_BIND(1,"已解绑");

        private int type;
        private String value;

        public String getValue() {
            return this.value;
        }
        public int getType() {
            return type;
        }

        private WYCarBindStatusEnum(int type, String value) {
            this.type = type;
            this.value = value;
        }

        public static String getValue(int code) {
            WYCarBindStatusEnum[] prints = WYCarBindStatusEnum.values();
            for (WYCarBindStatusEnum or : prints) {
                if (or.getType() == code) {
                    return or.getValue();
                }
            }
            return null;
        }
    }

    /**
     * 月租车生效方式
     */
    public enum WYEffectiveMode{
        CURR_MONTH(0,"当月生效"),
        NEXT_MONTH(1,"次月生效"),
        PRO_MONTH(2,"按月续上"),
        TO_DAY(3,"当日生效"),
        NEXT_DAY(4,"次日生效");

        private int type;
        private String value;

        public String getValue() {
            return this.value;
        }
        public int getType() {
            return type;
        }

        private WYEffectiveMode(int type, String value) {
            this.type = type;
            this.value = value;
        }

        public static String getValue(int code) {
            WYCarBindStatusEnum[] prints = WYCarBindStatusEnum.values();
            for (WYCarBindStatusEnum or : prints) {
                if (or.getType() == code) {
                    return or.getValue();
                }
            }
            return null;
        }
    }


}

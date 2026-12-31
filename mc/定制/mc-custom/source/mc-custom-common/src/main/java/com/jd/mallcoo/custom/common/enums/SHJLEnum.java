package com.jd.mallcoo.custom.common.enums;

/**
 * @Autor： ygm
 * @date： 2022/2/22
 * @description：商户激励相关枚举
 */
public class SHJLEnum {

    /**
     * 任务名称枚举类
     */
    public enum SHJLTaskNameEnum{
        REGISTER_OPENCARD(1,"注册开卡"),
        CONSUMPTION_POINTS(2,"消费积分"),
        ONLINE_RETAILERS(3,"电商");

        private int type;
        private String value;

        public String getValue() {
            return this.value;
        }
        public int getType() {
            return type;
        }

        private SHJLTaskNameEnum(int type, String value) {
            this.type = type;
            this.value = value;
        }

        public static String getValue(int code) {
            SHJLTaskNameEnum[] prints = SHJLTaskNameEnum.values();
            for (SHJLTaskNameEnum or : prints) {
                if (or.getType() == code) {
                    return or.getValue();
                }
            }
            return null;
        }
    }

    /**
     * 奖励条件枚举类
     */
    public enum SHJLReWardTermEnum{
        FINISH_REGI(1,"引导用户完成注册"),
        FINISH_OPENCARD(2,"引导用户完成会员卡开通"),
        FINISH_CONSUMPTION_POINTS(3,"完成消费积分上传"),
        FINISH_SELLED(4,"商品销售完成");

        private int type;
        private String value;

        public String getValue() {
            return this.value;
        }
        public int getType() {
            return type;
        }


        private SHJLReWardTermEnum(int type, String value) {
            this.type = type;
            this.value = value;
        }

        public static String getValue(int code) {
            SHJLReWardTermEnum[] prints = SHJLReWardTermEnum.values();
            for (SHJLReWardTermEnum or : prints) {
                if (or.getType() == code) {
                    return or.getValue();
                }
            }
            return null;
        }
    }

    /**
     * 奖励方式枚举类
     */
    public enum SHJLReWardWayEnum{
        SALES_SHARE(1,"销售分成"),
        FIXED_AMOUNT_REWARD(2,"固定金额奖励");

        private int type;
        private String value;

        public String getValue() {
            return this.value;
        }
        public int getType() {
            return type;
        }


        private SHJLReWardWayEnum(int type, String value) {
            this.type = type;
            this.value = value;
        }

        public static String getValue(int code) {
            SHJLReWardWayEnum[] prints = SHJLReWardWayEnum.values();
            for (SHJLReWardWayEnum or : prints) {
                if (or.getType() == code) {
                    return or.getValue();
                }
            }
            return null;
        }
    }

    /**
     * 电商任务预算
     */
    public enum SHJLOnlineRetailersBudgetEnum{
        NO_LIMIT(1,"无预算上限"),
        LIMITED(2,"预算上限");

        private int type;
        private String value;

        public String getValue() {
            return this.value;
        }
        public int getType() {
            return type;
        }


        private SHJLOnlineRetailersBudgetEnum(int type, String value) {
            this.type = type;
            this.value = value;
        }

        public static String getValue(int code) {
            SHJLOnlineRetailersBudgetEnum[] prints = SHJLOnlineRetailersBudgetEnum.values();
            for (SHJLOnlineRetailersBudgetEnum or : prints) {
                if (or.getType() == code) {
                    return or.getValue();
                }
            }
            return null;
        }
    }

    /**
     * 任务状态枚举类
     */
    public enum SHJLTaskStatusEnum{
        NO_START(0,"未开始"),
        BEING(1,"进行中"),
        FINISH(2,"已结束");

        private int type;
        private String value;

        public String getValue() {
            return this.value;
        }
        public int getType() {
            return type;
        }


        private SHJLTaskStatusEnum(int type, String value) {
            this.type = type;
            this.value = value;
        }

        public static String getValue(int code) {
            SHJLTaskStatusEnum[] prints = SHJLTaskStatusEnum.values();
            for (SHJLTaskStatusEnum or : prints) {
                if (or.getType() == code) {
                    return or.getValue();
                }
            }
            return null;
        }
    }

    /**
     * 任务审核状态枚举类
     */
    public enum SHJLTaskExamineStatusEnum{
        EXAMINING(2,"审核中"),
        EXAMINED(1,"已审核"),
        TO_BE_EXAMINE(0,"待审核");

        private int type;
        private String value;

        public String getValue() {
            return this.value;
        }
        public int getType() {
            return type;
        }


        private SHJLTaskExamineStatusEnum(int type, String value) {
            this.type = type;
            this.value = value;
        }

        public static String getValue(int code) {
            SHJLTaskExamineStatusEnum[] prints = SHJLTaskExamineStatusEnum.values();
            for (SHJLTaskExamineStatusEnum or : prints) {
                if (or.getType() == code) {
                    return or.getValue();
                }
            }
            return null;
        }
    }

    /**
     * 任务审批结果枚举类
     */
    public enum SHJLTaskexamineResultEnum{
        REJECT(1,"驳回"),
        PASSED(2,"审核通过");

        private int type;
        private String value;

        public String getValue() {
            return this.value;
        }
        public int getType() {
            return type;
        }


        private SHJLTaskexamineResultEnum(int type, String value) {
            this.type = type;
            this.value = value;
        }

        public static String getValue(int code) {
            SHJLTaskexamineResultEnum[] prints = SHJLTaskexamineResultEnum.values();
            for (SHJLTaskexamineResultEnum or : prints) {
                if (or.getType() == code) {
                    return or.getValue();
                }
            }
            return null;
        }
    }

    /**
     * 任务结算状态枚举类
     */
    public enum SHJLTaskSettlementStatusEnum{
        SETTLEMENTED(1,"已结算"),
        TO_BE_SETTLEMENT(0,"待结算");

        private int type;
        private String value;

        public String getValue() {
            return this.value;
        }
        public int getType() {
            return type;
        }


        private SHJLTaskSettlementStatusEnum(int type, String value) {
            this.type = type;
            this.value = value;
        }

        public static String getValue(int code) {
            SHJLTaskSettlementStatusEnum[] prints = SHJLTaskSettlementStatusEnum.values();
            for (SHJLTaskSettlementStatusEnum or : prints) {
                if (or.getType() == code) {
                    return or.getValue();
                }
            }
            return null;
        }
    }

    /**
     * 用户状态枚举类
     */
    public enum SHJLUserStatusEnum{
        /**
         * 信息不完整
         */
        NOINFO(-1,"信息不完整"),
        NORMAL(0,"正常"),
        FROZEN(1,"冻结");

        private int type;
        private String value;

        public String getValue() {
            return this.value;
        }
        public int getType() {
            return type;
        }


        private SHJLUserStatusEnum(int type, String value) {
            this.type = type;
            this.value = value;
        }

        public static String getValue(int code) {
            SHJLUserStatusEnum[] prints = SHJLUserStatusEnum.values();
            for (SHJLUserStatusEnum or : prints) {
                if (or.getType() == code) {
                    return or.getValue();
                }
            }
            return null;
        }
    }

    /**
     * 用户角色枚举类
     */
    public enum SHJLUserRoleEnum{
        CLERK(1,"店员"),
        SHOPOWNER(2,"店长"),
        DISTRIBUTOR(3,"分销员");

        private int type;
        private String value;

        public String getValue() {
            return this.value;
        }
        public int getType() {
            return type;
        }


        private SHJLUserRoleEnum(int type, String value) {
            this.type = type;
            this.value = value;
        }

        public static String getValue(int code) {
            SHJLUserRoleEnum[] prints = SHJLUserRoleEnum.values();
            for (SHJLUserRoleEnum or : prints) {
                if (or.getType() == code) {
                    return or.getValue();
                }
            }
            return null;
        }
    }

    /**
     * 任务启动状态枚举类
     */
    public enum SHJLTaskEnableStatusEnum{
        NORMAL(0,"正常"),
        FINISHED(1,"已结束"),
        FROZEN(2,"冻结");

        private int type;
        private String value;

        public String getValue() {
            return this.value;
        }
        public int getType() {
            return type;
        }


        private SHJLTaskEnableStatusEnum(int type, String value) {
            this.type = type;
            this.value = value;
        }

        public static String getValue(int code) {
            SHJLTaskEnableStatusEnum[] prints = SHJLTaskEnableStatusEnum.values();
            for (SHJLTaskEnableStatusEnum or : prints) {
                if (or.getType() == code) {
                    return or.getValue();
                }
            }
            return null;
        }
    }

}

package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 任务形式
 */
public enum TaskFormEnum implements CommonEnum {

    /**
     * 无意义数据
     */
    None(0,"无意义数据"),
    UpgradeMembership(1,"升级联名会员"),
    Invite(2,"邀请"),
    Walking(3,"步行"),
    BindEnergyPlate(4,"绑定新能源车牌"),
    EnergyPayment(5,"新能源车缴费"),
    TimedReading(6,"计时阅读"),
    EventEntry(7,"参与活动"),
    PhotoUpload(8,"拍照上传"),
    ScanCheckIn(9,"扫码打卡"),
    GreenConsumption(10,"绿色消费"),
    SignIn(11,"签到"),
    BringCup(12,"自带杯"),
    Recycling(13,"循环使用"),
    EXCHANGE(14,"兑换"),
    BeInvite(15,"助力"),
    ReturnGreenConsumption(16,"绿色消费退款"),
    CustomerServiceModifyEnergy(17,"客服调整"),
    EnergyReward(18,"绿能奖励"),

    ;

    private final int code;
    private final String desc;

    TaskFormEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }

    public static String getDesc(int code) {
        TaskFormEnum[] prints = TaskFormEnum.values();
        for (TaskFormEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }


    public static TaskFormEnum getEnum(int code) {
        TaskFormEnum[] o = TaskFormEnum.values();
        for (TaskFormEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }
}

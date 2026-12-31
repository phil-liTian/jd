package com.jd.mallcoo.crm.openapi.contract;

/**
 * 清零通知request
 */
public class BonusClearInformLogRequest {
    /**
     * 手机号码
     */
    public String mobile;

    /**
     * 会员卡号
     */
    public String mallCardNo;

    /**
     * 当前积分
     */

    public int curScore;

    /**
     * 变动积分
     */

    public int changeScore;

    /**
     * 变动时间
     */

    public String changeTime;

    /**
     * 积分事件
     */

    public int scoreEvent;


    /**
     * 消息发送时间
     */

    public String sendTime;


    /**
     * 变更备注
     */

    public String changeRemark;
}

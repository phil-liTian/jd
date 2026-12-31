package com.jd.mallcoo.custom.contract.base.mq;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;
import com.jdd.mallcoo.user.login.BaseRequest;

import java.time.LocalDateTime;

public class MQBonusChangeModel extends BaseRequest implements ICustomValidate {
    /**
     * 事件ID
     */
    public String EventID ;
    /**
     * 商场ID
     */
    public Long MallID ;
    /**
     * 用户ID
     */
    public Long UserID ;
    /**
     * 会员卡号
     */
    public String CardNo ;
    /**
     * 变更积分
     */
    public Double GetBonus ;
    /**
     * 变更后积分
     */
    public Double AfterBonus ;
    /**
     * 积分动作
     */
    public Integer BonusAction ;
    /**
     * 业务单号
     */
    public String RefID ;
    /**
     * 积分变更备注
     */
    public String Desc ;
    /**
     * 积分变动时间
     */
    public String CreateTime ;

    /**
     * 商户ID
     */
    public Long ShopID;

    public LocalDateTime TimeCreateTime() {
        return DateTimeUtil.getLocalDateTimeFromStr(CreateTime.replace("T", " ").replace("+08:00", "").replaceFirst("\\.\\d+",""), "");
    }

    @Override
    public String validate() {
        return null;
    }
}
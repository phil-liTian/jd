package com.jd.mallcoo.custom.contract.base.mq;

import com.jd.mallcoo.custom.contract.base.ICustomValidate;

public class MQUserLoginOffRequest implements ICustomValidate {

    /**
     * 项目ID
     */
    public long ProjectType ;

    /**
     * 商场ID
     */
    public long MallID ;

    /**
     * 用户ID
     */
    public long UserID ;
    /**
     * 手机号
     */
    public String Mobile ;
    /**
     * 注销类型
     */
    public Integer LoginOffType ;

    /**
     * 注销方式
     */
    public Integer LoginOffWays ;

    /**
     * 备注
      */
    public String Remarks ;

    /**
     * 注销时间
     */
    public String CreateTime ;

    /**
     * 会员ID
     */
    public long MallCardID ;

    /**
     * 会员卡上外部ID
     */
    public String MallCardRefID ;

    /**
     * 会员卡卡号
     */
    public String MallCardNo ;

    @Override
    public String validate() {
        return null;
    }
}

package com.jd.mallcoo.custom.contract.base.mq;

import com.jd.mallcoo.custom.contract.base.ICustomValidate;

public class MQUserLogin implements ICustomValidate {
    /// <summary>
    ///用户ID
    /// </summary>
    public Long UserID ;
    /// <summary>
    /// 项目类型
    /// </summary>
    public Long ProjectType ;
    /// <summary>
    ///// 商场id
    ///// </summary>
    public Long MallID ;
    /// <summary>
    ///手机（登录账号）
    /// </summary>
    public String Mobile ;
    /// <summary>
    /// Token
    /// </summary>
    public String Token ;
    /// <summary>
    /// 登录方式
    /// </summary>
    public Integer LoginWay ;
    /// <summary>
    /// 登录时间
    /// </summary>
    public String LoginTime ;

    @Override
    public String validate() {
        return null;
    }
}

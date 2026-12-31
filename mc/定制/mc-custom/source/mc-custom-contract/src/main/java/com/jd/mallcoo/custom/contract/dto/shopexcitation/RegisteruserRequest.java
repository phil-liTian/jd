package com.jd.mallcoo.custom.contract.dto.shopexcitation;

import java.time.LocalDateTime;

public class RegisteruserRequest {
    /// <summary>
    ///自增主键-用户ID
    /// </summary>
    public Long ID;
    /// <summary>
    /// 项目类型
    /// </summary>
    public Long ProjectType;
    /// <summary>
    ///// 商场id
    ///// </summary>
    public Long MallID;
    /// <summary>
    ///手机（登录账号）
    /// </summary>
    public String Mobile;
    /// <summary>
    /// 昵称
    /// </summary>
    public String NickName;

    /// <summary>
    /// 头像
    /// </summary>
    public String Avatar;
    /// <summary>
    /// 手机认证状态
    /// </summary>
    public Integer MobileVerStatus;
    /// <summary>
    /// 项目版来源UID
    /// </summary>
    public long PPUID;
    /// <summary>
    /// 邀请人UID
    /// </summary>
    public long InvitedUID;

    /// <summary>
    /// 设备来源
    /// </summary>
    public Integer DataSource;
    /// <summary>
    /// 业务来源ID{开放平台：1}
    /// </summary>
    public int BusinessSourceID;
    /// <summary>
    /// 业务来源自定义数据
    /// </summary>
    public String BusinessSourceData;
    /// <summary>
    /// 创建时间
    /// </summary>
    public String CreateTime;

}

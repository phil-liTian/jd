package com.jd.mallcoo.invitelease.service.core.client.user.dto;

/**
 * @Autor： ygm
 * @date： 2022/5/7
 * @description：
 */
public class UserPostCModel {

    //
    // 摘要:
    //     用户ID
    private Long ID;

    //
    // 摘要:
    //     手机（登录账号）
    private String Mobile;

    //
    // 摘要:
    //     昵称
    private String NickName;

    //
    // 摘要:
    //     头像
    private String Avatar;

    //
    // 摘要:
    //     猫酷账号
    private Long MallcooNo;

    //
    // 摘要:
    //     商场id
    private Long MallID;

    //
    // 摘要:
    //     原始密码
    private String OldPwd;

    //
    // 摘要:
    //     新密码
    private String NewPwd;

    //
    // 摘要:
    //     用户OpenID
    private String OpenID;

    //
    // 摘要:
    //     平台类型
    private Integer SNSType;

    //
    // 摘要:
    //     数据来源
    private Integer DataSource;

    //
    // 摘要:
    //     注册IP
    private String IP;

    //
    // 摘要:
    //     业务来源ID{开放平台：1}
    private Integer BusinessSourceID;

    //
    // 摘要:
    //     业务来源自定义数据
    private String BusinessSourceData;

    //
    // 摘要:
    //     轻UID
    private String LightUID;

    //
    // 摘要:
    //     修改人ID
    private Long UpdatorID;

    //
    // 摘要:
    //     修改人
    private String Updator;

    public Long getID() {
        return ID;
    }

    public void setID(Long ID) {
        this.ID = ID;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }

    public String getNickName() {
        return NickName;
    }

    public void setNickName(String nickName) {
        NickName = nickName;
    }

    public String getAvatar() {
        return Avatar;
    }

    public void setAvatar(String avatar) {
        Avatar = avatar;
    }

    public Long getMallcooNo() {
        return MallcooNo;
    }

    public void setMallcooNo(Long mallcooNo) {
        MallcooNo = mallcooNo;
    }

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }

    public String getOldPwd() {
        return OldPwd;
    }

    public void setOldPwd(String oldPwd) {
        OldPwd = oldPwd;
    }

    public String getNewPwd() {
        return NewPwd;
    }

    public void setNewPwd(String newPwd) {
        NewPwd = newPwd;
    }

    public String getOpenID() {
        return OpenID;
    }

    public void setOpenID(String openID) {
        OpenID = openID;
    }

    public Integer getSNSType() {
        return SNSType;
    }

    public void setSNSType(Integer SNSType) {
        this.SNSType = SNSType;
    }

    public Integer getDataSource() {
        return DataSource;
    }

    public void setDataSource(Integer dataSource) {
        DataSource = dataSource;
    }

    public String getIP() {
        return IP;
    }

    public void setIP(String IP) {
        this.IP = IP;
    }

    public Integer getBusinessSourceID() {
        return BusinessSourceID;
    }

    public void setBusinessSourceID(Integer businessSourceID) {
        BusinessSourceID = businessSourceID;
    }

    public String getBusinessSourceData() {
        return BusinessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        BusinessSourceData = businessSourceData;
    }

    public String getLightUID() {
        return LightUID;
    }

    public void setLightUID(String lightUID) {
        LightUID = lightUID;
    }

    public Long getUpdatorID() {
        return UpdatorID;
    }

    public void setUpdatorID(Long updatorID) {
        UpdatorID = updatorID;
    }

    public String getUpdator() {
        return Updator;
    }

    public void setUpdator(String updator) {
        Updator = updator;
    }
}

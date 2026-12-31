package com.jd.mallcoo.custom.contract.response.hjenergy;

public class InvitedUserResponse {
    /// <summary>
    /// 头像
    /// </summary>
    private String avatar;
    /// <summary>
    /// 姓名
    /// </summary>
    private String userName;
    /// <summary>
    /// 用户ID
    /// </summary>
    private long ID;

    /// <summary>
    /// 昵称
    /// </summary>
    private String nickName;

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }
}

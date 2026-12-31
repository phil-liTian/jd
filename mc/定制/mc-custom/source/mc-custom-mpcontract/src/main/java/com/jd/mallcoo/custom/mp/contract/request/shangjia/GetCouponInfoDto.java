package com.jd.mallcoo.custom.mp.contract.request.shangjia;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

public class GetCouponInfoDto extends BaseMallIDRequest {

    //
    // 摘要:
    //     卡券模板名称
    private String cardVoucherRuleName;

    //
    // 摘要:
    //     副标题
    private String subtitle;
    //
    // 摘要:
    //     使用状态（单券状态）
    private int useState;

    //
    // 摘要:
    //     状态
    private int state;

    //
    // 摘要:
    //     用户ID
    private long userId;

    //
    // 摘要:
    //     用户名
    private String userName;

    //
    // 摘要:
    //     昵称
    private String nickName;

    //
    // 摘要:
    //     手机号码
    private String mobile;

    public String getCardVoucherRuleName() {
        return cardVoucherRuleName;
    }

    public void setCardVoucherRuleName(String cardVoucherRuleName) {
        this.cardVoucherRuleName = cardVoucherRuleName;
    }

    public String getSubtitle() {
        return subtitle;
    }

    public void setSubtitle(String subtitle) {
        this.subtitle = subtitle;
    }

    public int getUseState() {
        return useState;
    }

    public void setUseState(int useState) {
        this.useState = useState;
    }

    public int getState() {
        return state;
    }

    public void setState(int state) {
        this.state = state;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}

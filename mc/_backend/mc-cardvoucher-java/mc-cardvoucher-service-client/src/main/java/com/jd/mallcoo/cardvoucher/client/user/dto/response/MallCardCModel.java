package com.jd.mallcoo.cardvoucher.client.user.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

import java.time.LocalDateTime;
import java.util.Date;

/**
 * 商场会员卡模型
 */
@Data
@Accessors(chain = true)
public class MallCardCModel {

    /**
     * 主键
     */
    private Long ID;

    /**
     * 微信OpenID
     */
    private String OauthID;

    /**
     * 外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
     */
    private String RefID;

    /**
     * 商场ID
     */
    private Long MallID;

    /**
     * 用户ID
     */
    private Long UID;

    /**
     * 卡类型ID
     */
    private Long CardTypeID;

    /**
     * 会员卡等级 (枚举类型: CardLevel)
     */
    private String CardLevel;

    /**
     * 当前会员卡名称（等级）
     */
    private String CardTitle;

    /**
     * 积分(当前拥有的)
     */
    private Double Bonus;

    /**
     * 缓存积分
     */
    private Double CacheBonus;

    /**
     * 积分(累计的)
     */
    private Double TotalBonus;

    /**
     * 消费总额
     */
    private Double TotalConsume;

    /**
     * 卡号 （会员卡卡号）
     */
    private String CardNo;

    /**
     * 手机号
     * 特殊逻辑：如果mobile以"Phone"开头，则返回空字符串
     */
    private String mobile;

    public String getMobile() {
        if (mobile != null && mobile.startsWith("Phone")) {
            return "";
        }
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    /**
     * 使用积分是否需要密码
     */
    private Boolean IsNeedPwd;

    /**
     * 卡图片
     */
    private String CardPhoto;

    /**
     * 会员卡二维码
     */
    private String QrCode;

    /**
     * 条形码
     */
    private String BarCode;

    /**
     * 动态码刷新时间
     */
    private Integer RefreshTime;

    /**
     * 验证码
     */
    private String VerificationCode;

    /**
     * 条形码二维码是否自定义0:不自定义，1：条形码二维码都自定义，2：只有条形码自定义，3：只有二维码自定义，目前只有0,1两种类型）
     */
    private Integer IsCodeCustom;

    /**
     * 异步卡开失败状态码(7:超时，1成功，其他是失败)
     */
    private Integer SyncErrCode;

    /**
     * 是否绑卡
     */
    private Boolean IsBindCard;

    /**
     * 异步卡开失败状态码(7:超时，1成功，其他是失败)
     */
    private Integer SyncState;

    /**
     * 异步开卡提示
     */
    private String SyncMsg;

    /**
     * 创建时间
     */
    private LocalDateTime CreateTime;

    /**
     * 卡代码
     */
    private String CardCode;

    /**
     * 升级后会员卡名称
     */
    private String CardTitleUP;

    /**
     * 升级所需积分
     */
    private Double UpdateBonus;

    /**
     * 会员卡升级起始积分
     */
    private Double CardDegreedeBonus;

    /**
     * 状态
     */
    private Integer Status;
}
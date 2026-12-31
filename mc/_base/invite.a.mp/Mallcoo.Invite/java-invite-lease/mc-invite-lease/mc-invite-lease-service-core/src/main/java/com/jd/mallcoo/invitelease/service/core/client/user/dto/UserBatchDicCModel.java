package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import java.util.Map;

/**
 * @author liuxiaoqing45
 * @date 2023-03-31
 */
public class UserBatchDicCModel {
    public Map<String, UserBatchCModel> UserBatchDic;
    public  static  class  UserBatchCModel{
        //
        // 摘要:
        //     MallID
        public long MallID ;

        //
        // 摘要:
        //     用户ID
        public long UserID ;

        //
        // 摘要:
        //     头像
        public String Avatar ;

        //
        // 摘要:
        //     昵称
        public String NickName;

        //
        // 摘要:
        //     手机（登录账号）
        public String Mobile;
        //
        // 摘要:
        //     卡号
        public String CardNo ;

        //
        // 摘要:
        //     支付宝用户ID
        public String AliPayUID ;

        //
        // 摘要:
        //     微信OauthID
        public String WXOauthID;

        //
        // 摘要:
        //     新美大UID
        public String MeiTuanUID ;

        //
        // 摘要:
        //     会员卡类型ID
        public Long CardTypeID ;

        //
        // 摘要:
        //     外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
        public String RefID;
    }
}

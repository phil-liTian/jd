package com.jd.mallcoo.tuan.mp.contract.response;

import lombok.Data;
import java.util.List;

/**
 * 全局配置编辑响应类
 */
@Data
public class GlobalConfigEditResponse {

    /**
     * 全局配置信息
     */
    private GlobalConfigDto globalConfig;

    /**
     * 是否开启微信商圈
     */
    private Boolean isOpenWxBusinessCircle;

    /**
     * 商场平台渠道支付账户列表
     */
    private List<MallPlatformPayAccountModel> mallPlatformChannelPayAccounts;

    /**
     * 优惠券验证配置链接URL
     */
    private String couponVerificateConfigLinkUrl;
}
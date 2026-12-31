package com.jd.mallcoo.tuan.common.utils;

import com.jd.mallcoo.tuan.common.enums.CommonEnum;
import com.jd.mallcoo.tuan.common.enums.CouponChangePlatformV2;
import com.jd.mallcoo.tuan.common.enums.DataSource;

public class TypeConvert {

    /// <summary>
    /// 数据来源转为卡券平台枚举
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static CouponChangePlatformV2 toChangePlatformV2(Integer source) {
        CouponChangePlatformV2 type = CouponChangePlatformV2.Other;
        try {
            switch (CommonEnum.getEnum(source, DataSource.class)) {
                case AliPay:
                case Web:
                    type = CouponChangePlatformV2.Web;
                    break;
                case Android:
                    type = CouponChangePlatformV2.Android;
                    break;
                case IOS:
                    type = CouponChangePlatformV2.IOS;
                    break;
                case Weixin:
                    type = CouponChangePlatformV2.WiXin;
                    break;
                default:
                    break;

            }
        } catch (Exception ignored) {
        }
        return type;
    }

    public static void main(String[] args) {
        System.out.println(toChangePlatformV2(0));
    }
}

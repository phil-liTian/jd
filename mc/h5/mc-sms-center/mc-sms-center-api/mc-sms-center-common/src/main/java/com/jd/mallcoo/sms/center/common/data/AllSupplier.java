package com.jd.mallcoo.sms.center.common.data;

import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;

/**
 * @author liuxiaoqing45
 * @date 2024-07-29
 */
public class AllSupplier {

    //普通短信
    public static Map<String, String> Supplier= new ConcurrentHashMap<>(){
        {
            put("阿里","aLi");
            put("纳客宝","nKB");
            put("奥克斯AUX","aux");
            put("ZSSMS","zssms");
            put("助通","zhuTong");
            put("软通动力","rt");
            put("百度","baidu");
            put("联麓","lianLu");
            put("梦网平台","mengWang");
            put("9527","nineFiveTwoSeven");
            put("快加易","kuaiJiaYi");
            put("优讯通_国际","YouXunTong");
            put("火山引擎","volcengine");
            put("北京国贸商城","BeiJingGuoMao");
            put("创蓝","ChuangLan");
            put("壹通道","YiTD");
        }
    };

    //视频彩信
    public static Map<String,String> MMSSupplier=new ConcurrentHashMap<>(){
        {
            put("优讯通", "YouXunTong");
            put("创蓝", "ChuangLan");
            put("上海地阳实业","DiYang");
            put("商信通","ShangXinTong");
        }
    };
}

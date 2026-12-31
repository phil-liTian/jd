package com.jd.mallcoo.custom.contract.base.mq;


import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.json.LenientLongListDeserializer;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;

import java.time.LocalDateTime;
import java.util.List;

public class MQConsumeBonusBase implements ICustomValidate {


    /**
     * 内部交易编号
     **/
    public String TradeID;


    /**
     * 设备ID
     **/
    public String DeviceID;


    /**
     * 交易时间
     **/
    public String TradeTime;


    /**
     * 消费积分来源
     **/
    public Integer ConsBonusOrigin;


    /**
     * 支付方式
     **/
    public Integer PayType;


    /**
     * 应用渠道ID
     **/
    public String AppChannelID;


    /**
     * 应用渠道名称
     **/
    public String AppChannelName;


    /**
     * 业务来源ID{开放平台：1}
     **/
    public Integer BusinessSourceID;


    /**
     * 业务来源自定义数据
     **/
    public String BusinessSourceData;


    /**
     * 积分类型
     **/
    public Integer BonusAction;


    /**
     * 积分
     **/
    public Double Bonus;


    /**
     * 当前可用积分
     **/
    public Double CurrentBonus;


    /**
     * 描述
     **/
    public String Desc;


    /**
     * 预留拓展字段
     **/
    public String Other;


    /**
     * 交易流水号（监听盒子生成的唯一的交易流水号）
     **/
    public String TradeSerialNo;


    /**
     * 交易单号
     **/
    public String TradeNo;


    /**
     * 消费小票集合
     **/
    public List<String> ConsumePhotoList;


    /**
     * 消费金额
     **/
    public Double Amount;


    /**
     * 业态名称
     **/
    public String CommercialTypeName;


    /**
     * 业态ID
     **/
    public Integer CommercialTypeID;


    /**
     * 用户手机
     **/
    public String Mobile;


    /**
     * 会员卡No
     **/
    public String CardNo;


    /**
     * 用户姓名
     **/
    public String UserName;


    /**
     * 用户ID
     **/
    public Long UserID;


    /**
     * 商户编号（ShopID、ShopCode）
     **/
    public String ShopCode;


    /**
     * 商家名称
     **/
    public String ShopName;


    /**
     * 商家ID
     **/
    public Long ShopID;


    /**
     * 商场名称
     **/
    public String MallName;


    /**
     * 商场ID
     **/
    public Long MallID;


    /**
     * 基础消费积分
     **/
    public Double BasicConsumeBonus;


    /**
     * 可用商场集合【扩展字段，非 MQ 原生字段】
     * 由 MQ 订阅平台在推送消息体中额外配置（如 [10228,11203]），用于定制功能判定当前消息所属商场是否在可用范围内；
     * 未配置（null/空）表示不做商场限制。
     * 兼容平台只能填字符串的情形："[10228,11203]"、"10228"、"10228,11203" 均可正确解析，见 LenientLongListDeserializer。
     **/
    @JsonDeserialize(using = LenientLongListDeserializer.class)
    public List<Long> MallList;

    public LocalDateTime TimeTradeTime() {
        return DateTimeUtil.getLocalDateTimeFromStr(TradeTime.replace("T", " ").replace("+08:00", ""), "");
    }

    @Override
    public String validate() {
        return null;
    }
}

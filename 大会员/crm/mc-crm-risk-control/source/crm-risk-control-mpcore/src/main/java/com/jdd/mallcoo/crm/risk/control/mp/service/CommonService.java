package com.jdd.mallcoo.crm.risk.control.mp.service;

import org.springframework.stereotype.Service;

import java.util.Map;

@Service
public class CommonService {
    private static final Map<Integer, String> ADD_BONUS_ACTIONS = initBonusActions();
    private static Map<Integer, String> initBonusActions() {
        return Map.ofEntries(
                Map.entry(2000, "其他"),
                Map.entry(7, "签到发放积分"),
                Map.entry(10, "新用户奖励积分"),
                Map.entry(12, "完善个人资料"),
                Map.entry(13, "回答问卷"),
                Map.entry(5, "游戏发放积分"),
                Map.entry(6, "抽奖发放积分"),
                Map.entry(23, "促销奖励"),
                Map.entry(22, "满赠赠送积分"),
                Map.entry(102, "支付宝专用金奖励积分"),
                Map.entry(101, "云闪付多倍积分"),
                Map.entry(100, "微信合并会员卡"),
                Map.entry(27, "兑换获得金币"),
                Map.entry(2001, "线下积分"),
                Map.entry(26, "第三方签到积分"),
                Map.entry(11, "手机验证奖励"),
                Map.entry(8, "参与活动发放积分"),
                Map.entry(9, "参与团购发放积分"),
                Map.entry(17, "发表评论"),
                Map.entry(18, "使用优惠券"),
                Map.entry(19, "使用团购券")
        );
    }

    private static final Map<Integer, String> USE_BONUS_ACTIONS = initUseBonusActions();

    private static Map<Integer, String> initUseBonusActions() {
        return Map.ofEntries(
                Map.entry(2000,"其他"),
                Map.entry(1023,"积分清零"),
                Map.entry(1025,"积分抵线下消费"),
                Map.entry(2101,"退货退积分"),
                Map.entry(1003,"积分游戏"),
                Map.entry(1022,"抽奖积分兑换"),
                Map.entry(1002,"活动扣积分"),
                Map.entry(1010,"积分抵团购"),
                Map.entry(1000,"礼品兑换"),
                Map.entry(1001,"电商"),
                Map.entry(1006,"积分换电影票"),
                Map.entry(1009,"积分抵停车费"),
                Map.entry(1034,"买单金额抵扣"),
                Map.entry(1035,"物品租借抵扣"),
                Map.entry(1024,"满赠扣除积分"),
                Map.entry(2028,"付费会员退款退权益"),
                Map.entry(1037,"云闪付多倍积分扣减"),
                Map.entry(100,"微信合并会员卡"),
                Map.entry(1033,"兑换金币"),
                Map.entry(1036,"会员礼品站抵扣"),
                Map.entry(2001,"线下积分"),
                Map.entry(1004,"积分换停车券"),
                Map.entry(1005,"积分换现金券"),
                Map.entry(1031,"预定车位"),
                Map.entry(1032,"延长预约车位"),
                Map.entry(1007,"畅销商品预定"),
                Map.entry(1008,"服务预定"),
                Map.entry(1028,"积分免密抵停车费")
        );
    }



    public Map<Integer, String> getAddBonusActions() {
        return ADD_BONUS_ACTIONS;
    }

    public Map<Integer, String> getUseBonusActions() {
        return USE_BONUS_ACTIONS;
    }
}

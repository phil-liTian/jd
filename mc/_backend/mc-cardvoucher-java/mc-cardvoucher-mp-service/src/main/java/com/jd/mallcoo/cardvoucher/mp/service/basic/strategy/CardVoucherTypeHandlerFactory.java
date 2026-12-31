package com.jd.mallcoo.cardvoucher.mp.service.basic.strategy;

import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.Map;

/**
 * 券类型处理策略工厂
 * 按 CardVoucherType 查找对应的 Handler
 */
@Component
public class CardVoucherTypeHandlerFactory {

    /**
     * Spring 自动注入所有 CardVoucherTypeHandler 实现，key 为 bean name
     */
    @Autowired
    private Map<String, CardVoucherTypeHandler> handlerMap;

    /**
     * 按券类型 code 获取对应的处理器
     */
    public CardVoucherTypeHandler getHandler(int type) {
        CardVoucherType voucherType = CommonEnum.getEnum(type, CardVoucherType.class);
        if (voucherType == null || voucherType == CardVoucherType.None) {
            return null;
        }
        String beanName = getHandlerBeanName(voucherType);
        return handlerMap.get(beanName);
    }

    private String getHandlerBeanName(CardVoucherType type) {
        return switch (type) {
            case Vouchers -> "vouchersHandler";
            case DiscountCoupon -> "discountCouponHandler";
            case ExchangeVoucher -> "exchangeVoucherHandler";
            case Coupon -> "couponHandler";
            case ParkingTicket -> "parkingTicketHandler";
            case BuyCoupons -> "buyCouponsHandler";
            case EntranceVoucher -> "entranceVoucherHandler";
            default -> null;
        };
    }
}
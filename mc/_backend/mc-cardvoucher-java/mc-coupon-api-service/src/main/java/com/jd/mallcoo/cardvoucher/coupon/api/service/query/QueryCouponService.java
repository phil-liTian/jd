package com.jd.mallcoo.cardvoucher.coupon.api.service.query;

import com.jd.mallcoo.cardvoucher.coupon.api.repository.config.CouponConfigRepository;
//import com.jd.mallcoo.cardvoucher.coupon.api.repository.config.SystemConfigRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.othersys.ShopRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.putin.PutInChannelRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.putin.PutInCouponManageRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.record.EDGetCouponRecordRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.record.CardVoucherInfoRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.rule.CardVoucherRuleRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 查询卡券相关服务
 *
 * @author mallcoo
 */
@Service
public class QueryCouponService {

    /**
     * 券信息-异步仓储
     */
    @Autowired
    private CardVoucherInfoRepository cardVoucherInfoRepository;

    /**
     * 券模板信息-异步仓储
     */
    @Autowired
    private CardVoucherRuleRepository cardVoucherRuleRepository;

    /**
     * 卡券系统配置服务
     */
    @Autowired
    private CouponConfigRepository couponConfigRepository;

    /**
     * 投放渠道-异步仓储
     */
    @Autowired
    private PutInChannelRepository putInChannelRepository;

    /**
     * 投放券管理-异步仓储
     */
    @Autowired
    private PutInCouponManageRepository putInCouponManageRepository;

    /**
     * 每日领券记录-异步仓储
     */
    @Autowired
    private EDGetCouponRecordRepository edGetCouponRecordRepository;

//    /**
//     * 系统配置-异步仓储
//     */
//    @Autowired
//    private SystemConfigRepository systemConfigRepository;

//    /**
//     * 商户表-异步仓储
//     */
//    @Autowired
//    private ShopRepository shopRepository;

    // 注意：本类中的所有方法已在C#端废弃（注释掉），仅保留字段定义以维持代码结构完整性
}

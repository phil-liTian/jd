package cn.mallcoo.ai.gateway.init;

import cn.mallcoo.ai.config.service.BusinessConfigService;
import cn.mallcoo.ai.storage.document.BusinessConfig;
import cn.mallcoo.ai.storage.repository.BusinessConfigRepository;
import lombok.RequiredArgsConstructor;
import lombok.extern.slf4j.Slf4j;
import org.springframework.boot.ApplicationArguments;
import org.springframework.boot.ApplicationRunner;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 应用启动时初始化 mc_business_config（幂等 upsert）。
 * 只覆盖各标准插件配置的路由字段，保留运营手动修改的 enabled、知识通道字段等其他内容。
 */
@Slf4j
@Component
@RequiredArgsConstructor
public class BusinessConfigDataInitializer implements ApplicationRunner {

    private final BusinessConfigRepository repository;
    private final BusinessConfigService configService;

    @Override
    public void run(ApplicationArguments args) {
        //upsert(buildCoupon());
        //upsert(buildParking());
        //upsert(buildCrm());
        //upsert(buildPay());
        //upsert(buildMallInfo());
        log.info("[DataInit] Business config initialization completed.");
    }


    private void upsert(BusinessConfig config) {
        repository.findByBusinessCode(config.getBusinessCode()).ifPresentOrElse(existing -> {
            existing.setKeywords(config.getKeywords());
            // bizLogConfig：仅同步 seed 的路由字段（bizName/indexPattern），保留运营在 UI 设置的 enabled 开关，
            // 避免每次重启把开关重置；存量首次（enabled 为 null）默认置 true
            mergeBizLogConfig(existing, config.getBizLogConfig());
            // traceConfig / centralLogConfig / operateLogConfig：同步 seed 的路由字段，保留运营设置的 enabled；
            // 存量首次（enabled 为 null）默认关闭，需运营手动开启并补全配置
            mergeTraceConfig(existing, config.getTraceConfig());
            mergeCentralLogConfig(existing, config.getCentralLogConfig());
            mergeOperateLogConfig(existing, config.getOperateLogConfig());
            BusinessConfigKnowledgeMerge.mergeKnowledgeFields(existing, config);
            if (existing.getIsEnabled() == null) existing.setIsEnabled(true);
            configService.save(existing);
            log.info("[DataInit] Updated config for: {}", config.getBusinessCode());
        }, () -> {
            if (config.getTraceConfig() == null) {
                config.setTraceConfig(BusinessConfig.TraceConfig.builder().enabled(false).build());
            }
            if (config.getCentralLogConfig() == null) {
                config.setCentralLogConfig(BusinessConfig.CentralLogConfig.builder().enabled(false).build());
            }
            if (config.getOperateLogConfig() == null) {
                config.setOperateLogConfig(BusinessConfig.OperateLogConfig.builder().enabled(false).build());
            }
            configService.save(config);
            log.info("[DataInit] Inserted business config: {}", config.getBusinessCode());
        });
    }

    private void mergeBizLogConfig(BusinessConfig existing, BusinessConfig.BizLogConfig seedLog) {
        if (seedLog == null) return;
        BusinessConfig.BizLogConfig liveLog = existing.getBizLogConfig();
        if (liveLog == null) {
            liveLog = BusinessConfig.BizLogConfig.builder().build();
            existing.setBizLogConfig(liveLog);
        }
        liveLog.setBizName(seedLog.getBizName());
        liveLog.setIndexPattern(seedLog.getIndexPattern());
        if (liveLog.getEnabled() == null) liveLog.setEnabled(false);
    }

    /** 同步 seed 的 services 列表，保留运营设置的 enabled；存量首次默认关闭 */
    private void mergeTraceConfig(BusinessConfig existing, BusinessConfig.TraceConfig seedTrace) {
        BusinessConfig.TraceConfig live = existing.getTraceConfig();
        if (live == null) {
            live = BusinessConfig.TraceConfig.builder().enabled(false).build();
            existing.setTraceConfig(live);
        }
        if (seedTrace != null) {
            live.setServices(seedTrace.getServices());
        }
        if (live.getEnabled() == null) live.setEnabled(false);
    }

    /** 同步 seed 的 services 列表，保留运营设置的 enabled；存量首次默认关闭 */
    private void mergeCentralLogConfig(BusinessConfig existing, BusinessConfig.CentralLogConfig seedCentral) {
        BusinessConfig.CentralLogConfig live = existing.getCentralLogConfig();
        if (live == null) {
            live = BusinessConfig.CentralLogConfig.builder().enabled(false).build();
            existing.setCentralLogConfig(live);
        }
        if (seedCentral != null) {
            live.setServices(seedCentral.getServices());
        }
        if (live.getEnabled() == null) live.setEnabled(false);
    }

    /** 同步 seed 的 bizId，保留运营设置的 enabled；存量首次默认关闭 */
    private void mergeOperateLogConfig(BusinessConfig existing, BusinessConfig.OperateLogConfig seedOperate) {
        BusinessConfig.OperateLogConfig live = existing.getOperateLogConfig();
        if (live == null) {
            live = BusinessConfig.OperateLogConfig.builder().build();
            existing.setOperateLogConfig(live);
        }
        if (seedOperate != null) {
            live.setBizId(seedOperate.getBizId());
        }
        if (live.getEnabled() == null) live.setEnabled(false);
    }

    // -----------------------------------------------------------------------
    // 业务配置构建
    // -----------------------------------------------------------------------

    /**
     * 操作日志平台业务类型 ID（bzTypeID）。
     * 来源：POST /api/bizlog/bizlog/getBasicDataList（code=3），下游契约要求数字。
     * 注意：CRM 用 43（CRM3.0，积分规则/升降级规则，查询用 tableName）；老积分体系是 9（会员积分），如需查老积分配置在 UI 单独调整。
     */
    private static final String OPERATE_BIZ_ID_MALL = "1";     // 商场
    private static final String OPERATE_BIZ_ID_COUPON = "10";  // 卡券
    private static final String OPERATE_BIZ_ID_PARK = "11";    // 车场
    private static final String OPERATE_BIZ_ID_PAY = "12";     // 支付
    private static final String OPERATE_BIZ_ID_CRM3 = "43";    // CRM3.0

    private static BusinessConfig.OperateLogConfig operateLogSeed(String bizId) {
        return BusinessConfig.OperateLogConfig.builder().bizId(bizId).build();
    }

    private BusinessConfig buildCoupon() {
        return BusinessConfig.builder()
                .businessCode("coupon")
                .businessName("优惠券")
                .businessDescription("商场优惠券领取、核销、退款全流程")
                .keywords(List.of("优惠券", "领券", "核销", "券", "coupon", "券码", "发券"))
                .bizLogConfig(BusinessConfig.BizLogConfig.builder()
                        .enabled(false).build())
                .operateLogConfig(operateLogSeed(OPERATE_BIZ_ID_COUPON))
                .promptOverrides(BusinessConfig.PromptOverrides.builder()
                        .build())
                .isEnabled(true)
                .build();
    }

    private BusinessConfig buildParking() {
        return BusinessConfig.builder()
                .businessCode("park")
                .businessName("停车场业务")
                .businessDescription("商场停车场无感支付、临停支付、月卡充值等流程")
                .keywords(List.of("停车", "停车场", "车场", "无感支付", "临停", "车牌", "月卡", "停车费",
                        "出场", "入场", "车辆", "闸机", "抬杆", "绑车", "绑定车辆", "车辆绑定", "绑定失败", "绑车失败"))
                .bizLogConfig(BusinessConfig.BizLogConfig.builder()
                        .enabled(true)
                        .bizName("park")
                        .indexPattern("prod-biz-log-*park*")
                        .build())
                .operateLogConfig(operateLogSeed(OPERATE_BIZ_ID_PARK))
                .promptOverrides(BusinessConfig.PromptOverrides.builder()
                        .build())
                .isEnabled(true)
                .build();
    }

    private BusinessConfig buildCrm() {
        return BusinessConfig.builder()
                .businessCode("crm")
                .businessName("CRM业务")
                .businessDescription("会员积分累计、积分兑换、会员等级、注册开卡等流程")
                .keywords(List.of("积分", "积分兑换", "积分不足", "兑换", "会员积分", "积分过期", "扣积分", "加积分", "会员", "开卡", "升级"))
                .bizLogConfig(BusinessConfig.BizLogConfig.builder()
                        .enabled(true)
                        .bizName("消费积分*，注册开卡，会员升降级")
                        .indexPattern("prod-biz-log-*crm*")
                        .build())
                .operateLogConfig(operateLogSeed(OPERATE_BIZ_ID_CRM3))
                .promptOverrides(BusinessConfig.PromptOverrides.builder()
                        .build())
                .isEnabled(true)
                .build();
    }
    private BusinessConfig buildPay() {
        return BusinessConfig.builder()
                .businessCode("pay")
                .businessName("支付业务")
                .businessDescription("商场收银支付、退款、对账等流程")
                .keywords(List.of("支付", "付款", "收银", "结算", "扣款", "退款", "对账", "支付失败", "到账", "充值"))
                .bizLogConfig(BusinessConfig.BizLogConfig.builder()
                        .enabled(true)
                        .bizName("paycenter")
                        .indexPattern("prod-biz-log-*paycenter*")
                        .build())
                .operateLogConfig(operateLogSeed(OPERATE_BIZ_ID_PAY))
                .promptOverrides(BusinessConfig.PromptOverrides.builder()
                        .build())
                .isEnabled(true)
                .build();
    }

    private BusinessConfig buildMallInfo() {
        return BusinessConfig.builder()
                .businessCode("mall_info")
                .businessName("商场基础信息")
                .businessDescription("商场、商户、业态、楼层等基础资料类问题排查")
                .keywords(List.of(
                        "商场信息", "商户信息", "业态信息", "楼层信息",
                        "楼层", "业态", "商户", "铺位", "商场基础"))
                .bizLogConfig(BusinessConfig.BizLogConfig.builder()
                        .enabled(false).build())
                .operateLogConfig(operateLogSeed(OPERATE_BIZ_ID_MALL))
                .isEnabled(true)
                .build();
    }

}

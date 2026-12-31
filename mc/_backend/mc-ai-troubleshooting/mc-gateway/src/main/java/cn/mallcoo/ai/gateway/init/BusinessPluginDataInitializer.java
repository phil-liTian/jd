package cn.mallcoo.ai.gateway.init;

import cn.mallcoo.ai.config.service.BusinessPluginService;
import cn.mallcoo.ai.storage.document.BusinessPlugin;
import lombok.RequiredArgsConstructor;
import lombok.extern.slf4j.Slf4j;
import org.springframework.boot.ApplicationArguments;
import org.springframework.boot.ApplicationRunner;
import org.springframework.core.annotation.Order;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 应用启动时初始化 mc_business_plugin（全量替换，确保与代码定义一致）。
 * 停车特有接口以插件形式注册，由 PromptMiddleware 按 businessTag 注入 LLM 提示词：
 *   - park-parking-record：停车记录查询（GetUserParkingRecord），需传 plateNo
 *   - park-vehicle-binding：绑车信息查询（GetUserBindCarInfo），需传 userId 或 mobile
 * 停车链路追踪日志走标准 trace 数据源，不在此注册。
 */
@Slf4j
@Component
@RequiredArgsConstructor
@Order(20)
public class BusinessPluginDataInitializer implements ApplicationRunner {

    private final BusinessPluginService pluginService;

    @Override
    public void run(ApplicationArguments args) {
        //upsert(buildParkingRecord());
        //upsert(buildParkVehicleBinding());
        // park-trace-logs 已移除：停车链路追踪日志走标准 trace 数据源，无需定制插件
        pluginService.findByCode("park-trace-logs")
                .ifPresent(p -> pluginService.delete(p.getPluginCode()));
        log.info("[PluginInit] Business plugin initialization completed.");
    }

    private void upsert(BusinessPlugin plugin) {
        // 全量替换：删旧建新，避免旧字段残留
        pluginService.findByCode(plugin.getPluginCode())
                .ifPresent(existing -> pluginService.delete(existing.getPluginCode()));
        pluginService.save(plugin);
        log.info("[PluginInit] Saved plugin: {}", plugin.getPluginCode());
    }

    // -----------------------------------------------------------------------
    // 停车业务插件
    // -----------------------------------------------------------------------

    private BusinessPlugin buildParkVehicleBinding() {
        return BusinessPlugin.builder()
                .pluginCode("park-vehicle-binding")
                .pluginName("绑车信息查询")
                .businessTag("park")
                .description("查询指定用户的车辆绑定信息，含绑车列表、绑车数量限制、本月剩余可绑次数、支持的认证渠道。" +
                        "适用：绑车失败、绑车数量超限、无法绑定新车牌、无感支付签约异常。")
                .url("https://mp.mallcoo.cn/api/bizlog/parkUserQuery/GetUserBindCarInfo")
                .method("POST")
                .authType("cookie")
                .requestTemplate("{\"MallID\":\"${mallId}\",\"UID\":\"${userId}\"," +
                        "\"Mobile\":\"${mobile}\"}")
                .responseSpec(BusinessPlugin.ResponseSpec.builder()
                        .successCodePath("m")
                        .successCodeValues("1")
                        .dataPath("d")
                        .errorMessagePath("e")
                        .build())
                .params(List.of(
                        BusinessPlugin.ParamSpec.builder().name("userId").description("用户ID，与 mobile 二选一").required(false).type("string").build(),
                        BusinessPlugin.ParamSpec.builder().name("mobile").description("手机号，与 userId 二选一").required(false).type("string").build()
                ))
                .enabled(true)
                .build();
    }

    private BusinessPlugin buildParkingRecord() {
        return BusinessPlugin.builder()
                .pluginCode("park-parking-record")
                .pluginName("停车记录查询")
                .businessTag("park")
                .description("按车牌查询停车记录，含入场/出场时间、支付状态。" +
                        "适用：无感支付异常、出场失败、停车费问题；**支持无会员缴费，仅需 plateNo**，不必强要 userId/mobile。" +
                        "【按时间窗口查询】必须用用户提供的时间传顶层 timeStart/timeEnd（禁止猜测）；" +
                        "系统在用户窗口两端各扩展 30 分钟后注入；缺时间会被拦截，须先 ask_user。")
                .url("https://mp.mallcoo.cn/api/bizlog/parkUserQuery/getUserParkingRecord")
                .method("POST")
                .authType("cookie")
                .requestTemplate("{\"MallID\":\"${mallId}\",\"UID\":\"${userId}\"," +
                        "\"Mobile\":\"${mobile}\",\"PlateNo\":\"${plateNo}\"," +
                        "\"StartTime\":\"${startTime}\",\"EndTime\":\"${endTime}\"}")
                .responseSpec(BusinessPlugin.ResponseSpec.builder()
                        .successCodePath("m")
                        .successCodeValues("1")
                        .dataPath("d")
                        .errorMessagePath("e")
                        .build())
                .params(List.of(
                        BusinessPlugin.ParamSpec.builder().name("userId").description("用户ID").required(false).type("string").build(),
                        BusinessPlugin.ParamSpec.builder().name("mobile").description("手机号").required(false).type("string").build(),
                        BusinessPlugin.ParamSpec.builder().name("plateNo").description("车牌号（必填）").required(true).type("string").build()
                ))
                .enabled(true)
                .build();
    }

}

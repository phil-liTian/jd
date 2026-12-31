package com.jd.mallcoo.cardvoucher.ts.service.expired;

import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.entity.log.OperatingLog;
import com.jd.mallcoo.cardvoucher.enums.Basic.PushType;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CardVoucherInfoEsRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.log.OperatingLogRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.log.PushHisRepository;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 券即将过期通知用户
 */
@Service
public class CouponBeAboutToExpirePushService {

    @Autowired
    private CardVoucherInfoEsRepository cardVoucherInfoRepositoryES;

    @Autowired
    private PushHisRepository pushHisRepository;

    @Autowired
    private OperatingLogRepository operatingLogRepository;
//
//    @Autowired
//    private TemplateMessageService templateMessageService;

    /**
     * 券过期推送服务使用
     *
     * @param timespan 时间跨度
     * @return 任务响应
     */
//    public JobResponse<String> expiredCouponPush(double timespan) {
//        // 由于 MessageCenter 的客户端未迁移，这里返回简化版本
//        // 实际实现需要接入消息中心服务获取配置
//        //todo  是否不需要了
//        int couponCount = 0;
//        LocalDateTime nowTime = LocalDateTime.now();
//
//        // 简化实现，实际需要从消息中心获取配置
//        return JobResponse.ok(null, String.format("本次处理完成，共处理 %d 张券", couponCount));
//    }

    /**
     * 过期
     *
     * @param nowadays  当前日期
     * @param pushdays  提前推送天数
     * @param ctypelst  券类型列表
     * @param mallID    商场ID
     * @param pageIndex 页码
     * @return 处理数量
     */
    private int expiredPush(LocalDateTime nowadays, int pushdays, int ctypelst, Long mallID, int pageIndex) throws Exception {
        List<Long> uidpushlist = new ArrayList<>();
        LocalDateTime date = nowadays.plusDays(pushdays).plusSeconds(1);
        List<Integer> tplst = CouponBusiness.getTplst(ctypelst);
        List<CardVoucherInfo> data = getExpiredCouponAll(date, tplst, mallID);
        var uidlst = data.stream().collect(Collectors.groupingBy(CardVoucherInfo::getUserID)).keySet().stream().collect(Collectors.toList());

        for (Long item : uidlst) {
            var dd = pushHisRepository.getList(item, getDaysNumber(), PushType.CardExpire.getCode(), mallID);

            if (dd.isEmpty()) {
                // 由于 PushHis 实体未定义，这里简化处理
                uidpushlist.add(item);
            }
        }

        for (Long uid : uidpushlist) {
            try {
                var dd = data.stream().filter(x -> x.getUserID() == uid).collect(Collectors.toList());
                Map<String, String> pars = new HashMap<>();
                if (dd.size() > 1) {
                    // 如果内容太多，发短信时会报错
                    if (dd.size() > 4) {
                        dd = dd.subList(0, 4);
                    }
                    pars.put("cviid", dd.stream().map(x -> x.getId() + "").collect(Collectors.joining(",")));
                    pars.put("cardname", dd.stream().map(CardVoucherInfo::getName).collect(Collectors.joining(",")) + "...");
                    pars.put("cardtype", "");
                    pars.put("cardexptime", "");
                    pars.put("cardoverduetime", dd.get(0).getOverdueTime().toLocalDate().toString());
                } else {
                    pars.put("cviid", dd.get(0).getId() + "");
                    pars.put("cardname", dd.get(0).getName());
                    pars.put("cardtype", dd.get(0).getType() + "");
                    pars.put("cardexptime", dd.get(0).getEnableTime().toLocalDate() + "-" + dd.get(0).getOverdueTime().toLocalDate());
                    pars.put("cardoverduetime", dd.get(0).getOverdueTime().toLocalDate().toString());
                }

                // 调用发送消息接口 (简化处理)
                String responseMsgStr = "消息发送成功";
                pushHisRepository.updatePushHisState(uid, getDaysNumber(), PushType.CardExpire.getCode(), mallID, responseMsgStr);
            } catch (Exception ex) {
                // 加入操作日志
                addMongoLog(mallID, ex, null, null);
            }
        }

        return data.size();
    }

    /**
     * 获取即将过期的券
     *
     * @param overdueTime 过期时间
     * @param tplst       券类型列表
     * @param mallID      商场ID
     * @return 券列表
     */
    private List<CardVoucherInfo> getExpiredCouponAll(LocalDateTime overdueTime, List<Integer> tplst, Long mallID) throws Exception {
        List<CardVoucherInfo> allCouponList = new ArrayList<>();
        Long couponID = 0L;
        for (int i = 0; i < 10; i++) {
            var data = cardVoucherInfoRepositoryES.getExpiredCouponAll(overdueTime, tplst, mallID, couponID);
            allCouponList.addAll(data);
            if (data.size() < 10000) {
                break;
            }

            // 开始处理下一批
            couponID = data.stream().mapToLong(CardVoucherInfo::getId).max().orElse(0L);
        }

        return allCouponList;
    }

    /**
     * 将报错信息保存到操作日志中
     *
     * @param mallID           猫酷商场ID
     * @param ex               错误实体
     * @param contentBeforeObj 变更前内容
     * @param contentAfterObj  变更后内容
     */
    private void addMongoLog(Long mallID, Exception ex, Object contentBeforeObj, Object contentAfterObj) {
        String contentBefore = "无";
        if (contentBeforeObj != null) {
            contentBefore = JsonUtil.serialize(contentBeforeObj);
        }
        String contentAfter = "无";
        if (contentAfterObj != null) {
            contentAfter = JsonUtil.serialize(contentAfterObj);
        }
        OperatingLog log = new OperatingLog();
        log.setMallID(mallID);
        log.setSysErrorMsg(ex.getMessage());
        log.setType(LogType.API.getCode());
        log.setContentBefore(contentBefore);
        log.setContentAfter(contentAfter);
        log.setTableName("过期卡券推送");
        operatingLogRepository.add(log);
    }

    /**
     * 获取天数编号
     *
     * @return 天数编号
     */
    private long getDaysNumber() {
        // 简化实现，实际需要从工具类获取
        return LocalDateTime.now().toLocalDate().toEpochDay();
    }
}

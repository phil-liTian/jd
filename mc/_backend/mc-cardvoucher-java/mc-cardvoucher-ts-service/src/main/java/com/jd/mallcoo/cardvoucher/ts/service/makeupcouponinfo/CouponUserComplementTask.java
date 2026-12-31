//package com.jd.mallcoo.cardvoucher.ts.service.makeupcouponinfo;
//
//import com.jd.mallcoo.cardvoucher.entity.task.CouponUserComplementTaskEntity;
//import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
//import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CardVoucherInfoRepository;
//import com.jd.mallcoo.cardvoucher.ts.repository.taskr.CouponUserComplementTaskRepository;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Service;
//
//import java.util.ArrayList;
//import java.util.List;
//import java.util.stream.Collectors;
//
///**
// * 卡券用户信息补全任务
// * 对应 C#: Mc.CardVoucher.TaskService.MakeUpCouponInfo.CouponUserComplementTask
// */
//@Slf4j
//@Service
//public class CouponUserComplementTask {
//
//    /**
//     * 任务最多执行次数
//     */
//    private static final int EXECUTE_COUNT = 20;
//
//    /**
//     * 每次获取的数据条数
//     */
//    private static final int LIMIT = 1000;
//
//    @Autowired
//    private CardVoucherInfoRepository cardVoucherInfoRepository;
//
//    @Autowired
//    private CouponUserComplementTaskRepository couponUserComplementTaskRepository;
//
//    @Autowired
//    private MakeUpUtil makeUpUtil;
//
//    /**
//     * 用户信息补全
//     * @param id 分割批次的任务ID
//     * @return 当前批次的最大任务ID
//     */
//    public long mcutProcess(long id) {
//        // 基本数据获取及验证
//        List<CouponUserComplementTaskEntity> taskList = couponUserComplementTaskRepository.getPending(id, LIMIT);
//        if (taskList == null || taskList.isEmpty()) {
//            return 0;
//        }
//
//        // 取得当前批次的最大任务ID
//        long preMaxTaskId = taskList.stream()
//                .mapToLong(CouponUserComplementTaskEntity::getId)
//                .max()
//                .orElse(0);
//
//        // 获取任务对应的券集合
//        List<Long> cviIds = taskList.stream()
//                .map(CouponUserComplementTaskEntity::getCviid)
//                .collect(Collectors.toList());
//        List<CardVoucherInfo> cviList = cardVoucherInfoRepository.getListByIds(cviIds);
//
//        // 需要执行和处理的卡券整理
//        List<CardVoucherInfo> cviListNeedMake = new ArrayList<>();
//        for (CouponUserComplementTaskEntity task : taskList) {
//            CardVoucherInfo cvi = cviList.stream()
//                    .filter(x -> x.getId().equals(task.getCviid()))
//                    .findFirst()
//                    .orElse(null);
//
//            // 没有找到对应卡券 或者 已经有会员卡号、手机号、昵称的卡券，不需要再做补全
//            if (cvi == null ||
//                (cvi.getCardNo() != null && !cvi.getCardNo().isEmpty() &&
//                 cvi.getMobile() != null && !cvi.getMobile().isEmpty() &&
//                 cvi.getNickName() != null && !cvi.getNickName().isEmpty())) {
//                // 物理删除任务（表示该卡券信息已经完整补全，不需要再处理了）
//                Long taskId = taskList.stream()
//                        .filter(x -> x.getCviid().equals(cvi.getId()))
//                        .findFirst()
//                        .map(CouponUserComplementTaskEntity::getId)
//                        .orElse(null);
//                if (taskId != null) {
//                    couponUserComplementTaskRepository.deleteById(taskId);
//                }
//                continue;
//            }
//            cviListNeedMake.add(cvi);
//        }
//
//        // 遍历卡券列表，执行更新操作
//        makeUpUtil.makeUpUserInfo(cviListNeedMake);
//
//        // 将当前任务标识为已处理
//        List<Long> taskIds = taskList.stream()
//                .map(CouponUserComplementTaskEntity::getId)
//                .collect(Collectors.toList());
//        couponUserComplementTaskRepository.updateProcess(taskIds);
//
//        // 下一批
//        if (taskList.size() >= LIMIT) {
//            try {
//                Thread.sleep(10);
//            } catch (InterruptedException e) {
//                log.error("线程休眠被中断", e);
//                Thread.currentThread().interrupt();
//            }
//            return mcutProcess(preMaxTaskId);
//        }
//
//        return preMaxTaskId;
//    }
//}

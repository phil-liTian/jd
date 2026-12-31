//package com.jd.mallcoo.cardvoucher.ts.service.makeupcouponinfo;
//
//import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
//import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CardVoucherInfoRepository;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
//import org.springframework.stereotype.Service;
//
//import java.time.LocalDateTime;
//import java.util.ArrayList;
//import java.util.List;
//import java.util.Map;
//import java.util.stream.Collectors;
//
///**
// * 卡券用户信息补全 帮助类
// * 对应 C#: Mc.CardVoucher.TaskService.MakeUpUtil
// */
//@Slf4j
//@Service
//public class MakeUpUtil {
//
//    @Autowired
//    private CardVoucherInfoRepository cardVoucherInfoRepository;
//
//    /**
//     * 调用用户接口获取用户信息，并将对应卡券补全
//     * @param couponList 卡券实体集合
//     */
//    public void makeUpUserInfo(List<CardVoucherInfo> couponList) {
//        if (couponList == null || couponList.isEmpty()) {
//            return;
//        }
//
//        // 按 UserID 和 MallID 分组
//        Map<String, List<CardVoucherInfo>> couponListGroupBy = couponList.stream()
//                .collect(Collectors.groupingBy(c -> c.getUserId() + "_" + c.getMallId()));
//
//        // TODO: 调用用户服务批量获取用户信息
//        // 原 C# 代码：
//        // GetUserBatchRequest userBatchRequest = new GetUserBatchRequest() { GetList = new List<GetUserBatchModel>() };
//        // var useBatch = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(userBatchRequest);
//        // 需要迁移用户服务调用逻辑
//
//        log.info("待补全用户信息的卡券数量: {}", couponList.size());
//
//        // 临时实现：直接返回，等待用户服务接入
//        // 实际实现应该调用用户服务获取用户信息后执行更新
//
//        for (Map.Entry<String, List<CardVoucherInfo>> entry : couponListGroupBy.entrySet()) {
//            List<CardVoucherInfo> groupCoupons = entry.getValue();
//
//            // 获取该组所有卡券ID
//            List<Long> couponIds = groupCoupons.stream()
//                    .map(CardVoucherInfo::getId)
//                    .collect(Collectors.toList());
//
//            // TODO: 从用户服务获取用户信息
//            // String userId = entry.getKey().split("_")[0];
//            // UserInfo userInfo = userService.getUserInfo(userId);
//
//            // 构建更新操作
//            Update update = new Update();
//            update.set("updateTime", LocalDateTime.now());
//
//            // TODO: 根据用户服务返回的信息更新字段
//            // if (userInfo != null) {
//            //     if (userInfo.getNickName() != null && !userInfo.getNickName().isEmpty()) {
//            //         update.set("nickName", userInfo.getNickName());
//            //     }
//            //     if (userInfo.getMobile() != null && !userInfo.getMobile().isEmpty()) {
//            //         update.set("mobile", userInfo.getMobile());
//            //     }
//            //     if (userInfo.getCardNo() != null && !userInfo.getCardNo().isEmpty()) {
//            //         update.set("cardNo", userInfo.getCardNo());
//            //     }
//            // }
//
//            // 执行批量更新
//            cardVoucherInfoRepository.updateManyByIds(couponIds, update);
//        }
//    }
//
//    /**
//     * 构建用户批量查询请求（待实现）
//     */
//    private void buildUserBatchRequest(List<CardVoucherInfo> couponList) {
//        // TODO: 实现用户批量查询请求构建
//        // 参考原 C# 代码：
//        // GetUserBatchRequest request = new GetUserBatchRequest();
//        // foreach (var item in couponListGroupBy) {
//        //     request.getList().add(new GetUserBatchModel() {
//        //         mallId = item.getKey().getValue(),
//        //         paraType = 1, // 1: userid
//        //         paraValue = String.valueOf(item.getKey().getKey()),
//        //         refId = String.valueOf(item.getKey().getKey())
//        //     });
//        // }
//    }
//}

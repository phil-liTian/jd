package com.jd.mallcoo.task.core.service.baseinfocomplement.complement;

import com.jd.mallcoo.common.apidto.user.response.UserBatchCModel;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.othersys.Mall;
import com.jd.mallcoo.pojo.taskz.RecordIDTask;
import com.jd.mallcoo.task.core.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.task.core.service.baseinfocomplement.ComplementCommon;
import com.jd.mallcoo.task.core.service.baseinfocomplement.IBaseInfoComplement;
import com.jd.mallcoo.task.core.service.baseinfocomplement.UserMakeUpUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.util.*;

/**
 * 券表 用户及商场信息补全
 */
@Component
public class CouponComplement implements IBaseInfoComplement {

    /**
     * 信息补全帮助类
     */
    @Autowired
    private ComplementCommon complementCommon;

    /**
     * 券表 仓储
     */
    @Autowired
    private CardVoucherInfoRepository couponRepo;

    @Autowired
    private UserMakeUpUtil userMakeUpUtil;

    @Override
    public void complement(RecordIDTask record, int limit) {
        // 获取一批券数据
        long maxID = Long.parseLong(record.getDataID());
        List<CardVoucherInfo> couponList = couponRepo.getListByMaxID(maxID, limit);
        if (couponList.isEmpty()) {
            return;
        }

        // 获取其对应的用户信息
        Map<String, UserBatchCModel> userBatch = userMakeUpUtil.getUserInfo(couponList);

        // 更新表中的用户和商场信息
        for (CardVoucherInfo coupon : couponList) {
            // 获取用户信息补全的Update
            Map<String, Object> userUpdateMap = userMakeUpUtil.getUserUpdate(userBatch, coupon);
            // 获取商场信息补全的Update
            Map<String, Object> mallUpdateMap = getMallUpdate(coupon);

            makeUpInfo(coupon.getId(), userUpdateMap, mallUpdateMap);
        }

        // 记录本次执行批次
        String dataID = couponList.stream().max(Comparator.comparing(CardVoucherInfo::getId)).get().getId() + "";
        complementCommon.recordUpdate(record, dataID);
    }

    /**
     * 补全券上面的相关信息
     *
     * @param couponID      券ID
     * @param userUpdateMap 用户信息Update
     * @param mallUpdateMap 商场信息Update
     */
    private void makeUpInfo(long couponID, Map<String, Object> userUpdateMap,
                            Map<String, Object> mallUpdateMap) {
        // 合并各个Update
        Map<String, Object> allUpdateMap = new HashMap<>();
        if (userUpdateMap != null && !userUpdateMap.isEmpty()) {
            allUpdateMap.putAll(userUpdateMap);
        }
        if (mallUpdateMap != null && !mallUpdateMap.isEmpty()) {
            allUpdateMap.putAll(mallUpdateMap);
        }

        if (allUpdateMap.isEmpty()) {
            return;
        }

        allUpdateMap.putIfAbsent("UpdateTime", LocalDateTime.now());

        couponRepo.makeUpInfo(couponID, allUpdateMap);
    }

    /**
     * 拼接修改商场信息的Update
     *
     * @param coupon 券信息
     * @return Update定义列表
     */
    private Map<String, Object> getMallUpdate(CardVoucherInfo coupon) {
        Map<String, Object> updateMap = new HashMap<>();

        if (coupon.getMallID() <= 0 || !isNullOrEmpty(coupon.getMallName())) {
            return updateMap;
        }

        Mall mall = complementCommon.getMallByID(coupon.getMallID());
        if (mall == null) {
            return updateMap;
        }

        updateMap.put("MallName", mall.getName());

        return updateMap;
    }

    @Override
    public String getTypeID() {
        return "CouponMallInfoTask";
    }

    /**
     * 判断字符串是否为空或null
     *
     * @param str 字符串
     * @return 是否为空或null
     */
    private boolean isNullOrEmpty(String str) {
        return str == null || str.isEmpty();
    }
}
package com.jd.mallcoo.task.core.service.baseinfocomplement.complement;

import com.jd.mallcoo.common.apidto.user.response.UserBatchCModel;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.taskz.CouponUserComplementTask;
import com.jd.mallcoo.pojo.taskz.RecordIDTask;
import com.jd.mallcoo.task.core.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.task.core.repository.taskz.CouponUserComplementTaskRepository;
import com.jd.mallcoo.task.core.service.baseinfocomplement.ComplementCommon;
import com.jd.mallcoo.task.core.service.baseinfocomplement.IBaseInfoComplement;
import com.jd.mallcoo.task.core.service.baseinfocomplement.UserMakeUpUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.util.Comparator;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 券表 核销后的用户信息再次补全
 */
@Component
public class CouponUseComplement implements IBaseInfoComplement {

    /**
     * 信息补全帮助类
     */
    @Autowired
    private ComplementCommon complementCommon;

    /**
     * 券用户信息补全任务表仓储
     */
    @Autowired
    private CouponUserComplementTaskRepository couponUserComplementRep;

    /**
     * 券表 仓储
     */
    @Autowired
    private CardVoucherInfoRepository couponRepo;

    @Autowired
    private UserMakeUpUtil userMakeUpUtil;

    @Override
    public void complement(RecordIDTask record, int limit) {
        // 获取一批任务数据
        List<CouponUserComplementTask> taskList = couponUserComplementRep.getPending(Long.parseLong(record.getDataID()), limit);
        if (taskList.isEmpty()) {
            return;
        }

        // 获取任务数据对应的券数据
        List<Long> couponIds = taskList.stream().map(CouponUserComplementTask::getCVIID).collect(Collectors.toList());
        List<CardVoucherInfo> couponList = couponRepo.getComplementListByIDs(couponIds);

        // 获取其对应的用户信息
        Map<String, UserBatchCModel> userBatch = userMakeUpUtil.getUserInfo(couponList);

        // 更新表中的用户信息
        for (CardVoucherInfo coupon : couponList) {
            // 获取用户信息补全的Update
            Map<String, Object> updateMap = userMakeUpUtil.getUserUpdate(userBatch, coupon);

            updateMap.put("UpdateTime",LocalDateTime.now());
            couponRepo.makeUpInfo(coupon.getId(), updateMap);
        }

        // 记录本次执行批次
        String dataID = taskList.stream().max(Comparator.comparing(CouponUserComplementTask::getId)).get().getId() + "";
        complementCommon.recordUpdate(record, dataID);
    }

    @Override
    public String getTypeID() {
        return "CouponUseUserInfoComplement";
    }
}
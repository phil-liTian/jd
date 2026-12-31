package com.jd.mallcoo.task.core.service.baseinfocomplement.complement;

import com.jd.mallcoo.pojo.info.CouponLifeCycle;
import com.jd.mallcoo.pojo.othersys.Mall;
import com.jd.mallcoo.pojo.taskz.RecordIDTask;
import com.jd.mallcoo.task.core.repository.coupon.CouponLifeCycleRepository;
import com.jd.mallcoo.task.core.service.baseinfocomplement.ComplementCommon;
import com.jd.mallcoo.task.core.service.baseinfocomplement.IBaseInfoComplement;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.Comparator;
import java.util.List;

/**
 * 券生命周期表 商场信息补全处理
 */
@Component
public class CouponLifeComplement implements IBaseInfoComplement {

    /**
     * 商场信息补全帮助类
     */
    @Autowired
    private ComplementCommon complementCommon;

    /**
     * 券生命周期仓储
     */
    @Autowired
    private CouponLifeCycleRepository couponLifeRepo;

    @Override
    public void complement(RecordIDTask record, int limit) {
        // 获取一批券生命周期数据
        List<CouponLifeCycle> couponLifeList = couponLifeRepo.getListByMaxID(record.getDataID(), limit);
        if (couponLifeList.isEmpty()) {
            return;
        }

        // 更新表中的商场信息
        for (CouponLifeCycle couponLife : couponLifeList) {
            if (couponLife.getOperatMallID() <= 0 || !isNullOrEmpty(couponLife.getOperatMallName())) {
                continue;
            }

            Mall mall = complementCommon.getMallByID(couponLife.getOperatMallID());
            if (mall == null) {
                continue;
            }

            couponLifeRepo.updateMallInfo(couponLife.getId(), mall.getName());
        }

        // 记录本次执行批次
        String dataID = couponLifeList.stream().max(Comparator.comparing(CouponLifeCycle::getId)).get().getId();
        complementCommon.recordUpdate(record, dataID);
    }

    @Override
    public String getTypeID() {
        return "CouponLifeMallInfoTask";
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
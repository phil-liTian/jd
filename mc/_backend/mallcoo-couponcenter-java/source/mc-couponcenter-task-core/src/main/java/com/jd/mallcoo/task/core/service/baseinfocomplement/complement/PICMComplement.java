package com.jd.mallcoo.task.core.service.baseinfocomplement.complement;

import com.jd.mallcoo.pojo.othersys.Mall;
import com.jd.mallcoo.pojo.rule.PutInCouponManage;
import com.jd.mallcoo.pojo.taskz.RecordIDTask;
import com.jd.mallcoo.task.core.repository.rule.PutInCouponManageRepository;
import com.jd.mallcoo.task.core.service.baseinfocomplement.ComplementCommon;
import com.jd.mallcoo.task.core.service.baseinfocomplement.IBaseInfoComplement;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.Comparator;
import java.util.List;

/**
 * 投放表 商场信息补全处理
 */
@Component
public class PICMComplement implements IBaseInfoComplement {

    /**
     * 商场信息补全帮助类
     */
    @Autowired
    private ComplementCommon complementCommon;

    /**
     * 投放表仓储
     */
    @Autowired
    private PutInCouponManageRepository picmRepo;

    @Override
    public void complement(RecordIDTask record, int limit) {
        // 获取一批投放数据
        long maxID = Long.parseLong(record.getDataID());
        List<PutInCouponManage> picmList = picmRepo.getListByMaxID(maxID, limit);
        if (picmList.isEmpty()) {
            return;
        }

        // 更新投放表中的商场信息
        for (PutInCouponManage picm : picmList) {
            if (picm.getMallID() <= 0 || !isNullOrEmpty(picm.getMallName())) {
                continue;
            }

            Mall mall = complementCommon.getMallByID(picm.getMallID());
            if (mall == null) {
                continue;
            }

            picmRepo.updateMallInfo(picm.getId(), mall.getName());
        }

        // 记录本次执行批次
        String dataID = picmList.stream().max(Comparator.comparing(PutInCouponManage::getId)).get().getId() + "";
        complementCommon.recordUpdate(record, dataID);
    }

    @Override
    public String getTypeID() {
        return "PICMMallInfoTask";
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
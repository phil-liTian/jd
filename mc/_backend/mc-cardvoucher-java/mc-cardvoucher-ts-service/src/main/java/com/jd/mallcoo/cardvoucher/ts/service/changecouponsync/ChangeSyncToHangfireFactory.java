package com.jd.mallcoo.cardvoucher.ts.service.changecouponsync;

import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import com.jd.mallcoo.cardvoucher.mp.business.ObjectFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 券变更接口后续补全任务压入Hangfire 工厂
 */
@Component
public class ChangeSyncToHangfireFactory {

    private final ObjectFactory objectFactory;

    @Autowired
    public ChangeSyncToHangfireFactory(ObjectFactory objectFactory) {
        this.objectFactory = objectFactory;
    }

    /**
     * 获取对应变更类别的处理对象
     *
     * @param changeType 券变更类别
     * @return 处理对象
     */
    public IChangeSyncToHangfire get(CouponChangeType changeType) {
        List<IChangeSyncToHangfire> syncToHangfires = objectFactory.getInsByInterface(IChangeSyncToHangfire.class);
        return syncToHangfires.stream()
                .filter(x -> x.getChangeType() == changeType)
                .findFirst()
                .orElse(null);
    }
}

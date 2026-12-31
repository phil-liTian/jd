//package com.jd.mallcoo.cardvoucher.ts.service.usestatenotifyservice;
//
//import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
//import com.jd.mallcoo.cardvoucher.mp.business.ObjectFactory;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Component;
//
//import java.util.List;
//
///**
// * 券变更通知业务 工厂
// */
//@Component
//public class UseStateNotifyFactory {
//
//    private final ObjectFactory objectFactory;
//
//    @Autowired
//    public UseStateNotifyFactory(ObjectFactory objectFactory) {
//        this.objectFactory = objectFactory;
//    }
//
//    /**
//     * 获取对应变更类别的处理对象
//     *
//     * @param changeType 券变更类别
//     * @return 处理对象
//     */
//    public IUseStateNotify get(CouponChangeType changeType) {
//        List<IUseStateNotify> instances = objectFactory.getInsByInterface(IUseStateNotify.class);
//        return instances.stream()
//                .filter(x -> x.getChangeType() == changeType)
//                .findFirst()
//                .orElse(null);
//    }
//}

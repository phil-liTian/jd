//package com.jd.mallcoo.cardvoucher.clientapp.service.shared;
//
//import com.jd.mallcoo.cardvoucher.clientapp.repository.shared.MallConfigRepository;
//import com.jd.mallcoo.spmall.pojo.MallConfig;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Service;
//
///**
// * 商场配置表-服务
// * 对应 C#: MallConfigService
// */
//@Service
//public class MallConfigService {
//
//    @Autowired
//    private MallConfigRepository mallConfigRepository;
//
//    /**
//     * 获取商场配置信息
//     *
//     * @param mallID 商场ID
//     * @return 商场配置
//     */
//    public MallConfig get(Long mallID) {
//        return mallConfigRepository.getByMallID(mallID);
//    }
//}

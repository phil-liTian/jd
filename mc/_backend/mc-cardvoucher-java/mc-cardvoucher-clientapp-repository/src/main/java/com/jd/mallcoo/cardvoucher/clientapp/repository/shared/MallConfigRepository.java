//package com.jd.mallcoo.cardvoucher.clientapp.repository.shared;
//
//import com.jd.mallcoo.cardvoucher.repository.mongo.MallBaseRepository;
//import com.jd.mallcoo.spmall.pojo.MallConfig;
//import org.springframework.data.mongodb.core.query.Criteria;
//import org.springframework.data.mongodb.core.query.Query;
//import org.springframework.stereotype.Repository;
//
//import java.util.ArrayList;
//import java.util.List;
//
///**
// * 商场配置表-仓储
// * 对应 C#: MallConfigRepo
// */
//@Repository
//public class MallConfigRepository extends MallBaseRepository<MallConfig, Long> {
//
//    /**
//     * 根据商场ID获取配置
//     *
//     * @param mallID 商场ID
//     * @return 商场配置
//     */
//    public MallConfig getByMallID(Long mallID) {
//        List<Criteria> criteriaList = new ArrayList<>();
//        criteriaList.add(Criteria.where("MallID").is(mallID));
//
//        Query query = Query.query(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
//        return get(query);
//    }
//}

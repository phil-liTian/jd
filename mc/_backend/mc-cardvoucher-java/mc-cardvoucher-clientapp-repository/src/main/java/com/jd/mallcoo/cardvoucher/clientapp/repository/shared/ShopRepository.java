//package com.jd.mallcoo.cardvoucher.clientapp.repository.shared;
//
//import com.jd.mallcoo.cardvoucher.repository.mongo.MallBaseRepository;
//import com.jd.mallcoo.spmall.pojo.Shop;
//import org.springframework.data.mongodb.core.query.Criteria;
//import org.springframework.data.mongodb.core.query.Query;
//import org.springframework.stereotype.Repository;
//
//import java.util.List;
//
///**
// * 商户仓储
// * 对应 C#: ShopRepo (MallSPBaseRepository_Mongo)
// */
//@Repository
//public class ShopRepository extends MallBaseRepository<Shop, Long> {
//
//    /**
//     * 批量获取指定商户对应的业态
//     *
//     * @param mallID 商场ID
//     * @param ids    商户ID集合
//     * @return 商户列表
//     */
//    public List<Shop> getListByIds(Long mallID, List<Long> ids) {
//        Query query = Query.query(
//            Criteria.where("MallID").is(mallID)
//                .and("_id").in(ids)
//        );
//        query.fields().include("_id").include("CommercialTypeID").include("CommercialTypeName");
//
//        return getList(query);
//    }
//
//    /**
//     * 根据ID获取对应的商户名称
//     *
//     * @param mallID 商场ID
//     * @param shopID 商户ID
//     * @return 商户名称
//     */
//    public String getNameByID(Long mallID, Long shopID) {
//        Query query = Query.query(
//            Criteria.where("MallID").is(mallID)
//                .and("_id").is(shopID)
//        );
//        query.fields().include("_id").include("Name");
//
//        Shop shop = get(query);
//        if (shop != null) {
//            return shop.getName();
//        }
//
//        return "";
//    }
//}

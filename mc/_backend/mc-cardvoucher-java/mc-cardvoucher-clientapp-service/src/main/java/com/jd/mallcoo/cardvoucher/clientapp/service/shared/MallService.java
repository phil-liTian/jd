//package com.jd.mallcoo.cardvoucher.clientapp.service.shared;
//
//import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.mall.model.GetMallResponse;
//import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.mall.model.MallModel;
//import com.jd.mallcoo.cardvoucher.clientapp.repository.shared.MallRepository;
//import com.jd.mallcoo.cardvoucher.clientapp.repository.shared.ShopRepository;
//import com.jd.mallcoo.spmall.pojo.group.Mall;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.data.mongodb.core.query.Criteria;
//import org.springframework.data.mongodb.core.query.Query;
//import org.springframework.stereotype.Service;
//
///**
// * 商场服务
// * 对应 C#: Mc.CardVoucher.ClientApp.Service.Shared.MallService
// */
//@Service
//public class MallService {
//
//    /**
//     * 商场信息-仓储
//     */
//    @Autowired
//    private MallRepository mallRepository;
//
//    /**
//     * 商户-仓储
//     */
//    @Autowired
//    private ShopRepository shopRepository;
//
//    /**
//     * 商场详情
//     *
//     * @param mallID 商场ID
//     * @return 商场详情响应
//     */
//    public GetMallResponse get(Long mallID) {
//        GetMallResponse result = new GetMallResponse();
//        // 根据商场ID和状态查询 (C#: x.ID == mallID && x.Status == Mc.Mall.Enum.Status.Normal)
//        Query query = Query.query(
//            Criteria.where("_id").is(mallID)
//                .and("status").is(1) // Normal = 1
//        );
//        Mall item = mallRepository.get(query);
//        if (item != null) {
//            result.setData(getData(item));
//        }
//        return result;
//    }
//
//    /**
//     * 转换商场数据为模型
//     *
//     * @param mall 商场实体
//     * @return 商场模型
//     */
//    private MallModel getData(Mall mall) {
//        MallModel model = new MallModel();
//        model.setId(mall.getId());
//        model.setName(mall.getName());
//        model.setLogo(mall.getLogo());
//        model.setEnName(mall.getEnName());
//        model.setAddress(mall.getAddress());
//        model.setDistrict(mall.getDistrict());
//        model.setTelphone(mall.getTelphone());
//        model.setPhoto(mall.getPhoto());
//        model.setCity(mall.getCity());
//        model.setDesc(mall.getDesc());
//        return model;
//    }
//
//    /**
//     * 根据ID获取对应的商户名称
//     *
//     * @param mallID 商场ID
//     * @param shopID 商户ID
//     * @return 商户名称
//     */
//    public String getShopNameByID(Long mallID, Long shopID) {
//        return shopRepository.getNameByID(mallID, shopID);
//    }
//}

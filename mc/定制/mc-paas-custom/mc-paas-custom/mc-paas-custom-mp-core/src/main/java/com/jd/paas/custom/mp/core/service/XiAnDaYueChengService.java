package com.jd.paas.custom.mp.core.service;

import cn.hutool.core.util.StrUtil;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.EasyExcelUtils;
import com.jd.paas.custom.mp.contract.request.xadyc.*;
import com.jd.paas.custom.mp.core.repository.mongo.xadyc.*;
import com.jd.paas.custom.pojo.mongo.xadyc.*;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.io.InputStream;
import java.util.List;
import java.util.function.Consumer;

@Service
public class XiAnDaYueChengService {

    @Autowired
    private XADYCMemberDiscountRepository xadycMemberDiscountRepository;

//    @Resource
//    private IRepository<XADYCTongShouShop> xadycTongShouShopIRepository;

    protected Criteria createMallIdCriteria(Long mallID){
        return  Criteria.where("MallID").is(mallID).and(DBConst.IS_DEL).is(false);

    }
    protected Criteria contain(Criteria criteria,String key,String val) {
        if(!StrUtil.isBlank(val)){
            return criteria.and(key).regex(String.format(".*%s.*", val));
        }
        return criteria;
    }
    public Boolean saveXADYCMemberDiscount(SaveXADYCMemberDiscountRequest request, Boolean isImport) {
        if (!isImport) {
            if (request.getId() == 0) {
                var where = createMallIdCriteria(request.getMallID());
                where.and("Brands").is(request.getBrands());
                var count = xadycMemberDiscountRepository.count(where);
                if (count > 0) {
                    throw new BizException(0, String.format("已存在品牌为%s的数据", request.getBrands()));
                }
            }
        }
        var where = createMallIdCriteria(request.getMallID());
        where.and("Brands").is(request.getBrands());
        XADYCMemberDiscount entity = xadycMemberDiscountRepository.queryOne(where);
        var id = 0L;
        if (entity != null) {
            id = entity.getId();
            entity = entity.CreateEntity();
        } else {
            entity = XADYCMemberDiscount.CreateEntity(XADYCMemberDiscount.class);
        }
        BeanUtils.copyProperties(request, entity);
        entity.setId(id);
        entity.setMallid(request.getMallID());
        ServiceUtil.defaultVal(entity);
        xadycMemberDiscountRepository.saveEntity(entity);
        return true;
    }

    public Boolean delXADYCMemberDiscount(IdRequest request) {

        XADYCMemberDiscount t = XADYCMemberDiscount.CreateEntity(XADYCMemberDiscount.class);
        t.setId(request.getId());
        t.setDel(true);
        ServiceUtil.defaultVal(t);
        xadycMemberDiscountRepository.saveEntity(t);
        return true;
    }

    public Pager<MemberDiscountResponse> getMemberDiscountList(MemberDiscountListRequest request) {
        var where = createMallIdCriteria(request.getMallID());
        if (!StrUtil.isBlank(request.getBrands())) {
            where = contain(where, "Brands", request.getBrands());
        }
        if (!StrUtil.isBlank(request.getStoreLocation())) {
            where = contain(where, "StoreLocation", request.getStoreLocation());
        }
        if (!StrUtil.isBlank(request.getFloor())) {
            where = contain(where, "Floor", request.getFloor());
        }
        com.jd.paas.custom.mp.contract.base.BasePageRequest basePageRequest = new com.jd.paas.custom.mp.contract.base.BasePageRequest();
        basePageRequest.setPageIndex(request.getPageIndex());
        basePageRequest.setPageSize(request.getPageSize());
        return xadycMemberDiscountRepository.getPageList(where, basePageRequest, DBConst.ID, Sort.Direction.DESC, MemberDiscountResponse.class, null);
    }

    private Consumer<List<ImportXADYCMemberDiscountRequest>> bathsaveWhiteUser(Long mallid) {
        return list -> {
            for (var item : list) {
                SaveXADYCMemberDiscountRequest request = new SaveXADYCMemberDiscountRequest();
                BeanUtils.copyProperties(item, request);
                request.setMallID(mallid);
                request.setStoreLocation(item.getStoreLocation());
                request.setPointPay(item.getPointPay());
                saveXADYCMemberDiscount(request, true);
            }
        };
    }


    public Boolean importXADYCMemberDiscount(InputStream inputStream, Long mallid) {
        EasyExcelUtils.handle2(inputStream, 0, 1, bathsaveWhiteUser(mallid), ImportXADYCMemberDiscountRequest.class);
        return true;
    }

//    public TSShopIdResponse getTSShopIds(BaseMallIDRequest request) {
//        TSShopIdResponse response = new TSShopIdResponse();
//        var entity = xadycTongShouShopIRepository.queryOneByMallId(request.getMallID());
//        if (entity == null) {
//            return new TSShopIdResponse() {{
//                setShopIds(new ArrayList<>());
//            }};
//        }
//        BeanUtils.copyProperties(entity, response);
//        return response;
//    }
//
//    public Boolean saveTSShopIds(SaveTSShopIdsRequest request) {
//        var entity = xadycTongShouShopIRepository.queryOneByMallId(request.getMallID());
//        if (entity == null) {
//            entity = XADYCTongShouShop.CreateEntity(XADYCTongShouShop.class);
//        } else {
//            entity = entity.CreateEntity();
//        }
//        entity.setShopIds(request.getShopids());
//        defaualVal(entity, request);
//        xadycTongShouShopIRepository.saveEntity(entity);
//        customExtConfigClient.AddMallExtentionConfig(new AddMallExtentionConfigRequest() {{
//            setMallID(request.getMallID());
//            setConfigKey("TSSHOPLIST");
//            setConfigValue(JsonUtil.obj2String(request.getShopids()));
//            setDescription("统收商户id");
//            setOpertor(getCurrUser().getName());
//            setOpetorID(getCurrUser().getId());
//        }});
//        return true;
//    }
}

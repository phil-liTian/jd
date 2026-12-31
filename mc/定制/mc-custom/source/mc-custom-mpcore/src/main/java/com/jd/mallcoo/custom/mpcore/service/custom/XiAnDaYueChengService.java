package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xadyc.*;
import com.jd.mallcoo.custom.mpcore.client.custom.CustomExtConfigClient;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.AddMallExtentionConfigRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.IRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xadyc.XADYCMemberDiscountRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.EasyExcelUtils;
import com.jd.mallcoo.custom.pojo.mongo.custom.xadyc.XADYCMemberDiscount;
import com.jd.mallcoo.custom.pojo.mongo.custom.xadyc.XADYCTongShouShop;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.io.InputStream;
import java.util.ArrayList;
import java.util.List;
import java.util.function.Consumer;

@Service
public class XiAnDaYueChengService extends ServiceBase {

    @Autowired
    private XADYCMemberDiscountRepository xadycMemberDiscountRepository;

    @Resource
    private IRepository<XADYCTongShouShop> xadycTongShouShopIRepository;

    public Boolean saveXADYCMemberDiscount(SaveXADYCMemberDiscountRequest request, Boolean isImport) {
        if (!isImport) {
            if (request.getId() == 0) {
                var where = createMallIdCriteria(request);
                where.and("Brands").is(request.getBrands());
                var count = xadycMemberDiscountRepository.count(where);
                if (count > 0) {
                    throw new BizException(0, String.format("已存在品牌为%s的数据", request.getBrands()));
                }
            }
        }
        var where = createMallIdCriteria(request);
        where.and("Brands").is(request.getBrands());
        var entity = xadycMemberDiscountRepository.queryOne(where);
        var id = 0L;
        if (entity != null) {
            id = entity.getId();
            entity = entity.CreateEntity();
        } else {
            entity = XADYCMemberDiscount.CreateEntity(XADYCMemberDiscount.class);
        }
        BeanUtils.copyProperties(request, entity);
        entity.setId(id);
        defaualVal(entity, request);
        xadycMemberDiscountRepository.saveEntity(entity);
        return true;
    }

    public Boolean delXADYCMemberDiscount(IdRequest request) {
        return del(xadycMemberDiscountRepository, XADYCMemberDiscount.class, request);
    }

    public Pager<MemberDiscountResponse> getMemberDiscountList(MemberDiscountListRequest request) {
        var where = createMallIdCriteria(request);
        if (!StrUtil.isBlank(request.getBrands())) {
            where = contain(where, "Brands", request.getBrands());
        }
        if (!StrUtil.isBlank(request.getStoreLocation())) {
            where = contain(where, "StoreLocation", request.getStoreLocation());
        }
        if (!StrUtil.isBlank(request.getFloor())) {
            where = contain(where, "Floor", request.getFloor());
        }
        return xadycMemberDiscountRepository.getPage(request.getPageModel(), where, MemberDiscountResponse.class);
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

    public TSShopIdResponse getTSShopIds(BaseMallIDRequest request) {
        TSShopIdResponse response = new TSShopIdResponse();
        var entity = xadycTongShouShopIRepository.queryOneByMallId(request.getMallID());
        if (entity == null) {
            return new TSShopIdResponse() {{
                setShopIds(new ArrayList<>());
            }};
        }
        BeanUtils.copyProperties(entity, response);
        return response;
    }

    public Boolean saveTSShopIds(SaveTSShopIdsRequest request) {
        var entity = xadycTongShouShopIRepository.queryOneByMallId(request.getMallID());
        if (entity == null) {
            entity = XADYCTongShouShop.CreateEntity(XADYCTongShouShop.class);
        } else {
            entity = entity.CreateEntity();
        }
        entity.setShopIds(request.getShopids());
        defaualVal(entity, request);
        xadycTongShouShopIRepository.saveEntity(entity);
        customExtConfigClient.AddMallExtentionConfig(new AddMallExtentionConfigRequest() {{
            setMallID(request.getMallID());
            setConfigKey("TSSHOPLIST");
            setConfigValue(JsonUtil.obj2String(request.getShopids()));
            setDescription("统收商户id");
            setOpertor(getCurrUser().getName());
            setOpetorID(getCurrUser().getId());
        }});
        return true;
    }
}

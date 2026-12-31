package com.jd.paas.custom.api.core.service;

import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.api.contract.request.rental.*;
import com.jd.paas.custom.api.contract.response.rental.*;
import com.jd.paas.custom.api.core.repository.mongo.rental.ShopRentalApplyRepository;
import com.jd.paas.custom.api.core.repository.mongo.rental.ShopRentalConfigRepository;
import com.jd.paas.custom.api.core.repository.mongo.rental.ShopRentalContentRepository;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.pojo.mongo.rental.ShopRentalApply;
import com.jd.paas.custom.pojo.mongo.rental.ShopRentalConfig;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/3/14 14:50
 * @Desc TODO
 */
@Service
public class RentalService {

    @Autowired
    private ShopRentalApplyRepository shopRentalApplyRepository;

    @Autowired
    private ShopRentalConfigRepository shopRentalConfigRepository;

    @Autowired
    private ShopRentalContentRepository shopRentalContentRepository;

    /*报错租赁申请*/
    public boolean saveShopRentalApply(ShopRentalApplyRequest request) {
        ShopRentalApply apply = ShopRentalApply.CreateEntity(ShopRentalApply.class);
        BeanUtils.copyProperties(request, apply);
        apply.setMallid(request.getMallId());
        shopRentalApplyRepository.insert(apply);
        return true;
    }

    /*获取全局配置大图*/
    public String getBigPhoto(BaseMallIdRequest request) {
        Criteria criteria = Criteria.where("ShopRentalType").is(0).and("MallID")
                .is(request.getMallId());
        ShopRentalConfig config = shopRentalConfigRepository.queryOne(criteria);
        if (config != null) {
            return config.getImage();
        }
        return "";
    }

    /*获取配置列表*/
    public List<ShopRentalConfigResponse> getShopRentalConfig(BaseMallIdRequest request) {
        Criteria criteria = Criteria.where("ShopRentalType").ne(0).and("MallID")
                .is(request.getMallId()).and("IsDel").is(false);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "Rank"));
        List<ShopRentalConfig> configs = shopRentalConfigRepository.query(query);
        if (!configs.isEmpty()) {
            List<ShopRentalConfigResponse> shopRentalConfigList = new ArrayList<>();
            for (var item : configs) {
                ShopRentalConfigResponse e = new ShopRentalConfigResponse();
                BeanUtils.copyProperties(item, e);
                shopRentalConfigList.add(e);
            }
            return shopRentalConfigList;
        }
        throw new BizException(0, "未找到配置信息");

    }

    /*获取内容列表*/
    public Pager<ShopRentalContentResponse> getShopRentalContentByConfigID(ShopRentalContentRequest request) {
        Criteria criteria = Criteria.where("ConfigID").is(request.getConfigID()).and("MallID")
                .is(request.getMallId());
        return shopRentalContentRepository.getPage(request.getPage().getPageIndex(),request.getPage().getPageSize(),
                criteria, ShopRentalContentResponse.class,"Rank");
    }


    /*获取内容详情*/
    public ShopRentalContentResponse getShopRentalContentDetailByID(ShopRentalContentDetailRequest request) {
        Criteria criteria = Criteria.where(DBConst.ID).is(request.getContentID()).and("MallID")
                .is(request.getMallId());
        var content = shopRentalContentRepository.queryOne(criteria);
        ShopRentalContentResponse result = ModelConverterUtil.toVo(content, ShopRentalContentResponse.class);// new ShopRentalContentResponse();
        return result;
    }


    /*public BonusConfigResponse getShopRentalApply(BaseMallIdRequest request) {
        ShopRentalApply config = shopRentalApplyRepository.getShopRentalApplyByMallID(request.getMallID());
        if (config == null) {
            throw new BizException(0, "未找到信息");
        }
        BonusConfigResponse result = new BonusConfigResponse();
        BeanUtils.copyProperties(config, result);
        return result;
    }*/
}

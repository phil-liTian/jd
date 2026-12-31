package com.jd.mallcoo.mp.mp.core.business;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.WeixinShareAppRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.weixin.WeixinShareApp;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;

/**
 * 微信分享应用业务服务
 * 对应C#: Mc.Mall.MP.Business.WeixinShareAppBusiness
 */
@Service
public class WeixinShareAppBusiness {

    @Autowired
    private MallRepository mallRepository;

    @Autowired
    private WeixinShareAppRepo weixinShareAppRepo;

    /**
     * 新增或更新
     */
    public void updateOne(WeixinShareApp model, Long userID, String userName) {
        LocalDateTime now = LocalDateTime.now();

        if (model.getId() != null && model.getId() > 0) {
            // 编辑
            WeixinShareApp originModel = weixinShareAppRepo.findById(model.getId());
            if (originModel == null) {
                return;
            }

            originModel.setAppMallID(model.getAppMallID());
            originModel.setMallID(model.getMallID());
            originModel.setUpdateTime(now);
            originModel.setUpdatorID(userID);
            originModel.setUpdator(userName);

            weixinShareAppRepo.update(originModel, userID, userName);
        } else {
            // 新增
            model.setCreateTime(now);
            model.setCreatorID(userID);
            model.setCreator(userName);
            model.setUpdateTime(now);
            model.setUpdatorID(userID);
            model.setUpdator(userName);
            model.setStatus(Status.Normal.getCode());

            weixinShareAppRepo.insert(model, userID, userName);
        }
    }

    /**
     * 删除
     */
    public void deleteAsync(Long id, Long userID, String userName) {
        weixinShareAppRepo.delete(id, userID, userName);
    }

    /**
     * 取得微信公众号所在的商场（用于多商场共用同一公众号）
     */
    public String getAppMallString(Long subMallID) {
        // 查询正常的微信分享应用，且子商场ID不等于主商场ID（表示使用了共用公众号）
        org.springframework.data.mongodb.core.query.Criteria criteria = 
            org.springframework.data.mongodb.core.query.Criteria.where("MallID").is(subMallID)
                .and("Status").is(Status.Normal.getCode());
        org.springframework.data.mongodb.core.query.Query query = 
            org.springframework.data.mongodb.core.query.Query.query(criteria);
        WeixinShareApp model = weixinShareAppRepo.getMongoTemplate().findOne(query, WeixinShareApp.class);

        if (model == null || model.getAppMallID() == null || model.getAppMallID().equals(subMallID)) {
            return "";
        }

        Mall appMall = mallRepository.findByIdAndStatus(model.getAppMallID(), Status.Normal.getCode());
        if (appMall == null) {
            return "";
        }

        return String.format("%s[%d]", appMall.getName(), appMall.getId());
    }
}

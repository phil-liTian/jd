package com.jd.mallcoo.service.core.repository.rule;

import com.jd.mallcoo.enums.basic.CreateLevelType;
import com.jd.mallcoo.enums.basic.LevelType;
import com.jd.mallcoo.enums.basic.PlatformType;
import com.jd.mallcoo.enums.logz.LogType;
import com.jd.mallcoo.pojo.logz.OperatingLog;
import com.jd.mallcoo.pojo.modul.CardVoucherRule;
import com.jd.mallcoo.service.core.repository.logz.OperatingLogRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import javax.annotation.PostConstruct;
import java.time.LocalDateTime;
import java.util.*;
import java.util.concurrent.CompletableFuture;

/**
 * 通用券模板mongodb操作类（支持各券模块）
 */
@Repository
public class CouponRuleGeneralRepository {

    /**
     * 数据操作日志仓储
     */
    @Autowired
    private OperatingLogRepository operatingRepo;

    /**
     * 券模块的mongodb数据库连接对象保存
     */
    private static final Map<Integer, MongoTemplate> ruleRepoDic = new HashMap<>();


    @Autowired
    @Qualifier("couponMongoTemplate")
    private MongoTemplate couponMongoTemplate;

    /**
     * 构造函数
     *
     */
//    public CouponRuleGeneralRepository() {
//        // 只执行一次
//        if (!ruleRepoDic.isEmpty()) {
//            return;
//        }
//
//        initMongo();
//    }

    /**
     * 初始化所有券模块的mongodb数据库对象
     */
    @PostConstruct
    private void initMongo() {
        ruleRepoDic.put(PlatformType.Mallcoo.getCode(),couponMongoTemplate);
    }

    /**
     * 获取要投放的券模板基本信息集合
     *
     * @param platformType 券模块类别
     * @param mallID       商场ID
     * @param groupID      集团ID
     * @param shopID       商户ID（商户券有值）
     * @param ids          券模块的券模板ID
     * @return
     */
    public List<CardVoucherRule> getListByIDs(int platformType, long mallID, long groupID, long shopID, List<Long> ids) {
        MongoTemplate ruleDB = ruleRepoDic.get(platformType);

        Query query = new Query(Criteria.where("_id").in(ids));
        if (mallID > 0 && shopID > 0) {    // 商户层
            query.addCriteria(Criteria.where("MallID").is(mallID)
                    .and("ShopID").is(shopID)
                    .and("LevelType").is(LevelType.Shop.getCode()));
        } else if (mallID > 0) { // 商场层
            query.addCriteria(Criteria.where("MallID").is(mallID));
        } else { // 集团层
            query.addCriteria(Criteria.where("GroupID").is(groupID)
                    .and("LevelType").is(LevelType.Group.getCode())
                    .and("CreateLevelType").is(CreateLevelType.OneSelf.getCode()));
        }

        return ruleDB.find(query, CardVoucherRule.class);
    }

    /**
     * 修改可用库存
     *
     * @param platformType  券模块类别
     * @param id            券模板ID
     * @param storeOverCount 要操作的库存（正数加，负数减）
     * @param mallID        商场ID
     * @param groupID       集团ID
     * @param userID        操作人ID
     * @param userName      操作人名称
     * @return
     */
    public CardVoucherRule operatingStoreOverGount(int platformType, long id, int storeOverCount,
                                                   long mallID, long groupID, long userID, String userName) {
        CardVoucherRule cvr;
        String msg = "";
        try {
            MongoTemplate ruleDB = ruleRepoDic.get(platformType);
            Query query = new Query(Criteria.where("_id").is(id));
            Update update = new Update().inc("StoreOverCount", storeOverCount);

            if (storeOverCount < 0) {
                query.addCriteria(Criteria.where("StoreOverCount").gte(Math.abs(storeOverCount)));
            }

            cvr = ruleDB.findAndModify(query, update, CardVoucherRule.class);
        } catch (Exception e) {
            msg = "更新失败";
            return null;
        } finally {
            // 新增日志
            operatingRepo.add(new OperatingLog(
                    "对ID为【" + id + "】的数据投放操作更新剩余库存【" + storeOverCount + "】",
                    msg,
                    "",
                    groupID,
                    mallID,
                    userID,
                    userName,
                    LocalDateTime.now(),
                    "CardVoucherRule",
                    LogType.UpdateStoreCount.getCode()
            ));
        }
        return cvr;
    }
}

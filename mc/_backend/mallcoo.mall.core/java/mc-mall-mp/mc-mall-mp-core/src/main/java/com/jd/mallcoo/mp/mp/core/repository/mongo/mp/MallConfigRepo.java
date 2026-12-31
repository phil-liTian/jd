package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.MallConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 商场配置 Repository (MP 管理后台)
 * 原 C#: MallConfigRepo
 * 继承: MallBase_OPLog_Repository_Mongo<MallConfig, long>
 * 数据库: SP_Mall (标准版)
 *
 * 注意：数据库字段名使用 @Field 注解值（PascalCase）
 * MallID, ActivityBonusScaler, IsBranWallEnable, BranWallPhoto, RecommendShopList,
 * ShopListDisplayType, ShopCollateList, UpdatorID, Updator
 */
@Repository
public class MallConfigRepo extends SPMallBaseRepository<MallConfig, Long> {

    /** 字段常量定义 */
    private static final String ID = "_id";
    private static final String MALL_ID = "MallID";
    private static final String ACTIVITY_BONUS_SCALER = "ActivityBonusScaler";
    private static final String IS_BRAN_WALL_ENABLE = "IsBranWallEnable";
    private static final String BRAN_WALL_PHOTO = "BranWallPhoto";
    private static final String RECOMMEND_SHOP_LIST = "RecommendShopList";
    private static final String SHOP_LIST_DISPLAY_TYPE = "ShopListDisplayType";
    private static final String SHOP_COLLATE_LIST = "ShopCollateList";
    private static final String KOU_BEI_ORDER_FLOW = "KouBeiOrderFlow";
    private static final String UPDATOR_ID = "UpdatorID";
    private static final String UPDATER = "Updator";
    private static final String UPDATE_TIME = "UpdateTime";

    /**
     * 更新积分换算比例配置
     *
     * @param mallId 商场ID
     * @param scaler 积分换算比例
     * @param updater 更新人
     * @param updaterId 更新人ID
     */
    public void updateBonusScaler(Long mallId, Integer scaler, String updater, Long updaterId) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId));
        Update update = new Update()
                .set(ACTIVITY_BONUS_SCALER, scaler)
                .set(UPDATER, updater)
                .set(UPDATOR_ID, updaterId)
                .set(UPDATE_TIME, LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, MallConfig.class);
    }

    /**
     * 获取积分换算比例配置
     *
     * @param mallId 商场ID
     * @return 积分换算比例
     */
    public Integer getBonusScalerByMallId(Long mallId) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId));
        query.fields().include(ACTIVITY_BONUS_SCALER);
        MallConfig config = get(query);
        return config != null ? config.getActivityBonusScaler() : 0;
    }

    /**
     * 修改商场配置
     *
     * @param entity 商场配置实体
     * @param updater 更新人
     * @param updaterId 更新人ID
     */
    public void updateMallConfig(MallConfig entity, String updater, Long updaterId) {
        Query query = new Query(Criteria.where(ID).is(entity.getId()));

        Update update = new Update()
                .set(IS_BRAN_WALL_ENABLE, entity.getIsBranWallEnable())
                .set(BRAN_WALL_PHOTO, entity.getBranWallPhoto())
                .set(RECOMMEND_SHOP_LIST, entity.getRecommendShopList())
                .set(SHOP_LIST_DISPLAY_TYPE, entity.getShopListDisplayType())
                .set(SHOP_COLLATE_LIST, entity.getShopCollateList())
                .set(UPDATOR_ID, updaterId)
                .set(UPDATER, updater)
                .set(UPDATE_TIME, LocalDateTime.now());

        getMongoTemplate().findAndModify(query, update, MallConfig.class);
    }

    /**
     * 更新商场基础配置（basicSettingEdit使用）
     */
    public void updateBasicConfig(Long mallId, String contract, String remark,
                                  Boolean hasPasswordForVerify, String passwordForVerify,
                                  Boolean isCheckPhoneForLogin, Boolean isComment,
                                  Boolean isAllowChangeMobile, Boolean isRegVerifiCode,
                                  Long updatorId, String updator) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId));
        Update update = new Update()
                .set("Contract", contract)
                .set("Remark", remark)
                .set("HasPasswordForVerify", hasPasswordForVerify)
                .set("PasswordForVerify", passwordForVerify)
                .set("IsCheckPhoneForLogin", isCheckPhoneForLogin)
                .set("IsComment", isComment)
                .set("IsAllowChangeMobile", isAllowChangeMobile)
                .set("IsRegVerifiCode", isRegVerifiCode)
                .set(UPDATOR_ID, updatorId)
                .set(UPDATER, updator)
                .set(UPDATE_TIME, LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
     * 根据商场ID获取配置
     *
     * @param mallId 商场ID
     * @return 商场配置
     */
    public MallConfig getByMallId(Long mallId) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId));
        return get(query);
    }

    /**
     * 更新口碑订单流水
     *
     * @param mallId 商场ID
     * @param kouBeiOrderFlow 口碑订单流水
     * @param updater 更新人
     * @param updaterId 更新人ID
     */
    public void updateKouBeiOrderFlow(Long mallId, String kouBeiOrderFlow, String updater, Long updaterId) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId));
        Update update = new Update()
                .set(KOU_BEI_ORDER_FLOW, kouBeiOrderFlow)
                .set(UPDATER, updater)
                .set(UPDATOR_ID, updaterId)
                .set(UPDATE_TIME, LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, MallConfig.class);
    }

    /**
     * 根据商场ID获取配置（别名方法，保持向后兼容）
     *
     * @param mallID 商场ID
     * @return 商场配置
     */
    public MallConfig findByMallID(Long mallID) {
        return getByMallId(mallID);
    }

    /**
     * 插入商场配置
     */
    public void insert(MallConfig mallConfig) {
        super.insert(mallConfig);
    }

    public void update(MallConfig mallConfig) {
        Query query = new Query(Criteria.where("_id").is(mallConfig.getId()));
        getMongoTemplate().findAndReplace(query,mallConfig);
    }
}

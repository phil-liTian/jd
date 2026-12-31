package com.jd.mallcoo.task.core.repository.coupon;

import com.jd.mallcoo.enums.basic.CouponChangeChannelV2;
import com.jd.mallcoo.enums.basic.PlatformType;
import com.jd.mallcoo.enums.basic.UseCouponState;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.task.core.repository.base.CouponExtBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.aggregation.AggregationUpdate;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.List;
import java.util.Date;
import java.util.Map;

/**
 * 券表 - 仓储
 */
@Repository
public class CardVoucherInfoRepository extends CouponExtBaseRepository<CardVoucherInfo, Long> {

    /**
     * 获取最新的一条数据 - 监控告警使用
     *
     * @return 最新的券信息
     */
    public CardVoucherInfo getLastUpdate() {
        Query query = new Query();
        query.fields().include("_id").include("UpdateTime");
        query.with(Sort.by(Sort.Direction.DESC, "UpdateTime"));

        return super.get(query);
    }

    /**
     * 获取指定一批券ID中的未使用券集合
     *
     * @param ids 券ID集合
     * @return 未使用券集合
     */
    public List<CardVoucherInfo> getListByUseState(List<Long> ids) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").in(ids).and("UseState").is(UseCouponState.Normal.getCode()));

        query.fields().include("_id").include("UseState").include("Name").include("Type")
                .include("EnableTime").include("OverdueTime");

        return super.getList(query);
    }

    /**
     * 获取指定的发券信息
     *
     * @param ids 券ID集合
     * @return 发券信息集合
     */
    public List<CardVoucherInfo> getListBySend(List<Long> ids) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").in(ids));

        query.fields().include("_id").include("MallID").include("UserID").include("TraceID")
                .include("CVRID").include("CouponCenterRuleID").include("PICMID")
                .include("VCode").include("PlatformVCode").include("CenterVCode").include("Type")
                .include("EnableTime").include("OverdueTime").include("BussinessID").include("PlatformType");

        return super.getList(query);
    }

    /**
     * 根据传入ID获取一批券数据【补全用户商场信息任务专用】
     *
     * @param maxID 最大ID
     * @param limit 每批次获取的数据量
     * @return 券数据集合
     */
    public List<CardVoucherInfo> getListByMaxID(long maxID, int limit) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").gt(maxID));

        query.fields().include("_id")
                .include("MallID")
                .include("MallName")
                .include("UserID")
                .include("CardNo")
                .include("Mobile")
                .include("NickName");

        query.with(Sort.by(Sort.Direction.ASC, "_id"));
        query.limit(limit);

        return super.getList(query);
    }

    /**
     * 根据传入ID获取一批券数据【券核销后再次补全用户信息专用】
     *
     * @param ids 券ID集合
     * @return 券数据集合
     */
    public List<CardVoucherInfo> getComplementListByIDs(List<Long> ids) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").in(ids));

        query.fields().include("_id")
                .include("MallID")
                .include("MallName")
                .include("UserID")
                .include("CardNo")
                .include("Mobile")
                .include("NickName");

        return super.getList(query);
    }

    /**
     * 券表的冗余信息补全
     *
     * @param id 券ID
     * @param updateMap 修改的update字典（key：字段名，value：值）
     */
    public void makeUpInfo(long id, Map<String, Object> updateMap) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").is(id));

        Update update = new Update();
        for (var upd : updateMap.entrySet()) {
            update = update.set(upd.getKey(), upd.getValue());
        }

        super.updateOne(query, update);
    }

    /**
     * 更新券表 单张券 使用状态
     *
     * @param mallID 商场ID
     * @param vcode 券码
     * @param platformType 平台类别
     * @param useState 券使用状态
     * @return 更新后的券信息
     */
    public CardVoucherInfo updateUseState(long mallID, String vcode, int platformType, int useState) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID)
                .and("VCode").is(vcode)
                .and("PlatformType").is(platformType));

        Update update = new Update()
                .set("UseState", useState)
                .set("UpdateTime", LocalDateTime.now());

        return super.findOneAndUpdate(query, update);
    }

    /**
     * 将券置为已核销
     *
     * @param mallID 核销商场ID
     * @param mallName 核销商场名称
     * @param vcode 券码
     * @param platformType 券平台
     * @param useState 券使用状态
     * @param useShopID 券使用商户ID
     * @param useShopName 券使用商户名称
     * @param operatorID 券使用人ID
     * @param operatorName 券使用人名称
     * @param operatorTime 券使用时间
     * @param verificationSource 券使用渠道
     * @param posID 券使用POSID
     * @param tradeSerialNo 券使用流水号
     * @param orderNo 订单编号
     * @param thirdOperator 第三方核销人名称
     * @return 更新后的券信息
     */
    public CardVoucherInfo use(long mallID, String mallName, String vcode, int platformType, int useState,
                               long useShopID, String useShopName, long operatorID, String operatorName, LocalDateTime operatorTime,
                               int verificationSource, String posID, String tradeSerialNo, String orderNo, String thirdOperator) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID)
                .and("VCode").is(vcode)
                .and("PlatformType").is(platformType));

        Update update = new Update()
                .set("OperatorMallID", mallID)
                .set("OperatorMallName", mallName)
                .set("OperatorShopID", useShopID)
                .set("OperatorShopName", useShopName)
                .set("OperatorID", operatorID)
                .set("OperatorName", operatorName)
                .set("OperatorTime", operatorTime)
                .set("VerificationSource", verificationSource)
                .set("UseState", useState)
                .set("POSID", posID)
                .set("TradeSerialNo", tradeSerialNo)
                .set("OrderNo", orderNo)
                .set("ThirdOperator", thirdOperator)
                .set("UpdateTime", LocalDateTime.now());

        return super.findOneAndUpdate(query, update);
    }
}
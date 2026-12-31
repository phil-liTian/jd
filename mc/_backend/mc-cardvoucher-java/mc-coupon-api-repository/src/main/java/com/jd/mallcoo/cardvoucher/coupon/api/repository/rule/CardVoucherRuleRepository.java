package com.jd.mallcoo.cardvoucher.coupon.api.repository.rule;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.common.utils.TimeUtil;
import com.jd.mallcoo.cardvoucher.enums.Basic.ActiveStatus;
import com.jd.mallcoo.cardvoucher.enums.Basic.BlevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CheckState;
import com.jd.mallcoo.cardvoucher.enums.Basic.CreateLevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.IndateType;
import com.jd.mallcoo.cardvoucher.enums.Basic.LevelType;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.contract.common.QueryResult;
import com.jd.mallcoo.cardvoucher.dto.v1.rule.param.GetDistributionForGroupRuleRequest;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.log.OperatingLogRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Date;
import java.util.List;

/**
 * 券模板信息仓储
 * 对应 C#: CardVoucherRuleRepositoryAsync (Mc.Coupon.API.Repository.Rule)
 */
@Repository
public class CardVoucherRuleRepository extends CardVoucherBaseRepository<CardVoucherRule, Long> {

    private static final String TABLE_NAME = "CardVoucherRule";

    @Autowired
    private OperatingLogRepository operatingLogRepository;

    /**
     * 修改可用库存
     *
     * @param id             券模板ID
     * @param storeOverCount 可用库存变化量
     * @param mallID         商场ID
     * @param userID         用户ID
     * @param userName       用户姓名
     * @return 更新后的券模板
     */
    public CardVoucherRule operatingStoreOverGount(long id, int storeOverCount, long mallID, long userID, String userName) {
        CardVoucherRule cvr;
        String msg = "";

        try {
            UpdateWrapper<CardVoucherRule> uw = new UpdateWrapper<>();
            uw.eq("id", id);
            uw.setSql("StoreOverCount = StoreOverCount + " + storeOverCount);

            if (storeOverCount < 0) {
                uw.ge("StoreOverCount", Math.abs(storeOverCount));
            }

            QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
            qw.eq("id", id);

            cvr = findOneAndUpdate(qw, uw);
        } catch (Exception e) {
            msg = "更新失败";
            return null;
        } finally {
            // 新增日志
            operatingLogRepository.addLog(mallID, userID, userName,
                    LogType.UpdateStoreCount,
                    "对ID为【" + id + "】的数据更新剩余库存【" + storeOverCount + "】" + msg, "", TABLE_NAME);
        }

        return cvr;
    }

    /**
     * 获取卡券模板信息
     *
     * @param cvrID  卡券模板ID
     * @param mallID 商场ID
     * @return 卡券模板
     */
    public CardVoucherRule getByCVRIDAndMallID(long cvrID, long mallID) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("id", cvrID).eq("MallID", mallID);
        return get(qw);
    }

    /**
     * 获取卡券模板信息
     *
     * @param ruleNO 卡券模板NO
     * @param mallID 商场ID
     * @return 卡券模板
     */
    public CardVoucherRule getByRuleNoAndMallID(String ruleNO, long mallID) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("RuleNo", ruleNO).eq("MallID", mallID);
        return get(qw);
    }

    /**
     * 根据卡券模板ID集合查询
     *
     * @param idList 卡券模板ID集合
     * @return 卡券模板列表
     */
    public List<CardVoucherRule> getListByIDList(List<Long> idList) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.in("id", idList);
        return getList(qw);
    }

    /**
     * 修改库存
     *
     * @param cvrid      卡券模板ID
     * @param storeCount 库存(正数加，负数减)
     * @param mallID     商场ID
     * @param userID     用户ID
     * @param userName   用户姓名
     * @return 更新后的卡券模板
     */
    public CardVoucherRule operatingStoreCount(long cvrid, int storeCount, long mallID, long userID, String userName) {
        CardVoucherRule cvr;
        String msg = "";

        try {
            UpdateWrapper<CardVoucherRule> uw = new UpdateWrapper<>();
            uw.eq("id", cvrid);
            uw.setSql("StoreCount = StoreCount + " + storeCount);
            uw.setSql("StoreOverCount = StoreOverCount + " + storeCount);

            if (storeCount < 0) {
                uw.ge("StoreCount", Math.abs(storeCount));
                uw.ge("StoreOverCount", Math.abs(storeCount));
            }

              QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
            qw.eq("id", cvrid);

            cvr = findOneAndUpdate(qw, uw);
        } catch (Exception e) {
            msg = "更新失败";
            return null;
        } finally {
            // 新增日志
            operatingLogRepository.addLog(mallID, userID, userName, LogType.UpdateStoreCount,
                    "对ID为【" + cvrid + "】的数据更新库存【" + storeCount + "】", msg, TABLE_NAME);
        }

        return cvr;
    }

    /**
     * 根据后台条件获取卡券模板列表
     *
     * @param cvr              卡券模板信息实体
     * @param typeList         券类型列表
     * @param createTimeBegin  创建时间[开始]
     * @param createTimeEnd    创建时间[结束]
     * @param updateTimeBegin  更新时间[开始]
     * @param updateTimeEnd    更新时间[结束]
     * @param checkStatList    审核状态列表
     * @param pageSize         每页大小
     * @param pageIndex        页码
     * @param shopID           商户ID
     * @param isOnlyValidData  是否只查询有效数据
     * @param blevelType       所属方类别
     * @param applyChannelList 适用业务渠道列表
     * @return 卡券模板列表和总数
     */
    public QueryResult<CardVoucherRule> getRules(CardVoucherRule cvr, List<CardVoucherType> typeList,
                                                 LocalDateTime createTimeBegin, LocalDateTime createTimeEnd,
                                                 LocalDateTime updateTimeBegin, LocalDateTime updateTimeEnd,
                                                 CheckState[] checkStatList, int pageSize, int pageIndex,
                                                 Long shopID, boolean isOnlyValidData, BlevelType blevelType,
                                                 List<Integer> applyChannelList) {
        // 取得查询条件
        QueryWrapper<CardVoucherRule> qw = getSelectWhere(cvr, typeList, createTimeBegin, createTimeEnd,
                updateTimeBegin, updateTimeEnd, checkStatList, shopID, isOnlyValidData, blevelType, applyChannelList);

        // 查询当前条件下数据的数量
        long count = count(qw);

        // 跳过的数量
        int skip = (pageIndex - 1) * pageSize;

        // 创建新的QueryWrapper用于分页查询（避免count后的wrapper被污染）
        QueryWrapper<CardVoucherRule> pageQw = getSelectWhere(cvr, typeList, createTimeBegin, createTimeEnd,
                updateTimeBegin, updateTimeEnd, checkStatList, shopID, isOnlyValidData, blevelType, applyChannelList);
        pageQw.orderByDesc("id");
        pageQw.last("LIMIT " + skip + "," + pageSize);

        List<CardVoucherRule> dataList = getList(pageQw);

        return new QueryResult<>(dataList, count);
    }

    /**
     * 获取查询条件
     */
    private QueryWrapper<CardVoucherRule> getSelectWhere(CardVoucherRule cvr, List<CardVoucherType> typeList,
                                 LocalDateTime createTimeBegin, LocalDateTime createTimeEnd,
                                 LocalDateTime updateTimeBegin, LocalDateTime updateTimeEnd,
                                 CheckState[] checkStatList, Long shopID,
                                 boolean isOnlyValidData, BlevelType blevelType,
                                 List<Integer> applyChannelList) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();

        // 根据商场ID或集团ID查询
        if (cvr.getMallID() > 0) {
            qw.eq("MallID", cvr.getMallID());
        } else {
            qw.eq("GroupID", cvr.getGroupID());
        }

        if (cvr.getShopID() > 0) {
            qw.eq("ShopID", cvr.getShopID());
        }

        if (cvr.getState() > 0) {
            qw.eq("State", cvr.getState());
        }

        if (cvr.getConsumerHotline() != null && !cvr.getConsumerHotline().isEmpty()) {
            qw.eq("ConsumerHotline", cvr.getConsumerHotline());
        }

        if (cvr.getCreateID() > 0) {
            qw.eq("CreateID", cvr.getCreateID());
        }

        if (cvr.getCreateName() != null && !cvr.getCreateName().isEmpty()) {
            qw.eq("CreateName", cvr.getCreateName());
        }

        if (createTimeBegin != null && createTimeEnd != null && createTimeBegin.isAfter(TimeUtil.getLocalDateTimeMin()) && createTimeEnd.isAfter(TimeUtil.getLocalDateTimeMin())) {
            qw.ge("CreateTime", createTimeBegin).le("CreateTime", createTimeEnd);
        } else if (createTimeBegin != null && createTimeBegin.isAfter(TimeUtil.getLocalDateTimeMin())) {
            qw.ge("CreateTime", createTimeBegin);
        } else if (createTimeEnd != null && createTimeEnd.isAfter(TimeUtil.getLocalDateTimeMin())) {
            qw.le("CreateTime", createTimeEnd);
        }

        if (updateTimeBegin != null && updateTimeEnd != null && updateTimeBegin.isAfter(TimeUtil.getLocalDateTimeMin()) && updateTimeEnd.isAfter(TimeUtil.getLocalDateTimeMin())) {
            qw.ge("UpdateTime", updateTimeBegin).le("UpdateTime", updateTimeEnd);
        } else if (updateTimeBegin != null && updateTimeBegin.isAfter(TimeUtil.getLocalDateTimeMin())) {
            qw.ge("UpdateTime", updateTimeBegin);
        } else if (updateTimeEnd != null && updateTimeEnd.isAfter(TimeUtil.getLocalDateTimeMin())) {
            qw.le("UpdateTime", updateTimeEnd);
        }

        if (cvr.getName() != null && !cvr.getName().isEmpty()) {
            qw.like("Name", cvr.getName());
        }

        // 券模板编号查询条件
        if (cvr.getRuleNo() != null && !cvr.getRuleNo().isEmpty() && !"-1".equals(cvr.getRuleNo())) {
            qw.like("RuleNo", cvr.getRuleNo());
        }

        // 集团券模板编号
        if (cvr.getGroupRuleNo() != null && !cvr.getGroupRuleNo().isEmpty() && !"-1".equals(cvr.getGroupRuleNo())) {
            qw.like("GroupRuleNo", cvr.getGroupRuleNo());
        }

        // 商户券模板编号
        if (cvr.getShopRuleNo() != null && !cvr.getShopRuleNo().isEmpty() && !"-1".equals(cvr.getShopRuleNo())) {
            qw.like("ShopRuleNo", cvr.getShopRuleNo());
        }

        if (cvr.getType() > 0) {
            qw.eq("Type", cvr.getType());
        } else if (typeList != null && !typeList.isEmpty()) {
            List<Integer> typeCodes = new ArrayList<>();
            for (CardVoucherType type : typeList) {
                typeCodes.add(type.getCode());
            }
            qw.in("Type", typeCodes);
        }

        if (cvr.getVerification() > 0) {
            qw.eq("Verification", cvr.getVerification());
        }

        if (cvr.getIndateType() == IndateType.Fixed.getCode() && cvr.getFixedDateEnd() != null) {
            // orOperator: FixedDateEnd >= value OR FixedDateEnd < epoch
            qw.and(w -> w.ge("FixedDateEnd", cvr.getFixedDateEnd())
                    .or(ow -> ow.lt("FixedDateEnd", new Date(0))));
        }

        if (checkStatList != null && checkStatList.length > 0) {
            List<Integer> stateCodes = new ArrayList<>();
            for (CheckState state : checkStatList) {
                stateCodes.add(state.getCode());
            }
            qw.in("WXCheckState", stateCodes);
        } else {
            qw.eq("WXCheckState", CheckState.Success.getCode());
        }

        if (shopID != null && shopID > 0) {
            qw.eq("JoinShopListID", shopID);
        }

        if (isOnlyValidData) {
            qw.gt("StoreCount", 0);
            qw.gt("StoreOverCount", 0);
            // orOperator: (IndateType=Fixed AND FixedDateEnd>now) OR IndateType=Empty OR IndateType!=Fixed
            qw.and(w -> w
                    .and(inner -> inner.eq("IndateType", IndateType.Fixed.getCode()).gt("FixedDateEnd", LocalDateTime.now()))
                    .or(inner -> inner.eq("IndateType", IndateType.Empty.getCode()))
                    .or(inner -> inner.ne("IndateType", IndateType.Fixed.getCode()))
            );
            qw.eq("ActiveStatus", ActiveStatus.Activated.getCode());
        }

        // 券模板层级查询
        List<BlevelType> blevelList = groupBlevel(blevelType);
        if (!blevelList.isEmpty()) {
            addBlevelCriteria(qw, blevelList);
        }

        // 适用业务
        if (applyChannelList != null && !applyChannelList.isEmpty()) {
            qw.and(w -> w.eq("IsAllApplyBusiness", true)
                    .or(ow -> ow.in("ApplyChannelList", applyChannelList)));
        }

        return qw;
    }

    /**
     * 添加所属方查询条件
     */
    private void addBlevelCriteria(QueryWrapper<CardVoucherRule> qw, List<BlevelType> blevels) {
        if (blevels == null || blevels.isEmpty()) {
            return;
        }

        qw.and(w -> {
            for (int i = 0; i < blevels.size(); i++) {
                BlevelType blevel = blevels.get(i);
                int levelType = getLevelTypeCode(blevel);
                int createLevelType = getCreateLevelTypeCode(blevel);

                if (i == 0) {
                    w.and(inner -> inner.eq("LevelType", levelType).eq("CreateLevelType", createLevelType));
                } else {
                    w.or(inner -> inner.eq("LevelType", levelType).eq("CreateLevelType", createLevelType));
                }
            }
        });
    }

    private int getLevelTypeCode(BlevelType blevel) {
        switch (blevel) {
            case Group:
            case GroupToMall:
                return LevelType.Group.getCode();
            case Mall:
                return LevelType.Mall.getCode();
            case Shop:
            case ShopToMall:
                return LevelType.Shop.getCode();
            default:
                return 0;
        }
    }

    private int getCreateLevelTypeCode(BlevelType blevel) {
        switch (blevel) {
            case Group:
            case Mall:
            case Shop:
                return CreateLevelType.OneSelf.getCode();
            case GroupToMall:
            case ShopToMall:
                return CreateLevelType.Distribution.getCode();
            default:
                return 0;
        }
    }

    /**
     * 组合所属方
     */
    private List<BlevelType> groupBlevel(BlevelType blevel) {
        List<BlevelType> blevelList = new ArrayList<>();

        switch (blevel) {
            case Group:
            case Mall:
            case GroupToMall:
            case Shop:
            case ShopToMall:
                blevelList.add(blevel);
                break;
            case Mall_GroupToMall_ShopToMall:
                blevelList.add(BlevelType.Mall);
                blevelList.add(BlevelType.GroupToMall);
                blevelList.add(BlevelType.ShopToMall);
                break;
            case Shop_And_ShopToMall:
                blevelList.add(BlevelType.Shop);
                blevelList.add(BlevelType.ShopToMall);
                break;
        }

        return blevelList;
    }

    /**
     * 获取指定券模板信息列表【发券接口专用】
     *
     * @param ids 券模板ID集合
     * @return 券模板列表
     */
    public List<CardVoucherRule> getListForSend(List<Long> ids) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.in("id", ids).eq("State", State.Normal.getCode());
        return getList(qw);
    }

    /**
     * 获取指定集团券模板分配到商场的券模板基础信息
     *
     * @param request 请求参数
     * @return 券模板列表
     */
    public List<CardVoucherRule> getBaseBelongListForGroupRule(GetDistributionForGroupRuleRequest request) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("GroupRuleNo", request.getGroupRuleNo())
          .eq("LevelType", LevelType.Group.getCode())
          .eq("CreateLevelType", CreateLevelType.Distribution.getCode());

        if (request.getMallID() > 0) {
            qw.eq("MallID", request.getMallID());
        }

        qw.select("id", "RuleNo", "MallID", "StoreCount", "StoreOverCount");
        return getList(qw);
    }

    /**
     * 根据ID获取券模板
     *
     * @param id 券模板ID
     * @return 券模板
     */
    public CardVoucherRule getById(long id) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("id", id);
        return get(qw);
    }

    /**
     * 根据券模板ID集合和商场ID获取券模板基础信息【投放校验专用】
     *
     * @param ruleIds 券模板ID集合
     * @param mallID  商场ID
     * @return 券模板列表（仅包含 ID、RuleNo、StoreOverCount、State、Type 字段）
     */
    public List<CardVoucherRule> getListForPutIn(List<Long> ruleIds, long mallID) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.in("id", ruleIds).eq("MallID", mallID);
        qw.select("id", "RuleNo", "StoreOverCount", "State", "Type");
        return getList(qw);
    }

}
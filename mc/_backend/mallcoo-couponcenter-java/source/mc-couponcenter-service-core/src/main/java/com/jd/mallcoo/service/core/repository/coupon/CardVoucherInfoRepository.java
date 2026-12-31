package com.jd.mallcoo.service.core.repository.coupon;

import com.jd.mallcoo.common.business.CouponBusiness;
import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.State;
import com.jd.mallcoo.enums.basic.CardVoucherType;
import com.jd.mallcoo.enums.basic.PlatformType;
import com.jd.mallcoo.enums.basic.ReceiveState;
import com.jd.mallcoo.enums.basic.UseCouponState;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetCouponListByShopParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.SendCoupon_UserInfo;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.GetMyCouponListBaseParam;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.GetMyCouponListParam;
import com.jd.mallcoo.service.core.repository.base.CouponExtBaseRepository;
import com.jd.mallcoo.service.inner.contract.v1.coupon.model.InnerCouponDetailModel;
import org.springframework.data.mongodb.core.query.*;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.stereotype.Repository;

import java.util.*;
import java.time.LocalDateTime;

/**
 * 券表 - 仓储
 */
@Repository
public class CardVoucherInfoRepository extends CouponExtBaseRepository<CardVoucherInfo, Long> {

    // 新增券信息

    /**
     * 新增券信息
     *
     * @param cvi 卡券信息实体
     */
    public void add(CardVoucherInfo cvi) {
        // 获取当前券的主键ID
        long id = super.createIncID();
        cvi.setId(id);

        // 兼容券模块自己不保存券数据的情况（将券的当前主键ID置为"券模块ID"）
        if (cvi.getPlatformID() == 0) {
            cvi.setPlatformID(cvi.getId());
        }

        super.insert(cvi);
    }

    // 根据券ID或券码获取券基本信息

    /**
     * 根据券ID获取券基本信息
     *
     * @param couponID 券ID
     * @return 券基本信息
     */
    public CardVoucherInfo getBasicByID(long couponID) {
        Query query = new Query(Criteria.where("_id").is(couponID));
        query.fields().include(getBasicProjection());
        return handleCoupon(super.get(query));
    }

    /**
     * 根据券码获取券基本信息
     *
     * @param vcode 券码
     * @return 券基本信息
     */
    public CardVoucherInfo getBasicByVCode(String vcode) {
        Query query = new Query(Criteria.where("VCode").is(vcode));
        query.fields().include(getBasicProjection());
        return handleCoupon(super.get(query));
    }

    // 根据券ID集合获取其对应的核销方版本集合

    /**
     * 根据券ID集合获取其对应的核销方版本集合
     *
     * @param ids 券ID集合
     * @return 券信息列表
     */
    public List<CardVoucherInfo> getVrIDsByIDs(List<Long> ids) {
        Query query = new Query(Criteria.where("_id").in(ids));
        query.fields().include("_id", "VerifiRuleVersionID");
        return super.getList(query);
    }

    // 根据券码集合获取券基本信息

    /**
     * 根据券码集合获取券基本信息
     *
     * @param mallID    商场ID
     * @param vcodeList 券码集合
     * @return 券基本信息列表
     */
    public List<CardVoucherInfo> getBasicListByVCodes(long mallID, List<String> vcodeList) {
        Query query = new Query(Criteria.where("VCode").in(vcodeList)
                .andOperator(Criteria.where("MallID").is(mallID).orOperator(Criteria.where("JoinMallIDList").in(mallID))));
        query.fields().include(getBasicProjection());
        return handleCouponList(super.getList(query));
    }

    // 根据券码集合获取券基本信息【核销接口专用】
    public List<CardVoucherInfo> getListForUse(long mallID, List<String> vCodes) {
        Query query = new Query(Criteria.where("VCode").in(vCodes).and("JoinMallIDList").in(mallID));
        query.fields().include(getBasicProjection());
        return handleCouponList(super.getList(query));
    }

    // 获取基础信息的返回列
    private String[] getBasicProjection() {
        return new String[]{
                "_id", "PlatformID", "PlatformType", "Name", "MallID", "Type", "CVRID",
                "CouponCenterRuleID", "PICMID", "UserID", "UserRefID", "BussinessID",
                "VCode", "PlatformVCode", "CenterVCode", "Verification", "VerificationSource",
                "OperatorMallID", "OperatorMallName", "OperatorShopID", "OperatorTime", "UseState",
                "ReceiveState", "State", "OPType", "PICID", "TraceID", "EnableTime",
                "OverdueTime", "NickName", "Mobile", "CardNo", "VerifiRuleVersionID"
        };
    }

    // 赋值核销成功的数据【券核销接口专用】

    /**
     * 赋值核销成功的数据【券核销接口专用】
     *
     * @param coupon     券实体
     * @param hasThirdNo 是否有第三方核销相关信息
     */
    public void useAssign(CardVoucherInfo coupon, boolean hasThirdNo) {
        Query query = new Query(Criteria.where("_id").is(coupon.getId()));
        Update update = new Update()
                .set("OperatorMallID", coupon.getOperatorMallID())
                .set("OperatorMallName", coupon.getOperatorMallName())
                .set("OperatorShopID", coupon.getOperatorShopID())
                .set("OperatorShopName", coupon.getOperatorShopName())
                .set("OperatorID", coupon.getOperatorID())
                .set("OperatorName", coupon.getOperatorName())
                .set("OperatorTime", coupon.getOperatorTime())
                .set("VerificationSource", coupon.getVerificationSource())
                .set("UseState", coupon.getUseState())
                .set("UpdateTime", LocalDateTime.now());

        // 如果在使用核销能力时，有第三方单号相关，才会记录
        if (hasThirdNo) {
            update.addToSet("POSID", coupon.getPOSID())
                    .addToSet("TradeSerialNo", coupon.getTradeSerialNo())
                    .addToSet("OrderNo", coupon.getOrderNo())
                    .addToSet("ThirdOperator", coupon.getThirdOperator())
                    .addToSet("OrderAmount", coupon.getOrderAmount());
        }

        super.updateOne(query, update);
    }

    // 券冻结/解冻 状态变更

    /**
     * 券冻结/解冻 状态变更
     *
     * @param couponID 券主键ID
     * @param state    券冻结/解冻 状态
     */
    public void freezeAndThaw(long couponID, int state) {
        Query query = new Query(Criteria.where("_id").is(couponID));
        Update update = new Update()
                .set("State", state)
                .set("UpdateTime", LocalDateTime.now());

        super.updateOne(query, update);
    }

    // 券作废状态变更

    /**
     * 券作废状态变更
     *
     * @param id       券主键ID
     * @param useState 券使用状态
     */
    public void invalid(long id, UseCouponState useState) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("UseState", useState.getCode())
                .set("UpdateTime", LocalDateTime.now());

        super.updateOne(query, update);
    }

    // 券合并

    /**
     * 券合并
     *
     * @param mallID       商场ID
     * @param ids          券ID主键集合
     * @param oldUserID    老的用户ID
     * @param newUserID    新的用户ID
     * @param newUserRefID 新的用户RefID
     * @param userName     新的用户名
     * @param nickName     新的用户昵称
     * @param cardNo       新的用户卡号
     * @param mobile       新的手机号
     */
    public void merge(long mallID, List<Long> ids, long oldUserID, long newUserID, String newUserRefID,
                      String userName, String nickName, String cardNo, String mobile) {
        Query query = new Query(Criteria.where("MallID").is(mallID).and("_id").in(ids));
        Update update = new Update()
                .set("UserID", newUserID)
                .set("UserRefID", newUserRefID)
                .set("OriginalUID", oldUserID)
                .set("UserName", userName)
                .set("NickName", nickName)
                .set("CardNo", cardNo)
                .set("Mobile", mobile)
                .set("UpdateTime", LocalDateTime.now());

        super.updateMany(query, update);
    }

    // 领取券

    /**
     * 领取券
     *
     * @param couponIDs 券ID集合
     */
    public void receiveByVCode(List<Long> couponIDs) {
        Query query = new Query(Criteria.where("_id").in(couponIDs));
        Update update = new Update()
                .set("ReceiveState", ReceiveState.Receive.getCode())
                .set("ReceiveTime", LocalDateTime.now())
                .set("UpdateTime", LocalDateTime.now());

        super.updateMany(query, update);
    }

    // 撤销核销券

    /**
     * 撤销核销券
     *
     * @param id          主键ID
     * @param cancelCount 撤销核销次数
     * @param UseState    券使用状态
     */
    public void cancelVerifi(long id, long cancelCount, UseCouponState UseState) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("CancelCount", cancelCount)
                .set("UseState", UseState.getCode())
                .set("UpdateTime", LocalDateTime.now());

        super.updateOne(query, update);
    }

    // 获取已核销券列表信息

    /**
     * 获取已核销券列表 - 分页
     *
     * @param mallID    核销商场ID
     * @param shopID    核销商户ID
     * @param veriType  核销类别
     * @param cvrID     券模板ID
     * @param vcode     券码
     * @param startTime 时间段-开始时间
     * @param endTime   时间段-结束时间
     * @param pageSize  每页条数
     * @param pageIndex 当前页码
     * @return 已核销券列表
     */
    public List<CardVoucherInfo> getUseDetailList(long mallID, long shopID, int veriType, long cvrID,
                                                  String vcode, LocalDateTime startTime, LocalDateTime endTime, int pageSize, int pageIndex) {
        Query query = new Query(Criteria.where("OperatorMallID").is(mallID)
                .and("OperatorShopID").is(shopID)
                .and("Verification").is(veriType)
                .and("UseState").is(UseCouponState.Used.getCode()));

        if (cvrID > 0) {
            query.addCriteria(Criteria.where("CouponCenterRuleID").is(cvrID));
        }
        if (vcode != null && !vcode.isEmpty()) {
            query.addCriteria(Criteria.where("VCode").is(vcode.trim()));
        }
        if (startTime != null && endTime != null) {
            query.addCriteria(Criteria.where("OperatorTime").gte(startTime).lte(endTime));
        }

        query.fields().include("_id", "CouponCenterRuleID", "CVRID", "Name",
                "OperatorTime", "Mobile", "VCode", "Type", "OperatorName");
        query.with(Sort.by(Sort.Direction.DESC, "OperatorTime"));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);

        return handleCouponList(super.getList(query));
    }

    // 根据VCode获取券ID

    /**
     * 根据VCode获取券ID
     *
     * @param mallID 商场ID
     * @param vcode  券码
     * @return 券ID
     */
    public long getIDByVCode(long mallID, String vcode) {
        Query query = new Query(Criteria.where("MallID").is(mallID).and("VCode").is(vcode));
        query.fields().include("_id");
        CardVoucherInfo result = super.get(query);
        return result != null ? result.getId() : 0;
    }

    /**
     * 根据VCode集合获取券ID集合
     *
     * @param userID    用户ID
     * @param vcodeList 券码集合
     * @return 券信息列表
     */
    public List<CardVoucherInfo> getIDsByVocdes(long userID, List<String> vcodeList) {
        Query query = new Query(Criteria.where("VCode").in(vcodeList).and("UserID").is(userID));
        query.fields().include("_id", "VCode");
        return super.getList(query);
    }

    /**
     * 根据ID集合获取券码集合
     *
     * @param userID       用户ID
     * @param couponIdList 券ID集合
     * @return 券信息列表
     */
    public List<CardVoucherInfo> getVocdesByIDs(long userID, List<Long> couponIdList) {
        Query query = new Query(Criteria.where("_id").in(couponIdList).and("UserID").is(userID));
        query.fields().include("_id", "VCode");
        return super.getList(query);
    }


    /**
     * 获取券ID
     *
     * @param filter 查询条件
     * @return 券ID
     */
    private long getID(Criteria filter) {
        Query query = new Query(filter);
        query.fields().include("_id");

        CardVoucherInfo result = super.get(query);
        if (result != null) {
            return result.getId();
        }
        return 0;
    }

    /**
     * 获取某个用户下的券列表（支持多条件查询）
     *
     * @param request 请求参数
     * @param limit   获取数量
     * @return 券列表
     */
    public List<CardVoucherInfo> getListByMyCoupon(GetMyCouponListParam request, int limit) {
        Criteria filter = getFilterByMyCoupon(request);

        // 分页
        int skipCount = 0;
        // 分页查询 - 根据ID分页
        if (request.getMinID() > 0) {
            filter = filter.and("_id").lt(request.getMinID());
        }
        // 根据页码分页
        else if (request.getPageIndex() > 0) {
            skipCount = (request.getPageIndex() - 1) * request.getPageSize();
        }

        Query query = new Query(filter);
        query.fields()
                .include("_id")
                .include("Name")
                .include("CVRID")
                .include("Type")
                .include("EnableTime")
                .include("OverdueTime")
                .include("VCode")
                .include("UseState")
                .include("State")
                .include("PICMID")
                .include("ThirdPartyID")
                .include("TPIID")
                .include("BussinessID")
                .include("PlatformType")
                .include("VerifiRuleVersionID")
                .include("Verification")
                .include("IsCompensation")
                .include("IsCompenScale");

        query.with(getSortByMyCoupon(request));
        query.limit(limit);
        query.skip(skipCount);

        return handleCouponList(super.getList(query));
    }

    /**
     * 获取某个用户下的券列表数量（支持多条件查询）
     *
     * @param request 请求参数
     * @return 券数量
     */
    public long getCountByMyCoupon(GetMyCouponListBaseParam request) {
        Criteria filter = getFilterByMyCoupon(request);
        return count(new Query(filter));
    }

    /**
     * 获取用户券的排序
     *
     * @param request 请求参数
     * @return 排序定义
     */
    private Sort getSortByMyCoupon(GetMyCouponListParam request) {
        List<Sort.Order> orders = new ArrayList<>();

        // 领取时间排序（其实就是创建时间）
        if (request.getReceiveTimeSort() == 1) {
            orders.add(Sort.Order.asc("CreateTime"));
        } else if (request.getReceiveTimeSort() == 2) {
            orders.add(Sort.Order.desc("CreateTime"));
        }

        // 券过期时间排序
        if (request.getOverdueTimeSort() == 1) {
            orders.add(Sort.Order.asc("OverdueTime"));
        } else if (request.getOverdueTimeSort() == 2) {
            orders.add(Sort.Order.desc("OverdueTime"));
        }

        // 如果是按照页码分页，则默认按照过期时间正序排列（加入request.OverdueTimeSort判断是避免同字段重复判断）
        if (request.getPageType() == 2 && orders.isEmpty()) {
            // 历史券要根据修改时间倒叙排列，即最近操作的券排在最上面
            if (request.getSearchType() == 3) {
                orders.add(Sort.Order.desc("UpdateTime"));
            } else {
                orders.add(Sort.Order.asc("OverdueTime"));
            }
        }

        orders.add(Sort.Order.desc("_id"));

        return Sort.by(orders);
    }

    /**
     * 获取某个用户下的券，根据传入的多条件拼接
     *
     * @param request 请求参数
     * @return 查询条件
     */
    private Criteria getFilterByMyCoupon(GetMyCouponListBaseParam request) {
        List<Criteria> criteriaOrList = new ArrayList<>();

        Criteria filter = Criteria.where("UserID").is(request.getUserID());
        // 当前有效券（剔除集团券发到该商场，但是该商场不在适用商场中的情况）
        if (request.getSearchType() == 2) {
            filter = filter.and("JoinMallIDList").in(request.getMallID());
        } else {
            criteriaOrList.add(new Criteria().orOperator(
                    Criteria.where("MallID").is(request.getMallID()),
                    Criteria.where("JoinMallIDList").in(request.getMallID())
            ));
        }

        // 查询类别
        switch (request.getSearchType()) {
            case 1: // 可用券
                filter = filter.and("UseState").is(UseCouponState.Normal.getCode())
                        .and("OverdueTime").gt(LocalDateTime.now())
                        .and("ReceiveState").is(ReceiveState.Receive.getCode())
                        .and("State").is(State.Normal.getCode());
                break;
            case 2: // 当前有效券
                filter = filter.and("EnableTime").lte(LocalDateTime.now())
                        .and("OverdueTime").gt(LocalDateTime.now())
                        .and("UseState").is(UseCouponState.Normal.getCode())
                        .and("ReceiveState").is(ReceiveState.Receive.getCode())
                        .and("State").is(State.Normal.getCode());
                break;
            case 3: // 历史券
                criteriaOrList.add(new Criteria().andOperator(
                        new Criteria().orOperator(
                                Criteria.where("UseState").ne(UseCouponState.Normal.getCode()),
                                Criteria.where("UseState").is(UseCouponState.Normal.getCode()).and("OverdueTime").lte(LocalDateTime.now()),
                                Criteria.where("State").is(State.Freezed.getCode())
                        ),
                        Criteria.where("ReceiveState").is(ReceiveState.Receive.getCode()),
                        Criteria.where("State").ne(State.Deleted.getCode())
                ));
                break;
        }

        // 券模板集合
        if (request.getCVRIDList() != null && !request.getCVRIDList().isEmpty()) {
            filter = filter.and("CouponCenterRuleID").in(request.getCVRIDList());
        }

        // 券类型集合
        if (request.getCouponTypeList() != null && !request.getCouponTypeList().isEmpty()) {
            filter = filter.and("Type").in(request.getCouponTypeList());
        }

        // 过期时间
        if (request.getOverdueTimeBegin() != null) {
            filter = filter.and("OverdueTime").gte(request.getOverdueTimeBegin());
        }
        if (request.getOverdueTimeEnd() != null) {
            filter = filter.and("OverdueTime").lte(request.getOverdueTimeEnd());
        }

        // 券使用状态
        Criteria useStateCriteria = getUseStateFilter(request.getUseState());
        if (useStateCriteria != null) {
            criteriaOrList.add(useStateCriteria);
        }

        // 投放ID集合
        if (request.getPICMIDList() != null && !request.getPICMIDList().isEmpty()) {
            filter = filter.and("PICMID").in(request.getPICMIDList());
        }

        // 渠道ID集合
        // 一级渠道ID集合
        if (request.getThirdPartyIDList() != null && !request.getThirdPartyIDList().isEmpty()) {
            filter = filter.and("ThirdPartyID").in(request.getThirdPartyIDList());
        }
        // 二级渠道ID集合
        if (request.getThirdPartyItemIDList() != null && !request.getThirdPartyItemIDList().isEmpty()) {
            filter = filter.and("TPIID").in(request.getThirdPartyItemIDList());
        }
        // 三级渠道ID集合
        if (request.getBusinessIDList() != null && !request.getBusinessIDList().isEmpty()) {
            filter = filter.and("BussinessID").in(request.getBusinessIDList());
        }

        // 券平台类型
        filter = getPlatformTypeFilter(filter, request.getPlatformTypeList());

        // 券码集合
        if (request.getVCodeList() != null && !request.getVCodeList().isEmpty()) {
            filter = filter.and("VCode").in(request.getVCodeList());
        }

        // 第三方券
        if (request.getIsThirdVCode() != null) {
            filter = filter.and("IsThirdVCode").is(request.getIsThirdVCode());
        }

        // 归类组合查询（统一只做一次 andOperator）
        if (!criteriaOrList.isEmpty()) {
            filter = filter.andOperator(criteriaOrList);
        }

        return filter;
    }


    /**
     * 获取单张卡券信息
     *
     * @param mallID   商场ID
     * @param userID   用户ID
     * @param couponID 券ID
     * @param vcode    券码
     * @return
     */
    public CardVoucherInfo getInfo(long mallID, long userID, long couponID, String vcode) {
        Criteria criteria = new Criteria().orOperator(
                Criteria.where("MallID").is(mallID),
                Criteria.where("JoinMallIDList").in(mallID)
        );

        if (userID > 0) {
            criteria = criteria.and("UserID").is(userID);
        }

        if (couponID > 0) {
            criteria = criteria.and("_id").is(couponID);
        } else {
            criteria = criteria.and("VCode").is(vcode);
        }

        Query query = new Query(criteria);
        return handleCoupon(super.get(query));
    }

    /**
     * 根据UID查询该用户所有指定的券（分页）
     *
     * @param mallID   MallID
     * @param uid      UserID
     * @param cvType   卡券类型
     * @param ucState  券使用状态
     * @param minID    券最小ID（分页用）
     * @param pageSize 每页获取条数
     * @return
     */
    public Map.Entry<List<CardVoucherInfo>, Long> getPageByUIDAndTypeState(long mallID, long uid, int cvType, int ucState,
                                                                           long minID, int pageSize) {
        Criteria criteria = new Criteria().andOperator(
                Criteria.where("UserID").is(uid),
                new Criteria().orOperator(
                        Criteria.where("MallID").is(mallID),
                        Criteria.where("JoinMallIDList").in(mallID)
                ),
                Criteria.where("State").is(State.Normal.getCode()),
                Criteria.where("ReceiveState").is(ReceiveState.Receive.getCode())
        );

        if (cvType != CardVoucherType.None.getCode()) {
            criteria = criteria.and("Type").is(cvType);
        }

        Criteria useStateCriteria = getUseStateFilter(ucState);
        if (useStateCriteria != null) {
            criteria = criteria.andOperator(useStateCriteria);
        }

        if (minID > 0) {
            criteria = criteria.and("_id").lt(minID);
        }

        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.fields()
                .include("_id")
                .include("CVRID")
                .include("Name")
                .include("VCode")
                .include("UseState")
                .include("EnableTime")
                .include("OverdueTime")
                .include("OperatorTime")
                .include("IsCompensation");

        long count = super.count(query);
        query.limit(pageSize);
        List<CardVoucherInfo> cviList = handleCouponList(super.getList(query));

        return new AbstractMap.SimpleEntry<>(cviList, count);
    }

    /**
     * 检查是否已经发送过[发券接口专用]
     *
     * @param mallID           商场ID
     * @param sendUserInfoList 用户信息列表
     * @return 券信息列表
     */
    public List<CardVoucherInfo> batchCheckSend(long mallID, List<SendCoupon_UserInfo> sendUserInfoList) {
        Query query = new Query();
        List<Criteria> criterias = new ArrayList<>();
        for (var sendUserInfo : sendUserInfoList) {
            criterias.add(Criteria.where("UserID").is(sendUserInfo.getUserID()).and("TraceID").is(sendUserInfo.getTraceID()).and("MallID").is(mallID));
        }
        query.addCriteria(new Criteria().orOperator(criterias));

        getCheckSendProjection(query);

        return handleCouponList(super.getList(query));
    }

    /**
     * 获取已经发放过的券信息【异步发券结果查询接口专用】
     *
     * @param idList 券ID集合
     * @return 券信息列表
     */
    public List<CardVoucherInfo> getBatchSend(List<Long> idList) {
        Query query = Query.query(Criteria.where("_id").in(idList));
        getCheckSendProjection(query);

        return handleCouponList(super.getList(query));
    }

    /**
     * 获取券发放检查字段对象
     *
     * @param query
     */
    private void getCheckSendProjection(Query query) {
        query.fields().include("_id", "Name", "MallID", "UserID", "CardNo", "TraceID", "CVRID", "CVRNo", "CouponCenterRuleID", "CouponCenterRuleNo", "VCode", "PlatformVCode", "CenterVCode", "Type", "EnableTime", "OverdueTime", "BussinessID", "PlatformType");
    }

    /**
     * 更新券信息（发券完成后同步券信息）
     *
     * @param mallID           商场ID
     * @param id               券中心的券主键ID
     * @param picID            渠道标识ID
     * @param thirdPartyID     第三方ID
     * @param thirdPartyName   第三方名称
     * @param thirdPartyItemID 第三方子项ID
     * @param model            券详情Model
     * @return 更新后的券信息
     */
    public CardVoucherInfo couponDataSync(long mallID, long id, long picID, String thirdPartyID, String thirdPartyName, String thirdPartyItemID,
                                          InnerCouponDetailModel model) {
        Query query = Query.query(Criteria.where("_id").is(id));

        Update update = new Update();
        update.set("Name", model.getName())
                .set("PICID", picID)
                .set("ThirdPartyID", thirdPartyID)
                .set("ThirdPartyName", thirdPartyName)
                .set("TPIID", thirdPartyItemID)
                .set("State", State.Normal.getCode())
                .set("UpdateTime", LocalDateTime.now());

        if (model.getType() > 0) {
            update.set("Type", model.getType());
        }
        if (model.getNickName() != null) {
            update.set("NickName", model.getNickName());
        }
        if (model.getCardNo() != null) {
            update.set("CardNo", model.getCardNo());
        }
        if (model.getMobile() != null) {
            update.set("Mobile", model.getMobile());
        }
        if (model.getVerification() > 0) {
            update.set("Verification", model.getVerification());
        }
        if (model.getDelTime() != null) {
            update.set("DelTime", model.getDelTime());
        }
        if (model.getEnableTime() != null) {
            update.set("EnableTime", model.getEnableTime());
        }
        if (model.getOverdueTime() != null) {
            update.set("OverdueTime", model.getOverdueTime());
        }
        if (model.getUseState() > 0) {
            update.set("UseState", model.getUseState());
        }
        if (model.getVerifiRuleVersionID() > 0) {
            update.set("VerifiRuleVersionID", model.getVerifiRuleVersionID());
        }

        // JoinMallIDList处理
        if (model.getJoinMallIDList() == null || model.getJoinMallIDList().isEmpty()) {
            model.setJoinMallIDList(List.of(mallID));
        }
        update.set("JoinMallIDList", model.getJoinMallIDList());

        // 券优惠金额补差
        update.set("IsCompensation", model.getIsCompensation());
        update.set("IsCompenScale", model.getIsCompenScale());

        // 券消息提醒设置
        update.set("IsExpireMsg", model.getIsExpireMsg());

        return handleCoupon(super.findOneAndUpdate(query, update));
    }

    /**
     * 获取指定订单集合中的券信息（可指定用户）
     *
     * @param mallID      商场ID
     * @param userID      用户ID
     * @param businessIDs 事务ID集合
     * @return
     */
    public List<CardVoucherInfo> getListByBusinessIDs(long mallID, long userID, List<String> businessIDs) {
        Criteria criteria = Criteria.where("MallID").is(mallID).and("BussinessID").in(businessIDs);
        if (userID > 0) {
            criteria = criteria.and("UserID").is(userID);
        }
        Query query = new Query(criteria);
        query.fields()
                .include("_id")
                .include("CVRID")
                .include("CouponCenterRuleID")
                .include("BussinessID")
                .include("Name")
                .include("VCode")
                .include("EnableTime")
                .include("OverdueTime")
                .include("Type")
                .include("UseState")
                .include("State")
                .include("OperatorTime")
                .include("PlatformType")
                .include("VerifiRuleVersionID");

        query.with(Sort.by(Sort.Direction.ASC, "OverdueTime"));

        return handleCouponList(super.getList(query));
    }

    /**
     * 获取用户对应商场下的票券【接口】
     *
     * @param mallID 商场ID
     * @param userID 用户ID
     * @param picmID 投放ID
     * @return 返回部分字段
     */
    public List<CardVoucherInfo> getMallByUserAllPart(long mallID, long userID, long picmID) {
        Query query = new Query(Criteria.where("MallID").is(mallID)
                .and("UserID").is(userID)
                .and("PICMID").is(picmID));
        query.fields()
                .include("CVRID")
                .include("PICMID")
                .include("_id");

        query.limit(500);
        query.with(Sort.by(Sort.Direction.DESC, "CreateTime"));

        return handleCouponList(super.getList(query));
    }

    /**
     * 获取当前用户下状态正常的券列表【返回部分参数】
     *
     * @param param
     * @param mallIDList
     * @return
     */
    public List<CardVoucherInfo> getByUserList(GetCouponListByShopParam param, List<Long> mallIDList) {
        Query query = getByUserQuery(param, mallIDList);

        if (param.getMinID() > 0) {
            query.addCriteria(Criteria.where("_id").lt(param.getMinID()));
        }

        query.fields()
                .include("_id")
                .include("MallID")
                .include("CVRID")
                .include("CouponCenterRuleID")
                .include("UserID")
                .include("EnableTime")
                .include("OverdueTime")
                .include("ReceiveTime")
                .include("VCode")
                .include("VerifiRuleVersionID")
                .include("UseState")
                .include("OperatorTime");

        int batchCount = param.getPageSize();
        if (param.getShopID() > 0) {
            batchCount = 500;
        }

        query.limit(batchCount);
        query.with(Sort.by(Sort.Direction.DESC, "_id"));

        return handleCouponList(super.getList(query));
    }

    /**
     * 获取当前用户下状态正常的券列表数量
     *
     * @param param
     * @param mallIDList 一批商场ID
     * @return
     */
    public long getByUserListCount(GetCouponListByShopParam param, List<Long> mallIDList) {
        Query query = getByUserQuery(param, mallIDList);
        return count(query);
    }

    /**
     * 获取当前用户下状态正常的券分页的Query
     *
     * @param param
     * @param mallIDList 一批商场ID
     * @return
     */
    private Query getByUserQuery(GetCouponListByShopParam param, List<Long> mallIDList) {
        Criteria criteria = Criteria.where("UserID").is(param.getUserID())
                .and("UseState").in(param.getUseStateList())
                .and("State").is(State.Normal.getCode())
                .and("ReceiveState").is(ReceiveState.Receive.getCode());

        if (mallIDList != null && !mallIDList.isEmpty()) {
            criteria = criteria.and("MallID").in(mallIDList);
        } else {
            criteria = criteria.and("MallID").is(param.getMallID());
        }

        if (param.getUseStateList().size() == 1 && param.getUseStateList().get(0) == UseCouponState.Normal.getCode()) {
            criteria = criteria.and("OverdueTime").gt(LocalDateTime.now());
        }

        if (param.getType() != CardVoucherType.None.getCode()) {
            criteria = criteria.and("Type").is(param.getType());
        }

        return new Query(criteria);
    }

    /**
     * 检查是否已经发送过
     *
     * @param mallID  商场ID
     * @param userID  用户ID
     * @param traceID 追踪ID
     * @return
     */
    public CardVoucherInfo checkSend(long mallID, long userID, String traceID) {
        Query query = new Query(Criteria.where("MallID").is(mallID)
                .and("UserID").is(userID)
                .and("TraceID").is(traceID));
        return handleCoupon(super.get(query));
    }

    /**
     * 获取券发放检查字段对象
     *
     * @return
     */
    private Query getCheckSendQuery() {
        Query query = new Query();
        query.fields()
                .include("_id")
                .include("MallID")
                .include("UserID")
                .include("TraceID")
                .include("CVRID")
                .include("CouponCenterRuleID")
                .include("PICMID")
                .include("VCode")
                .include("PlatformVCode")
                .include("CenterVCode")
                .include("Type")
                .include("EnableTime")
                .include("OverdueTime")
                .include("BussinessID")
                .include("PlatformType");

        return query;
    }

    /**
     * 获取用户指定的券信息
     *
     * @param ids    主键集合
     * @param mallID 商场ID
     * @param userID 用户ID
     * @return
     */
    public List<CardVoucherInfo> getListByUserAndIDs(List<Long> ids, long mallID, long userID) {
        Query query = new Query(Criteria.where("_id").in(ids)
                .orOperator(
                        Criteria.where("MallID").is(mallID),
                        Criteria.where("JoinMallIDList").in(mallID)
                )
                .and("UserID").is(userID));
        return handleCouponList(super.getList(query));
    }

    /**
     * 获取指定一批券的部分信息【发券后的信息同步接口专用】
     *
     * @param ids 券ID集合
     * @return
     */
    public List<CardVoucherInfo> getListByCouponDataSync(List<Long> ids) {
        Query query = new Query(Criteria.where("_id").in(ids));
        query.fields()
                .include("_id")
                .include("MallID")
                .include("UserID")
                .include("UserRefID")
                .include("CVRID")
                .include("PICMID")
                .include("PlatformID")
                .include("PlatformVCode")
                .include("PlatformType")
                .include("State");

        return handleCouponList(super.getList(query));
    }

    /**
     * 获取在指定平台中的一批券信息
     *
     * @param ids          券ID集合
     * @param platformType 券平台类别
     * @return
     */
    public List<CardVoucherInfo> getListByIDsAndPlatform(List<Long> ids, int platformType) {
        Query query = new Query(Criteria.where("_id").in(ids)
                .and("PlatformType").is(platformType));
        return handleCouponList(super.getList(query));
    }

    /**
     * 券表通用的使用状态查询条件拼接
     *
     * @param useState 券使用状态
     * @return
     */
    private Criteria getUseStateFilter(Integer useState) {
        if (useState == null || useState <= 0) {
            return null;
        }

        UseCouponState useStateEnum = CommonEnum.getEnum(useState, UseCouponState.class);
        if (useStateEnum == null) {
            return Criteria.where("UseState").is(useState);
        }

        switch (useStateEnum) {
            case Normal:
                /**
                 * 未使用的券只有一种情况
                 * 1. 已处于未使用，且未到过期时间
                 */
                return new Criteria().andOperator(
                        Criteria.where("UseState").is(UseCouponState.Normal.getCode()),
                        Criteria.where("OverdueTime").gt(LocalDateTime.now())
                );
            case Expire:
                /**
                 * 已过期的券有两种情况
                 * 1. 已处于过期状态
                 * 2. 处于未使用但是到了过期时间
                 */
                return new Criteria().andOperator(
                        Criteria.where("UseState").in(UseCouponState.Expire.getCode(), UseCouponState.Normal.getCode()),
                        Criteria.where("OverdueTime").lte(LocalDateTime.now())
                );
            default:
                return Criteria.where("UseState").is(useState);
        }
    }

        

        

    /**
     * 券表通用的使用状态处理【单条】
     *
     * @param coupon
     * @return
     */
    private CardVoucherInfo handleCoupon(CardVoucherInfo coupon) {
        if (coupon == null) {
            return coupon;
        }

        coupon.setUseState(CouponBusiness.getExpireState(coupon.getUseState(), coupon.getOverdueTime()));
        return coupon;
    }

    /**
     * 券表通用的使用状态处理【多条】
     *
     * @param couponList 券实体集合
     * @return
     */
    private List<CardVoucherInfo> handleCouponList(List<CardVoucherInfo> couponList) {
        if (couponList == null || couponList.isEmpty()) {
            return couponList;
        }

        for (CardVoucherInfo coupon : couponList) {
            coupon.setUseState(CouponBusiness.getExpireState(coupon.getUseState(), coupon.getOverdueTime()));
        }

        return couponList;
    }

    /**
     * 定制渠道渠道
     */
    private final List<Integer> PLATOFRMTYPE_CUSTOM_LIST = Arrays.asList(
            PlatformType.WuShang.getCode(), PlatformType.Enjoyit.getCode(), PlatformType.KeChuan.getCode()
    );

    /**
     * 获取券渠道查询条件
     *
     * @param filter
     * @param platforms
     * @return
     */
    private Criteria getPlatformTypeFilter(Criteria filter, List<Integer> platforms) {
        if (platforms != null && !platforms.isEmpty()) {
            filter = filter.and("PlatformType").in(platforms);
            return filter;
        }

        return filter.and("PlatformType").nin(PLATOFRMTYPE_CUSTOM_LIST);
    }

    /**
     * 根据券ID或三级渠道ID查询券列表信息
     *
     * @param mallID
     * @param userID
     * @param businessID
     * @param couponID
     * @return
     */
    public List<CardVoucherInfo> getListByIDOrBusinessID(long mallID, long userID, String businessID, long couponID) {
        Query query = new Query(Criteria.where("MallID").in(mallID));
        if (userID > 0) {
            query = query.addCriteria(Criteria.where("UserID").is(userID));
        }
        if (couponID > 0) {
            query = query.addCriteria(Criteria.where("_id").is(couponID));
        } else {
            query = query.addCriteria(Criteria.where("BussinessID").is(businessID));
        }
        return handleCouponList(super.getList(query));
    }

    /**
     * 查询券列表信息【券作废接口专用】
     * @param mallID
     * @param uid
     * @param bussinessIDs
     * @param vCodes
     * @return
     */
    public List<CardVoucherInfo> getListForCancel(long mallID, long uid, List<String> bussinessIDs, List<String> vCodes) {
        Query query = new Query(Criteria.where("MallID").in(mallID));
        if (uid > 0) {
            query = query.addCriteria(Criteria.where("UserID").is(uid));
        }
        if (bussinessIDs != null && bussinessIDs.size() > 0) {
            query = query.addCriteria(Criteria.where("BussinessID").in(bussinessIDs));
        }
        if (vCodes != null && vCodes.size() > 0) {
            query = query.addCriteria(Criteria.where("VCode").in(vCodes));
        }
        query.fields().include(getBasicProjection());
        query.limit(999);
        return handleCouponList(super.getList(query));
    }

    /**
     * 根据券ID集合和商场ID获取券基本信息列表（用于撤销核销记录）
     *
     * @param mallID 商场ID
     * @param ids    券ID集合
     * @return 券基本信息列表
     */
    public List<CardVoucherInfo> getListByIDsAndMallIDForCancelList(long mallID, List<Long> ids) {
        Query query = new Query(Criteria.where("MallID").is(mallID).and("_id").in(ids));
        query.fields()
                .include("_id")
                .include("Name")
                .include("Mobile")
                .include("Type")
                .include("OperatorName");
        return handleCouponList(super.getList(query));
    }

    /**
     * 获取指定用户下所有券基本信息
     *
     * @param mallID 商场ID
     * @param userID 用户ID
     * @return 券基本信息列表
     */
    public List<CardVoucherInfo> getListByUserID(long mallID, long userID) {
        Query query = new Query(Criteria.where("MallID").is(mallID).and("UserID").is(userID));
        query.fields().include(getBasicProjection());
        return handleCouponList(super.getList(query));
    }
}



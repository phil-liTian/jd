package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.lang.Pair;
import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.dto.xgll.*;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.pojo.mongo.base.CardTypeEntity;

import java.time.LocalDate;
import java.time.LocalDateTime;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.repository.mongo.IRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xgll.ExchangePointsRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xgll.ExchangePointsRule;
import com.jd.mallcoo.custom.pojo.mongo.custom.xgll.XGLLUserBindData;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import jodd.util.StringUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.time.LocalTime;
import java.util.*;

@Service
public class XGLLService extends ServiceBase {

    @Autowired
    private IRepository<XGLLUserBindData> xgllUserBindDataIRepository;
    @Autowired
    private ThirdApi thirdApi;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private IRepository<ExchangePointsRule> exchangePointsRuleIRepository;
    @Autowired
    private IRepository<ExchangePointsRecord> exchangePointsRecordIRepository;
    @Autowired
    private RedisUtils redisUtils;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    public Boolean userRegisterInitData(UserRegisterInitDataRequest request) {
        var entity = getUserBindData(request.getMallID(),
                request.getUserId());
        if (entity == null) {
            entity = new XGLLUserBindData();
        }
        entity = entity.CreateEntity();
        entity.setUserId(request.getUserId());
        entity.setRegisterSLC(request.getRegisterSLC());
        entity.setMallid(request.getMallID());
        if(entity.getId()==0){
            entity.setStatus(0);
            entity.setActivateStatus(0);
        }
        if(entity.getActivateStatus() == null)
        {
            entity.setActivateStatus(0);
        }

        xgllUserBindDataIRepository.saveEntity(entity);

        // 异步注册香格里拉会员
        if (request.getRegisterSLC()) {
            asyncService.asyncDo(() -> {
                registerXGLLUser(request.getMallID(), request.getUserId());
            });
        }
        return true;
    }

    /**
     * 注册香格里拉会员
     *
     * @param mid
     * @param uid
     * @return
     */
    public BizResult<Boolean> registerXGLLUser(long mid, long uid) {
        var entity = getUserBindData(mid,
                uid);
        if (entity == null || entity.getRegisterSLC() == null || entity.getRegisterSLC() == false) {
            return new BizResult<>(0, "用户未授权注册");
        }
        XGLLUserBindData n_entity = entity.CreateEntity();
        var mc_user_req = new BaseUserIdRequest() {{
            setMallID(mid);
            setUserId(uid);
        }};
        var user = getCurrUser(mc_user_req, false);
        var card = getMallcard(mc_user_req, false);
        if (user == null || card == null) {
            return new BizResult<>(0, "用户或会员不存在");
        }
        n_entity.setMobile(card.getMobile());
        n_entity.setActivateStatus(0);
        n_entity.setCardNo(card.getCardNo());
        n_entity.setCardID(card.getRefID());
        n_entity.setUserName(user.getUserName());
        CardTypeEntity cardTypeEntity = new CardTypeEntity();
        cardTypeEntity.setCardTypeID(card.getCardTypeID());
        cardTypeEntity.setCardTypeName(card.getCardTitle());
        n_entity.setCardType(cardTypeEntity);
        n_entity.setFirstName(user.Remark1);
        n_entity.setLastName(user.Remark2);
        // 请求注册
        var internationalTel = new ArrayList<>(Arrays.asList(n_entity.getMobile().split("-")));
        if (internationalTel.size() == 1) {
            internationalTel.add(0, "+86");
        } else {
            internationalTel.set(0, "+" + internationalTel.get(0));
        }
        var registerResp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(mid);
            setMethod("register");
            setArgs(new ArrayList<>() {{
                add(uid + "");
                add(user.Remark1);
                add(user.Remark2);
                add(internationalTel.get(0));
                add(internationalTel.get(1));
                add(card.getCardNo());
            }});
        }});

        try {
            if (registerResp.getCode() == 1 && entity.getStatus() != 1) {
                var registerData = registerResp.getFormatData(XGLLUserRegisterResponse.class);
                // 注册成功、自动绑定
                var resp = thirdApi.AnyMallCard(new AnyRequest() {{
                    setMallID(mid);
                    setMethod("link");
                    setArgs(new ArrayList<>() {{
                        add(uid + "");
                        add(registerData.getMemberNo());
                        add(registerData.getLastName());
                        add(card.getCardNo());
                    }});
                }});
                if (resp.getCode() != 1) {
                    throw new BizException(resp.getCode(), resp.getMessage());
                }
                n_entity.setStatus(1);
                n_entity.setXgllMemberNo(registerData.getMemberNo());
                // SLC会员等级
                n_entity.setXgllMemberTier(registerData.getMemberTier());
                // 更新卡级别
                gradeChange(entity, n_entity, registerData.getMemberTier());
                return new BizResult<>(true);
            }
        } finally {
            xgllUserBindDataIRepository.saveEntity(n_entity);
        }
        return new BizResult<>(0, registerResp.getMessage());
    }

    /**
     * slc会员绑定
     *
     * @param request
     * @return
     */
    public Boolean slcUserBind(XGLLUserDataRequest request) {
        var entity = getUserBindData(request.getMallID(),
                request.getUserId());
        if (entity == null || !entity.getRegisterSLC()) {
            throw new BizException(0, "用户未授权注册酒店会员");
        }
        if (entity.getStatus() == 1) {
            throw new BizException(0, "会员已绑定slc会员卡");
        }
        XGLLUserBindData n_entity = entity.CreateEntity();

        var userResp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("getbaseuserinfo");
            setArgs(new ArrayList<>() {{
                add(request.getUserId().toString());
                add(request.getCode());
            }});
        }});
        if (userResp.getCode() != 1) {
            throw new BizException(userResp.getCode(), userResp.getMessage());
        }
        var userInfo = userResp.getFormatData(XGLLUserDataResponse.class);
        n_entity.setXgllMemberNo(userInfo.getPreferred_username());
        n_entity.setFirstName(userInfo.getFamily_name());
        if(StringUtils.isBlank(entity.getCardNo())){
            GetMallCardResponse mallcard = getMallcard(new BaseUserIdRequest(entity.getUserId(), entity.getMallid()),false);
            if(mallcard!=null)
                entity.setCardNo(mallcard.getCardNo());
        }
        // 注册成功、自动绑定
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("link");
            setArgs(new ArrayList<>() {{
                add(request.getUserId().toString());
                add(userInfo.getPreferred_username());
                add(userInfo.getFamily_name());
                add(entity.getCardNo());
            }});
        }});
        if (resp.getCode() != 1) {
            throw new BizException(resp.getCode(), resp.getMessage());
        }

        gradeChange(entity, n_entity, userInfo.getLevel());

        n_entity.setStatus(1);// 已绑定
        n_entity.setActivateStatus(1);//已激活
        // SLC会员等级
        n_entity.setXgllMemberTier(resp.getData());
        xgllUserBindDataIRepository.saveEntity(n_entity);
        return true;
    }

    private void gradeChange(XGLLUserBindData entity, XGLLUserBindData n_entity, String memberTier) {
        // 判断 “卡级别” 是否需要升级
        if (entity.getGradeChange() == null || entity.getGradeChange() == false) {
            var ruleConfig = getExtConfig(entity.getMallid(), "GradeChangeRules");
            if (StringUtil.isNotBlank(ruleConfig)) {
                var changeRules = JSON.parseArray(ruleConfig, ChangeCardRuleModel.class);
                var card = getCurrUserCard(new BaseUserIdRequest(entity.getUserId(), entity.getMallid()), false);
                if (card != null && card.getCardTypeID() != null) {
                    // 查询商场对应的卡配置
                    var memberCardConfig = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(entity.getMallid()));
                    if (memberCardConfig != null && memberCardConfig.getCode() == 1 && memberCardConfig.getData() != null) {
                        var cardLevelOpt = memberCardConfig.getData().stream().filter(e -> e.getId() == card.getCardTypeID())
                                .findFirst();
                        cardLevelOpt.ifPresent(f -> {
                            var changeRuleOpt = changeRules.stream()
                                    .filter(e -> e.SlcGrade.equals(memberTier)
                                            && e.McCurrent == f.getCardLevel().intValue()).findFirst();
                            changeRuleOpt.ifPresent(y -> {
                                // 是否需要升级
                                if (y.McCurrent != y.McTarget) {
                                    var destCardLevelOpt = memberCardConfig.getData().stream().filter(e -> e.getCardLevel() == y.McTarget)
                                            .findFirst();
                                    destCardLevelOpt.ifPresent(m -> {
                                        // 会员卡升级
                                        var cardType = new CardTypeEntity();
                                        cardType.setCardTypeID((int) m.getId());
                                        cardType.setCardTypeName(m.getTitle());
                                        var up_res = updateUserCardLevel(entity.getMallid(), entity.getUserId(), cardType);
                                        if (up_res) {
                                            n_entity.setGradeChange(true);
                                            n_entity.setCardType(cardType);
                                        }
                                    });
                                }
                                // 是否需要保级
                                // TODO
                            });
                        });
                    }
                }
            }
        }
    }

    public XGLLUserDataResponse getXGLLUserData(XGLLUserDataRequest request) {
        var entity = getUserBindData(request.getMallID(),
                request.getUserId());

        var authorization_codeData = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("userinfo");
            setArgs(new ArrayList<>() {{
                add(request.getUserId() + "");
            }});
        }});
        if (authorization_codeData.getCode() != 1) {
            throw new BizException(authorization_codeData.getCode(), authorization_codeData.getMessage());
        }
        return authorization_codeData.getFormatData(XGLLUserDataResponse.class);
    }

    public Boolean memberbindStatusChange(MemberbindStatusChangeRequest request) {
        var where = createMallIdCriteria(new BaseUserIdRequest() {{
            setMallID(request.getMallID());
        }}).and("CardNo").is(request.getMallcooCardNo());
        var bindData = xgllUserBindDataIRepository.queryOne(where);
        if (bindData == null) {
            // 查询会员及用户
            var mallcard = getMallcardByCardNo(request.getMallID(), request.getMallcooCardNo(), true);
            bindData = new XGLLUserBindData();
            bindData.setUserId(mallcard.getUID());
            bindData.setXgllMemberNo(request.getXgllCardNo());
            bindData.setStatus(request.getStatus());
            bindData.setActivateStatus(0);
            bindData.setRegisterSLC(true);
            bindData.setGradeChange(false);
            bindData.setMobile(mallcard.getMobile());
            bindData.setCardNo(mallcard.getCardNo());
            bindData.setCardID(mallcard.getRefID());
            bindData.setCardType(new CardTypeEntity() {{
                setCardTypeName(mallcard.getCardTitle());
                setCardTypeID(mallcard.getCardTypeID());
            }});
            bindData.setMallid(request.getMallID());
            bindData.setCreatorId(0L);
            bindData.setCreator("slc");
            bindData.setCreateTime(LocalDateTime.now());
            bindData.setUpdateTime(LocalDateTime.now());
            bindData.setIsDel(false);
            xgllUserBindDataIRepository.saveEntity(bindData);
            return true;
        }

        Query query = new Query(where);
        Update update = new Update();
        update.set("RegisterSLC", true);
        update.set("Status", request.getStatus());
        update.set("ActivateStatus",0);
        if (request.getStatus() == 0) {
            update.set("XgllmemberNo", "");
        } else {
            update.set("XgllmemberNo", request.getXgllCardNo());
        }
        update.set("UpdateTime", LocalDateTime.now());
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        xgllUserBindDataIRepository.findAndModify(query, update, options,
                XGLLUserBindData.class);
        return true;
    }

    /**
     * 香格里拉会员解绑
     *
     * @param request
     * @return
     */
    public Boolean slcUserUnbind(BaseUserIdRequest request) {
        var entity = getUserBindData(request.getMallID(),
                request.getUserId());

        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("unlink");
            setArgs(new ArrayList<>() {{
                add(request.getUserId() + "");
                add(entity.getXgllMemberNo());
                add(entity.getCardNo());
            }});
        }});
        if (resp.getCode() != 1) {
            throw new BizException(resp.getCode(), resp.getMessage());
        }

        XGLLUserBindData n_entity = entity.CreateEntity();
        n_entity.setStatus(2);
        n_entity.setActivateStatus(0);
        n_entity.setUpdateTime(LocalDateTime.now());
        xgllUserBindDataIRepository.saveEntity(n_entity);
        return true;
    }

    /**
     * 用户状态查询
     *
     * @param request
     * @return 0:未激活 1:未绑定 2:已绑定
     */
    public Integer slcUserStatus(XGLLUserDataRequest request) {
        var entity = getUserBindData(request.getMallID(),
                request.getUserId());
        if (entity == null || entity.getStatus() != 1)
            return 1;
        else {
            if(entity.getActivateStatus() == null || entity.getActivateStatus() == 0){
                return 0;
            }
            XGLLUserBindData n_entity = entity.CreateEntity();
            n_entity.setActivateStatus(1);
            try {
                var xgllUserData = getXGLLUserData(request);
                if (xgllUserData == null)
                {
                    n_entity.setActivateStatus(2);
                    return 0;
                }
            } catch (Exception e) {
                n_entity.setActivateStatus(2);
                return 0;
            }
            finally {
                xgllUserBindDataIRepository.saveEntity(n_entity);
            }
            return 2;
        }
    }

    private XGLLUserBindData getUserBindData(long mallId, long userId) {
        var where = createMallIdCriteria(new BaseUserIdRequest() {{
            setMallID(mallId);
        }}).and("UserId").is(userId);
        return xgllUserBindDataIRepository.queryOne(where,true);
    }

    /**
     * slc会员激活
     *
     * @param request
     * @return
     */
    public Boolean slcUserActivite(XGLLUserDataRequest request) {
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("authorization_code");
            setArgs(new ArrayList<>() {{
                add(request.getUserId() + "");
                add(request.getCode());
            }});
        }});
        if (resp.getCode() != 1) {
            throw new BizException(resp.getCode(), resp.getMessage());
        }
        // 判断香格里拉卡号是否一致
        var userResp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("getbaseuserinfo");
            setArgs(new ArrayList<>() {{
                add(request.getUserId().toString());
                add("");
            }});
        }});
        if (userResp.getCode() != 1) {
            throw new BizException(userResp.getCode(), userResp.getMessage());
        }
        var userInfo = userResp.getFormatData(XGLLUserDataResponse.class);
        var entity = getUserBindData(request.getMallID(),
                request.getUserId());
        if (entity == null || entity.getRegisterSLC() == null || entity.getRegisterSLC() == false) {
            throw new BizException(0, "用户未授权绑定SLC会员");
        }

        if (entity.getStatus() == 0) {
            request.setCode("");
            return slcUserBind(request);
        } else if (entity.getStatus() == 1 && !entity.getXgllMemberNo().equals(userInfo.getPreferred_username())) {
            throw new BizException(2, "当前绑定的SLC卡号与您本次登录的账号不一致，是否需要切换绑定");
        }
        XGLLUserBindData n_entity = entity.CreateEntity();
        n_entity.setActivateStatus(1);
        xgllUserBindDataIRepository.saveEntity(n_entity);
        return true;
    }


    public Boolean slcExchangeBind(XGLLUserDataRequest request) {
        if (slcUserUnbind(request)) {
            var entity = getUserBindData(request.getMallID(),
                    request.getUserId());
            if (entity == null || !entity.getRegisterSLC()) {
                throw new BizException(0, "用户未授权注册酒店会员");
            }
            if (entity.getStatus() == 1) {
                throw new BizException(0, "会员已绑定slc会员卡");
            }
            XGLLUserBindData n_entity = entity.CreateEntity();
            var userResp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("getbaseuserinfo");
                setArgs(new ArrayList<>() {{
                    add(request.getUserId().toString());
                    add(request.getCode());
                }});
            }});
            if (userResp.getCode() != 1) {
                throw new BizException(userResp.getCode(), userResp.getMessage());
            }
            var userInfo = userResp.getFormatData(XGLLUserDataResponse.class);

            n_entity.setXgllMemberNo(userInfo.getPreferred_username());
            n_entity.setFirstName(userInfo.getFamily_name());
            // 注册成功、自动绑定
            var resp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("link");
                setArgs(new ArrayList<>() {{
                    add(request.getUserId().toString());
                    add(userInfo.getPreferred_username());
                    add(userInfo.getFamily_name());
                    add(entity.getCardNo());
                }});
            }});
            if (resp.getCode() != 1) {
                throw new BizException(resp.getCode(), resp.getMessage());
            }

            gradeChange(entity, n_entity, userInfo.getLevel());

            n_entity.setStatus(1);// 已绑定
            n_entity.setActivateStatus(1);// 已激活
            // SLC会员等级
            n_entity.setXgllMemberTier(resp.getData());
            xgllUserBindDataIRepository.saveEntity(n_entity);
            return true;

        }
        return false;
    }

    public ExChangeRuleResponse exChangeRule(BaseUserIdRequest request) {
        var checkReult = preExchangeCheck(request);
        var exchangePointsRule = checkReult.getValue();
        ExChangeRuleResponse exChangeRuleResponse = new ExChangeRuleResponse();
        exChangeRuleResponse.setOriginPoints(exchangePointsRule.getOriginPoints());
        exChangeRuleResponse.setDestPoints(exchangePointsRule.getDestPoints());
        exChangeRuleResponse.setDestType(exchangePointsRule.getDestType());
        exChangeRuleResponse.setMinExUnit(exchangePointsRule.getMinExUnit());
        exChangeRuleResponse.setMaxPointsPre(exchangePointsRule.getMaxPointsPre());
        exChangeRuleResponse.setMinPointsPre(exchangePointsRule.getMinPointsPre());
        exChangeRuleResponse.setExchangeRules(exchangePointsRule.getExchangeRules());
        return exChangeRuleResponse;
    }

    private Pair<XGLLUserBindData, ExchangePointsRule> preExchangeCheck(BaseUserIdRequest request) {
        XGLLUserBindData userBindData = getUserBindData(request.getMallID(), request.getUserId());
        if (userBindData == null || userBindData.getStatus() == null || userBindData.getStatus() != 1) {
            throw new BizException(101, "未绑定香格里拉会会员卡");
        }

        // 激活状态
        var authorization_codeData = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("userinfo");
            setArgs(new ArrayList<>() {{
                add(request.getUserId() + "");
            }});
        }});
        if (authorization_codeData.getCode() != 1) {
            throw new BizException(102, "绑定SLC会员已失效,请至个人中心重新激活");
        }

        ExchangePointsRule exchangePointsRule = exchangePointsRuleIRepository.queryOneByMallId(request.getMallID());
        if (exchangePointsRule == null) {
            throw new BizException(0, "未配置积分兑换规则");
        }
        if (exchangePointsRule.getEffectiveTime().compareTo(LocalDateTime.now()) > 0) {
            throw new BizException(0, "积分兑换规则未生效");
        }
        return new Pair(userBindData, exchangePointsRule);
    }

    /**
     * 积分兑换
     *
     * @param request
     * @return
     */
    public Boolean doExChange(DoExChangeRequest request) {
        var checkReult = preExchangeCheck(request);
        var rule = checkReult.getValue();
        if (rule.getMaxPointsPre() < request.getBonus()) {
            throw new BizException(0, "超过单次可兑换的最大积分数");
        }
        if (rule.getMinPointsPre() > request.getBonus()) {
            throw new BizException(0, "低于单次可兑换的最小积分数");
        }
        if (request.getBonus() % rule.getMinExUnit() != 0) {
            throw new BizException(0, "积分最小兑换单位为" + rule.getMinExUnit() + "积分");
        }
        if (request.getBonus() % rule.getOriginPoints() != 0) {
            throw new BizException(0, "无效的兑换规则");
        }
        var destPoints = request.getBonus() / rule.getOriginPoints();
        var key = "ExchangeSLC:" + request.getUserId();
        var bindUser = checkReult.getKey();
        var record = new ExchangePointsRecord();
        try {
            if (!redisUtils.getLock(key, 1, 2000L)) {
                throw new BizException(0, "重复请求，请稍后重试");
            }
            if (rule.getLimitType() != null && rule.getLimitType() == 1) {
                // 当天
                LocalDate now = LocalDate.now();
                Criteria criteria = new Criteria();
                criteria.where("MallID").is(request.getMallID())
                        .and("Status").ne(-1)
                        .and("UserId").is(request.getUserId())
                        .and("CreateTime").gte(now.atStartOfDay())
                        .and("CreateTime").lt(LocalDateTime.of(now, LocalTime.MAX));
                long ex_count = exchangePointsRecordIRepository.count(criteria);
                if (ex_count > (rule.getLimitNum() - 1)) {
                    throw new BizException(0, "超过当日兑换次数上限");
                }
            }

            record.setExchangeNo(autoIncrementedStringRepository.getNextCode("EPR" + request.getMallID(),
                    request.getMallID(), "ExchangePointsRecord", "ExchangeNo", "0000000000"));
            record.setUserId(request.getUserId());
            record.setCardNo(bindUser.getCardNo());
            record.setMobile(bindUser.getMobile());
            record.setDestUserId(bindUser.getXgllMemberNo());
            record.setOriginPoints(request.getBonus());
            record.setDestPoints(destPoints);
            record.setMallid(request.getMallID());
            record.setCreatorId(bindUser.getUserId());
            record.setCreator(bindUser.getUserName());
            record.setCreateTime(LocalDateTime.now());
            record.setUpdatorId(0L);
            record.setUpdateTime(LocalDateTime.now());
            record.setStatus(0);// 兑换中
            exchangePointsRecordIRepository.saveEntity(record);
        } finally {
            redisUtils.releaseLock(key);
        }
        // 扣减积分
        BonusPostRequest bonusPost = new BonusPostRequest();
        bonusPost.setBonus(-request.getBonus());
        bonusPost.setBonusAction(2000);
        bonusPost.setBonusTime(LocalDateTime.now());
        bonusPost.setCreatorID(LoginUtil.getUserId());
        bonusPost.setCreator(bindUser.getUserName());
        bonusPost.setMallID(request.getMallID());
        bonusPost.setReason("兑换香格里拉会积分");
        bonusPost.setUserID(LoginUtil.getUserId());
        bonusPost.setCost(0);
        bonusPost.setPwd("");
        bonusPost.setRefID(record.getExchangeNo());
        record.setStatus(-1);
        try {
            var bonusResult = clientUser.ModifyVipBonus(bonusPost);
            if (bonusResult.getCode() != 1) {
                throw new BizException(bonusResult.getCode(), bonusResult.getMessage());
            }
            // 兑换香格里拉积分
            var resp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("changepoints");
                setArgs(new ArrayList<>() {{
                    add(request.getUserId() + "");
                    add(record.getExchangeNo());
                    add(record.getDestPoints() + "");
                    add(record.getExchangeNo());
                    add(bonusPost.getReason());
                    add(record.getDestUserId());
                }});
            }});
            if (resp.getCode() != 1) {
                bonusPost.setBonus(request.getBonus());
                bonusPost.setReason("兑换香格里拉会积分失败,积分返还");
                bonusPost.setRefID("Re-"+record.getExchangeNo());
                clientUser.ModifyVipBonus(bonusPost);
                throw new BizException(resp.getCode(), resp.getMessage());
            }
            record.setStatus(1);
            return true;
        } catch (Exception ex) {
            throw new BizException(0, ex.getMessage());
        } finally {
            var fields = new HashMap<String, Object>();
            fields.put("Status", record.getStatus());
            exchangePointsRecordIRepository.updateFieldsById(record.getId(), fields);
        }
    }

    public UserInitDataResponse userInitData(BaseUserIdRequest request) {
        XGLLUserBindData userBindData = getUserBindData(request.getMallID(), request.getUserId());
        if (userBindData == null || userBindData.getStatus() == null || userBindData.getStatus() != 1) {
            throw new BizException(101, "未绑定香格里拉会会员卡");
        }
        if(StringUtils.isBlank(userBindData.getMobile())){
            throw new BizException(0, "无效的手机号");
        }
        var res = new UserInitDataResponse();
        res.setMobile(userBindData.getMobile());
        res.setCardNo(userBindData.getCardNo());
        res.setXgllMemberNo(userBindData.getXgllMemberNo());
        res.setFirstName(userBindData.getLastName());//名字
        res.setLastName(userBindData.getFirstName());// 姓氏
        var internationalTels = userBindData.getMobile().split("-");
        if (internationalTels.length == 1) {
            res.setMobileArea("+86");
        } else {
            res.setMobileArea("+" + internationalTels[0]);
        }
        return res;
    }

    public BizResult delInitData(IdRequest request) {
        if(request.getId()>0)
        {
            // 删除单条记录
            xgllUserBindDataIRepository.delById(request.getId());
        }
        else{
            // 删除 2023-08-16前的数据
            LocalDateTime now = LocalDateTime.of(2023, 8, 16,0,0);
            List<XGLLUserBindData> list = xgllUserBindDataIRepository.query(Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                    .and("CreateTime").lte(now));
            if(list.size()>0)
            {
                for (XGLLUserBindData xgllUserBindData : list) {
                   xgllUserBindDataIRepository.delById(xgllUserBindData.getId());
                }
            }
        }
        return BizResultUtil.success();
    }
}

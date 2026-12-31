package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.request.xtd3auth.Xtd3AuthAuditRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3auth.Xtd3AuthGetDetailRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3auth.Xtd3AuthLogQueryRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3auth.Xtd3AuthQueryPageRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3auth.Xtd3AuthRevokeRequest;
import com.jd.mallcoo.custom.mp.contract.response.xtd3auth.Xtd3AuthLogQueryResponse;
import com.jd.mallcoo.custom.mp.contract.response.xtd3auth.Xtd3AuthQueryPageResponse;
import com.jd.mallcoo.custom.mpcore.client.msg2.MessageCenterClient;
import com.jd.mallcoo.custom.mpcore.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.custom.mpcore.client.msg2.dto.UserAuth;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.AddMemberTagRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.DeleteMemberTagRequest;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.alibaba.fastjson.JSONObject;
import org.apache.commons.lang3.StringUtils;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3auth.Xtd3AuthOperationLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3auth.Xtd3WhiteCollarAuth;
import com.mongodb.ReadPreference;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.regex.Pattern;

/**
 * 新天地V3 社区身份认证 — 管理后台服务
 *
 * 功能：审核列表分页、审核操作（通过/驳回）、解除认证、详情查看、操作日志查询
 *       审核通过 → 打会员标签(标签ID由研发扩展配置) + 消息中心通知用户 + 写操作日志
 *       审核驳回 → 消息中心通知用户 + 写操作日志
 *       解除认证 → 删会员标签 + 消息中心通知用户 + 写操作日志
 */
@Service
public class Xtd3IdentityAuthMpService extends ServiceBase {

    private static final Logger logger = LoggerFactory.getLogger(Xtd3IdentityAuthMpService.class);

    private static final DateTimeFormatter DTF = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    /** 认证状态：0=未认证 1=审核中 2=已认证 3=已驳回 4=已解除 */
    private static final int STATUS_NOT_APPLIED = 0;
    private static final int STATUS_REVIEWING = 1;
    private static final int STATUS_VERIFIED = 2;
    private static final int STATUS_REJECTED = 3;
    private static final int STATUS_REVOKED = 4;

    /** 操作类型：1=提交申请 2=审核通过 3=审核驳回 4=解除认证 */
    private static final int OP_SUBMIT = 1;
    private static final int OP_AUDIT_PASS = 2;
    private static final int OP_AUDIT_REJECT = 3;
    private static final int OP_REVOKE = 4;

    /** 操作人类型：1=C端用户 2=MP后台用户 */
    private static final int OPERATOR_C_USER = 1;
    private static final int OPERATOR_MP_USER = 2;

    /** 研发扩展配置Key：认证类型 → 会员标签ID 映射，配置值为JSON，如 {"ruianOwner":26630,"ruianOffice":26631,"nearbyOffice":26632} */
    private static final String EXT_CONFIG_KEY = "Xtd3IdentityAuth_TagId_Map";

    /** 认证类型中文映射（列表展示用） */
    private static final Map<String, String> AUTH_TYPE_TEXT_MAP = new HashMap<>();
    static {
        AUTH_TYPE_TEXT_MAP.put("ruianOwner", "瑞安业主");
        AUTH_TYPE_TEXT_MAP.put("ruianOffice", "瑞安办公");
        AUTH_TYPE_TEXT_MAP.put("nearbyOffice", "周边办公");
    }

    /** 状态中文映射 */
    private static final Map<Integer, String> STATUS_TEXT_MAP = new HashMap<>();
    static {
        STATUS_TEXT_MAP.put(STATUS_REVIEWING, "审核中");
        STATUS_TEXT_MAP.put(STATUS_VERIFIED, "已认证");
        STATUS_TEXT_MAP.put(STATUS_REJECTED, "已驳回");
        STATUS_TEXT_MAP.put(STATUS_REVOKED, "已解除");
    }

    /** 操作类型中文映射 */
    private static final Map<Integer, String> OP_TYPE_TEXT_MAP = new HashMap<>();
    static {
        OP_TYPE_TEXT_MAP.put(OP_SUBMIT, "提交申请");
        OP_TYPE_TEXT_MAP.put(OP_AUDIT_PASS, "审核通过");
        OP_TYPE_TEXT_MAP.put(OP_AUDIT_REJECT, "审核驳回");
        OP_TYPE_TEXT_MAP.put(OP_REVOKE, "解除认证");
    }

    /** 操作人类型中文映射 */
    private static final Map<Integer, String> OPERATOR_TYPE_TEXT_MAP = new HashMap<>();
    static {
        OPERATOR_TYPE_TEXT_MAP.put(OPERATOR_C_USER, "C端用户");
        OPERATOR_TYPE_TEXT_MAP.put(OPERATOR_MP_USER, "后台管理员");
    }

    @Autowired
    private MongoTemplate mongoTemplate;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private MessageCenterClient messageCenterClient;

    @Autowired
    private AsyncService asyncService;

    /**
     * 审核列表分页查询
     */
    public Xtd3AuthQueryPageResponse queryPage(Xtd3AuthQueryPageRequest request) {
        int pageIndex = request.getPageIndex() != null ? request.getPageIndex() : 1;
        int pageSize = request.getPageSize() != null ? request.getPageSize() : 20;

        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and("IsDel").ne(true);

        if (request.getStatus() != null) {
            criteria.and("Status").is(request.getStatus());
        }
        if (request.getKeyword() != null && !request.getKeyword().trim().isEmpty()) {
            String kw = request.getKeyword().trim();
            // 一个关键词 OR 联合匹配姓名/手机号/公司
            Pattern pattern = Pattern.compile(kw, Pattern.CASE_INSENSITIVE);
            criteria.orOperator(
                    Criteria.where("UserName").regex(pattern),
                    Criteria.where("Mobile").regex(pattern),
                    Criteria.where("CompanyName").regex(pattern)
            );
        }

        Query query = new Query(criteria);
        long total = mongoTemplate.count(query, Xtd3WhiteCollarAuth.class);
        query.with(Sort.by(Sort.Direction.DESC, "ApplyTime"))
                .skip((long) (pageIndex - 1) * pageSize)
                .limit(pageSize);
        List<Xtd3WhiteCollarAuth> list = mongoTemplate.find(query, Xtd3WhiteCollarAuth.class);

        List<Xtd3AuthQueryPageResponse.AuthItem> items = new ArrayList<>();
        for (Xtd3WhiteCollarAuth auth : list) {
            items.add(convertToItem(auth));
        }

        Xtd3AuthQueryPageResponse response = new Xtd3AuthQueryPageResponse();
        response.setList(items);
        response.setTotal((int) total);
        response.setPageIndex(pageIndex);
        response.setPageSize(pageSize);
        return response;
    }

    /**
     * 审核操作（通过/驳回）
     *
     * 审核通过：打会员标签 + 发消息通知用户 + 写操作日志
     * 审核驳回：发消息通知用户 + 写操作日志
     */
    public Boolean audit(Xtd3AuthAuditRequest request) {
        if (request.getId() == null || request.getId() <= 0) {
            throw new BizException(0, "记录ID不能为空");
        }
        if (request.getStatus() == null || (request.getStatus() != STATUS_VERIFIED && request.getStatus() != STATUS_REJECTED)) {
            throw new BizException(0, "审核状态不合法");
        }
        if (request.getStatus() == STATUS_REJECTED && (request.getRejectReason() == null || request.getRejectReason().trim().isEmpty())) {
            throw new BizException(0, "驳回时必须填写驳回原因");
        }

        Xtd3WhiteCollarAuth auth = findByIdFromPrimary(request.getId());
        if (auth == null) {
            throw new BizException(0, "认证记录不存在");
        }
        if (auth.getStatus() != null && auth.getStatus() != STATUS_REVIEWING) {
            throw new BizException(0, "该记录不是审核中状态，无法审核");
        }

        // 获取当前操作人（MP后台用户）
        var currUser = getCurrUser();

        // 1. 更新审核状态
        Update update = new Update();
        update.set("Status", request.getStatus());
        update.set("AuditTime", LocalDateTime.now());
        update.set("UpdateTime", LocalDateTime.now());
        if (request.getStatus() == STATUS_REJECTED) {
            update.set("RejectReason", request.getRejectReason().trim());
        } else {
            update.unset("RejectReason");
        }

        mongoTemplate.updateFirst(
                new Query(Criteria.where("_id").is(request.getId())),
                update,
                Xtd3WhiteCollarAuth.class);

        // 2. 审核通过 → 打会员标签
        if (request.getStatus() == STATUS_VERIFIED) {
            addMemberTag(auth);
        }

        // 3. 异步发送消息通知（通过/驳回都发）
        sendAuditNotifyMessage(auth, request.getStatus(), request.getRejectReason());

        // 4. 写操作日志
        int opType = request.getStatus() == STATUS_VERIFIED ? OP_AUDIT_PASS : OP_AUDIT_REJECT;
        String remark = request.getStatus() == STATUS_REJECTED ? request.getRejectReason().trim() : null;
        writeOperationLog(auth, opType, OPERATOR_MP_USER,
                currUser != null ? currUser.getId() : 0,
                currUser != null ? currUser.getName() : "未知",
                remark);

        return true;
    }

    /**
     * 解除认证（仅对已认证记录操作）
     *
     * 将状态改为已解除(4)，删除会员标签，发消息通知用户，写操作日志
     */
    public Boolean revoke(Xtd3AuthRevokeRequest request) {
        if (request.getId() == null || request.getId() <= 0) {
            throw new BizException(0, "记录ID不能为空");
        }

        Xtd3WhiteCollarAuth auth = findByIdFromPrimary(request.getId());
        if (auth == null) {
            throw new BizException(0, "认证记录不存在");
        }
        if (auth.getStatus() == null || auth.getStatus() != STATUS_VERIFIED) {
            throw new BizException(0, "该记录不是已认证状态，无法解除");
        }

        // 获取当前操作人（MP后台用户）
        var currUser = getCurrUser();

        // 1. 更新状态为已解除
        Update update = new Update();
        update.set("Status", STATUS_REVOKED);
        update.set("RevokeTime", LocalDateTime.now());
        update.set("UpdateTime", LocalDateTime.now());
        update.unset("RejectReason");
        mongoTemplate.updateFirst(
                new Query(Criteria.where("_id").is(request.getId())),
                update,
                Xtd3WhiteCollarAuth.class);

        // 2. 删除会员标签
        removeMemberTag(auth);

        // 3. 异步发送消息通知
        sendRevokeNotifyMessage(auth);

        // 4. 写操作日志
        writeOperationLog(auth, OP_REVOKE, OPERATOR_MP_USER,
                currUser != null ? currUser.getId() : 0,
                currUser != null ? currUser.getName() : "未知",
                null);

        return true;
    }

    /**
     * 获取详情
     */
    public Xtd3AuthQueryPageResponse.AuthItem getDetail(Xtd3AuthGetDetailRequest request) {
        if (request.getId() == null || request.getId() <= 0) {
            throw new BizException(0, "记录ID不能为空");
        }
        Xtd3WhiteCollarAuth auth = findByIdFromPrimary(request.getId());
        if (auth == null) {
            throw new BizException(0, "认证记录不存在");
        }
        return convertToItem(auth);
    }

    /**
     * 查询操作日志
     */
    public Xtd3AuthLogQueryResponse queryLog(Xtd3AuthLogQueryRequest request) {
        int pageIndex = request.getPageIndex() != null ? request.getPageIndex() : 1;
        int pageSize = request.getPageSize() != null ? request.getPageSize() : 20;

        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and("IsDel").ne(true);

        if (request.getAuthId() != null && request.getAuthId() > 0) {
            criteria.and("AuthID").is(request.getAuthId());
        }

        Query query = new Query(criteria);
        long total = mongoTemplate.count(query, Xtd3AuthOperationLog.class);
        query.with(Sort.by(Sort.Direction.DESC, "OperationTime"))
                .skip((long) (pageIndex - 1) * pageSize)
                .limit(pageSize);
        List<Xtd3AuthOperationLog> list = mongoTemplate.find(query, Xtd3AuthOperationLog.class);

        List<Xtd3AuthLogQueryResponse.LogItem> items = new ArrayList<>();
        for (Xtd3AuthOperationLog log : list) {
            items.add(convertToLogItem(log));
        }

        Xtd3AuthLogQueryResponse response = new Xtd3AuthLogQueryResponse();
        response.setList(items);
        response.setTotal((int) total);
        response.setPageIndex(pageIndex);
        response.setPageSize(pageSize);
        return response;
    }

    // ========== 私有方法 ==========

    /**
     * 写操作日志
     * 失败不影响主流程，仅记录错误日志
     */
    private void writeOperationLog(Xtd3WhiteCollarAuth auth, int operationType,
                                   int operatorType, long operatorId, String operatorName, String remark) {
        try {
            Xtd3AuthOperationLog log = new Xtd3AuthOperationLog();
            log.setMallid(auth.getMallid());
            log.setAuthId(auth.getId());
            log.setUserId(auth.getUserID());
            log.setUserName(auth.getUserName());
            log.setMobile(auth.getMobile());
            log.setCompanyName(auth.getCompanyName());
            log.setAuthType(auth.getAuthType());
            log.setOperationType(operationType);
            log.setOperatorType(operatorType);
            log.setOperatorId(operatorId);
            log.setOperatorName(operatorName);
            log.setRemark(remark);
            log.setOperationTime(LocalDateTime.now());
            log.setIsDel(false);
            mongoTemplate.insert(log);
            logger.info("操作日志写入成功: authId={}, opType={}, operatorId={}, operatorName={}",
                    auth.getId(), operationType, operatorId, operatorName);
        } catch (Exception e) {
            logger.error("操作日志写入失败: authId={}, opType={}, error={}",
                    auth.getId(), operationType, e.getMessage(), e);
        }
    }

    /**
     * 从研发扩展配置读取认证类型对应的会员标签ID
     * 配置Key: Xtd3IdentityAuth_TagId_Map
     * 配置值(JSON): {"ruianOwner":26630,"ruianOffice":26631,"nearbyOffice":26632}
     *
     * @param mallId   商场ID
     * @param authType 认证类型
     * @return 标签ID，未配置或配置异常返回null
     */
    private Long getMemberTagIdByAuthType(Long mallId, String authType) {
        if (mallId == null || StringUtils.isEmpty(authType)) {
            return null;
        }
        try {
            String configValue = getExtConfig(mallId, EXT_CONFIG_KEY);
            if (StringUtils.isEmpty(configValue)) {
                logger.warn("研发扩展配置[{}]未配置或为空, mallId={}", EXT_CONFIG_KEY, mallId);
                return null;
            }
            JSONObject json = JSONObject.parseObject(configValue);
            Long tagId = json.getLong(authType);
            if (tagId == null) {
                logger.warn("研发扩展配置[{}]中未配置认证类型[{}]的标签ID, mallId={}", EXT_CONFIG_KEY, authType, mallId);
            }
            return tagId;
        } catch (Exception e) {
            logger.error("读取研发扩展配置[{}]异常: mallId={}, authType={}, error={}", EXT_CONFIG_KEY, mallId, authType, e.getMessage(), e);
            return null;
        }
    }

    /**
     * 打会员标签（审核通过时调用）
     * 标签ID由研发扩展配置 Xtd3IdentityAuth_TagId_Map 提供，按认证类型取值
     * 失败不影响主流程，仅记录日志
     */
    private void addMemberTag(Xtd3WhiteCollarAuth auth) {
        if (auth.getUserID() == null || auth.getMallid() == null) {
            logger.warn("打标签跳过：userId或mallId为空, id={}", auth.getId());
            return;
        }
        Long tagId = getMemberTagIdByAuthType(auth.getMallid(), auth.getAuthType());
        if (tagId == null) {
            logger.warn("打标签跳过：未配置认证类型[{}]对应的会员标签ID, mallId={}", auth.getAuthType(), auth.getMallid());
            return;
        }
        try {
            AddMemberTagRequest addRequest = new AddMemberTagRequest();
            addRequest.setMallID(auth.getMallid());
            addRequest.setMobile(auth.getMobile());
            addRequest.setMemberTagIDList(Collections.singletonList(tagId));
            var addTagRes = clientUser.addMemberTag(addRequest);
            if (addTagRes.getCode() != 1) {
                logger.error("打会员标签失败: userId={}, mallId={}, tagId={}, code={}, msg={}",
                        auth.getUserID(), auth.getMallid(), tagId, addTagRes.getCode(), addTagRes.getMessage());
            } else {
                logger.info("打会员标签成功: userId={}, mallId={}, tagId={}", auth.getUserID(), auth.getMallid(), tagId);
            }
        } catch (Exception e) {
            logger.error("打会员标签异常: userId={}, mallId={}, tagId={}, error={}",
                    auth.getUserID(), auth.getMallid(), tagId, e.getMessage(), e);
        }
    }

    /**
     * 发送审核结果消息通知（通过/驳回都发）
     * 通过消息中心 sendMessage 发送，消息中心会根据配置走短信等渠道
     * 失败不影响主流程，仅记录日志
     */
    private void sendAuditNotifyMessage(Xtd3WhiteCollarAuth auth, int auditStatus, String rejectReason) {
        if (auth.getUserID() == null || auth.getMallid() == null) {
            logger.warn("发消息跳过：userId或mallId为空, id={}", auth.getId());
            return;
        }
        asyncService.asyncDo(() -> {
            try {
                String event = auditStatus == STATUS_VERIFIED
                        ? "oneXtdAuthSuccess"
                        : "oneXtdAuthReject";

                SendMessageRequest sendRequest = new SendMessageRequest();
                sendRequest.Module = "custombusiness";
                sendRequest.Event = event;
                sendRequest.MallId = auth.getMallid();

                Map<String, String> parameters = new HashMap<>();
                parameters.put("time", LocalDateTime.now().format(DTF));
                parameters.put("userName", auth.getUserName() != null ? auth.getUserName() : "");
                if (auditStatus == STATUS_REJECTED) {
                    parameters.put("rejectReason", rejectReason != null ? rejectReason.trim() : "");
                }
                sendRequest.Parameters = parameters;

                UserAuth userAuth = new UserAuth();
                userAuth.UserId = auth.getUserID();
                userAuth.UserType = 1;
                sendRequest.UserAuth = userAuth;

                messageCenterClient.sendMessage(sendRequest);
                logger.info("消息通知发送成功: userId={}, mallId={}, event={}", auth.getUserID(), auth.getMallid(), event);
            } catch (Exception e) {
                logger.error("消息通知发送失败: userId={}, mallId={}, error={}", auth.getUserID(), auth.getMallid(), e.getMessage(), e);
            }
        });
    }

    /**
     * 删除会员标签（解除认证时调用）
     * 标签ID由研发扩展配置 Xtd3IdentityAuth_TagId_Map 提供，按认证类型取值
     * 失败不影响主流程，仅记录日志
     */
    private void removeMemberTag(Xtd3WhiteCollarAuth auth) {
        if (auth.getUserID() == null || auth.getMallid() == null) {
            logger.warn("删标签跳过：userId或mallId为空, id={}", auth.getId());
            return;
        }
        Long tagId = getMemberTagIdByAuthType(auth.getMallid(), auth.getAuthType());
        if (tagId == null) {
            logger.warn("删标签跳过：未配置认证类型[{}]对应的会员标签ID, mallId={}", auth.getAuthType(), auth.getMallid());
            return;
        }
        try {
            DeleteMemberTagRequest deleteRequest = new DeleteMemberTagRequest();
            deleteRequest.setMallID(auth.getMallid());
            deleteRequest.setMobile(auth.getMobile());
            deleteRequest.setMemberTagIDList(Collections.singletonList(tagId));
            var deleteTagRes = clientUser.DeleteMemberTag(deleteRequest);
            if (deleteTagRes.getCode() != 1) {
                logger.error("删会员标签失败: userId={}, mallId={}, tagId={}, code={}, msg={}",
                        auth.getUserID(), auth.getMallid(), tagId, deleteTagRes.getCode(), deleteTagRes.getMessage());
            } else {
                logger.info("删会员标签成功: userId={}, mallId={}, tagId={}", auth.getUserID(), auth.getMallid(), tagId);
            }
        } catch (Exception e) {
            logger.error("删会员标签异常: userId={}, mallId={}, tagId={}, error={}",
                    auth.getUserID(), auth.getMallid(), tagId, e.getMessage(), e);
        }
    }

    /**
     * 发送解除认证消息通知
     */
    private void sendRevokeNotifyMessage(Xtd3WhiteCollarAuth auth) {
        if (auth.getUserID() == null || auth.getMallid() == null) {
            logger.warn("发消息跳过：userId或mallId为空, id={}", auth.getId());
            return;
        }
        asyncService.asyncDo(() -> {
            try {
                SendMessageRequest sendRequest = new SendMessageRequest();
                sendRequest.Module = "custombusiness";
                sendRequest.Event = "oneXtdAuthRevoke";
                sendRequest.MallId = auth.getMallid();

                Map<String, String> parameters = new HashMap<>();
                parameters.put("time", LocalDateTime.now().format(DTF));
                parameters.put("userName", auth.getUserName() != null ? auth.getUserName() : "");
                sendRequest.Parameters = parameters;

                UserAuth userAuth = new UserAuth();
                userAuth.UserId = auth.getUserID();
                userAuth.UserType = 1;
                sendRequest.UserAuth = userAuth;

                messageCenterClient.sendMessage(sendRequest);
                logger.info("解除认证消息通知发送成功: userId={}, mallId={}", auth.getUserID(), auth.getMallid());
            } catch (Exception e) {
                logger.error("解除认证消息通知发送失败: userId={}, mallId={}, error={}", auth.getUserID(), auth.getMallid(), e.getMessage(), e);
            }
        });
    }

    /**
     * 从主节点读取认证记录（避免主从延迟导致读到旧数据）
     */
    private Xtd3WhiteCollarAuth findByIdFromPrimary(Long id) {
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.findOne(
                    new Query(Criteria.where("_id").is(id)),
                    Xtd3WhiteCollarAuth.class);
        } finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 手机号脱敏：前3位 + **** + 后4位，如 138****5678
     */
    private String maskMobile(String mobile) {
        if (mobile == null || mobile.isEmpty()) {
            return null;
        }
        if (mobile.length() < 7) {
            return mobile;
        }
        return mobile.substring(0, 3) + "****" + mobile.substring(mobile.length() - 4);
    }

    private Xtd3AuthQueryPageResponse.AuthItem convertToItem(Xtd3WhiteCollarAuth auth) {
        Xtd3AuthQueryPageResponse.AuthItem item = new Xtd3AuthQueryPageResponse.AuthItem();
        item.setId(auth.getId());
        item.setUserId(auth.getUserID());
        item.setUserName(auth.getUserName());
        item.setMobile(maskMobile(auth.getMobile()));
        item.setCompanyName(auth.getCompanyName());
        item.setOfficeBuilding(auth.getOfficeBuilding());
        item.setCardImage(auth.getCardImage());
        item.setStatus(auth.getStatus());
        item.setStatusText(STATUS_TEXT_MAP.getOrDefault(auth.getStatus(), ""));
        item.setRejectReason(auth.getRejectReason());
        item.setApplyTime(auth.getApplyTime() != null ? auth.getApplyTime().format(DTF) : null);
        item.setAuditTime(auth.getAuditTime() != null ? auth.getAuditTime().format(DTF) : null);
        item.setRevokeTime(auth.getRevokeTime() != null ? auth.getRevokeTime().format(DTF) : null);
        return item;
    }

    private Xtd3AuthLogQueryResponse.LogItem convertToLogItem(Xtd3AuthOperationLog log) {
        Xtd3AuthLogQueryResponse.LogItem item = new Xtd3AuthLogQueryResponse.LogItem();
        item.setId(log.getId());
        item.setAuthId(log.getAuthId());
        item.setUserId(log.getUserId());
        item.setUserName(log.getUserName());
        item.setMobile(maskMobile(log.getMobile()));
        item.setCompanyName(log.getCompanyName());
        item.setAuthType(log.getAuthType());
        item.setOperationType(log.getOperationType());
        item.setOperationTypeText(OP_TYPE_TEXT_MAP.getOrDefault(log.getOperationType(), ""));
        item.setOperatorType(log.getOperatorType());
        item.setOperatorTypeText(OPERATOR_TYPE_TEXT_MAP.getOrDefault(log.getOperatorType(), ""));
        item.setOperatorId(log.getOperatorId());
        item.setOperatorName(log.getOperatorName());
        item.setRemark(log.getRemark());
        item.setOperationTime(log.getOperationTime() != null ? log.getOperationTime().format(DTF) : null);
        return item;
    }
}

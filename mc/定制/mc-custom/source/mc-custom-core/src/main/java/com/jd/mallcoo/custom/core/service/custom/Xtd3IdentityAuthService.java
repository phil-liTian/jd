package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.request.xtd3auth.Xtd3AuthQueryRequest;
import com.jd.mallcoo.custom.contract.request.xtd3auth.Xtd3AuthSubmitRequest;
import com.jd.mallcoo.custom.contract.response.xtd3auth.Xtd3AuthStatusResponse;
import com.jd.mallcoo.custom.core.client.user.dto.UserCModel;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3auth.Xtd3AuthOperationLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3auth.Xtd3WhiteCollarAuth;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

/**
 * 新天地V3 社区身份认证 C 端服务
 *
 * 支持三种认证类型：ruianOwner, ruianOffice, nearbyOffice
 * 每次提交插入新记录，保留历史
 * 同一用户同一认证类型，审核中/已认证不允许重复提交
 */
@Service
public class Xtd3IdentityAuthService extends ServiceBase {

    private static final DateTimeFormatter DTF = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    /** 认证状态：0=未认证 1=审核中 2=已认证 3=已驳回 4=已解除 */
    private static final int STATUS_NOT_APPLIED = 0;
    private static final int STATUS_REVIEWING = 1;
    private static final int STATUS_VERIFIED = 2;
    private static final int STATUS_REJECTED = 3;
    private static final int STATUS_REVOKED = 4;

    /** 操作类型：1=提交申请 */
    private static final int OP_SUBMIT = 1;

    /** 操作人类型：1=C端用户 */
    private static final int OPERATOR_C_USER = 1;

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 获取所有认证类型的当前状态
     * 返回3种类型的最新状态列表
     */
    public List<Xtd3AuthStatusResponse> getStatusList(BaseUserIdRequest request) {
        Long mallID = request.getMallID();
        Long userId = request.getUserId();
        if (mallID == null || mallID <= 0) {
            throw new BizException(0, "商场ID不能为空");
        }
        if (userId == null || userId <= 0) {
            throw new BizException(0, "用户未登录");
        }

        String[] types = {"ruianOwner", "ruianOffice", "nearbyOffice"};
        List<Xtd3AuthStatusResponse> list = new ArrayList<>();
        for (String type : types) {
            Xtd3WhiteCollarAuth auth = findLatestAuth(mallID, userId, type);
            Xtd3AuthStatusResponse response;
            if (auth == null) {
                response = new Xtd3AuthStatusResponse();
                response.setAuthType(type);
                response.setStatus(STATUS_NOT_APPLIED);
            } else {
                response = convertToStatusResponse(auth);
            }
            list.add(response);
        }
        return list;
    }

    /**
     * 获取认证状态
     */
    public Xtd3AuthStatusResponse getStatus(Xtd3AuthQueryRequest request) {
        Long mallID = request.getMallID();
        Long userId = request.getUserId();
        if (mallID == null || mallID <= 0) {
            throw new BizException(0, "商场ID不能为空");
        }
        if (userId == null || userId <= 0) {
            throw new BizException(0, "用户未登录");
        }

        String authType = request.getAuthType();
        Xtd3WhiteCollarAuth auth = findLatestAuth(mallID, userId, authType);
        if (auth == null) {
            Xtd3AuthStatusResponse response = new Xtd3AuthStatusResponse();
            response.setAuthType(authType);
            response.setStatus(STATUS_NOT_APPLIED);
            return response;
        }
        return convertToStatusResponse(auth);
    }

    /**
     * 提交认证申请
     */
    public Xtd3AuthStatusResponse submit(Xtd3AuthSubmitRequest request) {
        Long mallID = request.getMallID();
        Long userId = request.getUserId();
        if (mallID == null || mallID <= 0) {
            throw new BizException(0, "商场ID不能为空");
        }
        if (userId == null || userId <= 0) {
            throw new BizException(0, "用户未登录");
        }
        String authType = request.getAuthType();
        if (authType == null || authType.trim().isEmpty()) {
            throw new BizException(0, "认证类型不能为空");
        }
        if (request.getCompanyName() == null || request.getCompanyName().trim().isEmpty()) {
            throw new BizException(0, "公司名称不能为空");
        }
        if (request.getOfficeBuilding() == null || request.getOfficeBuilding().trim().isEmpty()) {
            throw new BizException(0, "办公楼宇不能为空");
        }

        // 查询该类型最新记录
        Xtd3WhiteCollarAuth existing = findLatestAuth(mallID, userId, authType);

        if (existing != null) {
            // 已认证不允许重复提交
            if (existing.getStatus() != null && existing.getStatus() == STATUS_VERIFIED) {
                throw new BizException(0, "您已通过认证，无需重复提交");
            }
            // 审核中不允许重复提交
            if (existing.getStatus() != null && existing.getStatus() == STATUS_REVIEWING) {
                throw new BizException(0, "您的认证申请正在审核中，请耐心等待");
            }
        }

        // 根据登录用户 Token 获取用户信息，自动填充姓名和手机号（C端不传这两个字段）
        UserCModel user = getCurrUser(request, true);
        String userName = user.getUserName();
        String mobile = user.getMobile();
        logger.info("提交认证申请获取用户信息: userId={}, userName={}, mobile={}", userId, userName, mobile);

        // 插入新记录（保留历史）
        Xtd3WhiteCollarAuth auth = new Xtd3WhiteCollarAuth();
        auth.setMallid(mallID);
        auth.setUserID(userId);
        auth.setAuthType(authType);
        auth.setUserName(userName);
        auth.setMobile(mobile);
        auth.setCompanyName(request.getCompanyName().trim());
        auth.setOfficeBuilding(request.getOfficeBuilding().trim());
        auth.setCardImage(request.getCardImage());
        auth.setStatus(STATUS_REVIEWING);
        auth.setApplyTime(LocalDateTime.now());
        mongoTemplate.insert(auth);

        // 写操作日志（C端用户提交）
        writeSubmitLog(auth, user);

        return convertToStatusResponse(auth);
    }

    /**
     * 获取认证详情
     */
    public Xtd3AuthStatusResponse getDetail(Xtd3AuthQueryRequest request) {
        Long mallID = request.getMallID();
        Long userId = request.getUserId();
        if (mallID == null || mallID <= 0) {
            throw new BizException(0, "商场ID不能为空");
        }
        if (userId == null || userId <= 0) {
            throw new BizException(0, "用户未登录");
        }

        String authType = request.getAuthType();
        Xtd3WhiteCollarAuth auth = findLatestAuth(mallID, userId, authType);
        if (auth == null) {
            Xtd3AuthStatusResponse response = new Xtd3AuthStatusResponse();
            response.setAuthType(authType);
            response.setStatus(STATUS_NOT_APPLIED);
            return response;
        }
        return convertToStatusResponse(auth);
    }

    /**
     * 获取申请历史列表
     */
    public List<Xtd3AuthStatusResponse> getHistory(BaseUserIdRequest request) {
        Long mallID = request.getMallID();
        Long userId = request.getUserId();
        if (mallID == null || mallID <= 0) {
            throw new BizException(0, "商场ID不能为空");
        }
        if (userId == null || userId <= 0) {
            throw new BizException(0, "用户未登录");
        }

        List<Xtd3WhiteCollarAuth> records = mongoTemplate.find(
                new Query(Criteria.where("MallID").is(mallID)
                        .and("UserID").is(userId)
                        .and("IsDel").ne(true))
                        .with(Sort.by(Sort.Direction.DESC, "ApplyTime")),
                Xtd3WhiteCollarAuth.class);

        List<Xtd3AuthStatusResponse> list = new ArrayList<>();
        for (Xtd3WhiteCollarAuth auth : records) {
            list.add(convertToStatusResponse(auth));
        }
        return list;
    }

    // ========== 私有方法 ==========

    private Xtd3WhiteCollarAuth findLatestAuth(Long mallID, Long userId, String authType) {
        Query query = new Query(Criteria.where("MallID").is(mallID)
                .and("UserID").is(userId)
                .and("IsDel").ne(true));
        if (authType != null && !authType.isEmpty()) {
            query.addCriteria(Criteria.where("AuthType").is(authType));
        }
        query.with(Sort.by(Sort.Direction.DESC, "ApplyTime"));
        query.limit(1);
        return mongoTemplate.findOne(query, Xtd3WhiteCollarAuth.class);
    }

    private String getAuthTypeFromRequest(BaseUserIdRequest request) {
        // 不再使用反射，由 Xtd3AuthQueryRequest 直接提供
        return null;
    }

    private Xtd3AuthStatusResponse convertToStatusResponse(Xtd3WhiteCollarAuth auth) {
        Xtd3AuthStatusResponse response = new Xtd3AuthStatusResponse();
        response.setAuthType(auth.getAuthType());
        // 已解除(4) 对C端表现为未认证(0)，允许重新提交
        int status = auth.getStatus() != null ? auth.getStatus() : STATUS_NOT_APPLIED;
        if (status == STATUS_REVOKED) {
            status = STATUS_NOT_APPLIED;
        }
        response.setStatus(status);
        response.setRejectReason(auth.getRejectReason());
        // 仅已认证时返回真实姓名
        if (auth.getStatus() != null && auth.getStatus() == STATUS_VERIFIED) {
            response.setUserName(auth.getUserName());
        }
        response.setCompanyName(auth.getCompanyName());
        response.setOfficeBuilding(auth.getOfficeBuilding());
        response.setCardImage(auth.getCardImage());
        response.setApplyTime(auth.getApplyTime() != null ? auth.getApplyTime().format(DTF) : null);
        response.setAuditTime(auth.getAuditTime() != null ? auth.getAuditTime().format(DTF) : null);
        return response;
    }

    /**
     * 写提交申请操作日志（C端用户操作）
     * 失败不影响主流程，仅记录错误日志
     */
    private void writeSubmitLog(Xtd3WhiteCollarAuth auth, UserCModel user) {
        try {
            Xtd3AuthOperationLog log = new Xtd3AuthOperationLog();
            log.setMallid(auth.getMallid());
            log.setAuthId(auth.getId());
            log.setUserId(auth.getUserID());
            log.setUserName(auth.getUserName());
            log.setMobile(auth.getMobile());
            log.setCompanyName(auth.getCompanyName());
            log.setAuthType(auth.getAuthType());
            log.setOperationType(OP_SUBMIT);
            log.setOperatorType(OPERATOR_C_USER);
            log.setOperatorId(auth.getUserID() != null ? auth.getUserID() : 0);
            log.setOperatorName(user != null ? user.getUserName() : null);
            log.setOperationTime(LocalDateTime.now());
            log.setIsDel(false);
            mongoTemplate.insert(log);
        } catch (Exception e) {
            logger.error("C端提交操作日志写入失败: authId={}, error={}", auth.getId(), e.getMessage(), e);
        }
    }
}

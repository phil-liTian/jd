package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.contract.service.GetDeveloperInfoListRequest;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.model.mongo.open.entity.DeveloperInfo;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 开发者管理
 *
 * @author zhangzhiheng19
 */
@Repository
public class DeveloperInfoRepository extends OpenBaseMongoRepository<DeveloperInfo, Long> {

    private static final String ID = "_id";
    private static final String NAME = "Name";
    private static final String DESC = "Desc";
    private static final String PHONE_NUMBER = "PhoneNumber";
    private static final String REAL_NAME = "RealName";
    private static final String EMAIL = "Email";
    private static final String STATE = "State";
    private static final String IS_CHECK_SENSITIVE_INFO = "IsCheckSensitiveInfo";
    private static final String DISABLE_OUTPUT_MOBILE = "DisableOutputMobile";
    private static final String DISABLE_OUTPUT_ADDRESS = "DisableOutputAddress";
    private static final String DISABLE_OUTPUT_EMAIL = "DisableOutputEmail";
    private static final String DISABLE_OUTPUT_WXID = "DisableOutputWXID";
    private static final String DISABLE_OUTPUT_QQ = "DisableOutputQQ";
    private static final String DISABLE_OUTPUT_PLATE_NUMBER = "DisableOutputPlateNumber";
    private static final String UPDATE_ID = "UpdateID";
    private static final String UPDATE_NAME = "UpdateName";
    private static final String UPDATE_TIME = "UpdateTime";
    private static final String CREATE_TIME = "CreateTime";

    /**
    * 查询开发者分页列表（服务端契约）
    */
    public Pager<DeveloperInfo> pageList(com.jd.mallcoo.open.contract.service.GetDeveloperInfoListPageRequest request) {
        Criteria criteria = new Criteria();

        if (StringUtils.hasLength(request.getName())) {
            criteria = criteria.and(NAME).is(request.getName());
        }

        if (request.getId() != null) {
            criteria = criteria.and(ID).is(request.getId());
        }

        if (!CollectionUtils.isEmpty(request.getStateList())) {
            criteria = criteria.and(STATE).in(request.getStateList());
        }

        Query query = new Query(criteria);
        return getPageList(query, request.getPageIndex(), request.getPageSize(),
        Sort.by(Sort.Direction.DESC, ID));
    }

    /**
    * 查询开发者分页列表（管理端契约）
    */
    public Pager<DeveloperInfo> pageList(com.jd.mallcoo.open.contract.mpapi.GetDeveloperInfoListPageRequest request) {
        Criteria criteria = new Criteria();

        if (request.getName() != null && !"".equals(request.getName())) {
            Pattern pattern = Pattern.compile("^.*" + request.getName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and(NAME).regex(pattern);
        }

        if (StringUtils.hasLength(request.getCreateTimeStart()) && StringUtils.hasLength(request.getCreateTimeEnd())) {
            criteria = criteria.andOperator(
            Criteria.where(CREATE_TIME).gte(LocalDateTime.parse(request.getCreateTimeStart(), DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"))),
            Criteria.where(CREATE_TIME).lte(LocalDateTime.parse(request.getCreateTimeEnd(), DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")))
            );
        }

        if (request.getState() != null) {
            criteria = criteria.and(STATE).is(request.getState());
        }

        Query query = new Query(criteria);
        return getPageList(query, request.getPageIndex(), request.getPageSize(),
        Sort.by(Sort.Direction.DESC, ID));
    }

    /**
    * 查询开发者列表
    */
    public List<DeveloperInfo> findList(GetDeveloperInfoListRequest request) {
        Criteria criteria = new Criteria();

        if (!CollectionUtils.isEmpty(request.getStateList())) {
            criteria = criteria.and(STATE).in(request.getStateList());
        }

        Query query = new Query(criteria);
        return getList(query);
    }

    /**
    * 查询开发者详情
    */
    public DeveloperInfo getById(long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        return get(query);
    }

    /**
    * 查询开发者列表
    */
    public List<DeveloperInfo> findListById(Long id) {
        Criteria criteria = new Criteria();
        if (id != null) {
            criteria = criteria.and(ID).is(id);
        }
        Query query = new Query(criteria);
        return getList(query);
    }

    /**
    * 验证DevID是否存在且可用
    *
    * @param id
    * @return true：存在 false：不存在
    */
    public boolean existsById(Long id) {
        Criteria criteria = Criteria.where(ID).is(id).and(STATE).is(1);
        Query query = new Query(criteria);
        return getList(query) != null;
    }

    /**
    * 新增开发者
    */
    public DeveloperInfo addDeveloperInfo(DeveloperInfo developerInfo) {
        var userName = AuthContextUtil.getCurrentUser().getName();
        var userId = AuthContextUtil.getCurrentUser().getId();
        var now = LocalDateTime.now();

        developerInfo.setCreateTime(now);
        developerInfo.setCreator(userName);
        developerInfo.setCreatorId(userId);
        developerInfo.setUpdateTime(now);
        developerInfo.setUpdator(userName);
        developerInfo.setUpdatorId(userId);
        return insertAndReturn(developerInfo);
    }

    /**
    * 编辑开发者
    */
    public void updateDeveloperInfo(DeveloperInfo developerInfo) {
        Query query = new Query(Criteria.where(ID).is(developerInfo.getId()));

        Update update = new Update();
        update.set(UPDATE_ID, AuthContextUtil.getCurrentUser().getId());
        update.set(UPDATE_NAME, AuthContextUtil.getCurrentUser().getName());
        update.set(UPDATE_TIME, LocalDateTime.now());
        update.set(NAME, developerInfo.getName());
        update.set(DESC, developerInfo.getDesc());
        update.set(REAL_NAME, developerInfo.getRealName());
        update.set(PHONE_NUMBER, developerInfo.getPhoneNumber());
        update.set(EMAIL, developerInfo.getEmail());
        update.set(IS_CHECK_SENSITIVE_INFO, developerInfo.getIsCheckSensitiveInfo());
        update.set(DISABLE_OUTPUT_ADDRESS, developerInfo.getDisableOutputAddress());
        update.set(DISABLE_OUTPUT_EMAIL, developerInfo.getDisableOutputEmail());
        update.set(DISABLE_OUTPUT_MOBILE, developerInfo.getDisableOutputMobile());
        update.set(DISABLE_OUTPUT_QQ, developerInfo.getDisableOutputQQ());
        update.set(DISABLE_OUTPUT_WXID, developerInfo.getDisableOutputWXID());
        update.set(DISABLE_OUTPUT_PLATE_NUMBER, developerInfo.getDisableOutputPlateNumber());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
    * 编辑状态
    */
    public void updateState(DeveloperInfo developerInfo) {
        Query query = new Query(Criteria.where(ID).is(developerInfo.getId()));

        Update update = new Update();
        update.set(UPDATE_ID, AuthContextUtil.getCurrentUser().getId());
        update.set(UPDATE_NAME, AuthContextUtil.getCurrentUser().getName());
        update.set(UPDATE_TIME, LocalDateTime.now());
        update.set(STATE, developerInfo.getState());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
    * 查询所有已启用开发者列表
    */
    public List<DeveloperInfo> findListEnabled() {
        Query query = new Query(Criteria.where(STATE).is(1));
        return getList(query);
    }

    /**
    * 查询开发者列表
    */
    public List<DeveloperInfo> findListByDevId(Long id) {
        Criteria criteria = new Criteria();
        if (id != null) {
            criteria = criteria.and(ID).is(id);
        }
        Query query = new Query(criteria);
        return getList(query);
    }

    /**
    * 查询开发者列表
    */
    public List<DeveloperInfo> findListByDevIds(List<Long> devIdList) {
        Query query = new Query(Criteria.where(ID).in(devIdList));
        return getList(query);
    }
}

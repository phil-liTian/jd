package com.jd.mallcoo.mp.user.pmsn.custom.dao;

import com.jd.mallcoo.custom.JDThirdAccount;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.contract.pmsn.ThirdAccountListRequest;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

@Component
public class JDThirdAccountDao {

    @Autowired
    @Qualifier("customV2MongoTemplate")
    private MongoTemplate mongoTemplate;

    private static final String IS_DEL = "IsDel";
    private static final String ACCOUNT_TYPE = "AccountType";
    private static final String STATUS = "Status";
    private static final String ACCOUNT_NAME = "AccountName";
    private static final String PRJ_ID = "PrjID";
    private static final String CREATE_TIME = "CreateTime";

    /**
     * 第三方账户列表（分页查询）
     *
     * <p>对应 C# JinDiAccountService.ThirdAccountList</p>
     */
    public Pager<JDThirdAccount> getThirdAccountList(ThirdAccountListRequest request) {
        // 基础条件：未删除
        Criteria criteria = Criteria.where(IS_DEL).is(false);

        // 账户类型过滤
        if (request.getAccountType() != null) {
            criteria.and(ACCOUNT_TYPE).is(request.getAccountType());
        }

        // 账户状态过滤（对应 entity 的 Status 字段）
        if (request.getAccountStatus() != null) {
            criteria.and(STATUS).is(request.getAccountStatus());
        }

        // 账户名称模糊匹配
        if (StringUtils.isNotBlank(request.getAccountName())) {
            Pattern pattern = Pattern.compile(
                    Pattern.quote(request.getAccountName()),
                    Pattern.CASE_INSENSITIVE
            );
            criteria.and(ACCOUNT_NAME).regex(pattern);
        }

        // 项目ID列表过滤
        if (request.getProConfigIdList() != null) {
            criteria.and(PRJ_ID).in(request.getProConfigIdList());
        }

        Query query = new Query(criteria);
        long count = mongoTemplate.count(query, JDThirdAccount.class);

        List<JDThirdAccount> list = new ArrayList<>();
        if (count > 0) {
            query.skip((long) (request.getPageIndex() - 1) * request.getPageSize());
            query.limit(request.getPageSize());
            query.with(Sort.by(Sort.Direction.DESC, CREATE_TIME));
            list = mongoTemplate.find(query, JDThirdAccount.class);
        }

        return new Pager<>(request.getPageIndex(), request.getPageSize(), count, list);
    }
}

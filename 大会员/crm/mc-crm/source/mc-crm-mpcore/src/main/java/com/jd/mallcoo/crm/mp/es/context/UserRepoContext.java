package com.jd.mallcoo.crm.mp.es.context;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.crm.mp.domain.UserWrapperPageParam;
import com.jd.mallcoo.crm.mp.es.config.ElasticsearchConfig;
import com.jd.mallcoo.crm.mp.es.repository.ESUserRepository;
import com.jd.mallcoo.crm.mp.repository.UserRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

/**
 * UserRepository上下文，用于切换会员列表是查询mysql库，还是查询ES
 *
 * @author yuanchengman
 * @date 2023-01-06
 */
@Component
public class UserRepoContext {
    @Autowired
    private ElasticsearchConfig esConfig;
    @Autowired
    private ESUserRepository esUserRepository;
    @Autowired
    private UserRepository userRepository;

    public UserRepository getInstance(UserWrapperPageParam param) {
        if (esConfig.isEnabled() && isEs(param)) {
            return esUserRepository;
        }

        return userRepository;
    }

    /**
     * 根据查询条件判断是否查ES
     *
     * @param param
     * @return
     */
    private boolean isEs(UserWrapperPageParam param) {
        //一期：部分条件不支持ES查询
        if (StrUtil.isNotBlank(param.getUserName())) {
            return false;
        }
        if (param.getGender() != null) {
            return false;
        }
        if (param.getAgeStart() != null) {
            return false;
        }
        if (param.getAgeEnd() != null) {
            return false;
        }
        if (param.getBirthYearStart() != null) {
            return false;
        }
        if (param.getBirthYearEnd() != null) {
            return false;
        }
        if (param.getBirthDayStart() != null) {
            return false;
        }
        if (param.getBirthDayEnd() != null) {
            return false;
        }
        if (param.getBirthMonthStart() != null) {
            return false;
        }
        if (param.getBirthMonthEnd() != null) {
            return false;
        }
        if (param.getCredentialsType() != null) {
            return false;
        }
        if (StrUtil.isNotBlank(param.getCredentials())) {
            return false;
        }
        if (param.getEducation() != null) {
            return false;
        }
        if (param.getMarital() != null) {
            return false;
        }
        if (param.getHasChildren() != null) {
            return false;
        }
        if (param.getProvinceId() != null) {
            return false;
        }
        if (param.getCityId() != null) {
            return false;
        }
        if (param.getDistrcitsId() != null) {
            return false;
        }
        if (StrUtil.isNotBlank(param.getBusiness())) {
            return false;
        }
        if (param.getChildBirthMonthStart() != null) {
            return false;
        }
        if (param.getChildBirthMonthEnd() != null) {
            return false;
        }
        if (param.getChildBirthDayStart() != null) {
            return false;
        }
        if (param.getChildBirthDayEnd() != null) {
            return false;
        }
        if (param.getActivatedProjectId() != null) {
            return false;
        }

        return true;
    }
}

package com.jd.mallcoo.crm.mp.es.context;

import com.jd.mallcoo.crm.mp.domain.MemberPageQueryParam;
import com.jd.mallcoo.crm.mp.es.config.ElasticsearchConfig;
import com.jd.mallcoo.crm.mp.es.repository.ESMemberRepository;
import com.jd.mallcoo.crm.mp.repository.MemberRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

/**
 * MemberRepository上下文，用于切换会员列表是查询mysql库，还是查询ES
 *
 * @author yuanchengman
 * @date 2023-01-05
 */
@Component
public class MemberRepoContext {
    @Autowired
    private ElasticsearchConfig esConfig;
    @Autowired
    private ESMemberRepository esMemberRepository;
    @Autowired
    private MemberRepository memberRepository;

    public MemberRepository getInstance(MemberPageQueryParam param) {
        if (esConfig.isEnabled() && isEs(param)) {
            return esMemberRepository;
        }

        return memberRepository;
    }

    /**
     * 根据查询条件判断是否查ES
     *
     * @param param
     * @return
     */
    private boolean isEs(MemberPageQueryParam param) {
        //一期：集团层从ES查，项目层从mysql查
        if (param.getProjectId() != null && param.getProjectId() > 0L) {
            return false;
        }

        return true;
    }
}

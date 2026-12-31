package com.jd.mallcoo.crm.mp.business;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.domain.MemberSimple;
import com.jd.mallcoo.crm.mp.objmapping.MemberMapping;
import com.jd.mallcoo.crm.mp.repository.BonusRepository;
import com.jd.mallcoo.crm.mp.repository.MemberRepository;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.crm.mp.repository.UserInfoRepository;
import com.jd.mallcoo.crm.pojo.Bonus;
import com.jd.mallcoo.crm.pojo.Member;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.pojo.UserInfo;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-14
 */
@Service
public class MemberBizService {

    @Resource
    private MemberRepository memberRepository;

    @Resource
    private UserInfoRepository userInfoRepository;

    @Resource
    private BonusRepository bonusRepository;

    @Resource
    private ProjectRepository projectRepository;

    public MemberSimple getSimple(Long memberId) {
        Member member = memberRepository.selectById(memberId);
        if (member == null || member.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            return null;
        }

        MemberSimple simple = MemberMapping.INSTANCE.toSimple(member);

        UserInfo userInfo = userInfoRepository.getUserInfoByUserId(member.getUserId());
        if (userInfo != null){
            simple.setUserName(userInfo.getUserName());
        }

        Bonus bonus = bonusRepository.selectBonusByUserIdBonusPoolId(member.getGroupId(), null, member.getUserId());
        simple.setBonus(bonus == null ? null : bonus.getBonus());

        return simple;
    }

    public MemberSimple getSimple(Long memberId, Long projectId) {
        Member member = memberRepository.selectById(memberId);
        if (member == null || member.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            return null;
        }

        Project project = projectRepository.selectById(projectId);
        if (project == null) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS.getCode(), MpBizCodeEnum.PROJECT_NOT_EXISTS.getDesc());
        }

        MemberSimple simple = MemberMapping.INSTANCE.toSimple(member);

        UserInfo userInfo = userInfoRepository.getUserInfoByUserId(member.getUserId());
        if (userInfo != null) {
            simple.setUserName(userInfo.getUserName());
        }

        Bonus bonus = bonusRepository.selectBonusByUserIdBonusPoolId(member.getGroupId(), project.getBonusPoolId(), member.getUserId());
        simple.setBonus(bonus == null ? null : bonus.getBonus());

        return simple;
    }
}

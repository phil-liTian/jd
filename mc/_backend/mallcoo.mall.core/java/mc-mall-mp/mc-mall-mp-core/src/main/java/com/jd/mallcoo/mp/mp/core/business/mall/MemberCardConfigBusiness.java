package com.jd.mallcoo.mp.mp.core.business.mall;

import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MemberCardConfigRepo;
import com.jd.mallcoo.mp.pojo.entity.activity.MemberCardConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 会员卡配置业务服
 * 对应C#: Mc.Mall.MP.Business.MemberCardConfigBusiness
 */
@Service
public class MemberCardConfigBusiness {

    @Autowired
    private MemberCardConfigRepo memberCardConfigRepository;

    /**
     * 获取会员卡配置列
     * @param mallId 商场ID
     * @return 会员卡配置列
     */
    public List<MemberCardConfig> getMemberCardConfigList(Long mallId) {
        return memberCardConfigRepository.findByMallId(mallId);
    }
}

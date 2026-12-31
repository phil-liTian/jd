package com.jd.mallcoo.mp.host.mp;

import com.jd.mallcoo.mp.host.mp.service.AgreementService;
import com.jd.mallcoo.mp.mp.contract.response.agreement.UserAgreementMapper;
import com.jd.mallcoo.mp.pojo.entity.agreement.GroupUserAgreement;
import com.jd.mallcoo.mp.pojo.entity.agreement.UserAgreement;
import org.junit.jupiter.api.Test;
import org.springframework.test.util.ReflectionTestUtils;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNotNull;

public class AgreementServiceGroupPrivacyTest {

    @Test
    public void 集团协议启用隐私授权时项目协议保留该配置() {
        GroupUserAgreement groupAgreement = new GroupUserAgreement();
        groupAgreement.setId(10L);
        groupAgreement.setIsPrivacy(true);

        UserAgreement projectAgreement = ReflectionTestUtils.invokeMethod(
                new AgreementService(), "convertGroupToUserAgreement", groupAgreement, 10008L);

        assertNotNull(projectAgreement);
        assertEquals(Boolean.TRUE, projectAgreement.getIsPrivacy());
        assertEquals(Boolean.TRUE, UserAgreementMapper.INSTANCE.toDTO(projectAgreement).getIsPrivacy());
    }
}

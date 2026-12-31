package com.jd.mallcoo.mp.host.mp;

import com.jd.mallcoo.mp.host.mp.contract.request.groupagreement.GroupUserAgreementEditRequest;
import com.jd.mallcoo.mp.host.mp.controller.GroupAgreementController;
import com.jd.mallcoo.mp.mp.contract.response.agreement.GroupCustomAgreementDTO;
import com.jd.mallcoo.mp.mp.contract.response.agreement.GroupUserAgreementDTO;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.GroupCustomAgreementRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.GroupUserAgreementRepo;
import com.jd.mallcoo.mp.pojo.entity.agreement.GroupCustomAgreement;
import com.jd.mallcoo.mp.pojo.entity.agreement.GroupUserAgreement;
import org.junit.jupiter.api.Test;
import org.springframework.test.util.ReflectionTestUtils;

import java.util.Collections;
import java.util.List;
import java.util.concurrent.atomic.AtomicReference;

import static org.junit.jupiter.api.Assertions.*;

public class GroupUserAgreementEditTest {

    @Test
    public void 复制协议时保留子协议勾选状态并清空主协议编号() {
        GroupUserAgreement original = new GroupUserAgreement();
        original.setId(10L);
        original.setGroupId(20L);
        original.setAgreementShowType(2);
        GroupCustomAgreement child = new GroupCustomAgreement();
        child.setIsAgreementContent(true);
        child.setIsForcedConfirmation(true);
        child.setIsDefultChecked(true);
        child.setIsPrivacy(true);
        AtomicReference<Long> queriedVersionId = new AtomicReference<>();

        GroupUserAgreementRepo agreementRepo = new GroupUserAgreementRepo() {
            @Override
            public GroupUserAgreement getByIdAndGroupId(Long id, Long groupId) {
                assertEquals(Long.valueOf(10L), id);
                assertEquals(Long.valueOf(20L), groupId);
                return original;
            }
        };
        GroupCustomAgreementRepo customRepo = new GroupCustomAgreementRepo() {
            @Override
            public List<GroupCustomAgreement> findListByAgreementVersionId(Long agreementVersionId) {
                queriedVersionId.set(agreementVersionId);
                return Collections.singletonList(child);
            }
        };
        GroupAgreementController controller = new GroupAgreementController();
        ReflectionTestUtils.setField(controller, "groupUserAgreementRepo", agreementRepo);
        ReflectionTestUtils.setField(controller, "groupCustomAgreementRepo", customRepo);

        GroupUserAgreementEditRequest request = new GroupUserAgreementEditRequest();
        request.setId(10L);
        request.setMgroupId(20L);
        request.setIsCopy(true);
        GroupUserAgreementDTO result = controller.groupUserAgreementEdit(request).getData();

        assertNotNull(result);
        assertNull(result.getId());
        assertEquals(Long.valueOf(10L), original.getId());
        assertEquals(Long.valueOf(10L), queriedVersionId.get());
        assertEquals(1, result.getCustomAgreementList().size());
        GroupCustomAgreementDTO saved = result.getCustomAgreementList().get(0);
        assertEquals(Boolean.TRUE, saved.getIsAgreementContent());
        assertEquals(Boolean.TRUE, saved.getIsForcedConfirmation());
        assertEquals(Boolean.TRUE, saved.getIsDefultChecked());
        assertEquals(Boolean.TRUE, saved.getIsPrivacy());
    }
}

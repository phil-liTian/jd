package com.jd.mallcoo.crm.mp.test;

import com.jd.mallcoo.common.core.message.MessageConfig;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.mp.client.model.usercenter.ChangeMobileRequest;
import com.jd.mallcoo.crm.mp.contract.request.MaintCheckRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.ProjectShopDTO;
import com.jd.mallcoo.crm.mp.domain.MemberPreDePageQueryParam;
import com.jd.mallcoo.crm.mp.domain.MemberPreDeWrapper;
import com.jd.mallcoo.crm.mp.repository.dao.ProjectMapper;
import com.jd.mallcoo.crm.mp.service.MaintPageConfigService;
import com.jd.mallcoo.crm.mp.service.MemberPreDeService;
import com.jd.mallcoo.crm.mp.service.ShopService;
import com.jd.mallcoo.crm.mp.service.common.ApiService;
import com.jd.mallcoo.crm.mp.web.ServiceInitializer;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

import java.util.List;

@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class MpTest {
    @Autowired
    private ProjectMapper mapper;

    @Autowired
    private ApiService apiService;

    @Autowired
    private MessageConfig messageConfig;

    @Autowired
    private MemberPreDeService memberPreDeService;

    @Autowired
    private ShopService shopService;

    @Autowired
    private MaintPageConfigService maintPageConfigService;

    @Test
    public void test1() {
        Project project = mapper.selectById(1l);
        mapper.updateById(project);
    }

    /**
     * 修改用户中心手机号
     */
    @Test
    public void testUserCenterChangeMobile() {
        ChangeMobileRequest request = new ChangeMobileRequest();
        request.setProjectId(10122L);
        request.setUserId(3940905L);
        request.setNewMobile("15900904003");
        request.setOldMobile("15900904002");
        request.setRemark("test change mobile");
        request.setUpdatorId(0L);
        request.setUpdator("");

        BizResult bizResult = apiService.changeMpMobile(0L, 0L, request);
        System.out.println(JsonUtil.serialize(bizResult));
    }

    @Test
    public void getConfig(){
        String apiUrl = messageConfig.getApiUrl(MessageTypeEnum.SMS_BIZ_MSG.getCode());
        System.out.println(apiUrl);
    }

    @Test
    public void testGetMemberPreDeList(){
        MemberPreDePageQueryParam param = new MemberPreDePageQueryParam();
        param.setGroupId(844L);
        param.setProjectId(12066L);
        param.setPageIndex(1);
        param.setPageSize(10);

        Page<MemberPreDeWrapper> page = memberPreDeService.getMemberPreDePage(param);
        System.out.println(JsonUtil.serialize(page));
    }

    @Test
    public void testGetShopByMemberPoolId(){
        BizResult<List<ProjectShopDTO>> bizResult = shopService.getMemberPoolShops(2L);
        System.out.println(JsonUtil.serialize(bizResult));
    }

    @Test
    public void testMaintCheck(){
        MaintCheckRequest request = new MaintCheckRequest();
        request.setGroupId(844L);
        request.setProjectId(12066L);
        request.setPageRoute("/organization/groupmanage");

        ResultVO<?> bizResult = maintPageConfigService.checkMaint(request);
        System.out.println(JsonUtil.serialize(bizResult));
    }
}

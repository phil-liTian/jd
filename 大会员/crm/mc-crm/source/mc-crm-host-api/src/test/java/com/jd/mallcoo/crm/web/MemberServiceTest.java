package com.jd.mallcoo.crm.web;

import com.jd.mallcoo.crm.contract.request.GetGradeRecordsRequest;
import com.jd.mallcoo.crm.contract.request.GetMemberWithUserInfoRequest;
import com.jd.mallcoo.crm.contract.request.RegisterRequest;
import com.jd.mallcoo.crm.contract.request.UpdateMemberRequest;
import com.jd.mallcoo.crm.contract.response.dto.GradeRecordDTO;
import com.jd.mallcoo.crm.contract.response.dto.MemberPoolConfigDTO;
import com.jd.mallcoo.crm.contract.response.dto.MemberWithUserInfoDTO;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.openapi.contract.MergeMemberRequest;
import com.jd.mallcoo.crm.repository.MemberRepository;
import com.jd.mallcoo.crm.service.BonusOrderService;
import com.jd.mallcoo.crm.service.MemberPoolSettingService;
import com.jd.mallcoo.crm.service.MemberService;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

import java.util.ArrayList;
import java.util.List;

import static org.junit.Assert.assertTrue;

@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class)
public class MemberServiceTest {
    @Autowired
    private MemberService memberService;
    @Autowired
    private MemberPoolSettingService memberPoolSettingService;
    @Autowired
    private BonusOrderService bonusOrderService;

    @Autowired
    private MemberRepository memberRepository;

//    @Test
//    public void testBonusOrder() {
//        String test = bonusOrderService.test();
//        System.out.println(test);
//    }

    @Test
    public void updateMemberTest() {
        UpdateMemberRequest request = new UpdateMemberRequest();
        request.projectId = 63L;
        request.gradeRecordRemark = "";
        request.memberCardConfigId = 79L;
        request.userId = 886843792L;
        request.snsType = 0;
        request.tagIdList = new ArrayList<>();
        request.userInfo = "{\n" +
                "  \"carNo\": \"tesetawaf\",\n" +
                "  \"idNum\": \"\",\n" +
                "  \"userName\": \"test444\",\n" +
                "  \"birthday\": \"\",\n" +
                "  \"address\": \"上海市提篮桥\",\n" +
                "  \"age\": 10,\n" +
                "  \"business\": \"test\",\n" +
                "  \"childrenCount\": \"12\",\n" +
                "  \"email\": \"test123@163.com\",\n" +
                "  \"gender\": \"2\",\n" +
                "  \"hasChildren\": 0,\n" +
                "  \"income\": 0,\n" +
                "  \"isPostal\": \"1\",\n" +
                "  \"marital\": 3,\n" +
                "  \"provinceId\": \"1\",\n" +
                "  \"province\": null,\n" +
                "  \"cityId\": \"2\",\n" +
                "  \"city\": null,\n" +
                "  \"districtsId\": \"3\",\n" +
                "  \"districts\": null,\n" +
                "  \"reference\": \"test555\",\n" +
                "  \"wechat\": \"\",\n" +
                "  \"inviteCode\": \"\",\n" +
                "  \"remark1\": \"1\",\n" +
                "  \"remark2\": \"2\",\n" +
                "  \"remark3\": \"3\",\n" +
                "  \"remark4\": \"4\",\n" +
                "  \"remark5\": \"5\",\n" +
                "  \"remark6\": \"6\",\n" +
                "  \"remark7\": \"7\",\n" +
                "  \"remark8\": \"8\",\n" +
                "  \"remark9\": \"9\",\n" +
                "  \"remark10\": \"10\",\n" +
                "  \"remark11\": \"\",\n" +
                "  \"remark12\": \"\",\n" +
                "  \"remark13\": \"\",\n" +
                "  \"remark14\": \"\",\n" +
                "  \"remark15\": \"\",\n" +
                "  \"remark16\": \"\",\n" +
                "  \"remark17\": \"\",\n" +
                "  \"remark18\": \"\",\n" +
                "  \"remark19\": \"\",\n" +
                "  \"remark20\": \"\",\n" +
                "  \"acceptInfoTypeList\": [1,2,3],\n" +
                "  \"activeInterestList\": [1,2,3],\n" +
                "  \"focusInfoList\": [1,2,3],\n" +
                "  \"education\": \"4\",\n" +
                "  \"hobbyList\": [1,2,3],\n" +
                "  \"shoppingInterestList\": [1,2,3],\n" +
                "  \"conveyance\": 1,\n" +
                "  \"thirdCardNo\": \"\",\n" +
                "  \"credentialsType\": \"0\",\n" +
                "  \"credentials\": \"\",\n" +
                "  \"childBirthday1\": \"2023-12-02\",\n" +
                "  \"childBirthday2\": \"2023-12-02\",\n" +
                "  \"childBirthday3\": \"2023-12-02\"\n" +
                "}";
        request.status = 1;
        boolean flag = memberService.updateMember(request);
        assertTrue(flag);
    }

    @Test
    public void getMemberTest() {
        GetMemberWithUserInfoRequest request = new GetMemberWithUserInfoRequest();
        request.setProjectId(3L);
        request.setUserId(886843176L);
        request.setMobile("");

        BizResult<MemberWithUserInfoDTO> member = memberService.getMember(request);
        System.out.println(JsonUtil.serialize(member));
    }

    @Test
    public void getGradeRecordListTest() {
        GetGradeRecordsRequest request = new GetGradeRecordsRequest();
        request.projectId = 63L;
        request.userId = 886843235L;
        List<GradeRecordDTO> list = memberService.getGradeRecordList(request);
        System.out.println(JsonUtil.serialize(list));
    }

    @Test
    public void registerTest() {
        String json = "{\n" +
                "      \"deviceType\": 0,\n" +
                "      \"userInfo\": \"{\\\"ID\\\":2324624,\\\"ProjectType\\\":15710,\\\"MallID\\\":11868,\\\"UID\\\":3941536,\\\"UserName\\\":null,\\\"Gender\\\":null,\\\"Age\\\":null,\\\"Birthday\\\":null,\\\"BirthorYear\\\":null,\\\"IDNum\\\":null,\\\"Email\\\":null,\\\"Education\\\":null,\\\"Marital\\\":null,\\\"HasChildren\\\":null,\\\"ChildrenCount\\\":null,\\\"ProvinceID\\\":0,\\\"Province\\\":null,\\\"CityID\\\":0,\\\"City\\\":null,\\\"DistrictsID\\\":0,\\\"Districts\\\":null,\\\"ProvincialAreas\\\":null,\\\"Address\\\":null,\\\"Business\\\":null,\\\"Income\\\":null,\\\"Conveyance\\\":null,\\\"Wechat\\\":null,\\\"Reference\\\":null,\\\"InviteCode\\\":null,\\\"HobbyList\\\":null,\\\"ThirdCardNo\\\":null,\\\"IsPostal\\\":null,\\\"FocusInfoList\\\":null,\\\"AcceptInfoTypeList\\\":null,\\\"ShoppingInterestList\\\":null,\\\"ActiveInterestList\\\":null,\\\"CarNO\\\":null,\\\"CredentialsType\\\":0,\\\"Credentials\\\":null,\\\"ChildrenBirthday1\\\":null,\\\"ChildrenBirthday2\\\":null,\\\"ChildrenBirthday3\\\":null,\\\"Remark1\\\":null,\\\"Remark2\\\":null,\\\"Remark3\\\":null,\\\"Remark4\\\":null,\\\"Remark5\\\":null,\\\"Remark6\\\":null,\\\"Remark7\\\":null,\\\"Remark8\\\":null,\\\"Remark9\\\":null,\\\"Remark10\\\":null,\\\"Remark11\\\":null,\\\"Remark12\\\":null,\\\"Remark13\\\":null,\\\"Remark14\\\":null,\\\"Remark15\\\":null,\\\"Remark16\\\":null,\\\"Remark17\\\":null,\\\"Remark18\\\":null,\\\"Remark19\\\":null,\\\"Remark20\\\":null,\\\"MemberTagIDList\\\":[],\\\"CreateTime\\\":\\\"2021-09-07T16:27:14.294+08:00\\\",\\\"UpdateTime\\\":\\\"2021-09-07T16:27:14.294+08:00\\\",\\\"Status\\\":1}\",\n" +
                "      \"originSystem\": 0,\n" +
                "      \"operateId\": 0,\n" +
                "      \"memberCardConfigId\": 0,\n" +
                "      \"mobile\": \"18900904002\",\n" +
                "      \"snsType\": 3,\n" +
                "      \"projectId\": 11868,\n" +
                "      \"dataSource\": 17,\n" +
                "      \"tagIdList\": []\n" +
                "    }";
        RegisterRequest request = JsonUtil.parseObject(json, RegisterRequest.class);

        memberService.register(request);
    }

    @Test
    public void testGetMemberPoolConfig() {
        BizResult<MemberPoolConfigDTO> bizResult = memberPoolSettingService.getByProjectId(12079L);
        System.out.println(JsonUtil.serialize(bizResult));
    }

    @Test
    public void testGetLastGradeRecord() {
        GetGradeRecordsRequest request = new GetGradeRecordsRequest();
        request.projectId = 12079L;
        request.userId = 24809L;
        BizResult<GradeRecordDTO> bizResult = memberService.getLastGradeRecord(request);
        System.out.println(JsonUtil.serialize(bizResult));
    }

    @Test
    public void testMergeMember() {
        MergeMemberRequest request = new MergeMemberRequest();
        request.setProjectId(12066L);
        request.setUserId(0L);
        request.setMobile("13109589936");
        request.setBizStatus(0);
        request.setCardNo("");
        request.setSourceProjectId(0L);
        request.setUserInfo("{\"age\": 12}");

        memberService.mergeMember(request);
    }


    @Test
    public void testUpdate() {
        memberRepository.updateStatus(5L, BizStatusEnum.NORMAL.getCode());
    }
}

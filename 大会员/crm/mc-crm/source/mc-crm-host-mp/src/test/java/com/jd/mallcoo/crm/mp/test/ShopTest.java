
package com.jd.mallcoo.crm.mp.test;
import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.crm.mp.contract.request.BonusPool.GetDetailByBonusPoolRequest;
import com.jd.mallcoo.crm.mp.contract.request.BonusPool.UpdateBonusClearRemindRequest;
import com.jd.mallcoo.crm.mp.contract.request.TelPhone;
import com.jd.mallcoo.crm.mp.service.BonusClearRemindService;
import com.jd.mallcoo.crm.mp.service.ShopService;
import com.jd.mallcoo.crm.mp.web.ServiceInitializer;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.junit.Assert;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-14
 */
@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class ShopTest {

    @Resource
    private ShopService shopService;
    @Resource
    private BonusClearRemindService bonusClearRemindService;

    @Test
    public  void  testBonusClearRemindService()
    {
//        GetDetailByBonusPoolRequest request=new GetDetailByBonusPoolRequest();
//        request.setBonusPoolId(null);
//        request.setGroupId(2L);
//        request.setProjectId(3L);
//        bonusClearRemindService.getDetailByBonusPool(request);

        String strData="{\"groupId\":83,\"projectId\":\"\",\"bonusPoolId\":92,\"bonusClearRemind\":{\"isOpenRemind\":true,\"isProjectAloneSetting\":false,\"bonusClearDay\":60,\"sendMsgTime\":\"2021-04-25 16:54:16\",\"bonusClearRemindItemList\":[{\"bonusClearDay\":60,\"sendMsgTime\":\"2021-04-25 16:54:16\"},{\"bonusClearDay\":80,\"sendMsgTime\":\"2021-04-25 15:37:31\"}]},\"bonusClearInform\":{\"id\":8,\"bcrtype\":2,\"isOpenRemind\":false,\"bonusClearDay\":0,\"sendMsgTime\":\"2021-04-25 16:54:16\",\"isProjectAloneSetting\":false,\"bonusClearRemindItemList\":null}}";

        UpdateBonusClearRemindRequest request= JSON.parseObject(strData, UpdateBonusClearRemindRequest.class);
        BizResult bizResult = bonusClearRemindService.updateRemindInform(request);
        System.out.println(bizResult.getBizCode());

    }

    @Test
    public void TelephoneFormatSuccessTest() {
        List<TelPhone> list = new ArrayList<>();
        TelPhone telPhone1 = new TelPhone();
        telPhone1.setPhoneRemark("固话");
        telPhone1.setPhone("021-88888888");
        list.add(telPhone1);

        TelPhone telPhone2 = new TelPhone();
        telPhone2.setPhoneRemark("手机");
        telPhone2.setPhone("13100000000");
        list.add(telPhone2);

        try {
            shopService.checkTelPhoneFormat(list);
            Assert.assertTrue(true);
        } catch (Exception e) {
            Assert.fail();
        }
    }

    @Test
    public void TelephoneFormatFailedTest() {
        List<TelPhone> list = new ArrayList<>();
        TelPhone telPhone1 = new TelPhone();
        telPhone1.setPhoneRemark("固话");
        telPhone1.setPhone("02188888888");
        list.add(telPhone1);

        try {
            shopService.checkTelPhoneFormat(list);
            Assert.fail();
        } catch (Exception e) {
            Assert.assertTrue(true);
        }

        list = new ArrayList<>();
        telPhone1 = new TelPhone();
        telPhone1.setPhoneRemark("手机");
        telPhone1.setPhone("131000000000");
        list.add(telPhone1);

        try {
            shopService.checkTelPhoneFormat(list);
            Assert.fail();
        } catch (Exception e) {
            Assert.assertTrue(true);
        }

        list = new ArrayList<>();
        telPhone1 = new TelPhone();
        telPhone1.setPhoneRemark("手机");
        telPhone1.setPhone("1310000000");
        list.add(telPhone1);

        try {
            shopService.checkTelPhoneFormat(list);
            Assert.fail();
        } catch (Exception e) {
            Assert.assertTrue(true);
        }
    }
}

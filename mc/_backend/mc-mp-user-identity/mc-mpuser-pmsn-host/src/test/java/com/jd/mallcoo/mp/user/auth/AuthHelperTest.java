//package com.jd.mallcoo.mp.user.auth;
//
//import com.jd.mallcoo.mp.user.contract.GetCMSUserResponse;
//import com.jd.mallcoo.mp.user.contract.client.AuthApi;
//import com.jd.mallcoo.mp.user.pmsn.web.ServiceInitializer;
//import org.junit.Test;
//import org.junit.runner.RunWith;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.boot.test.context.SpringBootTest;
//import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;
//import org.springframework.util.CollectionUtils;
//
//@RunWith(SpringJUnit4ClassRunner.class)
//@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.RANDOM_PORT)
//public class AuthHelperTest {
//    @Autowired
//    private AuthApiClientProxy clientProxy;
//
//    @Autowired
//    private AuthApi authApi;
//
//    @Test
//    public void test1() {
////        String str = "91C77A3DA0335D91B15CDC6A61C0DA5347461B5FD6BFDC0E51F2EC3A0451647C22410D4BC1ACBAEEF4498C0E070B24698BAE72BC2D70B1ED";
////        JsonNode jsonNode = AuthHelper.parseSession(str);
//
//
////        HttpHeaders headers = new HttpHeaders();
////        MediaType type = MediaType.parseMediaType("application/json; charset=UTF-8");
////        headers.setContentType(type);
////        HttpEntity<String> entity = new HttpEntity<>("", headers);
////        String responseJson = restTemplate.postForObject("http://mpauth.innerapi-t.mallcoo.cn/User/get", entity, String.class);
////        System.out.println(responseJson);
//        String token = "U-R6GfSUFEqP2TQBGxnGmgaaw-2XxLME";
//        GetCMSUserResponse response = authApi.getUser(token);
//        clientProxy.validatePassword(response.Data);
//        long shopId = 0;
//        long mallId = 0;
//        long groupId = 0;
//        if (!CollectionUtils.isEmpty(response.Data.getShopIDList())) {
//            shopId = response.Data.getShopIDList().get(0);
//        }
//        if (!CollectionUtils.isEmpty(response.Data.getMallIDList())) {
//            mallId = response.Data.getMallIDList().get(0);
//        }
//        clientProxy.getPlatformInfo(shopId, mallId, groupId);
//    }
//}

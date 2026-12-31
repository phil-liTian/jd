//package com.jd.mallcoo.mp.user.dao;
//
//import com.jd.mallcoo.mp.user.pmsn.web.ServiceInitializer;
//import com.jd.mallcoo.mp.user.pojo.CMSUser;
//import org.junit.Assert;
//import org.junit.Test;
//import org.junit.runner.RunWith;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.boot.test.context.SpringBootTest;
//import org.springframework.data.mongodb.core.MongoTemplate;
//import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;
//
//import java.util.List;
//
//@RunWith(SpringJUnit4ClassRunner.class)
//@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.RANDOM_PORT)
//public class UserMongoTemplateTest {
//    @Autowired
//    private MongoTemplate mongoTemplate;
//
//    @Test
//    public void test1(){
//        List<CMSUser> list = mongoTemplate.findAll(CMSUser.class);
//        Assert.assertTrue(list.size()>0);
//    }
//}

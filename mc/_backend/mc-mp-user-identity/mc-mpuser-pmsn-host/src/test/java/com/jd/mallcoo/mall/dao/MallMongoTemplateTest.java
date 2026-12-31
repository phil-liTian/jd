//package com.jd.mallcoo.mall.dao;
//
//import com.jd.mallcoo.mall.pojo.Mall;
//import com.jd.mallcoo.mp.user.pmsn.web.ServiceInitializer;
//import org.junit.Assert;
//import org.junit.Test;
//import org.junit.runner.RunWith;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.beans.factory.annotation.Qualifier;
//import org.springframework.boot.test.context.SpringBootTest;
//import org.springframework.data.mongodb.core.MongoTemplate;
//import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;
//
//import java.util.List;
//
//@RunWith(SpringJUnit4ClassRunner.class)
//@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.RANDOM_PORT)
//public class MallMongoTemplateTest {
//
//    @Autowired
//    @Qualifier("mallMongoTemplate")
//    private MongoTemplate mongoTemplate;
//
//    @Test
//    public void test1(){
//        List<Mall> list = mongoTemplate.findAll(Mall.class);
//        Assert.assertTrue(list.size()>0);
//    }
//
//}

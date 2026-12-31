import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.crm.job.ServiceInitializer;
import com.jd.mallcoo.crm.repository.MemberRepository;
import org.apache.kafka.common.protocol.types.Field;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class Test2 {
    @Resource
    private MemberRepository memberRepository;
    @Test
    public void run() {

        //MemberEntity memberId = memberRepository.getMemberId(11);

        //region 注释
//        BigDecimal myval=new BigDecimal("100.969696");
//        System.out.println(new BigDecimal("-"+myval.toString()));

//        List<TestEntity> listtest = new ArrayList<>();
//        addList(listtest, 1, "张三", LocalDateTime.now().plusDays(-1), new BigDecimal("100"));
//        addList(listtest, 2, "张三2", LocalDateTime.now(), new BigDecimal("108.9"));
//        addList(listtest, 21, "张三21", LocalDateTime.now(), new BigDecimal("200.66"));
//        addList(listtest, 3, "李四", null, new BigDecimal("1022"));
//        addList(listtest, 5, "张三4", LocalDateTime.now().plusHours(-1), new BigDecimal("109.36"));
//        addList(listtest, 4, "李四2", null, new BigDecimal("-120"));
//        addList(listtest, 41, "李四421", null, new BigDecimal("-100.9"));
//
//        BigDecimal myBonus = listtest.stream().map(TestEntity::getBonus).reduce(BigDecimal::add).get();
//        BigDecimal myBonus2 = listtest.stream().map(TestEntity::getBonus).reduce(BigDecimal.ZERO, BigDecimal::add);
//        System.out.println(myBonus);
//        System.out.println(myBonus2);
        //region toJson
//        if (listtest.stream().anyMatch(f -> f.getId() == 12)) {
//            System.out.println(1);
//        } else {
//            System.out.println(0);
//        }
//
//        String strjosn = JSON.toJSONString(listtest); //JsonUtil.serialize(listtest);
//        List<TestEntity> listTestEntity = new ArrayList<>();
//        try {
//            listTestEntity = JSON.parseArray(strjosn, TestEntity.class); //JsonUtil.json2List(strjosn, TestEntity.class);
//        } catch (Exception ex) {
//            String error = ex.getMessage();
//        }
        //endregion

//        Map<String, List<TestEntity>> dicMallExpireBonuses=new HashMap<>();
//        if (!CollectionUtils.isEmpty(listtest)) {
//            for (TestEntity meb : listtest) {
//                var key = meb.getCreateTime() == null ? "NULL" : meb.getCreateTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
//                if (dicMallExpireBonuses.containsKey(key)) {
//                    List<TestEntity> list = new ArrayList<>();
//                    list.addAll(dicMallExpireBonuses.get(key));
//                    TestEntity projectExpireBonus = new TestEntity();
//                    projectExpireBonus.setId(meb.getId());
//                    projectExpireBonus.setCreateTime(meb.getCreateTime());
//                    projectExpireBonus.setName(meb.getName());
//                    list.add(projectExpireBonus);
//                    dicMallExpireBonuses.remove(key);
//                    dicMallExpireBonuses.put(key, list);
//                    //dicMallExpireBonuses.
//                } else {
//                    List<TestEntity> list = new ArrayList<>();
//                    TestEntity projectExpireBonus = new TestEntity();
//                    projectExpireBonus.setId(meb.getId());
//                    projectExpireBonus.setCreateTime(meb.getCreateTime());
//                    projectExpireBonus.setName(meb.getName());
//                    list.add(projectExpireBonus);
//                    dicMallExpireBonuses.put(key, list);
//                }
//            }
//        }
//
//        int size = dicMallExpireBonuses.size();
        //endregion

        List<Long> listtest=new ArrayList<>();
        listtest.add(199L);
        listtest.add(109L);
        listtest.add(129L);
        listtest.add(1209L);

        String strjosn = JSON.toJSONString(listtest); //JsonUtil.serialize(listtest);
        List<Long> listTestEntity = new ArrayList<>();
        try {
            listTestEntity = JSON.parseArray(strjosn, Long.class); //JsonUtil.json2List(strjosn, TestEntity.class);
        } catch (Exception ex) {
            String error = ex.getMessage();
        }

        System.out.println();
    }

    @Test
    public  void RunText() {
        String strTime = LocalDateTime.now().getYear() + "-" + LocalDateTime.now().getMonthValue() + "-" + LocalDateTime.now().getDayOfMonth() + " " + LocalDateTime.now().getHour() + ":" + LocalDateTime.now().getMinute() + ":" + LocalDateTime.now().getSecond();
        //LocalDateTime clearTime = LocalDateTime.parse(LocalDateTime.now().getYear() + "-" + LocalDateTime.now().getMonthValue() + "-" + LocalDateTime.now().getDayOfMonth() + " " + LocalDateTime.now().getHour() + ":" + LocalDateTime.now().getMinute() + ":" + LocalDateTime.now().getSecond(), DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        LocalDateTime clearTime = LocalDateTime.of(2020,11,12,LocalDateTime.now().getHour(),LocalDateTime.now().getMinute(),LocalDateTime.now().getSecond());
        System.out.println(strTime);
        //
    }

    private void addList(List<TestEntity> list, int id, String name, LocalDateTime time, BigDecimal bonus) {
        TestEntity test1 = new TestEntity();
        test1.setId(id);
        test1.setName(name);
        test1.setCreateTime(time);
        test1.setBonus(bonus);
        list.add(test1);
    }

}

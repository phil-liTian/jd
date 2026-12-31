import cn.hutool.core.lang.Tuple;
import cn.hutool.core.collection.ListUtil;
import com.jd.mallcoo.crm.business.BonusOrderLockBusiness;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BonusOrderTaskTypeEnum;
import com.jd.mallcoo.crm.job.ServiceInitializer;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.crm.repository.dao.ActiveProduceBonusMapper;
import com.jd.mallcoo.crm.repository.dao.BonusHistoryUserMapper;
import com.jd.mallcoo.crm.repository.dao.UserMapper;
import com.jd.mallcoo.crm.service.BonusClearService;
import com.jd.mallcoo.crm.service.BonusOrderService;
import net.sf.jsqlparser.expression.DateTimeLiteralExpression;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.ExecutorService;

@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class BonusOrderTest {
    @Resource
    private BonusOrderService bonusOrderService;
    @Resource
    private BonusOrderLockBusiness bonusOrderLockBusiness;
    @Resource
    private BonusClearService bonusClearService;
    @Resource
    private BonusHistoryUserRepository bonusHistoryUserRepository;
    @Resource
    private UserMapper userMapper;
    @Resource
    private BonusOrderUserBackrollRepository bonusOrderUserBackrollRepository;
    @Resource
    private MemberRepository memberRepository;
    @Resource
    private UserRepository userRepository;

    @Resource
    private ProjectExpireBonusRepository projectExpireBonusRepository;

    @Resource
    private ActiveProduceBonusRepository activeProduceBonusRepository;
    @Resource
    private ActiveProduceBonusMapper activeProduceBonusMapper;
    @Resource
    private BonusHistoryUserMapper bonusHistoryUserMapper;
    @Resource
    protected BonusOrderTaskRepository bonusOrderTaskRepository;
    @Resource
    protected BonusOrderMemberTaskRepository bonusOrderMemberTaskRepository;
    @Resource
    private BonusClearRuleRepository bonusClearRuleRepository;
    @Resource
    private ProjectRepository projectRepository;

    @Resource
    private BonusRepository bonusRepository;

    @Resource
    private BonusOrderLockTaskRepository bonusOrderLockTaskRepository;

    @Resource
    private BonusClearRemindsendMessageTaskRepository bonusClearRemindSendMessageTaskRepository;

    @Autowired
    private ExecutorService coreThreadPool;

    @Test
    public void test_Lock() {

        LocalDateTime dateTime=LocalDateTime.now();
        //var issu = bonusOrderLockBusiness.BonusClearRunLock(100L);

        CompletableFuture<Boolean> ij1 = CompletableFuture.supplyAsync(() -> {
            return bonusOrderLockBusiness.BonusClearRunLock(100L,dateTime);
        }, coreThreadPool);
        CompletableFuture<Boolean> ij2 = CompletableFuture.supplyAsync(() -> {
            return bonusOrderLockBusiness.BonusClearRunLock(100L,dateTime);
        }, coreThreadPool);
        CompletableFuture<Boolean> ij3 = CompletableFuture.supplyAsync(() -> {
            return bonusOrderLockBusiness.BonusClearRunLock(100L,dateTime);
        }, coreThreadPool);
        CompletableFuture.allOf(ij1, ij2, ij3).join();
        var issu1 = ij1.join();
        var issu2 = ij2.join();
        var issu3 = ij3.join();

        if (issu1) {
            System.out.println("1-成功！");
        } else {
            System.out.println("1-失败！");
        }

        if (issu2) {
            System.out.println("2-成功！");
        } else {
            System.out.println("2-失败！");
        }

        if (issu3) {
            System.out.println("3-成功！");
        } else {
            System.out.println("3-失败！");
        }

    }

    @Test
    public void test_BonusOrderLockTask() {
//        var task = new BonusOrderLockTask();
//        task.setId("test_zzp_001");
//        task.setGroupId(0L);
//        task.setValueStr("zzptest111222");
//        task.setValueLong(0L);
//        var bonusInsert = bonusOrderLockTaskRepository.insertUpdateBonusOrderLocakTask(task);
//        System.out.println(bonusInsert);

//        long l = bonusOrderLockBusiness.bonusClearSaveTaskIsLoad(108L, 101L);
//        System.out.println(l);

        Long myvalue = 3L;
        int i = 1;
        List<Long> listTest = new ArrayList<>(List.of(1L, 2L, 3L, 4L, 5L));
        listTest.remove(myvalue); // 移除值为 3L 的元素
        //listTest.remove(i);
        System.out.println(listTest); // 输出: [1, 2, 4, 5]


    }

    @Test
    public void test_BonusClearRule() {
        List<Long> list1 = new ArrayList<>();
        for (long i = 1; i <= 1000; i++) {
            list1.add(i);
        }
        List<List<Long>> split = ListUtil.split(list1, list1.size() / 3 + 1);
        List<List<Long>> split2 = ListUtil.split(list1, list1.size() / 4);
        List<List<Long>> split3 = ListUtil.split(list1, list1.size() / 4 + 1);
        for (List<Long> listChi : split) {
            System.out.println(listChi.size());
        }
        System.out.println("");

//        long minId = memberRepository.minId(1473L,1566L);
//        long maxId = memberRepository.maxId(1473L,1566L);
//
//        long minId2 = userRepository.minId(1473L);
//        long maxId2 = userRepository.maxId(1473L);
//
//        long minId3 = userRepository.minId(null);
//        long maxId3 = userRepository.maxId(null);
//
//        System.out.println(minId);
//        System.out.println(maxId);

//        long bonusPoolId = 72;
//
////        String str = "2022-01-01 00:00:59";
////        DateTimeFormatter dt1 = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
////        LocalDateTime dts = LocalDateTime.parse(str, dt1);
////        dts = dts.toLocalDate().atTime(0, 0, 0);
//        LocalDateTime dts = LocalDateTime.now().toLocalDate().atTime(0, 0, 0);
//        LocalDateTime dts_end = dts.toLocalDate().atTime(23, 59, 59, 999);
//        var bonusClearRuleList = bonusClearRuleRepository.getListAsync(bonusPoolId, dts);
//        boolean isBonusClear = false;
//        for (var bonusClear : bonusClearRuleList) {
//            if ((bonusClear.getClearTime().isAfter(dts) || bonusClear.getClearTime().equals(dts)) && (bonusClear.getClearTime().isBefore(dts_end))) {
//                isBonusClear = true;
//                break;
//            }
//        }

//        String str = "2023-09-04 00:00:00";
//        DateTimeFormatter dt1 = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
//        LocalDateTime dts = LocalDateTime.parse(str, dt1);
//
//        long bonusPoolId=1703;
//
//        List<Project> projectList = projectRepository.getProjectListNormal(bonusPoolId);
//        if (CollectionUtils.isEmpty(projectList)) {
//            return;
//        }
//        List<Long> projectIds = projectList.stream().map(m -> m.getId()).collect(Collectors.toList());
//
//        List<ProjectExpireBonus> listBasicClearOne = projectExpireBonusRepository.getListBasicClearOne(bonusPoolId, projectIds, dts);
//        if (CollectionUtils.isEmpty(listBasicClearOne)) {
//            return;
//        }
//
//        System.out.println(listBasicClearOne.size());

//        var list = bonusRepository.selectBonusClearList(92L, 1055472L, 1297109L, LocalDateTime.parse("2026-05-06 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
//        System.out.println(list.size());


    }

    @Test
    public void test_ActiveProduceBonusOrderTask() {
        String str = "2021-10-21 00:00:00";
        DateTimeFormatter dt1 = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        LocalDateTime myBonusExpireTime = LocalDateTime.parse(str, dt1);

        LocalDateTime myCreateTime = LocalDateTime.parse("2021-10-21 00:00:10", dt1);

        BonusOrderTask obj = new BonusOrderTask();
        obj.setCreateTime(myCreateTime);
        obj.setCalculateTime(myCreateTime);
        obj.setGroupId(706L);
        obj.setBonusPoolId(1634L);
        obj.setCardNo("20210000000001");
        obj.setUserId(92L);
        obj.setProjectId(11847L);
        obj.setMemberId(1001017L);
        obj.setMobile("13600000001");
        obj.setTaskType(BonusOrderTaskTypeEnum.ACTIVITYBONUSCLEAR.getCode());
        obj.setBonusClearRuleId(0L);
        obj.setBonusExpireTime(myBonusExpireTime);
        ActiveProduceBonus mc = activeProduceBonusMapper.selectById(7);

        var bonusHistoryUserInsert = bonusHistoryUserMapper.selectById(215);

        BonusOrderTask bonusOrderTaskObj = setBonusOrderTask(obj, new BigDecimal("-" + mc.getSurplusBonus().toString()), mc.getProjectId(), mc.getMemberId(), bonusHistoryUserInsert, BonusOrderTaskTypeEnum.ACTIVITYBONUSCLEAR, mc.getExpireTime());

        //endregion

        bonusOrderTaskRepository.insert(bonusOrderTaskObj);
        bonusOrderMemberTaskRepository.insertUpdateInc(obj.getBonusPoolId(), obj.getUserId(), obj.getMemberId(), 1);
//        bonusOrderLockBusiness.addUserBonusLock(obj.getGroupId(), obj.getBonusPoolId(), obj.getUserId(), obj.getMemberId(), 1);
    }

    private BonusOrderTask setBonusOrderTask(BonusOrderTask obj, BigDecimal bonus, long projectId, long memberId, BonusHistoryUser bonusHistoryUserInsert, BonusOrderTaskTypeEnum taskType, LocalDateTime bonusExpireTime) {

        BonusOrderTask bonusOrderTaskObj = new BonusOrderTask();
        bonusOrderTaskObj.setBonusPoolId(bonusHistoryUserInsert.getBonusPoolId());
        //bonusOrderTaskObj.setProjectId (mallExpireBonuse.getProjectId());
        bonusOrderTaskObj.setProjectId(projectId);
        bonusOrderTaskObj.setBonusTime(bonusHistoryUserInsert.getBonusTime());
        bonusOrderTaskObj.setBonus(bonus);
        //(new BigDecimal("-"+mallExpireBonuse.getSurplusBonus().toString()));
        //bonusOrderTaskObj.setTaskType (BonusOrderTaskTypeEnum.BASICBONUSCLEAR.getCode());
        bonusOrderTaskObj.setTaskType(taskType.getCode());
        bonusOrderTaskObj.setUserId(bonusHistoryUserInsert.getUserId());
        bonusOrderTaskObj.setBonusAction(bonusHistoryUserInsert.getBonusAction());
        bonusOrderTaskObj.setActionName(bonusHistoryUserInsert.getActionName());
        bonusOrderTaskObj.setBonusHistoryUserId(bonusHistoryUserInsert.getId());
        bonusOrderTaskObj.setUsableBonus(bonusHistoryUserInsert.getUseableBonus());
        bonusOrderTaskObj.setMobile(bonusHistoryUserInsert.getMobile());
        bonusOrderTaskObj.setCardNo(bonusHistoryUserInsert.getCardNo());
        bonusOrderTaskObj.setBizDesc(bonusHistoryUserInsert.getBhuDesc());
        bonusOrderTaskObj.setGroupId(bonusHistoryUserInsert.getGroupId());
        bonusOrderTaskObj.setMemberId(memberId);
        bonusOrderTaskObj.setCreateTime(bonusHistoryUserInsert.getCreateTime());
        bonusOrderTaskObj.setCalculateTime(bonusHistoryUserInsert.getCalculateTime());
        bonusOrderTaskObj.setUpdateTime(LocalDateTime.now());
        bonusOrderTaskObj.setIsUserBackroll(0);
        bonusOrderTaskObj.setReturnBonusHistoryUserId(0L);
        bonusOrderTaskObj.setIsReturnAccomplish(0);
        bonusOrderTaskObj.setIsReturnBonus(0);

        if (taskType == BonusOrderTaskTypeEnum.BASICBONUSCLEAR) {
            bonusOrderTaskObj.setBonusClearRuleId(obj.getBonusClearRuleId());
        }

        bonusOrderTaskObj.setBonusExpireTime(bonusExpireTime);
        return bonusOrderTaskObj;
    }


    @Test
    public void test() {
        try {
            var isStop = bonusOrderLockBusiness.isOrderTaskStop();
            if (!isStop) {
                bonusOrderService.basicBonusClearUpdateAsync();
            }

        } catch (Exception ex) {
            System.out.println(ex.getMessage());
        }
    }

    @Test
    public void save() {
        var mallCard = memberRepository.getMemberId(10000000000L, 1703, 81091381L, "20240000000105");
        System.out.println(mallCard.getBonus());
//        var listMallCard = memberRepository.getBonusPoolMembers(227, 6357);
//        List<BonusOrderUserBackroll> listBonusOrderUserBackroll = new ArrayList<>();
//        for (var mallcard : listMallCard) {
//            BonusOrderUserBackroll bonusOrderUserBackroll = new BonusOrderUserBackroll();
//            bonusOrderUserBackroll.setProjectId(mallcard.getProjectId());
//            bonusOrderUserBackroll.setGroupId(mallcard.getGroupId());
//            bonusOrderUserBackroll.setBonusPoolId(mallcard.getBonusPoolId());
//            bonusOrderUserBackroll.setUserId(mallcard.getUserId());
//            bonusOrderUserBackroll.setMemberId(mallcard.getId());
//            bonusOrderUserBackroll.setMemberPoolId(mallcard.getMemberPoolId());
//            bonusOrderUserBackroll.setPjName("");
//            bonusOrderUserBackroll.setBizStatus(BizStatusEnum.NORMAL.getCode());
//            //bonusOrderUserBackrollRepository.insert(bonusOrderUserBackroll);
//            listBonusOrderUserBackroll.add(bonusOrderUserBackroll);
//        }
//        bonusOrderUserBackrollRepository.saveBatch(listBonusOrderUserBackroll);
    }

    @Test
    public void getUserList() {
        var mallcard = memberRepository.getMemberId(236067, 92, 0L, "");
        BonusOrderUserBackroll bonusOrderUserBackroll = new BonusOrderUserBackroll();
        bonusOrderUserBackroll.setProjectId(mallcard.getProjectId());
        bonusOrderUserBackroll.setGroupId(mallcard.getGroupId());
        bonusOrderUserBackroll.setBonusPoolId(mallcard.getBonusPoolId());
        bonusOrderUserBackroll.setUserId(mallcard.getUserId());
        bonusOrderUserBackroll.setMemberId(mallcard.getId());
        bonusOrderUserBackroll.setMemberPoolId(mallcard.getMemberPoolId());
        bonusOrderUserBackroll.setPjName("");
        bonusOrderUserBackroll.setBizStatus(BizStatusEnum.NORMAL.getCode());
        bonusOrderUserBackrollRepository.insert(bonusOrderUserBackroll);
//        var list = userRepository.getUserProjectJoin(589, 147);
//        System.out.println(list.size());
    }

//    @Test
//    public void test2() {
//        var objBonus = bonusHistoryUserRepository.getById(4916278);
//        if (!CollectionUtils.isEmpty(objBonus.getBonusActivityRuleInfoList()) && objBonus.getBonus().compareTo(new BigDecimal("0")) == 1) {
//            System.out.printf("有消费活动积分");
//        } else {
//            System.out.printf("没有消费活动积分");
//        }

}
import com.jd.mallcoo.crm.business.ladder.center.MallCardUpDeManager;
import com.jd.mallcoo.crm.business.ladder.center.upgrade.MallCardUpSuper;
import com.jd.mallcoo.crm.domain.GradeChangeRuleDeEntity;
import com.jd.mallcoo.crm.domain.GradeChangeRuleEntity;
import com.jd.mallcoo.crm.domain.GradeChangeRuleUPEntity;
import com.jd.mallcoo.crm.domain.MemberEntity;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.GradeTypeEnum;
import com.jd.mallcoo.crm.job.ServiceInitializer;
import com.jd.mallcoo.crm.objmapping.GradeChangeRuleDeEntityMapping;
import com.jd.mallcoo.crm.pojo.ConsBonusHistory;
import com.jd.mallcoo.crm.pojo.MemberPreDe;
import com.jd.mallcoo.crm.pojo.MemberPreDeTask;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.crm.repository.dao.GradeChangeRuleMapper;
import com.jd.mallcoo.crm.repository.dao.MemberUpdeTaskMapper;
import com.jd.mallcoo.crm.repository.dao.ProjectExpireBonusMapper;
import com.jd.mallcoo.crm.service.MallCardDeService;

import com.jd.mallcoo.crm.service.MallCardUpService;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.temporal.ChronoUnit;
import java.util.*;
import java.util.stream.Collectors;

@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class LadderTaskJobTest {
    @Resource
    private MallCardUpService mallCardUpService;
    @Resource
    private MallCardDeService mallCardDeService;
    @Resource
    private GradeRecordRepository gradeRecordRepository;
    @Resource
    private MemberRepository memberRepository;
    @Resource
    private BonusHistoryUserRepository bonusHistoryUserRepository;
    @Resource
    private MemberPreDeTaskRepository memberPreDeTaskRepository;
    @Resource
    private MemberUpdeTaskMapper memberUpdeTaskMapper;

    @Resource
    private MallCardUpSuper mallCardUpSuper;
    @Resource
    private MemberPreDeRepository memberPreDeRepository;
    @Resource
    private ProjectExpireBonusRepository projectExpireBonusRepository;
    @Resource
    private ActiveProduceBonusRepository activeProduceBonusRepository;
    @Resource
    private UserRepository userRepository;
    @Resource
    private ConsBonusHistoryRepository consBonusHistoryRepository;
    @Resource
    private MallCardUpDeManager mallCardUpDeManager;

    @Resource
    private GradeChangeRuleMapper gradeChangeRuleMapper;


    @Resource
    private GradeConditionShopRepository gradeConditionShopRepository;

    @Test
    public void reUpdeRun() {
        ConsBonusHistory consBonusHistory = consBonusHistoryRepository.getById(29993);
        MemberEntity mallCard = memberRepository.getMemberEntityPoolIdAndUserIdNormal(consBonusHistory.getMemberPoolId(), consBonusHistory.getUserId(), 0);
        // boolean respre = mallCardUpDeManager.mallCardDeBackrollAsync(consBonusHistory.getProjectId(), "", mallCard, false, consBonusHistory.getCreateTime(), consBonusHistory.getTradeTime(), consBonusHistory.getProjectId(), false);

//        boolean respre = mallCardUpDeManager.mallCardDeBackrollAsync(consBonusHistory.getProjectId(), "", mallCard, false, consBonusHistory.getCreateTime(), consBonusHistory.getTradeTime(), consBonusHistory.getProjectId(), false);
//        memberPreDeTaskRepository.insertMallCardPreDeTask(mallCard.getMemberPoolId(), mallCard, consBonusHistory.getCreateTime(), consBonusHistory.getTradeTime());
    }

    @Test
    public void run() {
        try {
            String str = "2023-03-14 17:25:50";
            DateTimeFormatter dt1 = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
            LocalDateTime dts = LocalDateTime.parse(str, dt1);

            LocalDateTime dts2 = dts.plus(1, ChronoUnit.MILLIS);

            System.out.println(dts);
            System.out.println(dts2);


            List<Long> memberPoolIds = Arrays.asList(1701L, 1720L, 1985L, 1702L);
            Map<Long, List<GradeChangeRuleEntity>> dic_gradeChangeRule = new LinkedHashMap<>();
            Map<Long, List<GradeChangeRuleDeEntity>> dic_gradeChangeRule_de = new LinkedHashMap<>();

            Map<Long, List<GradeChangeRuleUPEntity>> dic_gradeChangeRule_Up = new LinkedHashMap<>();


            for (var memberPoolId : memberPoolIds) {

                if (!dic_gradeChangeRule.containsKey(memberPoolId)) {
                    List<GradeChangeRuleEntity> gradeChangeRuleEntities = gradeChangeRuleMapper.selectByBusinessPoolId(memberPoolId);
                    if (CollectionUtils.isEmpty(gradeChangeRuleEntities)) {
                        gradeChangeRuleEntities = new ArrayList<>();
                    }
                    dic_gradeChangeRule.put(memberPoolId, gradeChangeRuleEntities);
                    var gradeChangeRuleEntities_de = gradeChangeRuleEntities.stream().filter(f -> f.getGradeType() == GradeTypeEnum.DEGRADE.getCode()).collect(Collectors.toList());
                    List<GradeChangeRuleDeEntity> gradeChangeRuleDeList1 = GradeChangeRuleDeEntityMapping.toGradeChangeRuleDeEntity(gradeChangeRuleEntities_de, gradeConditionShopRepository);
                    dic_gradeChangeRule_de.put(memberPoolId, gradeChangeRuleDeList1);

                    var gradechangerulelist_up = gradeChangeRuleEntities.stream().filter(f -> f.getGradeType() == GradeTypeEnum.UPGRADE.getCode()).collect(Collectors.toList());
                    List<GradeChangeRuleUPEntity> GradeChangeRuleUPList = GradeChangeRuleDeEntityMapping.ToGradeChangeRuleUPEntity(gradechangerulelist_up, gradeConditionShopRepository);
                    dic_gradeChangeRule_Up.put(memberPoolId, GradeChangeRuleUPList);
                }
            }

            System.out.println(dic_gradeChangeRule.size());
            System.out.println(dic_gradeChangeRule_de.size());
            System.out.println(dic_gradeChangeRule_Up.size());

//            long minid = memberRepository.minId(1979L);
//            long maxid = memberRepository.maxId(1979L);
//            var con = gradeRecordRepository.getGradeRecord(1701L, 241791L, 49L, LocalDateTime.now());
//            System.out.println(1);

            //region 注释
//            List<MemberPreDeTask> memberPreDeTaskList = memberPreDeTaskRepository.getMemberPreDeTaskList();
//            System.out.printf(""+memberPreDeTaskList.size());

//            MemberPreDe userMemberPreDeList = memberPreDeRepository.getUserMemberPreDeList(1702L, 199038L, 1199942L);
//            if(userMemberPreDeList!=null)
//            {
//                System.out.println(1);
//            }
//            System.out.println(2);

            //mallCardDeService.mallCardPreDeTaskJob();
            // mallCardDeService.mallCardPreDeBackrollAsync();
            //mallCardUpService.memberUpJob();
            //mallCardDeService.mallCardDeRemindJob();
            //mallCardDeService.mallCardPreDeTaskJob();
//            LocalDateTime myLocalDate=LocalDateTime.now().plusSeconds(-7);
//            var list = memberUpdeTaskMapper.getMemberUpdeTaskList(myLocalDate);
//            System.out.println(list.size());

//            var member=memberRepository.getById(9170990);
//
//            MemberPreDeTask updateObj=new MemberPreDeTask();
//            updateObj.setMemberPoolId(member.getMemberPoolId());
//            updateObj.setMemberId(member.getId());
//            updateObj.setBizStatus(BizStatusEnum.NORMAL.getCode());
//            updateObj.setMobile(member.getMobile());
//            updateObj.setUserId(member.getUserId());
//            updateObj.setUpdateTime(LocalDateTime.now());
//            updateObj.setCreateTime(LocalDateTime.now());
//            updateObj.setGroupId(member.getGroupId());
//            updateObj.setCalculateTime(LocalDateTime.now());
//            updateObj.setOrderTime(LocalDateTime.now());
//
//            mallCardDeService.mallCardMallCardPreDeRun(updateObj);
            //endregion

        } catch (Exception e) {
            System.out.println(e.getMessage());
        }
    }

//    @Test
//    public void addPreDeTask() {
//
//        try {
//            MemberEntity member = memberRepository.getMemberId(103L);
//
//            memberPreDeTaskRepository.insertMallCardPreDeTask(member.getMemberPoolId(), member, LocalDateTime.now(), LocalDateTime.now());
//        } catch (Exception e) {
//            e.printStackTrace();
//        }
//    }
//
//    @Test
//    public void getMember() {
//        try {
//            //var maxId=bonusHistoryUserRepository.getMaxId();
//            var mallCard = memberRepository.getMemberId(9);
//            var gradeRecord = gradeRecordRepository.getGradeRecord(mallCard.getMemberPoolId(), mallCard.getUserId(), mallCard.getMemberCardConfigId(), LocalDateTime.now());
//            System.out.println(gradeRecord.getTitleAfter());
//        } catch (Exception ex) {
//            System.out.println(ex.getMessage());
//        }
//    }
}

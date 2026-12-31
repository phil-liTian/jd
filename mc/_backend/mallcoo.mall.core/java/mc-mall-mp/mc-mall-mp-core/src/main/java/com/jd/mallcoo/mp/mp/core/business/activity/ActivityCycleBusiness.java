package com.jd.mallcoo.mp.mp.core.business.activity;

import com.jd.mallcoo.mp.pojo.entity.activity.ActivityCycleSession;

import com.jd.mallcoo.mp.pojo.entity.activity.ActivityCycleSession;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ActivityCycleSessionRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PromotionSessionRepo;
import com.jd.mallcoo.mp.pojo.entity.promotion.Promotion;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionSession;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionSessionType;
import org.springframework.stereotype.Service;

import java.time.DayOfWeek;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.temporal.TemporalAdjusters;
import java.util.ArrayList;
import java.util.List;

@Service
public class ActivityCycleBusiness {

    private final ActivityCycleSessionRepo activityCycleSessionRep;
    private final PromotionSessionRepo activitySessionRepo;

    public ActivityCycleBusiness(ActivityCycleSessionRepo activityCycleSessionRep,
                                  PromotionSessionRepo activitySessionRepo) {
        this.activityCycleSessionRep = activityCycleSessionRep;
        this.activitySessionRepo = activitySessionRepo;
    }

    public void operateSession(Promotion activityEn, Long userID, String userName) {
        DayOfWeek dayOfWeekEnum = LocalDate.now().getDayOfWeek();
        int week = dayOfWeekEnum.getValue();

        LocalDate nextMondayDate = LocalDate.now().with(TemporalAdjusters.next(DayOfWeek.MONDAY));
        LocalDate currentMondayDate = nextMondayDate.minusDays(7);

        if (activityEn.getStartTime() != null && activityEn.getSignStartTime() != null) {
            LocalDate activityStartDate = activityEn.getStartTime().toLocalDate();
            LocalDate signStartTimeDate = activityEn.getSignStartTime().toLocalDate();

            if (activityStartDate.isAfter(nextMondayDate.minusDays(1)) && signStartTimeDate.isAfter(nextMondayDate.minusDays(1))) {
                return;
            }
        }

        List<ActivityCycleSession> sessionCycleList = activityCycleSessionRep.getSessionListByActivityID(
                activityEn.getMallID(), activityEn.getId());

        List<PromotionSession> sessionAllList = activitySessionRepo.getCycleListByActID(activityEn.getId());

        List<PromotionSession> sessionList = new ArrayList<>();
        if (sessionAllList != null && !sessionAllList.isEmpty()) {
            LocalDateTime currentMondayDateTime = currentMondayDate.atStartOfDay();
            for (PromotionSession session : sessionAllList) {
                if (session.getEnterStartTime() != null && 
                    (session.getEnterStartTime().isEqual(currentMondayDateTime) || session.getEnterStartTime().isAfter(currentMondayDateTime))) {
                    sessionList.add(session);
                }
            }

            List<PromotionSession> overdueList = new ArrayList<>();
            for (PromotionSession session : sessionAllList) {
                if (session.getEnterStartTime() != null && session.getEnterStartTime().isBefore(currentMondayDateTime)) {
                    overdueList.add(session);
                }
            }

            if (!overdueList.isEmpty()) {
                remedyCycle(overdueList, userID, userName);
            }
        }

        if (sessionList != null && !sessionList.isEmpty()) {
            for (ActivityCycleSession cycleItem : sessionCycleList) {
                if (cycleItem.getWeekList() == null) continue;
                
                for (Integer opWeekDay : cycleItem.getWeekList()) {
                    if (opWeekDay >= week) {
                        PromotionSession findSession = null;
                        for (PromotionSession session : sessionList) {
                            if (session.getCycleSessionID() != null && 
                                session.getCycleSessionID().equals(cycleItem.getId()) &&
                                session.getWeekDay() != null && session.getWeekDay().equals(opWeekDay) &&
                                session.getSessionTime() != null && session.getSessionTime().equals(cycleItem.getSessionTime()) &&
                                session.getEnterTime() != null && session.getEnterTime().equals(cycleItem.getEnterTime())) {
                                findSession = session;
                                break;
                            }
                        }

                        if (findSession != null && findSession.getId() != null && findSession.getId() > 0) {
                            if (findSession.getTotalCount() != null && cycleItem.getSingleCount() != null &&
                                !findSession.getTotalCount().equals(cycleItem.getSingleCount())) {
                                
                                int opCount = cycleItem.getSingleCount() - findSession.getTotalCount();

                                if (opCount > 0) {
                                    ActivityCycleSession useItem = activityCycleSessionRep.useCycleSessionTotalCount(
                                            cycleItem.getId(), opCount);
                                    if (useItem != null && useItem.getId() != null && useItem.getId() > 0) {
                                        cycleItem.setRemainCount(useItem.getRemainCount());
                                        modifyCycleCount(findSession.getId(), opCount);
                                    } else {
                                        if (cycleItem.getRemainCount() != null && cycleItem.getRemainCount() > 0) {
                                            useItem = activityCycleSessionRep.useCycleSessionTotalCount(
                                                    cycleItem.getId(), cycleItem.getRemainCount());
                                            if (useItem != null && useItem.getId() != null && useItem.getId() > 0) {
                                                modifyCycleCount(findSession.getId(), cycleItem.getRemainCount());
                                                cycleItem.setRemainCount(useItem.getRemainCount());
                                            }
                                        }
                                    }
                                } else {
                                    int resetCount = -opCount;
                                    if (findSession.getRemainCount() != null && findSession.getRemainCount() < resetCount) {
                                        resetCount = findSession.getRemainCount();
                                    }
                                    if (resetCount > 0) {
                                        modifyCycleCount(findSession.getId(), -resetCount);
                                        ActivityCycleSession useItem = activityCycleSessionRep.resetUseCycleSessionTotalCount(
                                                cycleItem.getId(), resetCount);
                                        if (useItem != null && useItem.getId() != null && useItem.getId() > 0) {
                                            cycleItem.setRemainCount(useItem.getRemainCount());
                                        }
                                    }
                                }
                            }
                        } else {
                            CycleSessionResult tupleItem = declareActSession(cycleItem, opWeekDay, week, userID, userName);
                            if (tupleItem != null && tupleItem.isSuccess()) {
                                cycleItem.setRemainCount(tupleItem.getCycleSession().getRemainCount());
                            }
                        }
                    }
                }
            }
        } else {
            for (ActivityCycleSession session : sessionCycleList) {
                if (session.getWeekList() == null) continue;
                
                for (Integer opWeekDay : session.getWeekList()) {
                    if (opWeekDay >= week) {
                        CycleSessionResult tupleItem = declareActSession(session, opWeekDay, week, userID, userName);
                        if (tupleItem != null && tupleItem.isSuccess()) {
                            session.setRemainCount(tupleItem.getCycleSession().getRemainCount());
                        }
                    }
                }
            }
        }
    }

    private CycleSessionResult declareActSession(ActivityCycleSession cycleSession, int weekDay, int dayOfWeek,
                                                   Long userID, String userName) {
        if (dayOfWeek <= weekDay) {
            return addActSession(cycleSession, weekDay, dayOfWeek, userID, userName);
        }
        return new CycleSessionResult(cycleSession, false);
    }

    private CycleSessionResult addActSession(ActivityCycleSession cycleSession, int weekDay, int dayOfWeek,
                                               Long userID, String userName) {
        CycleSessionDateResult cycleTupleData = getCycleSessionDate(weekDay, dayOfWeek);
        if (cycleTupleData.isSuccess()) {
            CycleSessionTimeResult cycleTupleSessionStartTime = getCycleSessionTime(weekDay, cycleSession.getSessionTime(), dayOfWeek, true, false);
            CycleSessionTimeResult cycleTupleSessionEndTime = getCycleSessionTime(weekDay, cycleSession.getSessionTime(), dayOfWeek, false, false);
            CycleSessionTimeResult cycleTupleSessionEnterStartTime = getCycleSessionTime(weekDay, cycleSession.getEnterTime(), dayOfWeek, true, true);
            CycleSessionTimeResult cycleTupleSessionEnterEndTime = getCycleSessionTime(weekDay, cycleSession.getEnterTime(), dayOfWeek, false, true);

            if (cycleTupleSessionStartTime.isSuccess() && cycleTupleSessionEndTime.isSuccess() &&
                cycleTupleSessionEnterStartTime.isSuccess() && cycleTupleSessionEnterEndTime.isSuccess()) {

                if (cycleSession.getRemainCount() != null && cycleSession.getRemainCount() > 0) {
                    int opCount = cycleSession.getSingleCount() != null ? cycleSession.getSingleCount() : 0;
                    if (cycleSession.getRemainCount() < opCount) {
                        opCount = cycleSession.getRemainCount();
                    }

                    ActivityCycleSession useItem = activityCycleSessionRep.useCycleSessionTotalCount(
                            cycleSession.getId(), opCount);
                    if (useItem != null && useItem.getId() != null && useItem.getId() > 0) {
                        PromotionSession newSession = new PromotionSession();
                        newSession.setMallID(cycleSession.getMallID());
                        newSession.setMallName(cycleSession.getMallName());
                        newSession.setPromotionID(cycleSession.getPromotionID());
                        newSession.setPromotionName(cycleSession.getPromotionName());
                        newSession.setSessionStartDate(cycleTupleData.getDate().atStartOfDay());
                        newSession.setSessionEndDate(cycleTupleData.getDate().atStartOfDay());
                        newSession.setSessionStartTime(cycleTupleSessionStartTime.getDateTime());
                        newSession.setSessionEndTime(cycleTupleSessionEndTime.getDateTime());
                        newSession.setEnterStartTime(cycleTupleSessionEnterStartTime.getDateTime());
                        newSession.setEnterEndTime(cycleTupleSessionEnterEndTime.getDateTime());
                        newSession.setTotalCount(opCount);
                        newSession.setRemainCount(opCount);
                        newSession.setIsMultiSession(true);
                        newSession.setSessionType(PromotionSessionType.Multi.getValue());
                        newSession.setIsDel(false);
                        newSession.setIsPreDel(false);
                        newSession.setIsPreEdit(false);
                        newSession.setChangeCount(0);
                        newSession.setCreateTime(LocalDateTime.now());
                        newSession.setCreatorID(userID);
                        newSession.setCreator(userName);
                        newSession.setUpdateTime(LocalDateTime.now());
                        newSession.setUpdatorID(userID);
                        newSession.setUpdator(userName);
                        newSession.setDesc("");
                        newSession.setIsCycleSession(true);
                        newSession.setCycleSessionID(cycleSession.getId());
                        newSession.setWeekDay(weekDay);
                        newSession.setUseCount(0);
                        newSession.setIsExpire(false);
                        newSession.setSessionTime(cycleSession.getSessionTime());
                        newSession.setEnterTime(cycleSession.getEnterTime());

                        activitySessionRepo.insert(newSession);

                        return new CycleSessionResult(useItem, true);
                    }
                }
            }
        }
        return new CycleSessionResult(cycleSession, false);
    }

    private CycleSessionTimeResult getCycleSessionTime(int weekDay, String time, int dayOfWeek, 
                                                         boolean isGetStartTime, boolean isEnterTime) {
        LocalDateTime returnTime = LocalDate.now().atStartOfDay();
        try {
            int hour;
            int minute;

            if (time == null || !time.contains("~")) {
                return new CycleSessionTimeResult(false, returnTime);
            }

            String[] timeParts = time.split("~");
            if (isGetStartTime) {
                String[] startParts = timeParts[0].split(":");
                hour = Integer.parseInt(startParts[0]);
                minute = Integer.parseInt(startParts[1]);
            } else {
                String[] endParts = timeParts[1].split(":");
                hour = Integer.parseInt(endParts[0]);
                minute = Integer.parseInt(endParts[1]);
            }

            if (dayOfWeek == 7) {
                if (weekDay == 7) {
                    returnTime = returnTime.withHour(hour).withMinute(minute);
                    if (!isGetStartTime && isEnterTime) {
                        if (returnTime.isBefore(LocalDateTime.now().plusMinutes(5))) {
                            return new CycleSessionTimeResult(false, returnTime);
                        }
                    }
                } else {
                    return new CycleSessionTimeResult(false, returnTime);
                }
            } else {
                if (dayOfWeek <= weekDay) {
                    returnTime = returnTime.plusDays(weekDay - dayOfWeek).withHour(hour).withMinute(minute);
                    if (!isGetStartTime && isEnterTime) {
                        if (returnTime.isBefore(LocalDateTime.now().plusMinutes(5))) {
                            return new CycleSessionTimeResult(false, returnTime);
                        }
                    }
                } else {
                    return new CycleSessionTimeResult(false, returnTime);
                }
            }
            return new CycleSessionTimeResult(true, returnTime);
        } catch (Exception e) {
            return new CycleSessionTimeResult(false, returnTime);
        }
    }

    private CycleSessionDateResult getCycleSessionDate(int weekDay, int dayOfWeek) {
        LocalDate dayTime = LocalDate.now().plusDays(weekDay - dayOfWeek);
        boolean isNeedGetWeek = (weekDay - dayOfWeek) >= 0;
        return new CycleSessionDateResult(isNeedGetWeek, dayTime);
    }

    private void remedyCycle(List<PromotionSession> sessions, Long userID, String userName) {
        for (PromotionSession session : sessions) {
            PromotionSession setCycleItem = setDisabledResetRemaindCount(
                    session.getId(), session.getPromotionID(), session.getRemainCount(), userID, userName);
            if (setCycleItem != null && setCycleItem.getId() != null && setCycleItem.getId() > 0) {
                if (session.getCycleSessionID() != null && session.getRemainCount() != null) {
                    activityCycleSessionRep.modifyCycleSessionRemaindCountByID(
                            session.getCycleSessionID(), session.getRemainCount());
                }
            }
        }
    }

    private void modifyCycleCount(Long id, int mcount) {
        PromotionSession session = activitySessionRepo.findById(id);
        if (session != null) {
            session.setTotalCount(session.getTotalCount() + mcount);
            session.setRemainCount(session.getRemainCount() + mcount);
            session.setUpdateTime(LocalDateTime.now());
            activitySessionRepo.update(session);
        }
    }

    private PromotionSession setDisabledResetRemaindCount(Long id, Long actID, Integer remaindCount, 
                                                           Long userID, String userName) {
        PromotionSession session = activitySessionRepo.findById(id);
        if (session != null) {
            session.setIsDel(true);
            session.setRemainCount(0);
            session.setUpdateTime(LocalDateTime.now());
            session.setUpdatorID(userID);
            session.setUpdator(userName);
            activitySessionRepo.update(session);
            return session;
        }
        return null;
    }

    private static class CycleSessionResult {
        private final ActivityCycleSession cycleSession;
        private final boolean success;

        public CycleSessionResult(ActivityCycleSession cycleSession, boolean success) {
            this.cycleSession = cycleSession;
            this.success = success;
        }

        public ActivityCycleSession getCycleSession() {
            return cycleSession;
        }

        public boolean isSuccess() {
            return success;
        }
    }

    private static class CycleSessionTimeResult {
        private final boolean success;
        private final LocalDateTime dateTime;

        public CycleSessionTimeResult(boolean success, LocalDateTime dateTime) {
            this.success = success;
            this.dateTime = dateTime;
        }

        public boolean isSuccess() {
            return success;
        }

        public LocalDateTime getDateTime() {
            return dateTime;
        }
    }

    private static class CycleSessionDateResult {
        private final boolean success;
        private final LocalDate date;

        public CycleSessionDateResult(boolean success, LocalDate date) {
            this.success = success;
            this.date = date;
        }

        public boolean isSuccess() {
            return success;
        }

        public LocalDate getDate() {
            return date;
        }
    }
}
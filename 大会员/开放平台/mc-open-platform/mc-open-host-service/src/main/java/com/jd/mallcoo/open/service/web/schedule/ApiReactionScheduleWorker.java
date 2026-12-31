package com.jd.mallcoo.open.service.web.schedule;

import com.jd.mallcoo.open.core.mongo.open.service.BaseNoticeService;
import com.jd.mallcoo.open.core.mongo.open.service.CallbackService;
import com.jd.mallcoo.open.core.mongo.open.service.NotifyService;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiReaction;
import com.jd.mallcoo.open.repository.open.ApiReactionRepository;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.scheduling.annotation.Scheduled;
import org.springframework.stereotype.Component;

import java.time.Duration;
import java.time.LocalDateTime;
import java.util.List;

/**
 * ApiReaction Mongo队列调度Worker。
 * <p>
 * 每次调度先恢复超时的Processing记录，再原子领取到期记录并同步处理。
 */
@Component
public class ApiReactionScheduleWorker {

    private static final int TYPE_CALLBACK = 0;
    private static final long POLL_INTERVAL_MILLIS = 1000L;
    private static final int BATCH_SIZE = 20;
    private static final int MAX_RETRY_COUNT = 3;
    private static final Duration RETRY_DELAY = Duration.ofSeconds(60);
    private static final Duration PROCESSING_TIMEOUT = Duration.ofSeconds(300);

    private final Logger logger = LoggerFactory.getLogger(getClass());

    private final ApiReactionRepository apiReactionRepository;
    private final CallbackService callbackService;
    private final NotifyService notifyService;

    public ApiReactionScheduleWorker(ApiReactionRepository apiReactionRepository,
                                     CallbackService callbackService,
                                     NotifyService notifyService) {
        this.apiReactionRepository = apiReactionRepository;
        this.callbackService = callbackService;
        this.notifyService = notifyService;
    }

    @Scheduled(fixedDelay = POLL_INTERVAL_MILLIS)
    public void pollAndProcess() {
        apiReactionRepository.resetStaleProcessing(PROCESSING_TIMEOUT);

        List<ApiReaction> apiReactions = apiReactionRepository.claimDueList(LocalDateTime.now(), BATCH_SIZE);
        for (ApiReaction apiReaction : apiReactions) {
            processOne(apiReaction);
        }
    }

    private void processOne(ApiReaction apiReaction) {
        try {
            BaseNoticeService noticeService = apiReaction.getType() == TYPE_CALLBACK
                    ? callbackService
                    : notifyService;
            noticeService.process(apiReaction, MAX_RETRY_COUNT, RETRY_DELAY);
        } catch (Exception e) {
            logger.error("process ApiReaction error,id:{}", apiReaction.getId(), e);
        }
    }
}

package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.mp.contract.request.ModelEngineVersionListRequest;
import com.jd.mallcoo.mp.repository.ModelEngineVersionRepository;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.ArgumentCaptor;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;

import java.util.Collections;
import java.util.List;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNull;
import static org.junit.jupiter.api.Assertions.assertSame;
import static org.mockito.ArgumentMatchers.anyList;
import static org.mockito.ArgumentMatchers.eq;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

/** 模型版本按评估类型筛选测试。 */
@ExtendWith(MockitoExtension.class)
public class ModelEngineVersionServiceTest {
    @Mock
    private ModelEngineVersionRepository repository;
    @InjectMocks
    private ModelEngineVersionService service;

    @Test
    public void getAllShouldUseCategoryAndCheckCapabilitiesForClassification() {
        var request = new ModelEngineVersionListRequest();
        request.setModelName("model");
        request.setEvaluationType(EvaluationTypeEnum.CLASSIFICATION);
        when(repository.getAll(eq("model"), anyList())).thenReturn(Collections.emptyList());

        service.getAll(request);

        @SuppressWarnings({"rawtypes", "unchecked"})
        ArgumentCaptor<List<Long>> captor = ArgumentCaptor.forClass((Class) List.class);
        verify(repository).getAll(eq("model"), captor.capture());
        assertEquals(List.of(2L, 3L), captor.getValue());
    }

    @Test
    public void getMatchingVersionShouldRejectUnsupportedCapability() {
        var version = new ModelEngineVersion();
        version.setCapabilityIds(List.of(2L));
        when(repository.getById(101L)).thenReturn(version);

        assertNull(service.getMatchingVersion(101L, EvaluationTypeEnum.EXTRACTION));
        assertSame(version,
                service.getMatchingVersion(101L, EvaluationTypeEnum.CLASSIFICATION));
    }
}

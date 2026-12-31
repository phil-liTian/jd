package com.jd.mallcoo.cardvoucher.mp.service.log.oplog;

import com.jd.mallcoo.cardvoucher.entity.log.OperatingLog;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.mp.repository.log.OperatingLogRepository;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.mockito.ArgumentCaptor;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.MockitoJUnitRunner;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertNotNull;
import static org.mockito.Mockito.any;
import static org.mockito.Mockito.doThrow;
import static org.mockito.Mockito.times;
import static org.mockito.Mockito.verify;

@RunWith(MockitoJUnitRunner.class)
public class OpLogWriterTest {

    @Mock
    private OperatingLogRepository operatingLogRepository;

    @InjectMocks
    private OpLogWriter opLogWriter;

    @Test
    public void write_insertsMappedEntity() {
        opLogWriter.write("CardVoucherInfo", LogType.Update, "手动作废券操作", "[v1]", 9L, "张三");

        ArgumentCaptor<OperatingLog> captor = ArgumentCaptor.forClass(OperatingLog.class);
        verify(operatingLogRepository, times(1)).insert(captor.capture());
        OperatingLog log = captor.getValue();
        assertEquals("CardVoucherInfo", log.getTableName());
        assertEquals(LogType.Update.getCode(), log.getType());
        assertEquals("手动作废券操作", log.getContentBefore());
        assertEquals("[v1]", log.getContentAfter());
        assertEquals(9L, log.getOperatingID());
        assertEquals("张三", log.getOperatingName());
        assertNotNull(log.getOperatingTime());
    }

    @Test
    public void write_swallowsRepositoryException() {
        doThrow(new RuntimeException("db")).when(operatingLogRepository).insert(any());
        opLogWriter.write("T", LogType.Add, null, "x", 1L, "a");
    }
}

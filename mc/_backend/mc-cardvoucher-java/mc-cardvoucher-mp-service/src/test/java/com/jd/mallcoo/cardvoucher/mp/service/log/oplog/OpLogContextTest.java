package com.jd.mallcoo.cardvoucher.mp.service.log.oplog;

import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import org.junit.After;
import org.junit.Test;

import java.util.List;

import static org.junit.Assert.*;

public class OpLogContextTest {

    @After
    public void tearDown() {
        OpLogContext.clear();
    }

    @Test
    public void take_returnsBeforeAfter_asSingleWriteItem() {
        OpLogContext.before("旧状态");
        OpLogContext.after("新状态");

        OpLogContext.Holder holder = OpLogContext.take();
        List<OpLogContext.WriteItem> items = holder.toWriteItems("CardVoucherRule", LogType.Update);

        assertEquals(1, items.size());
        assertEquals("CardVoucherRule", items.get(0).table);
        assertEquals(LogType.Update, items.get(0).type);
        assertEquals("旧状态", items.get(0).contentBefore);
        assertEquals("新状态", items.get(0).contentAfter);
        assertFalse(OpLogContext.take().hasContent());
    }

    @Test
    public void add_takesPrecedence_over_beforeAfter() {
        OpLogContext.before("ignore");
        OpLogContext.after("ignore");
        OpLogContext.add("T1", LogType.Add, null, "a");
        OpLogContext.add("T2", LogType.Update, "b", "c");

        OpLogContext.Holder holder = OpLogContext.take();
        List<OpLogContext.WriteItem> items = holder.toWriteItems("Ignored", LogType.Delete);

        assertEquals(2, items.size());
        assertEquals("T1", items.get(0).table);
        assertEquals(LogType.Add, items.get(0).type);
        assertNull(items.get(0).contentBefore);
        assertEquals("a", items.get(0).contentAfter);
        assertEquals("T2", items.get(1).table);
        assertEquals("b", items.get(1).contentBefore);
        assertEquals("c", items.get(1).contentAfter);
    }

    @Test
    public void clear_resetsAll() {
        OpLogContext.before("x");
        OpLogContext.add("T", LogType.Add, null, "y");
        OpLogContext.clear();
        assertFalse(OpLogContext.take().hasContent());
    }

    @Test
    public void toContent_stringAndNull() {
        assertEquals("手动作废", OpLogContext.toContent("手动作废"));
        assertNull(OpLogContext.toContent(null));
    }
}

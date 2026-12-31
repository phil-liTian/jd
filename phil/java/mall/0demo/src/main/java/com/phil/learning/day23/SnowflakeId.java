package com.phil.learning.day23;

import java.util.function.LongSupplier;

/** 教学版：41位时间+10位节点+12位序号；节点ID必须由部署侧保证唯一。 */
public final class SnowflakeId {
    public static final long EPOCH=1767225600000L;
    private final long node;
    private final LongSupplier clock;
    private long last=-1,sequence;
    public SnowflakeId(long node,LongSupplier clock) {
        if(node<0||node>1023)throw new IllegalArgumentException("节点ID范围0–1023");
        this.node=node;this.clock=clock;
    }
    public synchronized long next() {
        long now=clock.getAsLong();
        if(now<last)throw new IllegalStateException("时钟回拨，拒绝生成重复风险ID");
        if(now<EPOCH||now-EPOCH>=(1L<<41))throw new IllegalStateException("时间超出编码范围");
        sequence=now==last?sequence+1:0;
        if(sequence>4095)throw new IllegalStateException("本毫秒序号耗尽，调用者应等待下一毫秒再试");
        last=now;return ((now-EPOCH)<<22)|(node<<12)|sequence;
    }
}

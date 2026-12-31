package com.jd.mallcoo.crm.common.utils.tuple.center;

public class FourTuple<A, B, C,D> extends ThreeTuple<A, B,C> {
    public final D four;

    public FourTuple(A a, B b, C c,D d) {
        super(a, b,c);
        this.four = d;
    }
}
package com.jd.mallcoo.tuan.common.localcache;

public class TuanLocalCache<TData> {
    private static volatile InMemDataCache<?> _instance;
    private static final Object objLock = new Object();

    public static <T> InMemDataCache<T> getInstance() {
        if (_instance == null) {
            synchronized (objLock) {
                if (_instance == null) {
                    _instance = new InMemDataCache<T>();
                }
            }
        }
        return (InMemDataCache<T>) _instance;
    }
}

package com.jd.mallcoo.tuan.common.localcache;

import java.time.Duration;

public interface IDataCache<TData> {
    Duration getTtl();

    void set(String key, TData value);

    void set(String key, TData value, Duration ttl);

    Object get(String key);

    void purgeExpiredEntries();
}

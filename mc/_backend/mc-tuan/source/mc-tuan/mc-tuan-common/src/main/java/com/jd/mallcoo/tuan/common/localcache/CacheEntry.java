package com.jd.mallcoo.tuan.common.localcache;

import java.time.Instant;

public record CacheEntry<TData>(TData value, Instant expirationTime) {
}

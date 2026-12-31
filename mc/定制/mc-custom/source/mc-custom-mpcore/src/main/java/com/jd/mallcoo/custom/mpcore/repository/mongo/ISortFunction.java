package com.jd.mallcoo.custom.mpcore.repository.mongo;

import org.springframework.data.mongodb.core.query.Query;

@FunctionalInterface
public interface ISortFunction {
    Query result(Query request);
}

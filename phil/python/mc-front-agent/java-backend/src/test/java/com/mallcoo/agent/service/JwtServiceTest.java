package com.mallcoo.agent.service;

import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.assertEquals;

class JwtServiceTest {
    @Test
    void createsAndParsesToken() {
        JwtService jwt = new JwtService("test-secret-that-is-long-enough-for-hs256", 1);
        String token = jwt.create("admin", "admin");
        assertEquals("admin", jwt.parse(token).getSubject());
        assertEquals("admin", jwt.parse(token).get("role", String.class));
    }
}

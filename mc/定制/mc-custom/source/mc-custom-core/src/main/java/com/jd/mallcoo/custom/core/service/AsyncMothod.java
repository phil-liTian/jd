package com.jd.mallcoo.custom.core.service;

import com.fasterxml.jackson.core.JsonProcessingException;

@FunctionalInterface
public interface AsyncMothod {
    
    public abstract void result() throws JsonProcessingException;
}
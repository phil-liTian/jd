package com.phil.learning.day09;

import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.*;

@Service
public class AuditService {
    private final AuditMapper mapper;
    public AuditService(AuditMapper mapper) { this.mapper = mapper; }
    @Transactional(propagation = Propagation.REQUIRED)
    public void required(String message) { mapper.insert(message); }
    @Transactional(propagation = Propagation.REQUIRES_NEW)
    public void requiresNew(String message) { mapper.insert(message); }
}

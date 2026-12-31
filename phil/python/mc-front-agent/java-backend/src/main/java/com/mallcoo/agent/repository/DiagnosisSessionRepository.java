package com.mallcoo.agent.repository;

import com.mallcoo.agent.model.DiagnosisSession;
import org.springframework.data.domain.Page;
import org.springframework.data.domain.Pageable;
import org.springframework.data.mongodb.repository.MongoRepository;

import java.util.Optional;

public interface DiagnosisSessionRepository extends MongoRepository<DiagnosisSession, String> {
    Optional<DiagnosisSession> findByIdAndUserId(String id, String userId);
    Page<DiagnosisSession> findByUserId(String userId, Pageable pageable);
}

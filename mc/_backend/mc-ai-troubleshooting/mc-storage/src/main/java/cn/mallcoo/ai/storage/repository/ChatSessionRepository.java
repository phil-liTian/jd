package cn.mallcoo.ai.storage.repository;

import cn.mallcoo.ai.storage.document.ChatSession;
import org.springframework.data.domain.Page;
import org.springframework.data.domain.Pageable;
import org.springframework.data.mongodb.repository.MongoRepository;
import org.springframework.stereotype.Repository;

@Repository
public interface ChatSessionRepository extends MongoRepository<ChatSession, String> {
    Page<ChatSession> findByOperatorIdOrderByUpdatedAtDesc(String operatorId, Pageable pageable);
}

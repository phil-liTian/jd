package cn.mallcoo.ai.storage.repository;

import cn.mallcoo.ai.storage.document.ChatMessage;
import org.springframework.data.mongodb.repository.MongoRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public interface ChatMessageRepository extends MongoRepository<ChatMessage, String> {
    List<ChatMessage> findBySessionIdOrderBySeqAsc(String sessionId);
    long countBySessionId(String sessionId);
    void deleteBySessionId(String sessionId);
}

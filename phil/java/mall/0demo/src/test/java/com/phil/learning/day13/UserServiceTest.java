package com.phil.learning.day13;

import com.phil.learning.day11.*;
import com.phil.learning.day12.*;
import org.junit.jupiter.api.*;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.*;
import org.mockito.junit.jupiter.MockitoExtension;
import org.springframework.transaction.support.TransactionSynchronizationManager;
import static org.assertj.core.api.Assertions.*;
import static org.mockito.Mockito.*;

/** 不启动 Spring、不连接数据库，只验证 Service 的业务决定与调用契约。 */
@ExtendWith(MockitoExtension.class)
class UserServiceTest {
    @Mock UserMapper mapper;
    @Mock WelcomeNotifier notifier;
    @InjectMocks UserService service;
    @Test void missingUserIsRejected() {
        assertThatThrownBy(() -> service.get(99)).isInstanceOf(BusinessException.class);
        verifyNoInteractions(notifier);
    }
    @Test void notificationWaitsUntilCommit() {
        doAnswer(call -> {
            UserRow row = call.getArgument(0); row.setId(7L); return 1;
        }).when(mapper).insert(any(UserRow.class));
        TransactionSynchronizationManager.initSynchronization();
        try {
            UserRow user = service.create(new UserRequest("同学", "student@example.com"));
            assertThat(user.getId()).isEqualTo(7);
            verifyNoInteractions(notifier);
            TransactionSynchronizationManager.getSynchronizations().forEach(sync -> sync.afterCommit());
            verify(notifier).notifyUser(7L, "同学");
        } finally { TransactionSynchronizationManager.clearSynchronization(); }
    }
    @Test void deleteMissingUserIsRejected() {
        when(mapper.logicalDelete(99)).thenReturn(0);
        assertThatThrownBy(() -> service.delete(99)).isInstanceOf(BusinessException.class);
    }
    @Test void paginationComputesOffset() {
        when(mapper.findPage("张", 5, 10)).thenReturn(java.util.List.of());
        when(mapper.count("张")).thenReturn(12L);
        PageResult<UserRow> result = service.list("张", 3, 5);
        assertThat(result.total()).isEqualTo(12);
        verify(mapper).findPage("张", 5, 10);
    }
}

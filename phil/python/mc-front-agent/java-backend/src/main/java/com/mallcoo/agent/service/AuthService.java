package com.mallcoo.agent.service;

import com.mallcoo.agent.api.ApiException;
import com.mallcoo.agent.model.User;
import com.mallcoo.agent.repository.UserRepository;
import org.springframework.http.HttpStatus;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.stereotype.Service;

import java.time.Instant;

@Service
public class AuthService {
    private final UserRepository users;
    private final PasswordEncoder passwordEncoder;
    private final JwtService jwtService;

    public AuthService(UserRepository users, PasswordEncoder passwordEncoder, JwtService jwtService) {
        this.users = users;
        this.passwordEncoder = passwordEncoder;
        this.jwtService = jwtService;
    }

    public User authenticate(String username, String password) {
        User user = users.findByUsername(username)
                .filter(User::isActive)
                .filter(item -> passwordEncoder.matches(password, item.getPasswordHash()))
                .orElseThrow(() -> new ApiException(HttpStatus.UNAUTHORIZED, "用户名或密码错误"));
        user.setLastLoginAt(Instant.now());
        return users.save(user);
    }

    public String token(User user) {
        return jwtService.create(user.getUsername(), user.getRole());
    }

    public User currentUser(String authorization) {
        if (authorization == null || !authorization.startsWith("Bearer ")) {
            throw new ApiException(HttpStatus.UNAUTHORIZED, "无效的认证凭据");
        }
        try {
            String username = jwtService.parse(authorization.substring(7)).getSubject();
            return users.findByUsername(username)
                    .filter(User::isActive)
                    .orElseThrow(() -> new ApiException(HttpStatus.UNAUTHORIZED, "无效的认证凭据"));
        } catch (ApiException exception) {
            throw exception;
        } catch (Exception exception) {
            throw new ApiException(HttpStatus.UNAUTHORIZED, "无效的认证凭据");
        }
    }
}

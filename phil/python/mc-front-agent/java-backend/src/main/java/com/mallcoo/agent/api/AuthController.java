package com.mallcoo.agent.api;

import com.mallcoo.agent.model.User;
import com.mallcoo.agent.service.AuthService;
import jakarta.validation.Valid;
import org.springframework.http.HttpHeaders;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestHeader;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/auth")
public class AuthController {
    private final AuthService auth;

    public AuthController(AuthService auth) {
        this.auth = auth;
    }

    @PostMapping("/login")
    public ApiDtos.LoginResponse login(@Valid @RequestBody ApiDtos.LoginRequest request) {
        User user = auth.authenticate(request.username(), request.password());
        return new ApiDtos.LoginResponse(auth.token(user), "bearer", user.getUsername(), user.getRole());
    }

    @GetMapping("/me")
    public ApiDtos.MeResponse me(@RequestHeader(value = HttpHeaders.AUTHORIZATION, required = false) String authorization) {
        User user = auth.currentUser(authorization);
        return new ApiDtos.MeResponse(user.getId(), user.getUsername(), user.getRole(), user.isActive());
    }
}

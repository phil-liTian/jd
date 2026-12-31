package com.phil.learning.day11;

import jakarta.validation.constraints.Email;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.Size;
import io.swagger.v3.oas.annotations.media.Schema;

public record UserRequest(
        @Schema(example = "张三") @NotBlank @Size(max = 50) String username,
        @Schema(example = "zhang@example.com") @NotBlank @Email @Size(max = 100) String email) {}

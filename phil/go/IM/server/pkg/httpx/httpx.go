/*
 * @Author: phil
 * @Date: 2026-05-29 15:00:34
 */
// Package httpx 提供统一的 HTTP 响应格式与 JWT 认证中间件
package httpx

import (
	"net/http"
	"strings"

	"im-server/pkg/util"
	"github.com/gin-gonic/gin"
)

// R 标准响应体
type R struct {
	Code int         `json:"code"`           // 0=成功，非 0=失败
	Msg  string      `json:"msg"`
	Data interface{} `json:"data,omitempty"` // 成功时携带数据
}

// OK 返回成功响应
func OK(c *gin.Context, data interface{}) {
	c.JSON(http.StatusOK, R{Code: 0, Msg: "ok", Data: data})
}

// Fail 返回失败响应
func Fail(c *gin.Context, httpCode int, msg string) {
	c.AbortWithStatusJSON(httpCode, R{Code: -1, Msg: msg})
}

// AuthMiddleware 从 Authorization: Bearer <token> 中解析 UID，存入上下文
// AuthMiddleware 生成一个用于身份验证的Gin中间件函数
// 该中间件会检查请求头中的Authorization字段，验证Token的有效性
func AuthMiddleware() gin.HandlerFunc {
	// 返回一个处理函数，作为Gin中间件的核心逻辑
	return func(c *gin.Context) {
		// 从请求头中获取Authorization字段的值
		header := c.GetHeader("Authorization")
		
		// 检查Authorization是否以"Bearer "为前缀，这是OAuth2标准的Token格式
		if !strings.HasPrefix(header, "Bearer ") {
			// 如果格式不正确，调用Fail函数返回401未授权错误
			Fail(c, http.StatusUnauthorized, "缺少 Token")
			// 直接返回，不再继续执行后续中间件和处理函数
			return
		}
		
		// 去除"Bearer "前缀，获取实际的Token字符串
		// 使用util.ParseToken解析Token，提取用户ID信息
		uid, err := util.ParseToken(strings.TrimPrefix(header, "Bearer "))
		
		// 检查Token解析过程中是否发生错误（可能是Token已过期或格式错误）
		if err != nil {
			// 解析失败，返回401未授权错误
			Fail(c, http.StatusUnauthorized, "Token 无效或已过期")
			// 直接返回，不再继续执行
			return
		}
		
		// 将解析得到的用户ID存储到Gin上下文中
		// 后续的处理器函数可以通过c.Get("uid")获取当前用户身份
		c.Set("uid", uid)
		
		// 调用c.Next()将控制权交给下一个中间件或处理函数
		// 这是Gin中间件链式调用的关键，确保请求继续被处理
		c.Next()
	}
}

// LoginUID 从 gin.Context 中取当前登录用户 UID
func LoginUID(c *gin.Context) string {
	v, _ := c.Get("uid")
	s, _ := v.(string)
	return s
}

// Package user 实现用户注册、登录、信息查询等功能
package user

import (
	"database/sql"
	"net/http"
	"time"

	"im-server/pkg/db"
	"im-server/pkg/httpx"
	"im-server/pkg/util"

	"github.com/gin-gonic/gin"
)

// ----- 数据模型 -----

// User 用户数据库模型
type User struct {
	UID       string `json:"uid"`
	Username  string `json:"username"`
	Name      string `json:"name"`
	Password  string `json:"-"` // 不序列化密码
	Avatar    string `json:"avatar"`
	Phone     string `json:"phone"`
	CreatedAt int64  `json:"created_at"`
}

// ----- 请求/响应 -----

type registerReq struct {
	Username string `json:"username" binding:"required,min=3,max=30"`
	Name     string `json:"name"     binding:"required,min=1,max=30"`
	Password string `json:"password" binding:"required,min=6"`
	Phone    string `json:"phone"`
}

type loginReq struct {
	Username string `json:"username" binding:"required"`
	Password string `json:"password" binding:"required"`
}

type loginResp struct {
	Token string `json:"token"`
	User  *User  `json:"user"`
}

// ----- 数据库操作 -----

// getByUsername 按用户名查询用户
func getByUsername(username string) (*User, error) {
	row := db.DB.QueryRow(
		`SELECT uid, username, name, password, avatar, phone, created_at FROM users WHERE username=?`,
		username,
	)
	u := &User{}
	err := row.Scan(&u.UID, &u.Username, &u.Name, &u.Password, &u.Avatar, &u.Phone, &u.CreatedAt)
	if err == sql.ErrNoRows {
		return nil, nil
	}
	return u, err
}

// getByUID 按 UID 查询用户
func getByUID(uid string) (*User, error) {
	row := db.DB.QueryRow(
		`SELECT uid, username, name, password, avatar, phone, created_at FROM users WHERE uid=?`,
		uid,
	)
	u := &User{}
	err := row.Scan(&u.UID, &u.Username, &u.Name, &u.Password, &u.Avatar, &u.Phone, &u.CreatedAt)
	if err == sql.ErrNoRows {
		return nil, nil
	}
	return u, err
}

// createUser 插入新用户
func createUser(u *User) error {
	_, err := db.DB.Exec(
		`INSERT INTO users (uid, username, name, password, avatar, phone, created_at) VALUES (?,?,?,?,?,?,?)`,
		u.UID, u.Username, u.Name, u.Password, u.Avatar, u.Phone, u.CreatedAt,
	)
	return err
}

// ----- HTTP 处理器 -----

// RegisterRoutes 注册用户相关路由
// 公开路由挂在 open group，认证路由挂在 auth group
func RegisterRoutes(open, auth *gin.RouterGroup) {
	open.POST("/users/register", handleRegister) // 注册
	open.POST("/users/login", handleLogin)        // 登录

	auth.GET("/users/me", handleMe)               // 获取自己信息
	auth.GET("/users/:uid", handleGetUser)        // 获取指定用户信息
}

// handleRegister 用户注册
// POST /v1/users/register
func handleRegister(c *gin.Context) {
	var req registerReq
	if err := c.ShouldBindJSON(&req); err != nil {
		httpx.Fail(c, http.StatusBadRequest, "参数错误: "+err.Error())
		return
	}

	// 检查用户名是否已存在
	exist, err := getByUsername(req.Username)
	if err != nil {
		httpx.Fail(c, http.StatusInternalServerError, "服务异常")
		return
	}
	if exist != nil {
		httpx.Fail(c, http.StatusConflict, "用户名已被占用")
		return
	}

	// 哈希密码
	hashed, err := util.HashPassword(req.Password)
	if err != nil {
		httpx.Fail(c, http.StatusInternalServerError, "服务异常")
		return
	}

	u := &User{
		UID:       util.NewUID(),
		Username:  req.Username,
		Name:      req.Name,
		Password:  hashed,
		Phone:     req.Phone,
		CreatedAt: time.Now().Unix(),
	}
	if err := createUser(u); err != nil {
		httpx.Fail(c, http.StatusInternalServerError, "注册失败")
		return
	}
	httpx.OK(c, gin.H{"uid": u.UID})
}

// handleLogin 用户登录，返回 JWT
// POST /v1/users/login
func handleLogin(c *gin.Context) {
	var req loginReq
	if err := c.ShouldBindJSON(&req); err != nil {
		httpx.Fail(c, http.StatusBadRequest, "参数错误: "+err.Error())
		return
	}

	u, err := getByUsername(req.Username)
	if err != nil {
		httpx.Fail(c, http.StatusInternalServerError, "服务异常")
		return
	}
	if u == nil || !util.CheckPassword(req.Password, u.Password) {
		httpx.Fail(c, http.StatusUnauthorized, "用户名或密码错误")
		return
	}

	token, err := util.GenerateToken(u.UID)
	if err != nil {
		httpx.Fail(c, http.StatusInternalServerError, "生成 Token 失败")
		return
	}
	httpx.OK(c, loginResp{Token: token, User: u})
}

// handleMe 获取当前登录用户信息
// GET /v1/users/me
func handleMe(c *gin.Context) {
	uid := httpx.LoginUID(c)
	u, err := getByUID(uid)
	if err != nil || u == nil {
		httpx.Fail(c, http.StatusNotFound, "用户不存在")
		return
	}
	httpx.OK(c, u)
}

// handleGetUser 获取指定 UID 的用户信息（仅公开字段）
// GET /v1/users/:uid
func handleGetUser(c *gin.Context) {
	uid := c.Param("uid")
	u, err := getByUID(uid)
	if err != nil || u == nil {
		httpx.Fail(c, http.StatusNotFound, "用户不存在")
		return
	}
	httpx.OK(c, u)
}

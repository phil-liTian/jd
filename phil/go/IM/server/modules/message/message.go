// Package message 实现发送消息、拉取会话列表、拉取历史消息功能
package message

import (
	"net/http"
	"strconv"
	"time"

	"im-server/pkg/db"
	"im-server/pkg/httpx"

	"github.com/gin-gonic/gin"
)

// ----- 数据模型 -----

// Message 消息记录
type Message struct {
	ID          int64  `json:"id"`
	FromUID     string `json:"from_uid"`
	ChannelID   string `json:"channel_id"`
	ChannelType int    `json:"channel_type"` // 1=单聊 2=群聊
	Content     string `json:"content"`
	Type        int    `json:"type"` // 1=文本
	CreatedAt   int64  `json:"created_at"`
}

// Conversation 会话（最近一条消息）
type Conversation struct {
	ChannelID   string   `json:"channel_id"`
	ChannelType int      `json:"channel_type"`
	LastMessage *Message `json:"last_message"`
}

// ----- 请求 -----

type sendMsgReq struct {
	ChannelID   string `json:"channel_id"   binding:"required"`
	ChannelType int    `json:"channel_type"` // 默认 1
	Content     string `json:"content"       binding:"required"`
	Type        int    `json:"type"`         // 默认 1（文本）
}

// ----- 数据库操作 -----

// sendMessage 写入一条消息
func sendMessage(m *Message) (int64, error) {
	res, err := db.DB.Exec(
		`INSERT INTO messages (from_uid, channel_id, channel_type, content, type, created_at)
		 VALUES (?,?,?,?,?,?)`,
		m.FromUID, m.ChannelID, m.ChannelType, m.Content, m.Type, m.CreatedAt,
	)
	if err != nil {
		return 0, err
	}
	return res.LastInsertId()
}

// listHistory 拉取某会话的历史消息，支持按 before_id 分页（0 表示拉最新）
func listHistory(channelID string, channelType int, beforeID int64, limit int) ([]*Message, error) {
	var rows interface{ Next() bool; Scan(...interface{}) error; Close() error; Err() error }
	var err error

	if beforeID > 0 {
		rows, err = db.DB.Query(
			`SELECT id, from_uid, channel_id, channel_type, content, type, created_at
			 FROM messages WHERE channel_id=? AND channel_type=? AND id<? ORDER BY id DESC LIMIT ?`,
			channelID, channelType, beforeID, limit,
		)
	} else {
		rows, err = db.DB.Query(
			`SELECT id, from_uid, channel_id, channel_type, content, type, created_at
			 FROM messages WHERE channel_id=? AND channel_type=? ORDER BY id DESC LIMIT ?`,
			channelID, channelType, limit,
		)
	}
	if err != nil {
		return nil, err
	}
	defer rows.Close()

	var list []*Message
	for rows.Next() {
		m := &Message{}
		if err := rows.Scan(&m.ID, &m.FromUID, &m.ChannelID, &m.ChannelType, &m.Content, &m.Type, &m.CreatedAt); err != nil {
			return nil, err
		}
		list = append(list, m)
	}
	// 翻转为正序（最旧在前）
	for i, j := 0, len(list)-1; i < j; i, j = i+1, j-1 {
		list[i], list[j] = list[j], list[i]
	}
	return list, rows.Err()
}

// listConversations 查询某用户参与的所有会话（按最后一条消息倒序）
// 单聊：from_uid=uid 或 channel_id=uid（对方发来的单聊）
func listConversations(uid string) ([]*Conversation, error) {
	// 找出该用户所有相关的 channel，取每个 channel 最新的一条消息
	rows, err := db.DB.Query(
		`SELECT channel_id, channel_type, MAX(id) as last_id
		 FROM messages
		 WHERE (channel_type=1 AND (from_uid=? OR channel_id=?))
		    OR (channel_type=2 AND channel_id IN (SELECT channel_id FROM messages WHERE from_uid=?))
		 GROUP BY channel_id, channel_type
		 ORDER BY last_id DESC`,
		uid, uid, uid,
	)
	if err != nil {
		return nil, err
	}
	defer rows.Close()

	var convs []*Conversation
	for rows.Next() {
		var channelID string
		var channelType int
		var lastID int64
		if err := rows.Scan(&channelID, &channelType, &lastID); err != nil {
			return nil, err
		}
		// 查最后一条消息详情
		row := db.DB.QueryRow(
			`SELECT id, from_uid, channel_id, channel_type, content, type, created_at FROM messages WHERE id=?`,
			lastID,
		)
		m := &Message{}
		if err := row.Scan(&m.ID, &m.FromUID, &m.ChannelID, &m.ChannelType, &m.Content, &m.Type, &m.CreatedAt); err != nil {
			continue
		}
		convs = append(convs, &Conversation{
			ChannelID:   channelID,
			ChannelType: channelType,
			LastMessage: m,
		})
	}
	return convs, rows.Err()
}

// ----- HTTP 处理器 -----

// RegisterRoutes 注册消息相关路由（均需认证）
func RegisterRoutes(auth *gin.RouterGroup) {
	auth.POST("/messages", handleSend)               // 发送消息
	auth.GET("/messages", handleHistory)             // 拉取历史消息
	auth.GET("/conversations", handleConversations)  // 会话列表
}

// handleSend 发送消息
// POST /v1/messages
// Body: { "channel_id": "xxx", "channel_type": 1, "content": "你好", "type": 1 }
func handleSend(c *gin.Context) {
	var req sendMsgReq
	if err := c.ShouldBindJSON(&req); err != nil {
		httpx.Fail(c, http.StatusBadRequest, "参数错误: "+err.Error())
		return
	}
	if req.ChannelType == 0 {
		req.ChannelType = 1 // 默认单聊
	}
	if req.Type == 0 {
		req.Type = 1 // 默认文本
	}

	uid := httpx.LoginUID(c)
	m := &Message{
		FromUID:     uid,
		ChannelID:   req.ChannelID,
		ChannelType: req.ChannelType,
		Content:     req.Content,
		Type:        req.Type,
		CreatedAt:   time.Now().Unix(),
	}
	id, err := sendMessage(m)
	if err != nil {
		httpx.Fail(c, http.StatusInternalServerError, "发送失败")
		return
	}
	m.ID = id
	httpx.OK(c, m)
}

// handleHistory 拉取某会话历史消息
// GET /v1/messages?channel_id=xxx&channel_type=1&before_id=0&limit=20
func handleHistory(c *gin.Context) {
	channelID := c.Query("channel_id")
	if channelID == "" {
		httpx.Fail(c, http.StatusBadRequest, "channel_id 不能为空")
		return
	}
	channelType, _ := strconv.Atoi(c.DefaultQuery("channel_type", "1"))
	beforeID, _ := strconv.ParseInt(c.DefaultQuery("before_id", "0"), 10, 64)
	limit, _ := strconv.Atoi(c.DefaultQuery("limit", "20"))
	if limit <= 0 || limit > 100 {
		limit = 20
	}

	list, err := listHistory(channelID, channelType, beforeID, limit)
	if err != nil {
		httpx.Fail(c, http.StatusInternalServerError, "服务异常")
		return
	}
	if list == nil {
		list = []*Message{}
	}
	httpx.OK(c, list)
}

// handleConversations 获取当前用户的会话列表
// GET /v1/conversations
func handleConversations(c *gin.Context) {
	uid := httpx.LoginUID(c)
	list, err := listConversations(uid)
	if err != nil {
		httpx.Fail(c, http.StatusInternalServerError, "服务异常")
		return
	}
	if list == nil {
		list = []*Conversation{}
	}
	httpx.OK(c, list)
}

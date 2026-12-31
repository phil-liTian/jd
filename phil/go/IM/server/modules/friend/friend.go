// Package friend 实现好友申请、同意/拒绝、好友列表功能
package friend

import (
	"database/sql"
	"net/http"
	"time"

	"im-server/pkg/db"
	"im-server/pkg/httpx"

	"github.com/gin-gonic/gin"
)

// ----- 数据模型 -----

// FriendRequest 好友申请
type FriendRequest struct {
	ID        int64  `json:"id"`
	FromUID   string `json:"from_uid"`
	ToUID     string `json:"to_uid"`
	Status    int    `json:"status"` // 0=待处理 1=已同意 2=已拒绝
	CreatedAt int64  `json:"created_at"`
}

// Friend 好友关系
type Friend struct {
	UID       string `json:"uid"`
	Remark    string `json:"remark"`
	CreatedAt int64  `json:"created_at"`
}

// ----- 请求/响应 -----

type addFriendReq struct {
	ToUID string `json:"to_uid" binding:"required"`
}

type handleRequestReq struct {
	RequestID int64 `json:"request_id" binding:"required"`
	Accept    bool  `json:"accept"` // true=同意 false=拒绝
}

// ----- 数据库操作 -----

// isFriend 检查两个用户是否已是好友
func isFriend(uid, friendUID string) (bool, error) {
	var count int
	err := db.DB.QueryRow(
		`SELECT COUNT(*) FROM friends WHERE uid=? AND friend_uid=?`, uid, friendUID,
	).Scan(&count)
	return count > 0, err
}

// hasPendingRequest 检查是否已有待处理申请
func hasPendingRequest(fromUID, toUID string) (bool, error) {
	var count int
	err := db.DB.QueryRow(
		`SELECT COUNT(*) FROM friend_requests WHERE from_uid=? AND to_uid=? AND status=0`,
		fromUID, toUID,
	).Scan(&count)
	return count > 0, err
}

// createRequest 创建好友申请
func createRequest(fromUID, toUID string) error {
	_, err := db.DB.Exec(
		`INSERT INTO friend_requests (from_uid, to_uid, status, created_at) VALUES (?,?,0,?)`,
		fromUID, toUID, time.Now().Unix(),
	)
	return err
}

// getRequestByID 按 ID 查询申请
func getRequestByID(id int64) (*FriendRequest, error) {
	row := db.DB.QueryRow(
		`SELECT id, from_uid, to_uid, status, created_at FROM friend_requests WHERE id=?`, id,
	)
	r := &FriendRequest{}
	err := row.Scan(&r.ID, &r.FromUID, &r.ToUID, &r.Status, &r.CreatedAt)
	if err == sql.ErrNoRows {
		return nil, nil
	}
	return r, err
}

// acceptRequest 同意申请：更新状态，双向写入好友关系
func acceptRequest(req *FriendRequest) error {
	tx, err := db.DB.Begin()
	if err != nil {
		return err
	}
	now := time.Now().Unix()
	// 更新申请状态
	if _, err = tx.Exec(`UPDATE friend_requests SET status=1 WHERE id=?`, req.ID); err != nil {
		tx.Rollback()
		return err
	}
	// 双向添加好友（忽略已存在的情况）
	for _, pair := range [][2]string{{req.FromUID, req.ToUID}, {req.ToUID, req.FromUID}} {
		if _, err = tx.Exec(
			`INSERT IGNORE INTO friends (uid, friend_uid, remark, created_at) VALUES (?,?,'',?)`,
			pair[0], pair[1], now,
		); err != nil {
			tx.Rollback()
			return err
		}
	}
	return tx.Commit()
}

// rejectRequest 拒绝申请
func rejectRequest(id int64) error {
	_, err := db.DB.Exec(`UPDATE friend_requests SET status=2 WHERE id=?`, id)
	return err
}

// listFriends 获取某用户的好友列表
func listFriends(uid string) ([]*Friend, error) {
	rows, err := db.DB.Query(
		`SELECT friend_uid, remark, created_at FROM friends WHERE uid=? ORDER BY created_at DESC`, uid,
	)
	if err != nil {
		return nil, err
	}
	defer rows.Close()

	var list []*Friend
	for rows.Next() {
		f := &Friend{}
		if err := rows.Scan(&f.UID, &f.Remark, &f.CreatedAt); err != nil {
			return nil, err
		}
		list = append(list, f)
	}
	return list, rows.Err()
}

// listPendingRequests 获取发给我的待处理申请
func listPendingRequests(toUID string) ([]*FriendRequest, error) {
	rows, err := db.DB.Query(
		`SELECT id, from_uid, to_uid, status, created_at FROM friend_requests WHERE to_uid=? AND status=0 ORDER BY created_at DESC`,
		toUID,
	)
	if err != nil {
		return nil, err
	}
	defer rows.Close()

	var list []*FriendRequest
	for rows.Next() {
		r := &FriendRequest{}
		if err := rows.Scan(&r.ID, &r.FromUID, &r.ToUID, &r.Status, &r.CreatedAt); err != nil {
			return nil, err
		}
		list = append(list, r)
	}
	return list, rows.Err()
}

// ----- HTTP 处理器 -----

// RegisterRoutes 注册好友相关路由（均需认证）
func RegisterRoutes(auth *gin.RouterGroup) {
	auth.POST("/friends/apply", handleApply)          // 发送好友申请
	auth.POST("/friends/handle", handleRequest)       // 处理申请（同意/拒绝）
	auth.GET("/friends", handleList)                  // 我的好友列表
	auth.GET("/friends/requests", handlePendingList)  // 待处理的好友申请
}

// handleApply 发送好友申请
// POST /v1/friends/apply
func handleApply(c *gin.Context) {
	var req addFriendReq
	if err := c.ShouldBindJSON(&req); err != nil {
		httpx.Fail(c, http.StatusBadRequest, "参数错误: "+err.Error())
		return
	}
	uid := httpx.LoginUID(c)
	if uid == req.ToUID {
		httpx.Fail(c, http.StatusBadRequest, "不能添加自己为好友")
		return
	}

	// 已是好友则无需再申请
	already, err := isFriend(uid, req.ToUID)
	if err != nil {
		httpx.Fail(c, http.StatusInternalServerError, "服务异常")
		return
	}
	if already {
		httpx.Fail(c, http.StatusConflict, "已经是好友了")
		return
	}

	// 防重复申请
	pending, err := hasPendingRequest(uid, req.ToUID)
	if err != nil {
		httpx.Fail(c, http.StatusInternalServerError, "服务异常")
		return
	}
	if pending {
		httpx.Fail(c, http.StatusConflict, "已发送过申请，等待对方处理")
		return
	}

	if err := createRequest(uid, req.ToUID); err != nil {
		httpx.Fail(c, http.StatusInternalServerError, "申请发送失败")
		return
	}
	httpx.OK(c, gin.H{"msg": "申请已发送"})
}

// handleRequest 处理好友申请（同意或拒绝）
// POST /v1/friends/handle
func handleRequest(c *gin.Context) {
	var req handleRequestReq
	if err := c.ShouldBindJSON(&req); err != nil {
		httpx.Fail(c, http.StatusBadRequest, "参数错误: "+err.Error())
		return
	}
	uid := httpx.LoginUID(c)

	fr, err := getRequestByID(req.RequestID)
	if err != nil || fr == nil {
		httpx.Fail(c, http.StatusNotFound, "申请不存在")
		return
	}
	// 只有被申请方才能处理
	if fr.ToUID != uid {
		httpx.Fail(c, http.StatusForbidden, "无权处理该申请")
		return
	}
	if fr.Status != 0 {
		httpx.Fail(c, http.StatusConflict, "申请已处理")
		return
	}

	if req.Accept {
		if err := acceptRequest(fr); err != nil {
			httpx.Fail(c, http.StatusInternalServerError, "操作失败")
			return
		}
		httpx.OK(c, gin.H{"msg": "已同意"})
	} else {
		if err := rejectRequest(fr.ID); err != nil {
			httpx.Fail(c, http.StatusInternalServerError, "操作失败")
			return
		}
		httpx.OK(c, gin.H{"msg": "已拒绝"})
	}
}

// handleList 获取我的好友列表
// GET /v1/friends
func handleList(c *gin.Context) {
	uid := httpx.LoginUID(c)
	list, err := listFriends(uid)
	if err != nil {
		httpx.Fail(c, http.StatusInternalServerError, "服务异常")
		return
	}
	if list == nil {
		list = []*Friend{}
	}
	httpx.OK(c, list)
}

// handlePendingList 获取发给我的待处理好友申请
// GET /v1/friends/requests
func handlePendingList(c *gin.Context) {
	uid := httpx.LoginUID(c)
	list, err := listPendingRequests(uid)
	if err != nil {
		httpx.Fail(c, http.StatusInternalServerError, "服务异常")
		return
	}
	if list == nil {
		list = []*FriendRequest{}
	}
	httpx.OK(c, list)
}

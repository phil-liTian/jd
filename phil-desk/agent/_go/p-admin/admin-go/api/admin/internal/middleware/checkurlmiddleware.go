package middleware

import (
	"context"
	"encoding/json"
	"fmt"
	"net/http"
	"strings"

	"github.com/p-admin/admin-go/api/admin/internal/common/errorx"
	"github.com/zeromicro/go-zero/core/logc"
	"github.com/zeromicro/go-zero/core/stores/redis"
	"github.com/zeromicro/go-zero/rest/httpx"
)

type CheckUrlMiddleware struct {
	Redis       *redis.Redis
	ExcludeUrls string
}

func NewCheckUrlMiddleware(rds *redis.Redis, excludeUrls string) *CheckUrlMiddleware {
	return &CheckUrlMiddleware{Redis: rds, ExcludeUrls: excludeUrls}
}

func (m *CheckUrlMiddleware) Handle(next http.HandlerFunc) http.HandlerFunc {
	return func(w http.ResponseWriter, r *http.Request) {
		uri := strings.Split(r.RequestURI, "?")[0]
		userIdValue := r.Context().Value("userId")
		userNameValue := r.Context().Value("userName")

		userId, ok := userIdValue.(json.Number)
		if !ok || userId == "" {
			logc.Errorf(r.Context(), "缺少必要参数userId")
			httpx.Error(w, errorx.NewDefaultError("缺少必要参数userId"))
			return
		}

		userName, ok := userNameValue.(string)
		if !ok || userName == "" {
			logc.Errorf(r.Context(), "缺少必要参数userName")
			httpx.Error(w, errorx.NewDefaultError("缺少必要参数userName"))
			return
		}

		key := fmt.Sprintf("zero:user:%s", userId)

		loginStatus, err := m.checkLoginStatus(r.Context(), key, userName, uri)
		if err != nil {
			httpx.Error(w, err)
			return
		}

		if loginStatus.isAdmin {
			next(w, r)
			return
		}

		if !loginStatus.hasPermission {
			logc.Errorf(r.Context(), "用户: %s,没有访问: %s 路径的权限", userName, uri)
			httpx.Error(w, errorx.NewDefaultError(
				fmt.Sprintf("用户: %s,没有访问: %s 路径的权限,请联系管理员", userName, uri),
			))
			return
		}

		next(w, r)
	}
}

type loginStatus struct {
	isAdmin       bool
	hasPermission bool
}

func (m *CheckUrlMiddleware) checkLoginStatus(ctx context.Context, key, userName, uri string) (*loginStatus, error) {
	exists, err := m.Redis.HexistsCtx(ctx, key, "token")
	if err != nil {
		return nil, errorx.NewDefaultError(fmt.Sprintf("用户：%s,获取redis连接异常", userName))
	}
	if !exists {
		return nil, errorx.NewDefaultError(fmt.Sprintf("用户：%s,登录已超时，请重新登录", userName))
	}

	token, err := m.Redis.HgetCtx(ctx, key, "token")
	if err != nil || strings.TrimSpace(token) == "" {
		return nil, errorx.NewDefaultError(fmt.Sprintf("用户: %s,还没有登录,请先登录11", userName))
	}

	isAdmin, err := m.Redis.HgetCtx(ctx, key, "isAdmin")
	if err != nil {
		return nil, errorx.NewDefaultError(fmt.Sprintf("用户：%s,获取redis连接异常", userName))
	}
	if isAdmin == "1" {
		return &loginStatus{isAdmin: true}, nil
	}

	// permissions, err := m.Redis.HgetCtx(ctx, key, "permissions")
	// if err != nil || strings.TrimSpace(permissions) == "" {
	// 	return nil, errorx.NewDefaultError(fmt.Sprintf("用户: %s,还没有登录,请先登录", userName))
	// }

	// allUrls := strings.Split(fmt.Sprintf("%s,%s", permissions, m.ExcludeUrls), ",")
	return &loginStatus{hasPermission: true}, nil
}

func isValueExist(arr []string, value string) bool {
	for _, v := range arr {
		if v == value {
			return true
		}
	}
	return false
}

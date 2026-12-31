package handler

import (
	"net/http"

	"github.com/p-admin/admin-go/api/admin/internal/svc"
	"github.com/zeromicro/go-zero/rest/httpx"
)

func HealthHandler(serverCtx *svc.ServiceContext) http.HandlerFunc {
	return func(w http.ResponseWriter, r *http.Request) {
		httpx.OkJson(w, map[string]interface{}{
			"code": 0,
			"msg":  "ok",
		})
	}
}
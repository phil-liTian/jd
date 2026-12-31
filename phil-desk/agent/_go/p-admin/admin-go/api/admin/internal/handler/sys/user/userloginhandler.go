package user

import (
	"net/http"

	userlogic "github.com/p-admin/admin-go/api/admin/internal/logic/sys/user"
	"github.com/p-admin/admin-go/api/admin/internal/svc"
	"github.com/p-admin/admin-go/api/admin/internal/types"
	"github.com/zeromicro/go-zero/rest/httpx"
)

func UserLoginHandler(ctx *svc.ServiceContext) http.HandlerFunc {
	return func(w http.ResponseWriter, r *http.Request) {
		var req types.LoginReq
		if err := httpx.Parse(r, &req); err != nil {
			httpx.Error(w, err)
			return
		}

		l := userlogic.NewUserLoginLogic(r.Context(), ctx)
		resp, err := l.UserLogin(&req, httpx.GetRemoteAddr(r), r.UserAgent())
		if err != nil {
			httpx.Error(w, err)
		} else {
			httpx.OkJson(w, resp)
		}
	}
}

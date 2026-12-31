package handler

import (
	"net/http"

	sysUserHandler "github.com/p-admin/admin-go/api/admin/internal/handler/sys/user"
	"github.com/p-admin/admin-go/api/admin/internal/svc"
	"github.com/zeromicro/go-zero/rest"
)

func RegisterHandlers(server *rest.Server, serverCtx *svc.ServiceContext) {
	// 健康检测接口（无需认证）
	server.AddRoutes(
		[]rest.Route{
			{
				Method:  http.MethodGet,
				Path:    "/health",
				Handler: HealthHandler(serverCtx),
			},
		},
	)

	// 无需认证：用户登录
	server.AddRoutes(
		[]rest.Route{
			{
				Method:  http.MethodPost,
				Path:    "/api/sys/user/login",
				Handler: sysUserHandler.UserLoginHandler(serverCtx),
			},
		},
	)

	// 需要 JWT + URL 权限校验
	server.AddRoutes(
		rest.WithMiddlewares(
			[]rest.Middleware{serverCtx.CheckUrl},
			[]rest.Route{
				{
					Method:  http.MethodGet,
					Path:    "/api/sys/user/info",
					Handler: sysUserHandler.UserInfoHandler(serverCtx),
				},
			}...),
		rest.WithJwt(serverCtx.Config.Auth.AccessSecret),
	)
}

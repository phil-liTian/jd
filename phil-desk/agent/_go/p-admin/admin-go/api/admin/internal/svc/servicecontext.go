package svc

import (
	"github.com/p-admin/admin-go/api/admin/internal/config"
	"github.com/p-admin/admin-go/api/admin/internal/middleware"
	"github.com/p-admin/admin-go/rpc/sys/sysclient"
	"github.com/zeromicro/go-zero/core/stores/redis"
	"github.com/zeromicro/go-zero/rest"
	"github.com/zeromicro/go-zero/zrpc"
)

type ServiceContext struct {
	Config      config.Config
	CheckUrl    rest.Middleware
	AddLog      rest.Middleware
	UserService sysclient.UserServiceClient
	Redis       *redis.Redis
}

func NewServiceContext(c config.Config) *ServiceContext {
	rds := redis.MustNewRedis(redis.RedisConf{
		Host: c.Redis.Address,
		Pass: c.Redis.Pass,
		Type: "node",
	})

	sysRpc := zrpc.MustNewClient(c.SysRpc)

	checkUrl := middleware.NewCheckUrlMiddleware(rds, c.Auth.ExcludeUrl)
	addLog := middleware.NewAddLogMiddleware()

	return &ServiceContext{
		Config:      c,
		CheckUrl:    checkUrl.Handle,
		AddLog:      addLog.Handle,
		UserService: sysclient.NewUserServiceClient(sysRpc.Conn()),
		Redis:       rds,
	}
}

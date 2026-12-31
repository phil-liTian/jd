package config

import (
	"github.com/zeromicro/go-zero/rest"
	"github.com/zeromicro/go-zero/zrpc"
)

type Config struct {
	rest.RestConf

	SysRpc zrpc.RpcClientConf

	Auth struct {
		AccessSecret string
		AccessExpire int64
		ExcludeUrl   string
	}

	Redis struct {
		Address string
		Pass    string
	}

	Swagger struct {
		IsTest bool
		Path   string
	}
}

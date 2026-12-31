package svc

import (
	"time"

	"github.com/p-admin/admin-go/rpc/sys/gen/query"
	"github.com/p-admin/admin-go/rpc/sys/internal/config"
	"github.com/zeromicro/go-zero/core/logx"
	"github.com/zeromicro/go-zero/core/stores/redis"
	"gorm.io/driver/mysql"
	"gorm.io/gorm"
	"gorm.io/gorm/logger"
)

type ServiceContext struct {
	Config   config.Config
	DB       *gorm.DB
	Redis    *redis.Redis
	RedisKey string
}

func NewServiceContext(c config.Config) *ServiceContext {
	redisKey := c.RpcServerConf.Redis.Key
	rds := redis.MustNewRedis(c.RpcServerConf.Redis.RedisConf)

	db, err := gorm.Open(mysql.Open(c.Mysql.Datasource), &gorm.Config{
		SkipDefaultTransaction: true,
		PrepareStmt:            true,
		Logger:                 settingLogConfig(),
	})
	if err != nil {
		logx.Errorf("mysql连接失败：%s", err.Error())
		panic(err)
	}

	logx.Debug("mysql已连接")
	query.SetDefault(db)

	return &ServiceContext{
		Config:   c,
		DB:       db,
		Redis:    rds,
		RedisKey: redisKey,
	}
}

type Writer struct{}

func (w Writer) Printf(format string, args ...interface{}) {
	logx.Infof(format, args...)
}

func settingLogConfig() logger.Interface {
	return logger.New(
		Writer{},
		logger.Config{
			SlowThreshold:             200 * time.Millisecond,
			LogLevel:                  logger.Info,
			IgnoreRecordNotFoundError: true,
			Colorful:                  true,
		},
	)
}

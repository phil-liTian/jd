/*
 * @Author: phil
 * @Date: 2026-05-29 18:16:37
 */
package main

import (
	"flag"
	"fmt"
	"log"

	"im-server/config"
	"im-server/modules/friend"
	"im-server/modules/message"
	"im-server/modules/user"
	"im-server/pkg/db"
	"im-server/pkg/httpx"

	"github.com/gin-gonic/gin"
)

func main() {
	configPath := flag.String("config", "../config.yaml", "配置文件路径")
	flag.Parse()

	config.Load(*configPath)

	db.Init(config.C.MySQL.DSN())
	log.Printf("数据库已初始化")

	r := gin.Default()

	v1 := r.Group("/v1")
	open := v1.Group("")
	auth := v1.Group("", httpx.AuthMiddleware())

	user.RegisterRoutes(open, auth)
	friend.RegisterRoutes(auth)
	message.RegisterRoutes(auth)

	r.GET("/ping", func(c *gin.Context) {
		c.JSON(200, gin.H{"pong": true})
	})

	addr := config.C.Server.Addr
	fmt.Printf("唐僧叨叨后端服务启动，监听 %s\n", addr)
	if err := r.Run(addr); err != nil {
		log.Fatalf("服务启动失败: %v", err)
	}
}

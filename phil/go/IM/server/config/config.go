package config

import (
	"fmt"
	"log"
	"os"

	"gopkg.in/yaml.v3"
)

type Config struct {
	Server ServerConfig `yaml:"server"`
	MySQL  MySQLConfig  `yaml:"mysql"`
}

type ServerConfig struct {
	Addr string `yaml:"addr"`
}

type MySQLConfig struct {
	Host     string `yaml:"host"`
	Port     int    `yaml:"port"`
	User     string `yaml:"user"`
	Password string `yaml:"password"`
	Database string `yaml:"database"`
}

func (m *MySQLConfig) DSN() string {
	return fmt.Sprintf("%s:%s@tcp(%s:%d)/%s?charset=utf8mb4&parseTime=True&loc=Local",
		m.User, m.Password, m.Host, m.Port, m.Database)
}

var C Config

// Load 从 configPath 加载配置文件
func Load(configPath string) {
	data, err := os.ReadFile(configPath)
	if err != nil {
		log.Fatalf("读取配置文件失败 (%s): %v", configPath, err)
	}
	if err = yaml.Unmarshal(data, &C); err != nil {
		log.Fatalf("解析配置文件失败: %v", err)
	}
}

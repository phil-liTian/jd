package main

import (
	"database/sql"
	"fmt"
	"log"
	"os"
	"os/exec"
	"path/filepath"
	"strings"

	_ "github.com/go-sql-driver/mysql"
)

// 数据库配置
const (
	dbHost = "111.228.13.106"
	dbUser = "root"
	dbPass = "O1l(8DA2N_"
	dbName = "admin"
)

func main() {
	// 获取当前工作目录
	cwd, err := os.Getwd()
	if err != nil {
		log.Fatalf("获取工作目录失败: %v", err)
	}

	// 定位 SQL 文件目录 (scripts/sql/sys)
	sqlDir := filepath.Join(cwd, "scripts", "sql", "sys")

	log.Println("开始执行 SQL 初始化脚本...")

	// 执行 sys_login_log.sql
	sqlFiles := []string{
		"sys_login_log.sql",
		"sys_user.sql",
	}

	for _, sqlFile := range sqlFiles {
		sqlPath := filepath.Join(sqlDir, sqlFile)
		log.Printf("执行 %s...", sqlFile)
		
		if err := executeSQLFile(sqlPath); err != nil {
			log.Fatalf("%s 执行失败: %v", sqlFile, err)
		}
		log.Printf("%s 执行成功", sqlFile)
	}

	log.Println("数据库初始化完成!")
}

// executeSQLFile 执行 SQL 文件
func executeSQLFile(sqlPath string) error {
	content, err := os.ReadFile(sqlPath)
	if err != nil {
		return fmt.Errorf("读取文件失败: %w", err)
	}

	// 连接数据库
	dsn := fmt.Sprintf("%s:%s@tcp(%s)/%s?charset=utf8mb4&parseTime=true&loc=Asia%%2FShanghai",
		dbUser, dbPass, dbHost, dbName)
	
	db, err := sql.Open("mysql", dsn)
	if err != nil {
		return fmt.Errorf("连接数据库失败: %w", err)
	}
	defer db.Close()

	// 分割 SQL 语句
	statements := strings.Split(string(content), ";")
	
	for _, stmt := range statements {
		stmt = strings.TrimSpace(stmt)
		if stmt == "" || strings.HasPrefix(stmt, "--") {
			continue
		}
		
		_, err := db.Exec(stmt)
		if err != nil {
			// 忽略某些错误（如表已存在）
			if !strings.Contains(err.Error(), "Duplicate") {
				return fmt.Errorf("执行语句失败: %w", err)
			}
		}
	}

	return nil
}

// ExecuteSQLByMySQLCommand 使用 mysql 命令行执行 SQL 文件
func ExecuteSQLByMySQLCommand(sqlPath string) error {
	cmd := exec.Command("mysql",
		"-h"+dbHost,
		"-u"+dbUser,
		"-p"+dbPass,
		"--default-auth=mysql_native_password",
		dbName,
	)
	
	cmd.Stdin, _ = os.Open(sqlPath)
	
	output, err := cmd.CombinedOutput()
	if err != nil {
		return fmt.Errorf("mysql 命令执行失败: %w, output: %s", err, string(output))
	}
	
	return nil
}
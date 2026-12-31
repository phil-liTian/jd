package common

import (
	"context"

	"gorm.io/gorm"
)

// IsAdmin 判断是不是超级管理员
// 注意: 由于 sys_user_role 表已移除，此功能暂时返回 false
// 如果需要管理员判断，请通过其他方式实现
func IsAdmin(ctx context.Context, userId int64, db *gorm.DB) bool {
	// 暂时禁用管理员判断
	// 原逻辑: select count(1) from sys_user_role t1 where t1.role_id = 1 and t1.user_id = ?
	return false
}
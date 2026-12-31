package userservicelogic

import (
	"context"
	"errors"

	"github.com/p-admin/admin-go/rpc/sys/gen/query"
	"github.com/p-admin/admin-go/rpc/sys/internal/svc"
	"github.com/p-admin/admin-go/rpc/sys/sysclient"
	"github.com/zeromicro/go-zero/core/logc"
	"github.com/zeromicro/go-zero/core/logx"
	"gorm.io/gorm"
)

// UserInfoLogic 获取用户信息
/*
Author: LiuFeiHua
Date: 2023/12/18 14:30
*/
type UserInfoLogic struct {
	ctx    context.Context
	svcCtx *svc.ServiceContext
	logx.Logger
}

func NewUserInfoLogic(ctx context.Context, svcCtx *svc.ServiceContext) *UserInfoLogic {
	return &UserInfoLogic{
		ctx:    ctx,
		svcCtx: svcCtx,
		Logger: logx.WithContext(ctx),
	}
}

// UserInfo 获取用户信息
// 1.根据id查询用户信息
func (l *UserInfoLogic) UserInfo(in *sysclient.InfoReq) (*sysclient.InfoResp, error) {
	// 1.根据id查询用户信息
	q := query.SysUser
	info, err := q.WithContext(l.ctx).Where(q.ID.Eq(in.UserId)).First()

	switch {
	case errors.Is(err, gorm.ErrRecordNotFound):
		logc.Errorf(l.ctx, "用户不存在, 参数：%+v, 异常: %s", in, err.Error())
		return nil, errors.New("用户不存在")
	case err != nil:
		logc.Errorf(l.ctx, "查询用户信息, 参数：%+v, 异常: %s", in, err.Error())
		return nil, errors.New("查询用户信息异常")
	}

	return &sysclient.InfoResp{
		Avatar:         info.Avatar,   // 头像
		Name:           info.UserName, // 用户名
		MenuListTree:   nil,           // 菜单 (已移除)
		BackgroundUrls: nil,           // 权限 (已移除)
	}, nil
}
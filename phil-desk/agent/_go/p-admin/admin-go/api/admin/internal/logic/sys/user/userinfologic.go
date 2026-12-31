package user

import (
	"context"
	"encoding/json"
	"strings"

	"github.com/p-admin/admin-go/api/admin/internal/common/errorx"
	"github.com/p-admin/admin-go/api/admin/internal/svc"
	"github.com/p-admin/admin-go/api/admin/internal/types"
	"github.com/p-admin/admin-go/rpc/sys/sysclient"
	"github.com/zeromicro/go-zero/core/logc"
	"github.com/zeromicro/go-zero/core/logx"
	"google.golang.org/grpc/status"
)

type UserInfoLogic struct {
	logx.Logger
	ctx    context.Context
	svcCtx *svc.ServiceContext
}

func NewUserInfoLogic(ctx context.Context, svcCtx *svc.ServiceContext) UserInfoLogic {
	return UserInfoLogic{
		Logger: logx.WithContext(ctx),
		ctx:    ctx,
		svcCtx: svcCtx,
	}
}

func (l *UserInfoLogic) UserInfo() (*types.UserInfoResp, error) {
	userId, _ := l.ctx.Value("userId").(json.Number).Int64()

	resp, err := l.svcCtx.UserService.UserInfo(l.ctx, &sysclient.InfoReq{UserId: userId})
	if err != nil {
		logc.Errorf(l.ctx, "根据userId: %d,查询用户信息异常:%s", userId, err.Error())
		s, _ := status.FromError(err)
		return nil, errorx.NewDefaultError(s.Message())
	}

	var menuTree []*types.ListMenuTree
	var menuTreeVue []*types.ListMenuTreeVue

	for _, item := range resp.MenuListTree {
		menuTree = append(menuTree, &types.ListMenuTree{
			Id:       item.Id,
			Path:     item.Path,
			Name:     item.Name,
			ParentId: item.ParentId,
			Icon:     item.Icon,
			VueIcon:  item.VueIcon,
		})

		if strings.TrimSpace(item.VuePath) != "" {
			menuTreeVue = append(menuTreeVue, &types.ListMenuTreeVue{
				Id:           item.Id,
				ParentId:     item.ParentId,
				Title:        item.Name,
				Path:         item.VuePath,
				Name:         item.Name,
				Icon:         item.VueIcon,
				VueRedirect:  item.VueRedirect,
				VueComponent: item.VueComponent,
				Meta:         types.MenuTreeMeta{Title: item.Name, Icon: item.VueIcon},
			})
		}
	}

	return &types.UserInfoResp{
		Code:    "1",
		Message: "获取个人信息成功",
		Data: types.UserInfoData{
			Avatar:      resp.Avatar,
			Name:        resp.Name,
			MenuTree:    menuTree,
			MenuTreeVue: menuTreeVue,
		},
	}, nil
}

package user

import (
	"context"
	"strconv"
	"strings"
	"time"

	"github.com/p-admin/admin-go/api/admin/internal/common"
	"github.com/p-admin/admin-go/api/admin/internal/common/errorx"
	"github.com/p-admin/admin-go/api/admin/internal/svc"
	"github.com/p-admin/admin-go/api/admin/internal/types"
	"github.com/p-admin/admin-go/rpc/sys/sysclient"
	"github.com/zeromicro/go-zero/core/logc"
	"github.com/zeromicro/go-zero/core/logx"
	"google.golang.org/grpc/status"
)

type UserLoginLogic struct {
	logx.Logger
	ctx    context.Context
	svcCtx *svc.ServiceContext
}

func NewUserLoginLogic(ctx context.Context, svcCtx *svc.ServiceContext) UserLoginLogic {
	return UserLoginLogic{
		Logger: logx.WithContext(ctx),
		ctx:    ctx,
		svcCtx: svcCtx,
	}
}

func (l *UserLoginLogic) UserLogin(req *types.LoginReq, ip, userAgent string) (*types.LoginResp, error) {
	// 解析 User-Agent 获取操作系统和浏览器信息
	uaInfo := common.ParseUserAgent(userAgent)

	resp, err := l.svcCtx.UserService.Login(l.ctx, &sysclient.LoginReq{
		Account:   strings.TrimSpace(req.Account),
		Password:  strings.TrimSpace(req.Password),
		IpAddress: ip,
		Os:        uaInfo.OS,
		Browser:   uaInfo.Browser,
	})
	if err != nil {
		logc.Errorf(l.ctx, "用户登录：%+v,异常:%s", req, err.Error())
		s, _ := status.FromError(err)
		return nil, errorx.NewDefaultError(s.Message())
	}

	key := "zero:user:" + strconv.FormatInt(resp.Id, 10)
	_ = l.svcCtx.Redis.HsetCtx(l.ctx, key, "isAdmin", resp.IsAdmin)
	_ = l.svcCtx.Redis.HsetCtx(l.ctx, key, "token", resp.AccessToken)
	_ = l.svcCtx.Redis.HsetCtx(l.ctx, key, "loginTime", time.Now().Format("2006-01-02 15:04:05"))
	_ = l.svcCtx.Redis.HsetCtx(l.ctx, key, "userName", resp.UserName)
	_ = l.svcCtx.Redis.HsetCtx(l.ctx, key, "permissions", strings.Join(resp.ApiUrls, ","))

	return &types.LoginResp{
		Code:    "1",
		Message: "登录成功",
		Data:    types.LoginData{AccessToken: resp.AccessToken},
	}, nil
}

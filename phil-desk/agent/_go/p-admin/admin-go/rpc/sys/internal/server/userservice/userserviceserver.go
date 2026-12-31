package server

import (
	"context"

	userservicelogic "github.com/p-admin/admin-go/rpc/sys/internal/logic/userservice"
	"github.com/p-admin/admin-go/rpc/sys/internal/svc"
	"github.com/p-admin/admin-go/rpc/sys/sysclient"
	"google.golang.org/grpc/codes"
	"google.golang.org/grpc/status"
)

type UserServiceServer struct {
	svcCtx *svc.ServiceContext
	sysclient.UnimplementedUserServiceServer
}

func NewUserServiceServer(svcCtx *svc.ServiceContext) *UserServiceServer {
	return &UserServiceServer{svcCtx: svcCtx}
}

func (s *UserServiceServer) Login(ctx context.Context, in *sysclient.LoginReq) (*sysclient.LoginResp, error) {
	l := userservicelogic.NewLoginLogic(ctx, s.svcCtx)
	return l.Login(in)
}

func (s *UserServiceServer) UserInfo(ctx context.Context, in *sysclient.InfoReq) (*sysclient.InfoResp, error) {
	l := userservicelogic.NewUserInfoLogic(ctx, s.svcCtx)
	return l.UserInfo(in)
}

func (s *UserServiceServer) AddUser(ctx context.Context, in *sysclient.AddUserReq) (*sysclient.AddUserResp, error) {
	return nil, status.Error(codes.Unimplemented, "not implemented")
}

func (s *UserServiceServer) DeleteUser(ctx context.Context, in *sysclient.DeleteUserReq) (*sysclient.DeleteUserResp, error) {
	return nil, status.Error(codes.Unimplemented, "not implemented")
}

func (s *UserServiceServer) UpdateUser(ctx context.Context, in *sysclient.UpdateUserReq) (*sysclient.UpdateUserResp, error) {
	return nil, status.Error(codes.Unimplemented, "not implemented")
}

func (s *UserServiceServer) UpdateUserStatus(ctx context.Context, in *sysclient.UpdateUserStatusReq) (*sysclient.UpdateUserStatusResp, error) {
	return nil, status.Error(codes.Unimplemented, "not implemented")
}

func (s *UserServiceServer) QueryUserDetail(ctx context.Context, in *sysclient.QueryUserDetailReq) (*sysclient.QueryUserDetailResp, error) {
	return nil, status.Error(codes.Unimplemented, "not implemented")
}

func (s *UserServiceServer) QueryUserList(ctx context.Context, in *sysclient.QueryUserListReq) (*sysclient.QueryUserListResp, error) {
	return nil, status.Error(codes.Unimplemented, "not implemented")
}

func (s *UserServiceServer) ReSetPassword(ctx context.Context, in *sysclient.ReSetPasswordReq) (*sysclient.ReSetPasswordResp, error) {
	return nil, status.Error(codes.Unimplemented, "not implemented")
}

func (s *UserServiceServer) QueryUserRoleList(ctx context.Context, in *sysclient.QueryUserRoleListReq) (*sysclient.QueryUserRoleListResp, error) {
	return nil, status.Error(codes.Unimplemented, "not implemented")
}

func (s *UserServiceServer) UpdateUserRoleList(ctx context.Context, in *sysclient.UpdateUserRoleListReq) (*sysclient.UpdateUserRoleListResp, error) {
	return nil, status.Error(codes.Unimplemented, "not implemented")
}

func (s *UserServiceServer) QueryDeptAndPostList(ctx context.Context, in *sysclient.QueryDeptAndPostListReq) (*sysclient.QueryDeptAndPostListResp, error) {
	return nil, status.Error(codes.Unimplemented, "not implemented")
}

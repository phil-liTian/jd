package types

// BaseResp 通用响应
type BaseResp struct {
	Code    string `json:"code"`
	Message string `json:"message"`
}

// LoginReq 用户登录请求
type LoginReq struct {
	Account  string `json:"account"`
	Password string `json:"password"`
}

// LoginData 登录响应数据
type LoginData struct {
	AccessToken string `json:"token"`
}

// LoginResp 登录响应
type LoginResp struct {
	Code    string    `json:"code"`
	Message string    `json:"message"`
	Data    LoginData `json:"data"`
}

// ListMenuTree 菜单树（antd）
type ListMenuTree struct {
	Id       int64  `json:"id"`
	Path     string `json:"path"`
	Name     string `json:"name"`
	ParentId int64  `json:"parentId"`
	Icon     string `json:"icon"`
	VueIcon  string `json:"vueIcon"`
}

// MenuTreeMeta 菜单元数据
type MenuTreeMeta struct {
	Title string `json:"title"`
	Icon  string `json:"icon"`
}

// ListMenuTreeVue 菜单树（vue）
type ListMenuTreeVue struct {
	Id           int64        `json:"id"`
	ParentId     int64        `json:"parentId"`
	Title        string       `json:"title"`
	Path         string       `json:"path"`
	Name         string       `json:"name"`
	Icon         string       `json:"icon"`
	VueRedirect  string       `json:"redirect"`
	VueComponent string       `json:"component"`
	Meta         MenuTreeMeta `json:"meta"`
}

// UserInfoData 用户信息数据
type UserInfoData struct {
	Avatar      string             `json:"avatar"`
	Name        string             `json:"name"`
	MenuTree    []*ListMenuTree    `json:"menuTree"`
	MenuTreeVue []*ListMenuTreeVue `json:"menuTreeVue"`
}

// UserInfoResp 用户信息响应
type UserInfoResp struct {
	Code    string       `json:"code"`
	Message string       `json:"message"`
	Data    UserInfoData `json:"data"`
}

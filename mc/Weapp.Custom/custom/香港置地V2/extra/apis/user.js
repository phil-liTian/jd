import instance from './instance'

const uris = {
  getUserAndMallCard: 'api/custom/Common/GetUserAndMallCard',
  getUserAndMallCardV2: 'api/user/user/GetUserAndMallCard',
  getMemberCardConfig: 'api/custom/Common/GetMemberCardConfig',
  getMallCardUpCondition: 'api/user/User/GetMallCardUpConditionV2',
  getDynamicMallCard: 'api/user/MallCard/Get',
  getMemberPrivilegesByCardConfig: 'api/memberight/user/getMemberPrivilegesByCardConfig',
  getAboutToExpireCoupon: 'a/coupon/API/mycoupon/GetAboutToExpireCoupon',
  getUnreadMsgCount: 'api/msg2/notifyMessage/getUnReadMessageCount',
}

/**
 * 用户信息 + 会员卡
 *
 * 没有复用 apis/common.js 的同名方法 —— 那个把 notShowError 写死为 false，
 * 失败会弹 Toast 且不 reject。首页要求配置/数据读取一律静默降级，故本地重声明。
 *
 * 返回 res.d：{ NickName, Bonus, CardNo, CardTitle, Avatar, CardPhoto }
 *
 * v1 接口返回的头像路径不带前导斜杠且可能过期，这里补充读取
 * v2 接口（api/user/user/GetUserAndMallCard）的 Avatar 覆盖，失败时回退 v1 值。
 */
export function getUserAndMallCard () {
  const v1 = instance(uris.getUserAndMallCard, {}, true, {
    apiName: 'getUserAndMallCard',
    isSavePromise: true,
    noShowLoading: true,
  })
  const v2 = instance(uris.getUserAndMallCardV2, {}, true, {
    apiName: 'getUserAndMallCardV2',
    isSavePromise: true,
    noShowLoading: true,
  }).catch(() => null)

  return Promise.all([v1, v2]).then(([res, v2Res]) => {
    const avatar = v2Res && v2Res.d && v2Res.d.Avatar
    if (avatar && res && res.d) {
      // v2 头像带前导斜杠（/sp_mall/...），与 v1 的相对路径口径不一致，
      // 去掉单个前导斜杠后交给 mc-image 走 formatImgUrl，避免拼出双斜杠。
      res.d.Avatar = avatar.charAt(0) === '/' && avatar.charAt(1) !== '/' ? avatar.slice(1) : avatar
    }
    return res
  })
}

/**
 * 会员卡等级配置（全部等级名称 + 卡级图）
 *
 * 返回 res.d 为数组，每项 { ID, Title, CardLevel, Code, Photo, IsDefault }。
 * 会员码弹窗的等级星标由 Title + CardLevel 生成。
 */
export function getMemberCardConfig () {
  return instance(uris.getMemberCardConfig, {}, true, {
    apiName: 'getMemberCardConfig',
    isSavePromise: true,
    noShowLoading: true,
  })
}

/**
 * 会员卡升级条件（个人中心消费进度条的数据源）
 *
 * 与标准版「升级攻略」同一个接口，取升级条件而不是可用积分 Bonus ——
 * 设计稿「再消费 X 元升级到下一级会员」说的是消费额，不是积分差额。
 *
 * 返回 res.d：{
 *   NextMemberCardName,            下一级卡名
 *   GradeConditionList,            升级条件（或关系）
 *   GradeConditionListAnd,         升级条件（且关系）
 *   GradingGradeConditionList,     保级条件（或关系）
 *   GradingGradeConditionListAnd,  保级条件（且关系）
 *   IsGraded,                      是否已满足保级条件
 * }
 * 条件项：{ ConditionTitle, CurrentValue, ConditionNumberValue }
 */
export function getMallCardUpCondition () {
  return instance(uris.getMallCardUpCondition, {}, true, {
    apiName: 'getMallCardUpCondition',
    isSavePromise: true,
    noShowLoading: true,
  })
}

/**
 * 动态会员卡（二维码弹窗数据源）
 *
 * 与服务页 member-qrcode 组件同一个接口，取动态二维码 / 条形码 / 验证码。
 * IsDynamicCode: true 生成一次性动态码，有 RefreshTime 时需定时刷新。
 *
 * 返回 res.d：{ QrCode, BarCode, CardNo, CardTitle, RefreshTime, VerificationCode }
 * noCache=true 时先清掉 5s 请求缓存，保证拿到新码（手动刷新用）
 */
export function getDynamicMallCard (noCache) {
  if (noCache) instance.clearApiCache('centerMemberQrcode')
  return instance(uris.getDynamicMallCard, { IsDynamicCode: true }, true, {
    apiName: 'centerMemberQrcode',
    isSavePromise: true,
    noShowLoading: true,
  })
}

/**
 * 商场全部会员等级及对应权益（支持未登录）
 *
 * 返回 res.d.data：[{ MemberCardConfigID, MemberCardConfigTitle, CardLevel, Photo, Privileges }]
 */
export function getMemberPrivilegesByCardConfig () {
  return instance(uris.getMemberPrivilegesByCardConfig, {}, true, {
    apiName: 'getMemberPrivilegesByCardConfig',
    isSavePromise: true,
    noShowLoading: true,
    mallIdKey: 'MallID',
  })
}

/**
 * 即将到期的券列表
 *
 * 平台券模块接口（a/coupon/API），MallID 须大写（mallIdKey 配置）。
 * 返回 res.d 为券数组，每项含 OverdueTime（过期时间，格式 yyyy/MM/dd HH:mm:ss）。
 * PageType: 2 由服务端筛选「7天内过期」的券（与 GetAboutCoupon 非即将过期
 * 接口的调用口径对应），弹窗「X张券7天内过期」直接取列表长度即可。
 */
export function getAboutToExpireCoupon () {
  return instance(uris.getAboutToExpireCoupon, {
    PageSize: 999,
    PageType: 2,
    PageIndex: 1,
  }, true, {
    apiName: 'getAboutToExpireCoupon',
    isSavePromise: true,
    noShowLoading: true,
    mallIdKey: 'MallID',
  })
}

/**
 * 消息中心2.0未读消息数
 *
 * 首页导航栏铃铛角标数据源，同标准版 initPageData.getUnreadMsg
 * （ApiRoutUrl_Msg2 = domain + 'api/msg2/'）；铃铛跳转的 Notice/List
 * 即消息中心2.0页面，口径一致。
 *
 * 返回 res.d：{ count } —— 未读条数
 */
export function getUnreadMsgCount () {
  return instance(uris.getUnreadMsgCount, {}, true, {
    apiName: 'getUnreadMsgCount',
    noShowLoading: true,
  })
}

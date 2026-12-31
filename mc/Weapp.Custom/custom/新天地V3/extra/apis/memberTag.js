// 会员标签数据源（合并 BI 标签 + 会员标签两个接口）
// 供 home-member-card（member-tag 标签列表）、userInfo/userInfoV2/userInfoV3（机构标签）共用
//
// 数据源说明（不可混淆，详见 .joycode/memory/会员卡数据获取.md）：
//   BI 标签   GetUserTags(group:true)     → res.d.data[].tag_name
//   会员标签  GetMemberTagByUserID        → res.d.data.MemberTagList[].Name/TagName/Tag
//
// 原始标签 → 展示名映射：
//   集团业主(BI)        → 瑞安业主
//   INNO办公用户(BI)    → 瑞安办公
//   周边办公白领-TPQ(会员) → 周边办公
import instance from './instance'
import { getMemberTagByUserID } from './user/index'
const common = require('../../utils/common.js')

const BASE_URL = 'api/customv3/Common'

// BI 标签白名单 + 显示名映射
const BI_TAG_MAP = {
  '集团业主': '瑞安业主',
  'INNO办公用户': '瑞安办公',
}

// 会员标签白名单 + 显示名映射
const MEMBER_TAG_MAP = {
  '周边办公白领-TPQ': '周边办公',
}

/**
 * 获取用户 BI 标签列表（原始接口，不做过滤映射）
 * 后端接口: customv3/Common/GetUserTags
 * 入参: { group: true }（MallID 由 instance 自动注入）
 * 返回: res.d.data: Array<{ tag_name, ... }>
 * 缓存: isSavePromise + apiName 复用同 mallId 的 Promise，cacheSeconds 内不重复请求
 */
export const getUserTagList = (data = {}) =>
  instance(`${BASE_URL}/GetUserTags`, data, false, {
    mallIdKey: 'MallID',
    isSavePromise: true,
    apiName: 'xtdGetUserTags',
    cacheSeconds: 10 * 60 * 1000, // 10 分钟内复用同一请求
  })

/**
 * 获取会员标签数据（合并 BI 标签 + 会员标签，映射为展示名）
 * 未登录时直接返回空标签，不发起请求。
 * @return {Promise<{tags: string[], tagList: string[]}>}
 *   tags    — 兼容历史调用方（home-member-card / userInfo 等）
 *   tagList — 合并后的完整展示标签列表（瑞安业主/瑞安办公/周边办公）
 */
export const getMemberTags = () => {
  // 未登录兜底：直接返回空标签，不发无效请求
  if (!common.isLogin || !common.isLogin()) {
    return Promise.resolve({ tags: [], tagList: [] })
  }

  const uid = common.getUid && common.getUid()

  // 并行请求 BI 标签和会员标签，各自 catch 兜底不互相阻断
  return Promise.all([
    getUserTagList({ group: true }).catch(err => {
      console.error('[memberTag] getUserTagList 失败', err)
      return null
    }),
    getMemberTagByUserID({ UserID: uid }).catch(err => {
      console.error('[memberTag] getMemberTagByUserID 失败', err)
      return null
    }),
  ]).then(([biRes, memberRes]) => {
    // BI 标签 → 映射展示名
    const biList = (biRes && biRes.d && biRes.d.bizCode === 1 && biRes.d.data) || []
    const biTags = biList
      .map(item => (item && item.tag_name) || '')
      .filter(Boolean)
      .filter(name => name in BI_TAG_MAP)
      .map(name => BI_TAG_MAP[name])

    // 会员标签 → 映射展示名（元素取 Name/TagName/Tag 兜底）
    const memberData = (memberRes && memberRes.d && memberRes.d.bizCode === 1 && memberRes.d.data) || {}
    const memberList = memberData.MemberTagList || []
    const memberTags = memberList
      .map(item => (item && (item.Name || item.TagName || item.Tag)) || '')
      .filter(Boolean)
      .filter(name => name in MEMBER_TAG_MAP)
      .map(name => MEMBER_TAG_MAP[name])

    // 合并去重
    const tagList = [...new Set([...biTags, ...memberTags])]
    return { tags: tagList, tagList }
  })
}

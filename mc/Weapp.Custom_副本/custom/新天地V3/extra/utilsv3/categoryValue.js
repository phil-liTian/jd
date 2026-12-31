// custom/新天地V3/extra/utilsv3/categoryValue.js
// 配置中心 category-* 字段值归一化工具
//
// 值形态（multiple:true 时为数组，历史单选为字符串）：
//   多选: ["父id|子id", "父id|子id", ...]
//   单选: "父id|子id"
// 读取侧不应假设值形态，统一经本工具归一为数组后再取用。
//
// 解析约定（每个元素按 "|" 拆分）：
//   - 第一段  = 一级分类 cid
//   - 第二段  = 子分类 scid（缺失则为 ''）
// 列表接口对接：
//   - 双参接口（article GetList 的 cid/scid、GetXtdActList 的 CategoryID/SubCategoryID）
//     使用 pair.cid 与 pair.scid 两个值。
//   - gift GetGiftInfoList 首页取数：传 cids: List<long>（全部叶子分类ID数组），
//     一次调用覆盖多选分类（见 leafCategoryIds）；其列表页「更多」与 gift-waterfall
//     仍用单 cid（取首个叶子）。
//   - Promotion/GetList 仅接收单 CategoryID，使用叶子分类 leafCategoryId(pair) =
//     pair.scid || pair.cid（"父|子" 取子，"id" 取 id）；多选时按 fetchByCategoryIds 并发合并。

/**
 * 归一 category-* 配置值为字符串数组。
 * - 数组: 逐项 trim 后剔空
 * - 字符串: trim 后包成单元素数组
 * - null/undefined/其它: 兜底转字符串后处理，无有效内容返回 []
 * @param {*} raw 原始配置值
 * @returns {string[]} 形如 ["父id|子id", ...]
 */
export function normalizeCategoryValue (raw) {
  if (raw == null) return []
  if (Array.isArray(raw)) {
    return raw
      .map(function (v) {
        return String(v == null ? '' : v).trim()
      })
      .filter(function (v) {
        return v !== ''
      })
  }
  if (typeof raw === 'string') {
    var s = raw.trim()
    return s ? [s] : []
  }
  var s2 = String(raw).trim()
  return s2 ? [s2] : []
}

/**
 * 是否存在有效分类配置
 * @param {*} raw
 * @returns {boolean}
 */
export function hasCategoryValue (raw) {
  return normalizeCategoryValue(raw).length > 0
}

/**
 * 解析 category-* 配置值为分类对数组。
 * @param {*} raw
 * @returns {Array<{cid:string, scid:string}>}
 */
export function parseCategoryIds (raw) {
  return normalizeCategoryValue(raw)
    .map(function (item) {
      var parts = item.split('|')
      var cid = (parts[0] || '').trim()
      var scid = parts.length > 1 ? (parts[1] || '').trim() : ''
      return { cid: cid, scid: scid }
    })
    .filter(function (p) {
      return p.cid !== ''
    })
}

/**
 * 取首个分类对（用于仅取单值的场景：跳转列表页等）
 * @param {*} raw
 * @returns {{cid:string, scid:string}|null}
 */
export function firstCategoryPair (raw) {
  var list = parseCategoryIds(raw)
  return list.length ? list[0] : null
}

/**
 * 取分类对的叶子分类ID（最深一级）。
 * - "父id|子id" → 子id
 * - "id"        → id
 * 用于仅接收单个分类ID的列表接口（gift cid / promotion CategoryID）。
 * @param {{cid:string, scid:string}|null} pair
 * @returns {string}
 */
export function leafCategoryId (pair) {
  if (!pair) return ''
  return pair.scid || pair.cid
}

/**
 * 取全部叶子分类ID并转为数字数组，用于后端 List<long> 型多分类入参
 * （如 gift GetGiftInfoList 的 cids）。
 * - ["130","131"]          → [130, 131]
 * - ["父id|子id"]           → [子id]  （取叶子）
 * - "130"                  → [130]
 * 无效/空值返回 []。
 * @param {*} raw
 * @returns {number[]}
 */
export function leafCategoryIds (raw) {
  return parseCategoryIds(raw)
    .map(function (p) {
      return leafCategoryId(p)
    })
    .map(function (id) {
      return Number(id)
    })
    .filter(function (n) {
      return !Number.isNaN(n)
    })
}

/**
 * 从一个或多个 category-* 配置值中汇总分类ID集合（去重）。
 * 将各配置值解析为 {cid, scid} 对：一级 cid 去重入 categoryIds，
 * 二级 scid 去重入 subCategoryIds。中性工具，可同时用于：
 *   - 包含取数（office/life）：分别作 GetXtdActList 的 CategoryIDList / SubCategoryIDList；
 *   - 排除取数（social = 全量 − office − life）：分别作 ExcludeCategoryIDList / ExcludeSubCategoryIDList。
 * @param {...*} raws 多个配置原值（数组/字符串）
 * @returns {{ categoryIds: number[], subCategoryIds: number[] }}
 */
export function collectCategoryIds () {
  var cidSet = {}
  var scidSet = {}
  for (var i = 0; i < arguments.length; i++) {
    var pairs = parseCategoryIds(arguments[i])
    for (var j = 0; j < pairs.length; j++) {
      var cid = Number(pairs[j].cid)
      if (cid > 0) cidSet[cid] = true
      var scid = Number(pairs[j].scid)
      if (scid > 0) scidSet[scid] = true
    }
  }
  return {
    categoryIds: Object.keys(cidSet).map(Number),
    subCategoryIds: Object.keys(scidSet).map(Number),
  }
}

/**
 * 从多个 category-* 配置值中汇总全部叶子分类ID（去重）。
 * 用于 gift ecids（排除）等多配置合并场景：
 *   social 积分换礼 = 全量 − office − life → ecids = office+life 的叶子分类。
 * @param {...*} raws 多个配置原值
 * @returns {number[]}
 */
export function leafCategoryIdsFromMany () {
  var set = {}
  for (var i = 0; i < arguments.length; i++) {
    var ids = leafCategoryIds(arguments[i])
    for (var j = 0; j < ids.length; j++) set[ids[j]] = true
  }
  return Object.keys(set).map(Number)
}

/**
 * 多选分类并发取数并合并。
 * fetcher(pair) 应返回 Promise<Array>；任一分类失败按空数组处理，不影响其它分类。
 * 合并结果按分类顺序拼接，不去重不分页——调用方按需 slice 截断。
 *
 * 注意：仅当各分类接口均未开启 isSavePromise 时并发才安全（列表接口均未开启，
 * 仅 getCustomConfig 开启，故配置读取本身不会与列表取数冲突）。
 *
 * @param {*} raw 配置原值
 * @param {function} fetcher ({cid, scid}) => Promise<Array>
 * @returns {Promise<Array>} 合并后的扁平数组
 */
export function fetchByCategoryIds (raw, fetcher) {
  var pairs = parseCategoryIds(raw)
  if (!pairs.length) return Promise.resolve([])
  return Promise.all(
    pairs.map(function (p) {
      try {
        return Promise.resolve(fetcher(p)).catch(function () {
          return []
        })
      } catch (e) {
        return Promise.resolve([])
      }
    })
  ).then(function (results) {
    var merged = []
    for (var i = 0; i < results.length; i++) {
      var arr = Array.isArray(results[i]) ? results[i] : []
      for (var j = 0; j < arr.length; j++) merged.push(arr[j])
    }
    return merged
  })
}

export default {
  normalizeCategoryValue: normalizeCategoryValue,
  hasCategoryValue: hasCategoryValue,
  parseCategoryIds: parseCategoryIds,
  firstCategoryPair: firstCategoryPair,
  leafCategoryId: leafCategoryId,
  leafCategoryIds: leafCategoryIds,
  collectCategoryIds: collectCategoryIds,
  leafCategoryIdsFromMany: leafCategoryIdsFromMany,
  fetchByCategoryIds: fetchByCategoryIds,
}

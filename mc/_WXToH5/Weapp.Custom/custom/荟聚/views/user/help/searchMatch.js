/**
 * 轻量前端搜索匹配工具（无第三方依赖）
 * 支持：多关键词分词(AND) + 中文子串 + 拼音全拼 + 拼音首字母
 *
 * 说明：小程序不便引入完整拼音库(体积大)，这里内置帮助中心/会员
 * 场景常用汉字的拼音表；未收录的汉字不参与拼音匹配，但仍支持中文子串匹配。
 */

// 常用汉字 -> 全拼映射（可按需扩充）
const PINYIN_MAP = {
  积: 'ji', 分: 'fen', 补: 'bu', 录: 'lu', 会: 'hui', 员: 'yuan',
  卡: 'ka', 停: 'ting', 车: 'che', 优: 'you', 惠: 'hui', 券: 'quan',
  退: 'tui', 款: 'kuan', 发: 'fa', 票: 'piao', 订: 'ding', 单: 'dan',
  查: 'cha', 询: 'xun', 兑: 'dui', 换: 'huan', 礼: 'li', 品: 'pin',
  绑: 'bang', 定: 'ding', 解: 'jie', 注: 'zhu', 册: 'ce', 登: 'deng',
  账: 'zhang', 号: 'hao', 密: 'mi', 码: 'ma', 修: 'xiu', 改: 'gai',
  规: 'gui', 则: 'ze', 说: 'shuo', 明: 'ming', 使: 'shi', 用: 'yong',
  如: 'ru', 何: 'he', 获: 'huo', 取: 'qu', 消: 'xiao', 费: 'fei',
  商: 'shang', 场: 'chang', 活: 'huo', 动: 'dong', 报: 'bao', 名: 'ming',
  领: 'ling', 参: 'can', 加: 'jia', 支: 'zhi', 付: 'fu', 余: 'yu',
  额: 'e', 充: 'chong', 值: 'zhi', 提: 'ti', 现: 'xian', 收: 'shou',
  据: 'ju', 联: 'lian', 系: 'xi', 客: 'ke', 服: 'fu', 帮: 'bang',
  助: 'zhu', 中: 'zhong', 心: 'xin', 问: 'wen', 题: 'ti', 常: 'chang',
  见: 'jian', 我: 'wo', 的: 'de', 个: 'ge', 人: 'ren', 信: 'xin',
  息: 'xi', 等: 'deng', 级: 'ji', 权: 'quan', 益: 'yi', 生: 'sheng',
  日: 'ri', 期: 'qi', 有: 'you', 效: 'xiao',
}

/**
 * 为一段文本生成拼音索引：{ full: '全拼串', initial: '首字母串' }
 * 非汉字字符原样并入(小写)，未收录汉字跳过。
 */
function buildPinyinIndex (text) {
  const str = String(text || '')
  let full = ''
  let initial = ''
  for (const ch of str) {
    if (/[a-z0-9]/i.test(ch)) {
      full += ch.toLowerCase()
      initial += ch.toLowerCase()
      continue
    }
    const py = PINYIN_MAP[ch]
    if (py) {
      full += py
      initial += py[0]
    }
  }
  return { full, initial }
}

/**
 * 给单条数据补充搜索索引字段（在数据归一化时调用一次，避免重复计算）
 * @param {{title:string}} item
 * @returns {object} 带 _searchTitle / _searchPinyin 的 item
 */
function withSearchIndex (item) {
  const title = String(item.title || '')
  const pinyin = buildPinyinIndex(title)
  return {
    ...item,
    _searchTitle: title.toLowerCase(),
    _searchFull: pinyin.full,
    _searchInitial: pinyin.initial,
  }
}

/**
 * 单个关键词是否命中单条数据
 * 匹配优先级：
 *  1) 整词命中：中文子串 / 拼音全拼 / 拼音首字母
 *  2) 逐字命中：词里的每个汉字都出现在标题中(顺序无关、可不连续)
 *     —— 满足「我下降」命中「为什么我的等级下降了」这类需求
 */
function matchOne (item, word) {
  if (!word) return true
  const w = word.toLowerCase()
  // 1) 整词匹配
  if (item._searchTitle && item._searchTitle.indexOf(w) > -1) return true
  if (item._searchFull && item._searchFull.indexOf(w) > -1) return true
  if (item._searchInitial && item._searchInitial.indexOf(w) > -1) return true
  // 2) 逐字匹配（仅对含中文的词生效，避免英文/拼音被拆散误命中）
  const chars = w.split('').filter(c => /[\u4e00-\u9fa5]/.test(c))
  if (chars.length && chars.length === w.length) {
    return chars.every(c => item._searchTitle && item._searchTitle.indexOf(c) > -1)
  }
  return false
}

/**
 * 对列表做智能过滤：
 * - 按空格/逗号把关键词拆成多个词
 * - 每条数据需命中所有词(AND)
 * - 每个词支持：中文子串 / 拼音全拼 / 拼音首字母
 * @param {Array} list 已通过 withSearchIndex 处理的列表
 * @param {string} keyword 用户输入
 * @returns {Array}
 */
function searchFilter (list, keyword) {
  const kw = String(keyword || '').trim()
  if (!kw) return []
  const words = kw.split(/[\s,，、]+/).filter(Boolean).map(w => w.toLowerCase())
  if (!words.length) return []
  return (list || []).filter(item => words.every(w => matchOne(item, w)))
}

module.exports = {
  buildPinyinIndex,
  withSearchIndex,
  searchFilter,
}
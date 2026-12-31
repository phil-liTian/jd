/**
 * 从结论文案解析分区。
 * 兼容：## 咨询事项、## 现象、**现象**、1. **现象**：、【问题现象】、【排查结论】等。
 */

export interface ConclusionSections {
  consultation?: string
  phenomenon?: string
  judgment?: string
  evidence?: string
  suggestion?: string
  /** 文案里显式写的结论标题（如「发现问题」），可选展示 */
  headline?: string
  /** 首个分区标题之前的开场白 */
  preamble?: string
}

type SectionKey = 'consultation' | 'phenomenon' | 'judgment' | 'evidence' | 'suggestion'

const TITLE_ALIASES: { key: SectionKey; words: string[] }[] = [
  // 咨询事项须先于「现象」等短词匹配，避免 includes 误伤
  { key: 'consultation', words: ['咨询事项', '客户咨询', '咨询内容', '咨询要点'] },
  { key: 'phenomenon', words: ['问题现象', '故障现象', '用户问题', '现象'] },
  { key: 'judgment', words: ['排查结论', '判定', '根因分析', '根因判断', '故障分类', '结论'] },
  { key: 'evidence', words: ['关键信息', '数据依据', '排查依据', '依据', '证据'] },
  { key: 'suggestion', words: ['处理建议', '修复建议', '行动建议', '下一步', '建议'] },
]

const SECTION_TITLE_ALT =
  '咨询事项|客户咨询|咨询内容|咨询要点|问题现象|故障现象|用户问题|现象|排查结论|判定|根因分析|根因判断|故障分类|结论|关键信息|数据依据|排查依据|依据|证据|处理建议|修复建议|行动建议|下一步|建议'

const MD_HEADER_RE = new RegExp(
  `^(?:#{1,3}\\s*)?(?:\\d+\\.\\s*)?(?:\\*\\*)?(${SECTION_TITLE_ALT})(?:\\*\\*)?[：:\\s]*$`,
)

const MD_INLINE_RE = new RegExp(
  `^(?:#{1,3}\\s*)?(?:\\d+\\.\\s*)?(?:\\*\\*)?(${SECTION_TITLE_ALT})(?:\\*\\*)?[：:]\\s*(.+)$`,
)

const BRACKET_RE = /^【([^】]+)】\s*(.*)$/

function resolveKey(title: string): SectionKey | null {
  const t = title.replace(/[：:\s]+$/g, '').trim()
  for (const { key, words } of TITLE_ALIASES) {
    if (words.some(w => t === w || t.includes(w))) return key
  }
  return null
}

/** 解析成功（至少一段）返回 sections；否则 null */
export function parseConclusionSections(text: string): ConclusionSections | null {
  if (!text?.trim()) return null
  const lines = text.replace(/\r\n/g, '\n').split('\n')
  const result: ConclusionSections = {}
  let current: SectionKey | null = null
  const buf: string[] = []
  const preambleBuf: string[] = []
  let started = false

  const flush = () => {
    if (!current) return
    const body = buf.join('\n').trim()
    if (body) {
      // 同 key 多段时合并（如「排查结论」+「根因分析」都落到 judgment）
      result[current] = result[current] ? `${result[current]}\n\n${body}` : body
    }
    buf.length = 0
  }

  const beginSection = (key: SectionKey) => {
    if (!started) {
      const pre = preambleBuf.join('\n').trim()
      if (pre) result.preamble = pre
      preambleBuf.length = 0
      started = true
    }
    flush()
    current = key
  }

  for (const raw of lines) {
    const line = raw.trimEnd()
    const trimmed = line.trim()
    if (!trimmed) {
      if (current) buf.push('')
      else if (!started) preambleBuf.push('')
      continue
    }

    const bracket = trimmed.match(BRACKET_RE)
    if (bracket) {
      const title = bracket[1]
      const rest = bracket[2]?.trim() ?? ''
      const key = resolveKey(title)
      if (key) {
        beginSection(key)
        // 【排查结论】⚠ 发现问题 → 正文用 rest，并抽 headline
        if (key === 'judgment' && rest) {
          result.headline = rest.replace(/^[⚠⚠️✅❌\s]+/u, '').trim() || rest
          buf.push(rest)
        } else if (rest) {
          buf.push(rest)
        }
        continue
      }
    }

    const headerOnly = trimmed.match(MD_HEADER_RE)
    if (headerOnly) {
      const key = resolveKey(headerOnly[1])
      if (key) {
        beginSection(key)
        continue
      }
    }

    const inline = trimmed.match(MD_INLINE_RE)
    if (inline) {
      const key = resolveKey(inline[1])
      if (key) {
        beginSection(key)
        if (inline[2]?.trim()) buf.push(inline[2].trim())
        continue
      }
    }

    if (current) buf.push(line)
    else if (!started) preambleBuf.push(line)
  }
  flush()

  const hasAny = (['consultation', 'phenomenon', 'judgment', 'evidence', 'suggestion'] as SectionKey[])
    .some(k => !!result[k])
  return hasAny ? result : null
}

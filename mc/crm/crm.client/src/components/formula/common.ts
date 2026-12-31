// integral2 组件相关的数据定义
export interface VariableItem {
  label: string
  code: string
  type: 'Number' | 'String' | 'Double' | 'Float' | 'Decimal' | 'Integer' | 'Long'
}

export interface VariableGroup {
  title: string
  expand: boolean
  list: VariableItem[]
}

export interface FuncItem {
  name: string
  code: string
  // 插入到光标位置的模板，{}表示插入后光标定位的位置
  temp: string
  desc?: string
}

// 默认函数列表
export const defaultFuncList: FuncItem[] = [
  // { name: 'ABS', code: 'ABS', temp: 'ABS()', desc: '绝对值' },
  // { name: 'CEIL', code: 'CEIL', temp: 'CEIL()', desc: '向上取整' },
  // { name: 'FLOOR', code: 'FLOOR', temp: 'FLOOR()', desc: '向下取整' },
  // { name: 'ROUND', code: 'ROUND', temp: 'ROUND()', desc: '四舍五入' },
  // { name: 'MAX', code: 'MAX', temp: 'MAX(, )', desc: '取最大值' },
  // { name: 'MIN', code: 'MIN', temp: 'MIN(, )', desc: '取最小值' },
  // { name: 'POW', code: 'POW', temp: 'POW(, )', desc: '幂运算' },
  // { name: 'LOG', code: 'LOG', temp: 'LOG()', desc: '对数运算' },
  // { name: 'IF', code: 'IF', temp: 'IF(, , )', desc: '条件判断' },
  // { name: 'AND', code: 'AND', temp: 'AND(, )', desc: '逻辑与' },
  // { name: 'OR', code: 'OR', temp: 'OR(, )', desc: '逻辑或' }
]

// === 表达式 Tokenizer ===
// token 种类：
//  - variable    [[xxx]]
//  - number      123 / 1.5
//  - func        ABS / CEIL ...（必须紧跟左括号）
//  - ident       其他标识符（变量 code 形式，如 balance）
//  - lparen      (
//  - rparen      )
//  - comma       ,
//  - binop       双目运算符 + - * / && || == != >= <= > <
//  - unop        ! 一元前缀
//  - unknown     非法字符
type TokenType = 'variable' | 'number' | 'func' | 'ident' | 'lparen' | 'rparen' | 'comma' | 'binop' | 'unop' | 'unknown'
interface Token {
  type: TokenType
  value: string
  pos: number
}

const FUNC_NAMES = new Set(defaultFuncList.map((f) => f.code))

function tokenize(expr: string): { tokens: Token[]; error?: string } {
  const tokens: Token[] = []
  let i = 0
  const len = expr.length
  while (i < len) {
    const ch: string = expr.charAt(i)
    // 空白
    if (/\s/.test(ch)) {
      i++
      continue
    }
    // 变量 [[xxx]]
    if (ch === '[' && expr.charAt(i + 1) === '[') {
      const end = expr.indexOf(']]', i + 2)
      if (end === -1) return { tokens, error: `变量未闭合：位置 ${i}` }
      tokens.push({ type: 'variable', value: expr.slice(i, end + 2), pos: i })
      i = end + 2
      continue
    }
    // 数字
    if (/[0-9]/.test(ch)) {
      let j = i
      let dotSeen = false
      while (j < len) {
        const cj = expr.charAt(j)
        if (/[0-9]/.test(cj) || (cj === '.' && !dotSeen)) {
          if (cj === '.') dotSeen = true
          j++
        } else break
      }
      tokens.push({ type: 'number', value: expr.slice(i, j), pos: i })
      i = j
      continue
    }
    // 标识符 / 函数名
    if (/[a-zA-Z_]/.test(ch)) {
      let j = i
      while (j < len && /[a-zA-Z0-9_]/.test(expr.charAt(j))) j++
      const word = expr.slice(i, j)
      // 跳过空白后看是否是 (
      let k = j
      while (k < len && /\s/.test(expr.charAt(k))) k++
      if (FUNC_NAMES.has(word) && expr.charAt(k) === '(') {
        tokens.push({ type: 'func', value: word, pos: i })
      } else {
        tokens.push({ type: 'ident', value: word, pos: i })
      }
      i = j
      continue
    }
    // 多字符运算符
    const two = expr.slice(i, i + 2)
    if (['==', '!=', '>=', '<=', '&&', '||'].includes(two)) {
      tokens.push({ type: 'binop', value: two, pos: i })
      i += 2
      continue
    }
    // 单字符
    if (ch === '(') {
      tokens.push({ type: 'lparen', value: ch, pos: i })
      i++
      continue
    }
    if (ch === ')') {
      tokens.push({ type: 'rparen', value: ch, pos: i })
      i++
      continue
    }
    if (ch === ',') {
      tokens.push({ type: 'comma', value: ch, pos: i })
      i++
      continue
    }
    if (ch === '!') {
      tokens.push({ type: 'unop', value: ch, pos: i })
      i++
      continue
    }
    if ('+-*/<>'.indexOf(ch) >= 0) {
      tokens.push({ type: 'binop', value: ch, pos: i })
      i++
      continue
    }
    return { tokens, error: `非法字符 "${ch}"（位置 ${i}）` }
  }
  return { tokens }
}

// === 表达式语法校验（状态机） ===
// 操作数（操作数后期望运算符）：variable / number / ident / 函数调用 / 括号子表达式
export function validateSyntax(expr: string): { valid: boolean; message: string } {
  if (!expr || !expr.trim()) {
    return { valid: true, message: '语法合法' }
  }

  const { tokens, error } = tokenize(expr)
  if (error) return { valid: false, message: error }
  if (!tokens.length) return { valid: true, message: '语法合法' }

  // 括号栈，元素表示当前层级类型：
  //  - 'expr'    普通括号子表达式 (...)
  //  - 'call'    函数调用括号 fn(...) —— 内部允许 ","
  //  - 'arg'     函数调用的一个参数（用于判断空参）
  const ctxStack: Array<'expr' | 'call'> = []
  // 期望状态：true=期望操作数，false=期望运算符（或参数分隔/右括号）
  let expectOperand = true
  // 记录每个 call 层级里：当前参数是否已有任何 token（用于判定空参 / 空调用）
  const callArgFilled: boolean[] = []

  for (let idx = 0; idx < tokens.length; idx++) {
    const t = tokens[idx]!
    if (expectOperand) {
      switch (t.type) {
        case 'variable':
        case 'number':
        case 'ident':
          expectOperand = false
          if (callArgFilled.length) callArgFilled[callArgFilled.length - 1] = true
          break
        case 'unop': // ! 仍期望操作数
          if (callArgFilled.length) callArgFilled[callArgFilled.length - 1] = true
          break
        case 'binop':
          // 允许一元 + / -
          if (t.value === '+' || t.value === '-') {
            if (callArgFilled.length) callArgFilled[callArgFilled.length - 1] = true
            break
          }
          return { valid: false, message: `运算符 "${t.value}" 位置非法（位置 ${t.pos}）` }
        case 'lparen':
          ctxStack.push('expr')
          if (callArgFilled.length) callArgFilled[callArgFilled.length - 1] = true
          // 仍期望操作数（括号内必须有内容）
          break
        case 'func': {
          // 函数名后必须紧跟 (
          const next = tokens[idx + 1]
          if (!next || next.type !== 'lparen') {
            return { valid: false, message: `函数 ${t.value} 后缺少 "("（位置 ${t.pos}）` }
          }
          ctxStack.push('call')
          callArgFilled.push(false)
          idx++ // 消耗 '('
          // 函数调用括号内仍期望操作数
          if (callArgFilled.length > 1) {
            // 标记外层参数已被填充
            callArgFilled[callArgFilled.length - 2] = true
          }
          break
        }
        case 'rparen': {
          // 期望操作数却遇到 ) —— 只有"空函数调用 fn()"才允许
          const top = ctxStack[ctxStack.length - 1]
          if (top === 'call') {
            // 这里视为函数缺参 → 非法
            return { valid: false, message: `函数调用缺少参数（位置 ${t.pos}）` }
          }
          return { valid: false, message: `括号 ")" 位置非法（位置 ${t.pos}）` }
        }
        case 'comma':
          return { valid: false, message: `"," 位置非法（位置 ${t.pos}）` }
        default:
          return { valid: false, message: `非法 token "${t.value}"（位置 ${t.pos}）` }
      }
    } else {
      // 期望运算符 / ) / ,
      switch (t.type) {
        case 'binop':
          expectOperand = true
          break
        case 'rparen': {
          if (!ctxStack.length) return { valid: false, message: `多余的 ")"（位置 ${t.pos}）` }
          const top = ctxStack.pop()
          if (top === 'call') {
            // 校验最后一个参数已填
            const filled = callArgFilled.pop()
            if (!filled) return { valid: false, message: `函数参数为空（位置 ${t.pos}）` }
          }
          // ) 之后期望运算符
          break
        }
        case 'comma': {
          if (!ctxStack.length || ctxStack[ctxStack.length - 1] !== 'call') {
            return { valid: false, message: `"," 只能用于函数参数（位置 ${t.pos}）` }
          }
          const filled = callArgFilled[callArgFilled.length - 1]
          if (!filled) return { valid: false, message: `函数参数为空（位置 ${t.pos}）` }
          callArgFilled[callArgFilled.length - 1] = false
          expectOperand = true
          break
        }
        // 操作数 / 函数 / 左括号紧贴在另一个操作数后 —— 缺少运算符
        case 'variable':
        case 'number':
        case 'ident':
        case 'func':
        case 'lparen':
        case 'unop':
          return { valid: false, message: `"${t.value}" 前缺少运算符（位置 ${t.pos}）` }
        default:
          return { valid: false, message: `非法 token "${t.value}"（位置 ${t.pos}）` }
      }
    }
  }

  // 结束态
  if (expectOperand) return { valid: false, message: '表达式不完整' }
  if (ctxStack.length) return { valid: false, message: '括号未闭合' }
  return { valid: true, message: '语法合法' }
}

// 简易格式化：在运算符两侧补空格
export function formatExpression(expr: string): string {
  if (!expr) return ''
  return expr
    .replace(/\s+/g, ' ')
    .replace(/\s*([+\-*/])\s*/g, ' $1 ')
    .replace(/\s*(==|!=|>=|<=|>|<)\s*/g, ' $1 ')
    .replace(/\s*(&&|\|\|)\s*/g, ' $1 ')
    .replace(/\s*,\s*/g, ', ')
    .replace(/\(\s+/g, '(')
    .replace(/\s+\)/g, ')')
    .trim()
}

// 推断输出类型（极简实现）
export function inferOutputType(expr: string, variables: VariableItem[]): string {
  if (!expr || !expr.trim()) return 'Unknown'
  // 比较 / 逻辑运算符 → Boolean
  if (/(==|!=|>=|<=|>|<|&&|\|\||!)/.test(expr)) return 'Boolean'
  // 匹配到字符串变量 → String
  const usedVars = variables.filter((v) => new RegExp(`\\b${v.code}\\b`).test(expr) || expr.includes(`[[${v.label}]]`))
  if (usedVars.some((v) => v.type === 'String')) return 'String'
  if (usedVars.some((v) => v.type === 'DateTime')) return 'DateTime'
  if (usedVars.some((v) => v.type === 'Decimal')) return 'Decimal'
  if (usedVars.some((v) => v.type === 'Integer')) return 'Integer'
  if (usedVars.some((v) => v.type === 'Long')) return 'Long'
  if (usedVars.some((v) => v.type === 'Float')) return 'Float'
  if (usedVars.some((v) => v.type === 'Double')) return 'Double'
  if (usedVars.length && usedVars.every((v) => v.type === 'Number')) return 'Number'
  // 含数字
  if (/\d/.test(expr)) return 'Number'
  return 'Unknown'
}

// === code <-> 显示文本 互相转换 ===
// 编辑器内显示形式：[[变量中文名]]
// 实际存储形式：变量 code

// 转义正则特殊字符
function escapeRegExp(str: string): string {
  return str.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')
}

// 把存储的 code 转成编辑器显示文本（code -> [[label]]）
export function codeToDisplay(expr: string, variables: VariableItem[]): string {
  if (!expr) return ''
  let result = expr
  // 按 code 长度从长到短替换，避免 "balance" 部分匹配 "balanceX"
  const sorted = [...variables].sort((a, b) => b.code.length - a.code.length)
  for (const v of sorted) {
    const re = new RegExp(`\\b${escapeRegExp(v.code)}\\b`, 'g')
    result = result.replace(re, `[[${v.label}]]`)
  }
  return result
}

// 把显示文本转成存储 code（[[label]] -> code）
export function displayToCode(expr: string, variables: VariableItem[]): string {
  if (!expr) return ''
  let result = expr
  // 先处理较长的 label，避免重名前缀
  const sorted = [...variables].sort((a, b) => b.label.length - a.label.length)
  for (const v of sorted) {
    const re = new RegExp(`\\[\\[${escapeRegExp(v.label)}\\]\\]`, 'g')
    result = result.replace(re, v.code)
  }
  return result
}

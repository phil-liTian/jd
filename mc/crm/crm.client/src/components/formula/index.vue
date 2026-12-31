<template>
  <div class="integral2-wrap">
    <!-- 主体：左侧 + 右侧 -->
    <div class="body">
      <!-- 左侧 -->
      <div class="left">
        <div class="left-tabs">
          <div class="ltab" :class="{ active: leftTab === 'var' }" @click="leftTab = 'var'">变量</div>
          <!-- <div class="ltab" :class="{ active: leftTab === 'func' }" @click="leftTab = 'func'">函数</div> -->
        </div>

        <!-- 变量列表 -->
        <div class="left-content" v-show="leftTab === 'var'">
          <div class="var-group" v-for="group in variableGroups" :key="group.title">
            <div v-show="group.list.length" class="group-tit" @click="group.expand = !group.expand">
              <span>{{ group.title }}</span>
              <el-icon>
                <arrow-down v-if="group.expand" />
                <arrow-up v-if="!group.expand" />
              </el-icon>
            </div>
            <div class="group-list" v-show="group.expand">
              <div class="var-item" v-for="item in group.list" :key="item.code" @click="insertVariable(item)">
                <span class="var-label">{{ item.label }}</span>
                <span class="var-code">{{ item.fieldCode }}</span>
                <span class="var-type" :class="'type-' + item.type.toLowerCase()">{{ item.type }}</span>
              </div>
            </div>
          </div>
        </div>

        <!-- 函数列表 -->
        <div class="left-content" v-show="leftTab === 'func'">
          <div class="func-item" v-for="fn in funcList" :key="fn.code" @click="insertFunction(fn)">
            <span class="fn-name">{{ fn.name }}</span>
            <span class="fn-desc" v-if="fn.desc">{{ fn.desc }}</span>
          </div>
        </div>
      </div>

      <!-- 右侧 -->
      <div class="right">
        <!-- 顶部操作 -->
        <div class="right-toolbar">
          <button class="btn btn-default" @click="clearExpr">清空</button>
          <button class="btn btn-primary" @click="formatExpr">格式化</button>
        </div>

        <!-- 运算符提示 -->
        <div class="op-tip">
          <span class="label">支持的运算符：</span>
          <span class="op-group">
            <span class="op-name">算术</span>
            <span class="op-val arith">+ - * / ( )</span>
          </span>
          <!-- <span class="op-group">
            <span class="op-name">逻辑</span>
            <span class="op-val logic">&& || !</span>
          </span>
          <span class="op-group">
            <span class="op-name">比较</span>
            <span class="op-val compare">> < == != >= <=</span>
          </span> -->
        </div>

        <!-- 编辑区：CodeMirror -->
        <div class="editor-wrap">
          <Codemirror ref="cmRef" :value="displayValue" :options="cmOptions" border @ready="onCmReady" @focus="onCmFocus" @blur="onCmBlur" @change="onCmChange" />
        </div>

        <!-- 底部状态 -->
        <div class="footer">
          <div class="status" :class="{ error: !syntaxResult.valid }">
            <span class="dot">{{ syntaxResult.valid ? '✓' : '✕' }}</span>
            <span>{{ syntaxResult.message }}</span>
          </div>
          <div class="output">
            <span>输出类型：</span>
            <span class="output-type" :class="{ error: !syntaxResult.valid }">{{ syntaxResult.valid ? outputType : 'Error' }}</span>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted, watch, nextTick } from 'vue'
import Codemirror from 'codemirror-editor-vue3'
import 'codemirror/mode/javascript/javascript.js'
import 'codemirror/theme/dracula.css'
import 'codemirror/addon/mode/simple.js'
import { getLocalesKey } from '@/i18n'
import CodeMirror from 'codemirror'
import { DATA_TYPES } from '@/scripts/staticData'
import { postClyMateGetMetricsParam } from '@/api/operation/account'
import { defaultFuncList, validateSyntax, formatExpression, inferOutputType, codeToDisplay, displayToCode, type VariableItem, type FuncItem } from './common'
import storGlobal from '@/stores'
const globalStore = storGlobal()
const subjectTriggerProperty = globalStore.subjectTriggerProperty

const props = defineProps<{
  modelValue?: string
  fieldsdata?: Array<{}> // 表字段数据
  triggerId?: any
}>()
const emit = defineEmits<{
  (e: 'update:modelValue', val: string): void
}>()

const mode = ref<'ratio' | 'func'>('func')
const leftTab = ref<'var' | 'func'>('var')

// 初始数据
const variableGroups = reactive([
  {
    title: '主体特征',
    expand: true,
    list: [
      // { label: '客户年龄', code: 'customerAge', type: 'Number' },
    ]
  },
  {
    title: '上下文特征',
    expand: true,
    list: []
  }
])
const funcList = reactive<FuncItem[]>(defaultFuncList)

variableGroups[0].list =
  props.fieldsdata
    ?.map((x) => {
      x.type = DATA_TYPES[x.fieldType]
      x.code = x.metaCode
      x.label = x.fieldName[getLocalesKey()]
      return x
    })
    .filter((x) => x.dataType == 1) || []

variableGroups[1].list =
  props.fieldsdata
    ?.map((x) => {
      x.type = DATA_TYPES[x.fieldType]
      x.code = x.metaCode
      x.label = x.fieldName[getLocalesKey()]
      x.subjectType = x.subjectType
      return x
    })
    .filter((x) => x.dataType == 2) || []

// 所有变量（扁平化）—— 给类型推断 / 转换使用
const flatVariables = computed<VariableItem[]>(() => variableGroups.flatMap((g) => g.list))

// 内部存储：始终是 code 形式
const expression = ref(props.modelValue || '')
// 编辑器内显示：[[变量名]] 形式
const displayValue = ref(codeToDisplay(expression.value, flatVariables.value))

// 注册一个简易高亮 mode：把 [[xxx]] 标记为 variable-2
if (!(CodeMirror as any).modes['integral-expr']) {
  CodeMirror.defineSimpleMode('integral-expr', {
    start: [
      { regex: /\[\[[^\]]+\]\]/, token: 'variable-2' },
      { regex: /\b(ABS|CEIL|FLOOR|ROUND|MAX|MIN|POW|LOG|IF|AND|OR)\b/, token: 'keyword' },
      { regex: /\b\d+(?:\.\d+)?\b/, token: 'number' },
      { regex: /==|!=|>=|<=|&&|\|\||[+\-*/<>!]/, token: 'operator' },
      { regex: /[a-zA-Z_][\w]*/, token: 'variable' }
    ]
  })
}

const cmOptions: any = {
  mode: 'integral-expr',
  theme: 'dracula',
  lineNumbers: false,
  smartIndent: true,
  indentUnit: 2,
  styleActiveLine: true,
  readOnly: false,
  cursorHeight: 1,
  matchBrackets: true,
  lineWrapping: true
}

const cmRef = ref<any>(null)
const isFocus = ref(false)

const onCmReady = (cm: any) => {
  // 让光标默认聚焦
  setTimeout(() => cm && cm.refresh && cm.refresh(), 0)
}
const onCmFocus = () => (isFocus.value = true)
const onCmBlur = () => (isFocus.value = false)

// 编辑器内容变化 -> 反向把 [[label]] 转回 code 存入 expression
const onCmChange = (val: string) => {
  displayValue.value = val
  expression.value = displayToCode(val, flatVariables.value)
  emit('update:modelValue', expression.value)
}

// 监听外部传入 modelValue 的变化（回显）
watch(
  () => props.modelValue,
  (val) => {
    if (val !== expression.value) {
      expression.value = val || ''
      const display = codeToDisplay(expression.value, flatVariables.value)
      displayValue.value = display
      const cm = cmRef.value?.cminstance
      if (cm && cm.getValue() !== display) {
        cm.setValue(display)
      }
    }
  }
)

// 语法 / 输出类型校验（基于显示值即可，因为括号、运算符相同）
const syntaxResult = computed(() => validateSyntax(displayValue.value))
const outputType = computed(() => inferOutputType(displayValue.value, flatVariables.value))

// 在光标位置插入文本，并设置插入后光标位置
const insertToCursor = (text: string, caretOffsetFromStart?: number) => {
  const cm = cmRef.value?.cminstance
  if (!cm) return
  const cursor = cm.getCursor()
  cm.replaceRange(text, cursor, cursor)
  cm.focus()
  nextTick(() => {
    const newCh = typeof caretOffsetFromStart === 'number' ? cursor.ch + caretOffsetFromStart : cursor.ch + text.length
    cm.setCursor({ line: cursor.line, ch: newCh })
  })
}

// 点击左侧变量：插入 [[label]]
const insertVariable = (v: VariableItem) => {
  insertToCursor(`[[${v.label}]]`)
  if (v.subjectType == 3) {
    updateParam(v.metaCode)
  }
}

// 点击左侧函数：插入模板，并将光标放到第一个 "(" 之后
const insertFunction = (fn: FuncItem) => {
  const idx = fn.temp.indexOf('(')
  const caret = idx >= 0 ? idx + 1 : fn.temp.length
  insertToCursor(fn.temp, caret)
}

const clearExpr = () => {
  const cm = cmRef.value?.cminstance
  if (cm) cm.setValue('')
  displayValue.value = ''
  expression.value = ''
  emit('update:modelValue', '')
  nextTick(() => cm?.focus())
}

const formatExpr = () => {
  const formatted = formatExpression(displayValue.value)
  displayValue.value = formatted
  const cm = cmRef.value?.cminstance
  if (cm) cm.setValue(formatted)
  expression.value = displayToCode(formatted, flatVariables.value)
  emit('update:modelValue', expression.value)
}

// 解析 displayValue 中实际使用到的变量（去重，保持出现顺序）
const getUsedVariables = (): VariableItem[] => {
  const text = displayValue.value || ''
  if (!text) return []
  const result: VariableItem[] = []
  const seen = new Set<string>()
  const re = /\[\[([^\]]+)\]\]/g
  let m: RegExpExecArray | null
  while ((m = re.exec(text)) !== null) {
    const label = m[1]
    if (!label || seen.has(label)) continue
    const v = flatVariables.value.find((x) => x.label === label)

    if (v) {
      seen.add(label)
      result.push(v)
    }
  }
  return result
}

const exportParam = () => {
  formatExpr()
  const usedVariables = getUsedVariables()
  const calcFields = usedVariables.map((x) => {
    let outputParam = {}
    if (x.subjectType == 3) {
      outputParam = {
        name: x.name,
        path: x.path,
        outputParam: x.outputParam,
        targets: x.targets.map((t) => {
          return {
            inputParam: t.inputParam,
            inputFqn: t.inputFqn,
            inputDataType: t.inputDataType
          }
        })
      }
    }
    return {
      fqn: x.metaCode,
      dataType: DATA_TYPES[x.fieldType],
      ...outputParam
    }
  })
  return {
    mode: mode.value,
    expression: expression.value, // 存储用 code
    display: displayValue.value, // 显示用 [[label]]
    valid: syntaxResult.value.valid,
    outputType: outputType.value,
    // 表达式中使用到的所有变量（去重，按出现顺序）
    calcFields,
    // 仅 code 列表，方便后端按需消费
    usedVariableCodes: usedVariables.map((v) => v.code)
  }
}

const init = () => {
  const usedVariables = getUsedVariables()

  usedVariables.forEach((x) => {
    if (x.subjectType == 3) {
      updateParam(x.metaCode)
    }
  })
}
const updateParam = async (metaCode) => {
  const findItem = flatVariables.value.find((x) => x.metaCode == metaCode)
  if (findItem && findItem.subjectType == 3 && !findItem.outputParam) {
    const getParam = await postClyMateGetMetricsParam({ interfaceId: findItem.metricsInterfaceId, progId: subjectTriggerProperty.progId, triggerId: props.triggerId })
    const { requestParams, responseParams, interfaceId } = getParam.data
    findItem.requestParams = findItem.requestParams || requestParams
    findItem.path = findItem.path || interfaceId
    findItem.name = findItem.name || interfaceId
    findItem.outputParam = findItem.outputParam || (responseParams[0] && responseParams[0].paramName)
    findItem.targets =
      findItem.targets ||
      findItem.requestParams.map((x) => {
        return {
          paramFQN: x.paramFQN, // 临时显示 提交参数时去掉
          inputParam: x.paramName,
          inputFqn: x.paramFQN,
          inputDataType: x.paramType ? (typeof x.paramType == 'string' ? x.paramType : DATA_TYPES[x.paramType]) : ''
        }
      })
  }
}

onMounted(() => {
  init()
})

defineExpose({ exportParam })
</script>

<style scoped lang="scss">
.integral2-wrap {
  background: #0f1623;
  color: #c8d0dd;
  margin: 20px 0;
  padding: 16px 20px;
  border-radius: 6px;
  min-height: 600px;
}
.header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16px;
  .title {
    display: flex;
    align-items: center;
    .bar {
      width: 3px;
      height: 16px;
      background: #2563eb;
      margin-right: 8px;
      border-radius: 2px;
    }
    h3 {
      margin: 0;
      font-size: 16px;
      color: #e6ecf5;
    }
  }
  .mode-tabs {
    display: flex;
    background: #1a2435;
    border-radius: 6px;
    padding: 3px;
    .tab {
      padding: 6px 14px;
      cursor: pointer;
      color: #8a96a8;
      border-radius: 4px;
      display: flex;
      align-items: center;
      font-size: 13px;
      .icon {
        margin-right: 6px;
        font-weight: bold;
      }
      &.active {
        background: #2563eb;
        color: #fff;
      }
    }
  }
}
.body {
  display: flex;
  border: 1px solid #1f2a3d;
  border-radius: 6px;
  overflow: hidden;
}
.left {
  width: 30%;
  min-width: 280px;
  background: #131b2a;
  border-right: 1px solid #1f2a3d;
  display: flex;
  flex-direction: column;
  .left-tabs {
    display: flex;
    border-bottom: 1px solid #1f2a3d;
    .ltab {
      flex: 1;
      text-align: center;
      padding: 10px 0;
      cursor: pointer;
      color: #8a96a8;
      border-bottom: 2px solid transparent;
      &.active {
        color: #fff;
        border-bottom-color: #2563eb;
      }
    }
  }
  .left-content {
    flex: 1;
    overflow-y: auto;
    padding: 8px 0;
    max-height: 600px;
  }
  .var-group {
    .group-tit {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 8px 14px;
      color: #8a96a8;
      cursor: pointer;
      font-size: 13px;
      .arrow {
        font-style: normal;
        transition: transform 0.2s;
        &.collapse {
          transform: rotate(180deg);
        }
      }
    }
  }
  .var-item {
    display: flex;
    align-items: center;
    padding: 7px 14px;
    cursor: pointer;
    font-size: 13px;
    &:hover {
      background: #1c2638;
    }
    .var-label {
      color: #d5dbe6;
      margin-right: 6px;
    }
    .var-code {
      color: #6b7686;
      font-family: monospace;
      flex: 1;
    }
    .var-type {
      font-size: 12px;
      color: #4ade80;
      &.type-number {
        color: #4ade80;
      }
      &.type-string {
        color: #4ade80;
      }
      &.type-datetime {
        color: #4ade80;
      }
      &.type-boolean {
        color: #4ade80;
      }
      &.type-double {
        color: #4ade80;
      }
    }
  }
  .func-item {
    padding: 8px 14px;
    cursor: pointer;
    display: flex;
    align-items: center;
    justify-content: space-between;
    font-size: 13px;
    &:hover {
      background: #1c2638;
    }
    .fn-name {
      color: #60a5fa;
      font-family: monospace;
    }
    .fn-desc {
      color: #6b7686;
      font-size: 12px;
    }
  }
}
.right {
  flex: 1;
  background: #131b2a;
  display: flex;
  flex-direction: column;
  position: relative;
  padding: 12px 16px;
  .right-toolbar {
    display: flex;
    justify-content: flex-end;
    margin-bottom: 10px;
    .btn {
      padding: 6px 14px;
      border-radius: 4px;
      border: 1px solid #2a3548;
      background: transparent;
      color: #d5dbe6;
      cursor: pointer;
      margin-left: 8px;
      font-size: 13px;
      &:hover {
        background: #1c2638;
      }
      &.btn-primary {
        background: #2563eb;
        border-color: #2563eb;
        color: #fff;
        &:hover {
          background: #1d4ed8;
        }
      }
    }
  }
  .op-tip {
    background: #182233;
    border: 1px solid #1f2a3d;
    border-radius: 4px;
    padding: 8px 12px;
    margin-bottom: 10px;
    font-size: 13px;
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    .label {
      color: #8a96a8;
      margin-right: 12px;
    }
    .op-group {
      margin-right: 18px;
      .op-name {
        color: #8a96a8;
        margin-right: 6px;
      }
      .op-val {
        font-family: monospace;
        &.arith {
          color: #fff;
        }
        &.logic {
          color: #facc15;
        }
        &.compare {
          color: #4ade80;
        }
      }
    }
  }
  .editor-wrap {
    flex: 1;
    min-height: 360px;
    border: 1px solid #1f2a3d;
    border-radius: 4px;
    overflow: hidden;
    :deep(.codemirror-container) {
      height: 360px !important;
    }
    :deep(.CodeMirror) {
      height: 100% !important;
      background: #0c1320;
      color: #e6ecf5;
      font-family: 'Consolas', 'Monaco', monospace;
      font-size: 14px;
      line-height: 1.6;
      .CodeMirror-sizer {
        margin-left: 10px !important;
      }
    }
    :deep(.CodeMirror-gutters) {
      background: #0c1320;
      border-right: none;
    }
    :deep(.CodeMirror-cursor) {
      border-left-color: #e6ecf5;
    }
    // 变量标记 [[xxx]] 高亮
    :deep(.cm-variable-2) {
      color: #60a5fa;
      background: rgba(37, 99, 235, 0.18);
      border-radius: 3px;
      padding: 0 3px;
    }
    :deep(.cm-keyword) {
      color: #f472b6;
    }
    :deep(.cm-number) {
      color: #fbbf24;
    }
    :deep(.cm-operator) {
      color: #4ade80;
    }
    :deep(.cm-variable) {
      color: #e6ecf5;
    }
  }
  .footer {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-top: 10px;
    background: #182233;
    border: 1px solid #1f2a3d;
    border-radius: 4px;
    padding: 8px 12px;
    .status {
      display: flex;
      align-items: center;
      color: #4ade80;
      font-size: 13px;
      .dot {
        display: inline-block;
        width: 16px;
        height: 16px;
        line-height: 16px;
        text-align: center;
        border-radius: 50%;
        background: #4ade80;
        color: #0c1320;
        margin-right: 6px;
        font-size: 12px;
        font-weight: bold;
      }
      &.error {
        color: #f87171;
        .dot {
          background: #f87171;
        }
      }
    }
    .output {
      font-size: 13px;
      color: #8a96a8;
      .output-type {
        margin-left: 8px;
        padding: 2px 10px;
        background: #0c1320;
        border: 1px solid #2a3548;
        border-radius: 3px;
        color: #60a5fa;
        font-family: monospace;
        &.error {
          color: #f87171;
          border: 1px solid #f87171;
          .dot {
            background: #f87171;
          }
        }
      }
    }
  }
}
</style>

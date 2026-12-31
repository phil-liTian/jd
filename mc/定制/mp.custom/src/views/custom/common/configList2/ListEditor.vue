<template>
  <div class="le" :class="`le--depth-${depthLevel}`">
    <div class="le-header">
      <div class="le-header-left">
        <i class="el-icon-files le-header-icon"></i>
        <span class="le-header-label">列表</span>
        <span class="le-depth-tag" v-if="depth > 1">L{{ depth }}</span>
        <span class="le-count">{{ rows.length }} 项</span>
      </div>
      <el-button
        type="primary"
        size="mini"
        icon="el-icon-plus"
        :disabled="!hasChildren"
        @click="addRow"
      >
        添加
      </el-button>
    </div>

    <vuedraggable
      v-if="rows.length > 0 && hasChildren"
      :list="rows"
      :handle="'.le-drag-handle'"
      :animation="180"
      :ghost-class="'le-ghost'"
      :drag-class="'le-drag'"
      class="le-body"
    >
      <div
        v-for="(row, ri) in rows"
        :key="row.id"
        class="le-card"
        :class="{ 'le-card--expanded': isExpanded(row), 'le-card--error': rowHasError(row) }"
      >
        <div class="le-card-bar"></div>
        <div class="le-card-main">
          <div class="le-card-header">
            <i class="el-icon-rank le-drag-handle" title="拖拽排序" aria-hidden="true"></i>
            <button
              type="button"
              class="le-card-toggle"
              @click="toggleExpand(row)"
              :aria-expanded="isExpanded(row) ? 'true' : 'false'"
              :aria-controls="bodyId(row)"
            >
              <span class="le-card-index">{{ ri + 1 }}</span>
              <span class="le-card-title" :title="cardTitle(row)" v-if="cardTitle(row)">{{ cardTitle(row) }}</span>
              <i class="le-toggle-icon" :class="isExpanded(row) ? 'el-icon-arrow-up' : 'el-icon-arrow-down'" aria-hidden="true"></i>
            </button>
            <el-button
              type="text"
              size="mini"
              class="le-delete-btn"
              aria-label="删除这一条"
              title="删除"
              @click.stop="removeRow(ri)"
            >
              <i class="el-icon-delete" aria-hidden="true"></i>
            </el-button>
          </div>
          <div class="le-card-body" v-show="isExpanded(row)" :id="bodyId(row)">
            <el-form-item
              v-for="(child, ci) in visibleChildren"
              :key="`le-field-${child.key || ci}-${row.id}`"
              :label="child.name"
              :required="!!child.required"
              :error="getFieldError(child.key, row.id)"
              label-width="88px"
              class="le-field"
            >
              <FormItemRenderer
                :item="child"
                :value="row"
                :is-init="isInit"
                mode="form"
                :item-prefix="itemPrefix"
                :richtext-in-dialog="richtextInDialog"
                :row-index="ri"
                :depth="depth"
                :field-errors="fieldErrors"
                :nested-err-key-prefix="`${errKeyPrefix}${item.key}.${row.id}.`"
              />
            </el-form-item>
          </div>
        </div>
      </div>
    </vuedraggable>

    <div v-else-if="!hasChildren" class="le-empty le-empty--warn">
      <i class="el-icon-warning-outline" aria-hidden="true"></i>
      <span>该列表暂无子项定义，请先在结构编辑中添加子项</span>
    </div>
    <div v-else class="le-empty">
      <i class="el-icon-folder-opened" aria-hidden="true"></i>
      <span>暂无数据</span>
      <el-button type="primary" size="mini" icon="el-icon-plus" @click="addRow">添加</el-button>
    </div>
  </div>
</template>

<script>
import vuedraggable from 'vuedraggable'
import FormItemRenderer from './FormItemRenderer.vue'
import { initRowData, nextId } from './utils.js'

const MAX_DEPTH = 6

export default {
  name: 'ListEditor',
  components: {
    vuedraggable,
    FormItemRenderer
  },
  props: {
    item: {
      type: Object,
      required: true
    },
    value: {
      type: Object,
      required: true,
      default() {
        return {}
      }
    },
    isInit: {
      type: Boolean,
      default: false
    },
    itemPrefix: {
      type: String,
      default: ''
    },
    richtextInDialog: {
      type: Boolean,
      default: false
    },
    depth: {
      type: Number,
      default: 1
    },
    fieldErrors: {
      type: Object,
      default: null
    },
    errKeyPrefix: {
      type: String,
      default: ''
    }
  },
  data() {
    return {
      // 手风琴：同一时间只展开一张卡片
      expandedId: null
    }
  },
  computed: {
    depthLevel() {
      return Math.min(this.depth || 1, MAX_DEPTH)
    },
    hasChildren() {
      return !!(this.item.children && this.item.children.length)
    },
    // 填值界面：跳过被标记为隐藏（hidden）的子项，行内不渲染、不参与校验
    visibleChildren() {
      return (this.item && this.item.children || []).filter(it => !it.hidden)
    },
    rows() {
      const data = this.value[this.item.key]
      return Array.isArray(data) ? data : []
    }
  },
  created() {
    if (!Array.isArray(this.value[this.item.key])) {
      this.$set(this.value, this.item.key, [])
    }
  },
  watch: {
    // 校验出错时自动展开第一条出错行，便于定位
    fieldErrors: {
      handler(errs) {
        if (!errs || !Object.keys(errs).length) return
        const firstErrRow = this.rows.find(r => this.rowHasError(r))
        if (firstErrRow) {
          this.expandedId = firstErrRow.id
        }
      },
      deep: true
    }
  },
  methods: {
    isExpanded(row) {
      return this.expandedId === row.id
    },
    // 该行是否存在未通过的字段（含后代），用于高亮出错卡片
    rowHasError(row) {
      if (!this.fieldErrors || !row) return false
      const prefix = `${this.errKeyPrefix}${this.item.key}.${row.id}.`
      return Object.keys(this.fieldErrors).some(k => k.indexOf(prefix) === 0)
    },
    // 卡片头按钮 aria-controls 指向卡片体 id
    bodyId(row) {
      return `le-body-${this._uid}-${row.id}`
    },
    // 取字段内联错误：直接错误优先；list 子项无直接错误时汇总后代错误数
    getFieldError(childKey, rowId) {
      if (!this.fieldErrors) return ''
      const base = `${this.errKeyPrefix}${this.item.key}.${rowId}.${childKey}`
      const direct = this.fieldErrors[base]
      if (direct) return direct.message
      const child = (this.item.children || []).find(c => c.key === childKey)
      if (child && child.type === 'list') {
        const prefix = base + '.'
        const n = Object.keys(this.fieldErrors).filter(k => k.indexOf(prefix) === 0).length
        if (n > 0) return `子列表内有 ${n} 项未通过`
      }
      return ''
    },
    // 手风琴：展开当前则收起，否则展开它并收起其他
    toggleExpand(row) {
      this.expandedId = this.expandedId === row.id ? null : row.id
    },
    cardTitle(row) {
      if (!this.hasChildren) return ''
      // 仅取纯字符串值的字段作标题；link 值为对象、image 为路径、richtext 为 HTML，均不合适
      const candidates = ['input', 'select', 'radio-group', 'color', 'datetime']
      const firstText = this.item.children.find(c => candidates.indexOf(c.type) !== -1)
      if (firstText && row[firstText.key] != null && row[firstText.key] !== '') {
        let val = row[firstText.key]
        if (typeof val === 'object') {
          val = val.name || val.text || val.label || val.title || val.url || ''
        }
        const str = String(val || '')
        if (!str) return ''
        return str.length > 24 ? str.slice(0, 24) + '…' : str
      }
      return ''
    },
    addRow() {
      if (!this.hasChildren) {
        this.$message.warning('请先在结构编辑中为该列表添加子项')
        return
      }
      if (!Array.isArray(this.value[this.item.key])) {
        this.$set(this.value, this.item.key, [])
      }
      const newRow = { id: nextId(this.value[this.item.key]) }
      initRowData(this.item.children, newRow)
      this.value[this.item.key].push(newRow)
      // 新增行直接展开，便于立即填写
      this.expandedId = newRow.id
    },
    removeRow(index) {
      if (!Array.isArray(this.value[this.item.key])) return
      this.$confirm('确定要删除这一条吗？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        const removed = this.value[this.item.key].splice(index, 1)[0]
        if (removed && this.expandedId === removed.id) {
          this.expandedId = null
        }
        this.$message.success('删除成功')
      }).catch(() => {})
    }
  }
}
</script>

<style scoped>
.le {
  width: 100%;
  max-width: 980px;
  border: 1px solid var(--cl-accent-border, #c6e2ff);
  border-radius: var(--cl-radius-md, 6px);
  background: var(--cl-bg, #fff);
  overflow: hidden;
}

/* 有色头面板：与普通字段拉开区分度 */
.le-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0px 16px;
  background: var(--cl-accent-soft, #ecf5ff);
  border-bottom: 1px solid var(--cl-accent-border, #c6e2ff);
  height: 36px;
}
.le--depth-2 .le-header {
  background: var(--cl-depth-2-bg, #f7fbf3);
  border-bottom-color: var(--cl-depth-2-border, #d9ecb4);
}
.le--depth-3 .le-header {
  background: var(--cl-depth-3-bg, #fdf8f0);
  border-bottom-color: var(--cl-depth-3-border, #f3d9a8);
}

.le-header-left {
  display: flex;
  align-items: center;
  gap: 8px;
}

.le-header-icon {
  color: var(--cl-accent, #409eff);
  font-size: 15px;
}
.le--depth-2 .le-header-icon { color: var(--cl-depth-2-accent, #67c23a); }
.le--depth-3 .le-header-icon { color: var(--cl-depth-3-accent, #e6a23c); }

.le-header-label {
  font-size: 13px;
  font-weight: 600;
  color: var(--cl-accent, #409eff);
  letter-spacing: 0.5px;
}
.le--depth-2 .le-header-label { color: var(--cl-depth-2-accent, #67c23a); }
.le--depth-3 .le-header-label { color: var(--cl-depth-3-accent, #e6a23c); }

.le-depth-tag {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  min-width: 26px;
  height: 20px;
  padding: 0 7px;
  font-size: 12px;
  font-weight: 600;
  color: #fff;
  background: var(--cl-accent, #409eff);
  border-radius: 10px;
  line-height: 1;
}

.le-count {
  font-size: 12px;
  color: var(--cl-text-secondary, #909399);
}

.le-body {
  display: flex;
  flex-direction: column;
  gap: 10px;
  padding: 12px;
  background: #fbfcfd;
}

/* 卡片：左侧色条 + 主体，层级递进配色 */
.le-card {
  display: flex;
  border: 1px solid var(--cl-border-soft, #ebeef5);
  border-radius: var(--cl-radius-md, 6px);
  background: var(--cl-bg, #fff);
  overflow: hidden;
  transition: box-shadow 0.2s, border-color 0.2s;
}
.le-card:hover {
  border-color: var(--cl-accent-border, #c6e2ff);
  box-shadow: var(--cl-shadow-sm, 0 1px 3px rgba(0,0,0,0.06));
}
/* 出错卡片高亮 */
.le-card--error {
  border-color: var(--cl-danger, #f56c6c);
}
.le-card--error .le-card-bar {
  background: var(--cl-danger, #f56c6c);
}

.le-card-bar {
  width: 4px;
  flex-shrink: 0;
  background: var(--cl-depth-1-accent, #409eff);
}
.le--depth-2 .le-card-bar { background: var(--cl-depth-2-accent, #67c23a); }
.le--depth-3 .le-card-bar { background: var(--cl-depth-3-accent, #e6a23c); }

.le-card-main {
  flex: 1;
  min-width: 0;
}

.le-card-header {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 8px 12px;
  user-select: none;
  border-bottom: 1px solid transparent;
  transition: background 0.15s;
}
.le-card--expanded .le-card-header {
  border-bottom-color: var(--cl-border-soft, #ebeef5);
}
.le-card-header:hover {
  background: var(--cl-bg-hover, #f5f7fa);
}

.le-drag-handle {
  cursor: move;
  color: var(--cl-text-placeholder, #c0c4cc);
  font-size: 15px;
  transition: color 0.2s;
  flex-shrink: 0;
}
.le-drag-handle:hover {
  color: var(--cl-accent, #409eff);
}

/* 卡片头切换按钮：原生 button 语义，键盘可达 */
.le-card-toggle {
  flex: 1;
  min-width: 0;
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 0;
  border: none;
  background: transparent;
  cursor: pointer;
  color: inherit;
  font: inherit;
  text-align: left;
}
.le-card-toggle:focus-visible {
  outline: 2px solid var(--cl-accent, #409eff);
  outline-offset: 2px;
  border-radius: var(--cl-radius-sm, 4px);
}
.le-toggle-icon {
  margin-left: auto;
  color: var(--cl-text-placeholder, #c0c4cc);
  font-size: 13px;
  flex-shrink: 0;
}

.le-card-index {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  min-width: 20px;
  height: 20px;
  padding: 0 5px;
  font-size: 12px;
  font-weight: 600;
  color: var(--cl-text-secondary, #909399);
  background: var(--cl-bg-hover, #f5f7fa);
  border-radius: 10px;
  line-height: 1;
  flex-shrink: 0;
}

.le-card-title {
  font-size: 13px;
  font-weight: 500;
  color: var(--cl-text, #303133);
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.le-delete-btn {
  color: var(--cl-danger, #f56c6c);
  padding: 4px 6px;
  flex-shrink: 0;
}
.le-delete-btn:hover {
  color: var(--cl-danger, #f56c6c);
  background: var(--cl-danger-soft, #fef0f0);
}
.le-delete-btn:focus-visible {
  outline: 2px solid var(--cl-danger, #f56c6c);
  outline-offset: 2px;
  border-radius: var(--cl-radius-sm, 4px);
}

.le-card-body {
  padding: 14px 16px 4px 16px;
}

/* 字段：el-form-item，内容区限宽避免控件过宽 */
.le-field {
  margin-bottom: 18px;
}
.le-field ::v-deep .el-form-item__label {
  font-size: 13px;
  color: var(--cl-text-regular, #606266);
}
.le-field ::v-deep .el-form-item__content {
  max-width: 680px;
}
.le-field ::v-deep .el-form-item__error {
  position: static;
  padding-top: 4px;
}

.le-empty {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 6px;
  padding: 24px 12px;
  color: var(--cl-text-secondary, #909399);
  font-size: 13px;
  background: var(--cl-bg-hover, #f5f7fa);
  border-radius: var(--cl-radius-sm, 4px);
}
.le-empty--warn {
  color: var(--cl-warning, #e6a23c);
  background: var(--cl-depth-3-bg, #fdf8f0);
}

/* 拖拽视觉 */
.le-ghost {
  opacity: 0.5;
  background: var(--cl-accent-soft, #ecf5ff) !important;
}
.le-drag {
  box-shadow: var(--cl-shadow-md, 0 2px 8px rgba(0,0,0,0.08)) !important;
}

/* 尊重用户动效偏好：关闭非必要过渡与拖拽动画 */
@media (prefers-reduced-motion: reduce) {
  .le-card-header,
  .le-drag-handle,
  .le-card-toggle,
  .le-delete-btn {
    transition: none !important;
  }
}
</style>

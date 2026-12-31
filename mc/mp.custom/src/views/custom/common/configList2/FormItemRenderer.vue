<template>
  <div>
    <!-- 文本输入 -->
    <div v-if="item.type === 'input'" class="input-with-link">
      <el-input 
        v-model="value[item.key]" 
        :placeholder="`请输入${item.name}`" 
        :size="size"
        clearable 
        class="main-input">
      </el-input>
      <link-selector
        v-if="item.supportLink"
        v-model="value[`${item.key}Link`]"
        :size="size"
        :placeholder="'请选择链接'"
        :is-init="isInit"
        @change="handleLinkChange"
      />
    </div>

    <!-- 图片上传 -->
    <div v-else-if="item.type === 'image'" class="image-upload-with-link">
      <div class="image-upload-section">
        <custom-upload
          :key="`image-${item.id || ''}-${item.key}-${Math.random().toString(36).substr(2, 9)}`"
          :Iconfontsize="imageSize"
          :check="!!item.imageCheck"
          :ShowSty="imageStyle"
          :fKey="item.key"
          :width="imageCheckDims.width"
          :height="imageCheckDims.height"
          tipwidth="100%"
          v-model="value"
          :size="size"
          @change="imageChange"
        />
        <link-selector
          v-if="item.supportLink"
          v-model="value[`${item.key}Link`]"
          :size="'small'"
          :placeholder="'请选择链接'"
          :is-init="isInit"
          @change="handleLinkChange"
        />
      </div>
    </div>

    <!-- 富文本编辑 -->
    <div v-else-if="item.type === 'richtext'">
      <!-- 弹窗模式 -->
      <template v-if="richtextInDialog">
        <el-button
          :size="size"
          @click="showRichtextDialog"
          :type="value[item.key] ? 'text' : 'primary'"
          plain
        >
          {{ getRichtextDisplayText(item.key) }}
        </el-button>
        
        <!-- 富文本编辑弹窗 -->
        <el-dialog
          :title="`编辑${item.name}`"
          :visible.sync="richtextDialogVisible"
          width="80%"
          :close-on-click-modal="false"
        >
          <quill-editor
            v-if="richtextDialogVisible"
            :id="`richtext_${item.key}`"
            :ref="`richtext_${item.key}`"
            v-model="tempRichtextValue"
            class="myQuillEditor"
            :height="400"
          ></quill-editor>
          <div slot="footer" class="dialog-footer">
            <el-button @click="cancelRichtextEdit">取消</el-button>
            <el-button type="primary" @click="confirmRichtextEdit">确定</el-button>
          </div>
        </el-dialog>
      </template>
      
      <!-- 直接显示模式 -->
      <quill-editor
        v-else
        :id="`richtext_${item.key}`"
        :ref="`richtext_${item.key}`"
        v-model="value[item.key]"
        class="myQuillEditor wd-1000"
        :height="220"
      ></quill-editor>
    </div>

    <!-- 时间选择 -->
    <el-date-picker v-else-if="item.type === 'datetime'" v-model="value[item.key]" type="datetime"
      :placeholder="`请选择${item.name}`" format="yyyy-MM-dd HH:mm:ss" value-format="yyyy-MM-dd HH:mm:ss" :size="size"
      style="width: 100%" />

    <!-- 颜色选择 -->
    <div v-else-if="item.type === 'color'" class="color-picker-wrapper">
      <el-color-picker v-model="value[item.key]" :predefine="predefineColors" :size="size" />
      <el-input v-model="value[item.key]" :placeholder="`请选择${item.name}`" :size="size"
        style="margin-left: 5px; flex: 1" />
    </div>

    <!-- 下拉选择 -->
    <div v-else-if="item.type === 'select'" class="select-with-preview">
      <el-select 
        v-model="value[item.key]" 
        :placeholder="`请选择${item.name}`" 
        :size="size"
        clearable
        style="width: 100%"
      >
        <el-option
          v-for="option in item.options"
          :key="option.value"
          :label="option.name"
          :value="option.value"
        />
      </el-select>
      <!-- 选中项预览 -->
      <option-preview
        v-if="selectedOption"
        :preview-type="selectedOption.previewType"
        :preview-content="selectedOption.previewContent"
        class="selected-preview"
      />
    </div>

    <!-- 单选按钮组 -->
    <div v-else-if="item.type === 'radio-group'" class="radio-with-preview">
      <el-radio-group v-model="value[item.key]" :size="size">
        <el-radio
          v-for="option in item.options"
          :key="option.value"
          :label="option.value"
          class="radio-item"
        >
          {{ option.name }}
        </el-radio>
      </el-radio-group>
      <!-- 选中项预览 -->
      <option-preview
        v-if="selectedOption"
        :preview-type="selectedOption.previewType"
        :preview-content="selectedOption.previewContent"
        class="selected-preview"
      />
    </div>

    <!-- 链接选择 -->
    <div v-else-if="item.type === 'link'">
      <link-selector
        v-model="value[item.key]"
        :size="size"
        :placeholder="`请选择${item.name}`"
        :is-init="isInit"
        @change="handleLinkChange"
      />
    </div>

    <!-- 分类选择（文章/活动/优惠/团购/积分换礼） -->
    <div v-else-if="isCategoryType" class="category-selector">
      <el-cascader
        :key="cascaderKey"
        :value="categoryCascaderValue"
        :placeholder="`请选择${item.name}`"
        :size="size"
        :options="isArticleCategory ? undefined : categoryList"
        :props="cascaderProps"
        :loading="categoryLoading"
        clearable
        filterable
        :collapse-tags="isCategoryMultiple"
        style="width: 100%"
        @visible-change="onCategoryDropdown"
        @change="onCategoryChange"
      />
    </div>

    <!-- 列表类型：单元格内永远走「按钮 + 弹窗」，弹窗内是卡片式 ListEditor -->
    <div v-else-if="item.type === 'list'" class="fir-list">
      <el-button
        size="small"
        type="primary"
        plain
        @click="listDialogVisible = true"
      >
        <i class="el-icon-files" aria-hidden="true"></i>
        {{ listHasData ? `管理子列表（${listRows.length} 项）` : '配置子列表' }}
      </el-button>
      <el-dialog
        :title="`管理子列表 - ${item.name || '未命名'}`"
        :visible.sync="listDialogVisible"
        width="80%"
        :append-to-body="true"
        :close-on-click-modal="false"
        custom-class="cl2 fir-list-dialog"
      >
        <list-editor
          :item="item"
          :value="value"
          :is-init="isInit"
          :item-prefix="itemPrefix"
          :richtext-in-dialog="richtextInDialog"
          :depth="depth + 1"
          :field-errors="fieldErrors"
          :err-key-prefix="nestedErrKeyPrefix"
        />
        <div slot="footer" class="dialog-footer">
          <el-button type="primary" @click="listDialogVisible = false">完成</el-button>
        </div>
      </el-dialog>
    </div>

    <!-- 字段组合类型：内联渲染 children 子项字段（数据为单个对象） -->
    <div v-else-if="item.type === 'group'" class="fir-group">
      <div v-if="item.description" class="fir-group-desc">{{ item.description }}</div>
      <config-list-item
        :config-items="item.children"
        :form-data="groupFormData"
        :item-prefix="groupItemPrefix"
        :is-init="isInit"
        :field-errors="fieldErrors"
      />
    </div>

    <!-- 其他类型显示为文本 -->
    <span v-else>{{ value[item.key] }}</span>

    <!-- 配置项描述提示 -->
    <div v-if="item.description" class="form-item-desc">{{ item.description }}</div>
  </div>
</template>

<script>
import customSystem from '@/components/custom-system'
import customUpload from '@/components/customUpload'
import QuillEditor from '@/components/QuillEditor'
import OptionPreview from '@/components/OptionPreview'
import LinkSelector from './LinkSelector'
import { formatImgUrl } from '@/utils'
import { CONFIG_ITEM_TYPE } from './constants'
import { getGiftCategoryPageList, getTuanCategorys, getArticleCategoryList, getPromotionCategoryTree } from '@/api/common'
import console from 'console'
export default {
  name: 'FormItemRenderer',
  components: {
    customSystem,
    customUpload,
    QuillEditor,
    OptionPreview,
    LinkSelector,
    // 异步导入打破与 ListEditor 的循环依赖
    ListEditor: () => import('./ListEditor.vue'),
    // 异步导入打破与 ConfigListItem 的循环依赖
    ConfigListItem: () => import('./ConfigListItem.vue')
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
    size: {
      type: String,
      default: 'large'
    },
    mode: {
      type: String,
      default: 'form', // 'form' 或 'table'
      validator: value => ['form', 'table'].includes(value)
    },
    itemPrefix: {
      type: String,
      default: ''
    },
    rowIndex: {
      type: Number,
      default: 0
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
    nestedErrKeyPrefix: {
      type: String,
      default: ''
    }
  },
  data() {
    return {
      richtextDialogVisible: false,
      tempRichtextValue: '',
      listDialogVisible: false,
      categoryList: [],
      categoryLoading: false,
      // 文章分类懒加载：cascader 变更 key 以在回显数据就绪后重建
      cascaderKey: 0,
      predefineColors: [
        '#ff4500',
        '#ff8c00',
        '#ffd700',
        '#90ee90',
        '#00ced1',
        '#1e90ff',
        '#c71585',
        '#ff1493',
        '#000000',
        '#ffffff'
      ]
    }
  },
  computed: {
    imageSize() {
      return this.mode === 'table' ? 40 : 60
    },
    imageStyle() {
      return this.mode === 'table'
        ? { width: 80, height: 80 }
        : { width: 120, height: 120 }
    },
    textareaRows() {
      return this.mode === 'table' ? 2 : 4
    },
    // 获取当前选中的选项
    selectedOption() {
      if (!this.value[this.item.key] || !this.item.options) return null
      return this.item.options.find(opt => opt.value === this.value[this.item.key]) || null
    },
    // list 类型：当前列表数组
    listRows() {
      const data = this.value[this.item.key]
      return Array.isArray(data) ? data : []
    },
    listHasData() {
      return this.listRows.length > 0
    },
    // 图片限制参数：未配置时为 0（custom-upload 据此跳过校验）
    imageCheckDims() {
      const c = this.item.imageCheck || {}
      return {
        width: Number(c.width) || 0,
        height: Number(c.height) || 0
      }
    },
    // 是否为分类选择类型
    isCategoryType() {

      return [
        CONFIG_ITEM_TYPE.CATEGORY_ARTICLE,
        CONFIG_ITEM_TYPE.CATEGORY_ACTIVITY,
        CONFIG_ITEM_TYPE.CATEGORY_Promotion,
        CONFIG_ITEM_TYPE.CATEGORY_TUAN,
        CONFIG_ITEM_TYPE.CATEGORY_GIFT
      ].includes(this.item.type)
    },
    // 是否为文章分类（走后端单层懒加载）
    isArticleCategory() {
      return this.item.type === CONFIG_ITEM_TYPE.CATEGORY_ARTICLE
    },
    // 是否为多选分类（item.multiple 开启时分类选择支持多选）
    isCategoryMultiple() {
      return this.item.multiple === true
    },
    // el-cascader props：文章分类用懒加载，其他类型用静态 children；多选时启用 multiple
    cascaderProps() {
      const base = { checkStrictly: true, emitPath: true, value: 'value', label: 'label', children: 'children' }
      if (this.isCategoryMultiple) {
        base.multiple = true
      }
      if (this.isArticleCategory) {
        return Object.assign({}, base, { lazy: true, lazyLoad: this.articleLazyLoad })
      }
      return base
    },
    // 将存储值转为 el-cascader 所需格式：
    //   单选："父id|子id" -> ['父id', '子id']
    //   多选：["父id|子id", ...] -> [['父id', '子id'], ...]
    categoryCascaderValue() {
      const v = this.value[this.item.key]
      if (this.isCategoryMultiple) {
        if (!Array.isArray(v)) return []
        return v
          .map(item => String(item).split('|').filter(Boolean))
          .filter(arr => arr.length > 0)
      }
      if (!v) return []
      return String(v).split('|').filter(Boolean)
    },
    // group 类型：子项数据对象（确保响应式）
    groupFormData() {
      const obj = this.value[this.item.key]
      if (obj && typeof obj === 'object' && !Array.isArray(obj)) {
        return obj
      }
      // 兜底：初始化为空对象
      this.$set(this.value, this.item.key, {})
      return this.value[this.item.key]
    },
    // group 类型：item-prefix 用于 field-errors 定位
    groupItemPrefix() {
      const base = this.nestedErrKeyPrefix || this.itemPrefix || ''
      return base ? `${base}.${this.item.key}` : this.item.key
    }
  },
  mounted() {
    // 初始化链接字段
    this.initLinkFields()
    // 文章分类走懒加载：el-cascader 会依据 :value 路径自动逐层触发 lazyLoad 完成回显，无需预加载
    // 其他分类类型且已有值时，提前加载分类列表以支持回显
    if (this.isCategoryType && !this.isArticleCategory) {
      const v = this.value[this.item.key]
      // 多选时空数组 [] 也算“无值”，无需预加载（下拉展开时按需加载）
      const hasValue = this.isCategoryMultiple
        ? Array.isArray(v) && v.length > 0
        : !!v
      if (hasValue) {
        this.loadCategoryList()
      }
    }
  },
  methods: {
    // 初始化链接字段
    initLinkFields() {
      if (this.isInit && this.item && this.item.supportLink) {
        const linkKey = `${this.item.key}Link`
        if (!this.value[linkKey]) {
          this.$set(this.value, linkKey, '')
        }
      }
    },

    async imageChange(value) {
      if (value) {
        try {
          // 获取图片的原始宽高
          const dimensions = await this.getImageDimensions(value)
          // 将宽高信息拼接到图片路径后面: path?width=xxx&.
          const imageWithPath = `${value}?width=${dimensions.width}&height=${dimensions.height}`
          this.$set(this.value, this.item.key, imageWithPath)
        } catch (error) {
          console.error('获取图片尺寸失败:', error)
          // 如果获取失败，只保存图片路径
          this.$set(this.value, this.item.key, value)
        }
      } else {
        this.$set(this.value, this.item.key, value)
      }
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', this.value)
    },

    // 获取图片尺寸
    getImageDimensions(imagePath) {
      return new Promise((resolve, reject) => {
        const img = new Image()
        img.onload = function() {
          resolve({
            width: this.naturalWidth,
            height: this.naturalHeight
          })
        }
        img.onerror = function() {
          reject(new Error('图片加载失败'))
        }
        // 解析图片路径，移除可能存在的宽高信息
        const path = imagePath.split('?')[0]
        // 使用 formatImgUrl 格式化图片URL以确保能正确加载
        const formattedUrl = formatImgUrl(path, 0, 0)
        img.src = formattedUrl
      })
    },
    
    // 显示富文本编辑弹窗
    showRichtextDialog() {
      this.tempRichtextValue = this.value[this.item.key] || ''
      this.richtextDialogVisible = true
    },
    
    // 获取富文本显示文本
    getRichtextDisplayText(key) {
      if (this.value[key]) {
        // 移除HTML标签，只显示纯文本预览
        const text = this.value[key].replace(/<[^>]*>/g, '')
        return text.length > 20 ? text.substring(0, 20) + '...' : text || '点击编辑富文本'
      }
      return '点击编辑富文本'
    },
    
    // 取消富文本编辑
    cancelRichtextEdit() {
      this.richtextDialogVisible = false
      this.tempRichtextValue = ''
    },
    
    // 确认富文本编辑
    confirmRichtextEdit() {
      this.$set(this.value, this.item.key, this.tempRichtextValue)
      this.$emit('change', this.value)
      this.richtextDialogVisible = false
      this.tempRichtextValue = ''
    },

    // 处理图片加载错误
    handleImageError(event) {
      event.target.style.display = 'none'
    },

    // 打开链接
    openLink(url) {
      if (url) {
        window.open(url, '_blank')
      }
    },
    
    // 处理链接变化
    handleLinkChange(linkData) {
      this.$emit('change', this.value)
    },

    // 分类下拉展开时按需加载
    // el-cascader 选中后将路径写回：
    //   单选：['父id', '子id'] -> "父id|子id"
    //   多选：[['父id', '子id'], ...] -> ["父id|子id", ...]
    onCategoryChange(pathArr) {
      if (this.isCategoryMultiple) {
        const val = Array.isArray(pathArr) && pathArr.length
          ? pathArr
              .map(p => (Array.isArray(p) ? p.join('|') : String(p)))
              .filter(Boolean)
          : []
        this.$set(this.value, this.item.key, val)
      } else {
        const val = Array.isArray(pathArr) && pathArr.length ? pathArr.join('|') : ''
        this.$set(this.value, this.item.key, val)
      }
    },
    async onCategoryDropdown(visible) {
      if (!visible || this.categoryList.length > 0) return
      await this.loadCategoryList()
    },

    // 将接口树形节点转换为 el-cascader 所需格式 { label, value, children }
    buildCategoryTree(nodes) {
      return (nodes || []).map(node => {
        const item = { label: node.text, value: String(node.id) }
        if (node.children && node.children.length) {
          item.children = this.buildCategoryTree(node.children)
        }
        return item
      })
    },

    // 文章分类：按 ParentID 请求单层。ParentID=0 取根层，>0 取子层。
    // 返回 el-cascader 节点数组 [{ label, value, leaf }]
    async fetchArticleCategoryLevel(parentID) {
      const res = await getArticleCategoryList({ ParentID: parentID })
      const list = Array.isArray(res && res.d) ? res.d : []
      return list.map(i => ({
        label: i.Title,
        value: String(i.ID),
        // 叶子标记留空，由是否能再拉到下层决定；这里默认非叶子，允许继续展开
        leaf: false
      }))
    },

    // el-cascader 懒加载回调：node.value 即父级 ID（根节点为 0）
    async articleLazyLoad(node, resolve) {
      const parentID = node && node.value != null && node.value !== ''
        ? Number(node.value)
        : 0
      try {
        const nodes = await this.fetchArticleCategoryLevel(parentID)
        // 无子节点则将当前节点标记为叶子
        if (!nodes.length && node && typeof node.level === 'number' && node.level > 0) {
          node.data && (node.data.leaf = true)
        }
        resolve(nodes)
      } catch (e) {
        console.error('加载文章分类失败:', e)
        resolve([])
      }
    },

    // 根据类型加载分类数据
    async loadCategoryList() {
      this.categoryLoading = true
      try {
        let list = []
        const type = this.item.type
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', type)

        if (type === CONFIG_ITEM_TYPE.CATEGORY_ARTICLE) {
          // 文章分类：走 el-cascader 懒加载(lazyLoad)，此处不预加载
          this.categoryLoading = false
          return

        } else if (type === CONFIG_ITEM_TYPE.CATEGORY_ACTIVITY) {
          // 活动分类：返回 { success, data: [{ id, text, children[] }] }
          const res = await getPromotionCategoryTree({ usedForType: 'Activity' })
          const root = (res && res.data && res.data[0] && res.data[0].children) ? res.data[0].children : []
          list = this.buildCategoryTree(root)

        } else if (type === CONFIG_ITEM_TYPE.CATEGORY_Promotion) {
          // 优惠分类：同接口 usedForType=Promotion
          const res = await getPromotionCategoryTree({ usedForType: 'Promotion' })
          const root = (res && res.data && res.data[0] && res.data[0].children) ? res.data[0].children : []
          list = this.buildCategoryTree(root)

        } else if (type === CONFIG_ITEM_TYPE.CATEGORY_TUAN) {
          // 团购分类：返回 { m:1, d: [{ Id, Name }] }
          const res = await getTuanCategorys({})
          const raw = Array.isArray(res && res.d) ? res.d : []
          list = raw.map(i => ({ label: i.Name, value: String(i.Id) }))

        } else if (type === CONFIG_ITEM_TYPE.CATEGORY_GIFT) {
          // 积分换礼分类：返回 { d: [{ID, Name}], m, c }
          const res = await getGiftCategoryPageList({})
          const raw = Array.isArray(res && res.d) ? res.d : []
          list = raw.map(i => ({ label: i.Name, value: String(i.ID) }))
        }

        this.categoryList = list
      } catch (e) {
        console.error('加载分类列表失败:', e)
        this.categoryList = []
      } finally {
        this.categoryLoading = false
      }
    }
  }
  }
</script>

<style scoped>
.color-picker-wrapper {
  display: flex;
  align-items: center;
  width: 100%;
}

.option-preview{
  margin: 10px 0;
}

.radio-item {
  margin-right: 20px;
  display: inline-block;
}

.selected-preview {
  width: 100%;
}

/* 图片上传+链接样式 */
.image-upload-with-link {
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.image-upload-section {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.link-input-section {
  display: flex;
  align-items: center;
  gap: 8px;
}

.link-input {
  flex: 1;
}

.open-link-btn {
  color: #409eff;
  padding: 5px;
}

.open-link-btn:hover {
  color: #66b1ff;
}

/* 文本输入+链接样式 */
.input-with-link {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.main-input {
  width: 100%;
}

/* list 类型容器 */
.fir-list {
  width: 100%;
}

/* group 类型容器 */
.fir-group {
  width: 100%;
  padding: 12px 16px;
  border: 1px solid #ebeef5;
  border-radius: 4px;
  background: #fafafa;
}

.fir-group-desc {
  margin-bottom: 8px;
  font-size: 12px;
  color: #909399;
  line-height: 1.4;
}

.form-item-desc {
  margin-top: 4px;
  font-size: 12px;
  color: #909399;
  line-height: 1.4;
}

/* 多选分类：el-cascader 选中标签在标签容器内垂直居中 */
.category-selector ::v-deep .el-cascader__tags .el-tag {
  align-self: center;
}
</style>

<!-- 非 scoped：弹窗 append-to-body 在组件 DOM 之外，需全局样式 -->
<style>
.fir-list-dialog .el-dialog__body {
  padding: 16px 24px;
}
.fir-list-dialog .el-dialog__header {
  border-bottom: 1px solid #ebeef5;
}
</style>
<template>
  <div class="config-item-table">
    <el-draggable-table
      :data="configItems"
      style="width: 100%"
      class="config-table"
      :row-key="(row) => row.id"
      :draggable-props="{ handle: '.drag-handle' }"
      :default-expand-all="true"
      :tree-props="{children: 'children2', hasChildren: 'hasChildren'}"
      @sort-data="handleTableSort"
    >
      <!-- 拖拽手柄列 -->
      <el-table-column label="排序" width="100" align="center" class-name="drag-handle">
        <template slot-scope="scope">
          <i class="el-icon-rank drag-handle" title="拖拽排序" style="cursor: move; color: #909399;"></i>
        </template>
      </el-table-column>
      <el-table-column label="序号" prop="id" align="center" ></el-table-column>
      <el-table-column label="配置项名称" align="center" min-width="200">
        <template slot-scope="scope">
          <div class="name-cell">
            <el-input
              v-model="scope.row.name"
              placeholder="请输入配置项名称"
              @keydown.native="handleInputKeydown"
            ></el-input>
          </div>
        </template>
      </el-table-column>
      
      <el-table-column label="配置项Key" align="center" min-width="200">
        <template slot-scope="scope">
          <div class="key-cell">
            <el-input
              v-model="scope.row.key"
              placeholder="请输入配置项Key"
              :class="{ 'key-duplicate': isDuplicateKey(scope.row) }"
              @keydown.native="handleInputKeydown"
            ></el-input>
            <div class="key-duplicate-tip" v-if="isDuplicateKey(scope.row)">同级Key重复</div>
          </div>
        </template>
      </el-table-column>
      
      <el-table-column align="center" label="配置项类型" min-width="200">
        <template slot-scope="scope">
          <el-select
            v-model="scope.row.type"
            placeholder="请选择类型"
            style="width: 100%"
            @change="handleTypeChange(scope.row, scope.$index)"
          >
            <el-option
              v-for="type in configItemTypes"
              :key="type.value"
              :label="type.label"
              :value="type.value"
            ></el-option>
          </el-select>
        </template>
      </el-table-column>

      <!-- 选项配置列 (仅select和radio-group显示) -->
      <el-table-column 
        v-if="hasSelectOrRadioType" 
        label="选项配置" 
        min-width="200"
        align="center"
      >
        <template slot-scope="scope">
          <div v-if="scope.row.type === 'select' || scope.row.type === 'radio-group'">
            <el-button 
              type="text" 
              size="mini" 
              @click="openOptionsDialog(scope.row)"
              icon="el-icon-setting"
            >
              配置选项
            </el-button>
            <span v-if="scope.row.options && scope.row.options.length > 0" style="margin-left: 5px; color: #909399;">
              ({{ scope.row.options.length }}项)
            </span>
          </div>
        </template>
      </el-table-column>

      <!-- 支持链接配置 (image和input类型显示) -->
      <el-table-column
        v-if="hasLinkSupportType"
        label="支持链接"
        width="100"
        align="center"
      >
        <template slot-scope="scope">
          <el-switch
            v-if="scope.row.type === 'image' || scope.row.type === 'input'"
            v-model="scope.row.supportLink"
            active-text=""
            inactive-text=""
          >
          </el-switch>
        </template>
      </el-table-column>

      <!-- 多选配置 (分类类型显示) -->
      <el-table-column
        v-if="hasCategoryType"
        label="多选"
        width="80"
        align="center"
      >
        <template slot-scope="scope">
          <el-switch
            v-if="isCategoryItem(scope.row.type)"
            v-model="scope.row.multiple"
            active-text=""
            inactive-text=""
          >
          </el-switch>
        </template>
      </el-table-column>

      <!-- 必填配置 -->
      <el-table-column
        v-if="hasRequiredType"
        label="必填"
        width="80"
        align="center"
      >
        <template slot-scope="scope">
          <el-switch
            v-if="scope.row.type !== 'list'"
            v-model="scope.row.required"
            active-text=""
            inactive-text=""
          >
          </el-switch>
        </template>
      </el-table-column>

      <!-- 图片限制配置 (image类型显示) -->
      <el-table-column
        v-if="hasImageType"
        label="图片限制"
        width="120"
        align="center"
      >
        <template slot-scope="scope">
          <div v-if="scope.row.type === 'image'">
            <el-button
              type="text"
              size="mini"
              icon="el-icon-setting"
              class="table-manage-btn"
              @click="openImageCheckDialog(scope.row)"
            >
              {{ scope.row.imageCheck ? '已配置' : '配置' }}
            </el-button>
          </div>
        </template>
      </el-table-column>

      <el-table-column label="配置项描述" min-width="200">
        <template slot-scope="scope">
          <el-input
            v-model="scope.row.description"
            placeholder="请输入配置项描述（可选）"
            @keydown.native="handleInputKeydown"
          ></el-input>
        </template>
      </el-table-column>
      
      <!-- 隐藏配置 (任意类型可用；填值界面不渲染、不参与必填校验) -->
      <el-table-column
        label="隐藏"
        width="80"
        align="center"
      >
        <template slot-scope="scope">
          <el-switch
            v-model="scope.row.hidden"
            active-text=""
            inactive-text=""
          >
          </el-switch>
        </template>
      </el-table-column>

      <el-table-column label="操作" width="180" align="center">
        <template slot-scope="scope">
          <el-button
            v-if="scope.row.type === 'list' || scope.row.type === 'group'"
            type="text"
            icon="el-icon-setting"
            class="table-manage-btn"
            @click="openSubItemDialog(scope.row, scope.$index)"
            size="mini"
          >
            管理子项
          </el-button>
          <el-button
            type="text"
            icon="el-icon-delete"
            class="table-delete-btn"
            @click="removeConfigItem(scope.$index)"
            size="mini"
          >
            删除
          </el-button>
        </template>
      </el-table-column>
    </el-draggable-table>

    <!-- 选项配置弹窗 -->
    <el-dialog
      :title="`配置选项 - ${currentOptionsItem.name || '未命名'}`"
      :visible.sync="optionsDialogVisible"
      width="70%"
      :close-on-click-modal="false"
      :append-to-body="true"
      class="options-dialog"
    >
      <div class="dialog-header">
        <el-button
          type="primary"
          icon="el-icon-plus"
          @click="addOption"
          size="small"
        >
          新增选项
        </el-button>
        <span class="item-count">共 {{ currentOptions.length }} 项</span>
      </div>

      <el-table :data="currentOptions" border style="width: 100%" class="options-table">
        <el-table-column label="序号" type="index" width="60" align="center"></el-table-column>
        <el-table-column label="选项值" min-width="150">
          <template slot-scope="scope">
            <el-input v-model="scope.row.value" placeholder="请输入选项值" size="small"></el-input>
          </template>
        </el-table-column>
        <el-table-column label="选项名称" min-width="150">
          <template slot-scope="scope">
            <el-input v-model="scope.row.name" placeholder="请输入选项名称" size="small"></el-input>
          </template>
        </el-table-column>
        <el-table-column label="预览类型" width="120" align="center">
          <template slot-scope="scope">
            <el-select v-model="scope.row.previewType" placeholder="选择类型" size="small" style="width: 100%">
              <el-option label="无预览" value="none"></el-option>
              <el-option label="图片预览" value="image"></el-option>
              <el-option label="文本预览" value="text"></el-option>
            </el-select>
          </template>
        </el-table-column>
        <el-table-column label="预览内容" min-width="300">
          <template slot-scope="scope">
            <div v-if="scope.row.previewType === 'image'">
              <div class="image-upload-container">
                <custom-upload
                  :key="`optionImage_${scope.$index}`"
                  :check="false" 
                  :Iconfontsize="24"
                  :ShowSty="{ width: 80, height: 80 }"
                  fKey="previewContent"
                  :needPre="false"
                  v-model="scope.row"
                  @change="(val) => handleOptionImageChange(scope.$index, val)"
                />
              </div>
            </div>
            <div v-else-if="scope.row.previewType === 'text'">
              <el-input 
                v-model="scope.row.previewContent" 
                type="textarea" 
                :rows="3" 
                placeholder="请输入预览文本"
                size="small">
              </el-input>
            </div>
            <span v-else class="preview-hint">选择预览类型后可配置</span>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="100" align="center" fixed="right">
          <template slot-scope="scope">
            <el-button 
              type="text" 
              size="mini" 
              icon="el-icon-delete" 
              class="delete-btn"
              @click="removeOption(scope.$index)"
            >
              删除
            </el-button>
          </template>
        </el-table-column>
      </el-table>

      <div slot="footer" class="dialog-footer">
        <el-button @click="optionsDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="saveOptions">保存</el-button>
      </div>
    </el-dialog>

    <!-- 子项管理弹窗 -->
    <el-dialog
      :title="`管理子项 - ${currentParentItem.name || '未命名'}`"
      :visible.sync="subItemDialogVisible"
      width="90%"
      :close-on-click-modal="false"
      :append-to-body="true"
      class="sub-item-dialog"
    >
      <div class="dialog-header">
        <el-button
          type="primary"
          icon="el-icon-plus"
          @click="addSubItem"
          size="small"
        >
          新增子项
        </el-button>
        <span class="item-count">共 {{ currentSubItems.length }} 项</span>
      </div>

      <div class="dialog-table-container">
        <config-item-table
          :config-items="currentSubItems"
          :config-item-types="configItemTypes"
          :config-item-rules="configItemRules"
          @remove-item="removeSubItem"
          @add-item="handleDialogAddItem"
          @sort-data="handleSubItemSort"
          class="dialog-nested-table"
        />
      </div>

      <div slot="footer" class="dialog-footer">
        <el-button @click="subItemDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="saveSubItems">保存</el-button>
      </div>
    </el-dialog>

    <!-- 图片限制配置弹窗 -->
    <el-dialog
      :title="`图片限制 - ${currentImageCheckItem.name || '未命名'}`"
      :visible.sync="imageCheckDialogVisible"
      width="480px"
      :close-on-click-modal="false"
      :append-to-body="true"
      class="image-check-dialog"
    >
      <div class="image-check-tip">填 0 或留空表示不限制。上传图片需与限定宽高完全一致。</div>
      <el-form :model="currentImageCheck" label-width="96px" size="small" class="image-check-form">
        <el-form-item label="限定宽度">
          <el-input-number v-model="currentImageCheck.width" :min="0" controls-position="right" placeholder="精确宽度"></el-input-number>
          <span class="image-check-unit">px</span>
        </el-form-item>
        <el-form-item label="限定高度">
          <el-input-number v-model="currentImageCheck.height" :min="0" controls-position="right" placeholder="精确高度"></el-input-number>
          <span class="image-check-unit">px</span>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="clearImageCheck" v-if="currentImageCheckItem.imageCheck">清除限制</el-button>
        <el-button @click="imageCheckDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="saveImageCheck">保存</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import ElDraggableTable from '@/components/ElDraggableTable'
import customUpload from '@/components/customUpload'
import { formatImgUrl } from '@/utils'
import { isCategoryType } from './constants'

export default {
  name: 'ConfigItemTable',
  components: {
    ElDraggableTable,
    customUpload
  },
  computed: {
    showConfigItems() {
      return this.configItems.map(n => {
        const {children, ...rest} = n = n
        return rest
      })
    },
    // 检查是否有select或radio-group类型的配置项
    hasSelectOrRadioType() {
      const checkType = (items) => {
        for (const item of items) {
          if (item.type === 'select' || item.type === 'radio-group') {
            return true
          }
          if (item.children && item.children.length > 0) {
            if (checkType(item.children)) {
              return true
            }
          }
        }
        return false
      }
      return checkType(this.configItems)
    },

    // 检查是否有image或input类型的配置项
    hasLinkSupportType() {
      const checkType = (items) => {
        for (const item of items) {
          if (item.type === 'image' || item.type === 'input') {
            return true
          }
          if (item.children && item.children.length > 0) {
            if (checkType(item.children)) {
              return true
            }
          }
        }
        return false
      }
      return checkType(this.configItems)
    },

    // 检查是否有需要必填判断的类型（非 list）
    hasRequiredType() {
      const checkType = (items) => {
        for (const item of items) {
          if (item.type && item.type !== 'list') {
            return true
          }
          if (item.children && item.children.length > 0) {
            if (checkType(item.children)) {
              return true
            }
          }
        }
        return false
      }
      return checkType(this.configItems)
    },

    // 检查是否有 image 类型
    hasImageType() {
      const checkType = (items) => {
        for (const item of items) {
          if (item.type === 'image') {
            return true
          }
          if (item.children && item.children.length > 0) {
            if (checkType(item.children)) {
              return true
            }
          }
        }
        return false
      }
      return checkType(this.configItems)
    },

    // 检查是否有分类选择类型
    hasCategoryType() {
      const checkType = (items) => {
        for (const item of items) {
          if (isCategoryType(item.type)) {
            return true
          }
          if (item.children && item.children.length > 0) {
            if (checkType(item.children)) {
              return true
            }
          }
        }
        return false
      }
      return checkType(this.configItems)
    }
  },
  props: {
    configItems: {
      type: Array,
      default: () => []
    },
    configItemTypes: {
      type: Array,
      default: () => []
    },
    configItemRules: {
      type: Object,
      default: () => ({})
    },
  },
  data() {
    return {
      optionsDialogVisible: false,
      currentOptionsItem: {},
      currentOptions: [],
      subItemDialogVisible: false,
      currentParentItem: {},
      currentParentIndex: -1,
      currentSubItems: [],
      imageCheckDialogVisible: false,
      currentImageCheckItem: {},
      currentImageCheck: {
        width: 0,
        height: 0
      }
    }
  },
  methods: {
    // 打开选项配置弹窗
    openOptionsDialog(item) {
      this.currentOptionsItem = item
      // 深拷贝选项数据，避免直接修改原数据
      this.currentOptions = JSON.parse(JSON.stringify(item.options || []))
      // 确保每个选项都有对应的图片字段
      this.currentOptions.forEach((option, index) => {
        const imageKey = `optionImage_${index}`
        if (option[imageKey] === undefined) {
          option[imageKey] = null
        }
      })
      this.optionsDialogVisible = true
    },

    // 保存选项
    saveOptions() {
      // 验证选项数据
      for (let i = 0; i < this.currentOptions.length; i++) {
        const option = this.currentOptions[i]
        if (!option.value) {
          this.$message.warning(`第${i + 1}项的选项值不能为空`)
          return
        }
        if (!option.name) {
          this.$message.warning(`第${i + 1}项的选项名称不能为空`)
          return
        }
      }

      // 检查选项值是否重复
      const valueSet = new Set()
      for (const option of this.currentOptions) {
        if (valueSet.has(option.value)) {
          this.$message.warning(`选项值 "${option.value}" 重复，请修改`)
          return
        }
        valueSet.add(option.value)
      }

      // 清理临时字段，只保存必要数据
      const cleanedOptions = this.currentOptions.map(option => {
        const { value, name, previewType, previewContent } = option
        return { value, name, previewType, previewContent }
      })

      // 将修改后的选项数据保存回原数据
      if (!this.currentOptionsItem.options) {
        this.$set(this.currentOptionsItem, 'options', [])
      }
      this.currentOptionsItem.options = cleanedOptions
      this.optionsDialogVisible = false
      this.$message.success('选项保存成功')
    },

    // 添加选项
    addOption() {
      const optionIndex = this.currentOptions.length
      const newOption = {
        value: '',
        name: '',
        previewType: 'none',
        previewContent: '',
        [`optionImage_${optionIndex}`]: null
      }
      this.currentOptions.push(newOption)
    },

    // 处理选项图片上传
    async handleOptionImageChange(index, imagePath) {
      // 将上传的图片路径更新到 previewContent 中
      const option = this.currentOptions[index]
      if (option && imagePath) {
        // 获取图片的原始宽高
        try {
          const dimensions = await this.getImageDimensions(imagePath)
          // 将宽高信息拼接到图片路径后面: path?width=xxx&.
          const formattedPath = `${imagePath}?width=${dimensions.width}&height=${dimensions.height}`
          // 使用 $set 更新 previewContent，确保响应式更新
          this.$set(this.currentOptions, index, {
            ...this.currentOptions[index],
            previewContent: formattedPath,
            [`optionImage_${index}`]: formattedPath
          })
        } catch (error) {
          console.error('获取图片尺寸失败:', error)
          // 如果获取失败，只保存图片路径
          this.$set(this.currentOptions, index, {
            ...this.currentOptions[index],
            previewContent: imagePath,
            [`optionImage_${index}`]: imagePath

          })
          
        }
      }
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
        // 使用 formatImgUrl 格式化图片URL以确保能正确加载
        const formattedUrl = formatImgUrl(imagePath, 0, 0)
        img.src = formattedUrl
      })
    },

    // 删除选项
    removeOption(index) {
      this.$confirm('确定要删除这个选项吗？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        this.currentOptions.splice(index, 1)
        this.$message.success('删除成功')
      }).catch(() => {
        // 取消删除
      })
    },

    // 处理图片加载错误
    handleImageError(event) {
      event.target.style.display = 'none'
      event.target.parentNode.innerHTML = '<span class="load-error">图片加载失败</span>'
    },

    // 格式化预览图片URL
    formatPreviewImage(imagePath, index) {
      if (!imagePath) return ''
      
      // 解析图片路径，分离路径和宽高信息
      const parts = imagePath.split('|')
      const path = parts[0]
      const width = parts[1] ? parseInt(parts[1]) : 0
      const height = parts[2] ? parseInt(parts[2]) : 0
      
      // 如果是完整的URL，直接返回
      if (path.indexOf('http') === 0 || path.indexOf('https') === 0) {
        return path
      }
      
      // 否则使用 formatImgUrl 格式化商场图片
      // 传入原始宽高，让 formatImgUrl 处理
      return formatImgUrl(path, 0, 0, 3, 90)
    },

    // 获取预览图片样式
    getPreviewImageStyle(imagePath) {
      if (!imagePath) return {}
      
      // 解析图片路径中的宽高信息
      const parts = imagePath.split('|')
      const width = parts[1] ? parseInt(parts[1]) : 0
      const height = parts[2] ? parseInt(parts[2]) : 0
      
      if (!width || !height) {
        return {
          maxWidth: '750px',
          maxHeight: '750px'
        }
      }
      
      // 计算缩放比例，保持宽高比，最大750px
      const max = 750
      let displayWidth = width
      let displayHeight = height
      
      if (width > max || height > max) {
        const ratio = Math.min(max / width, max / height)
        displayWidth = Math.round(width * ratio)
        displayHeight = Math.round(height * ratio)
      }
      
      return {
        width: displayWidth + 'px',
        height: displayHeight + 'px',
        maxWidth: '750px',
        maxHeight: '750px',
        objectFit: 'contain'
      }
    },

    // 打开子项管理弹窗
    openSubItemDialog(parentItem, parentIndex) {
      this.currentParentItem = parentItem
      this.currentParentIndex = parentIndex
      // 深拷贝子项数据，避免直接修改原数据
      this.currentSubItems = JSON.parse(JSON.stringify(parentItem.children || []))
      this.subItemDialogVisible = true
    },

    // 保存子项
    saveSubItems() {
      // 将修改后的子项数据保存回原数据
      if (!this.currentParentItem.children) {
        this.$set(this.currentParentItem, 'children', [])
      }
      this.currentParentItem.children = JSON.parse(JSON.stringify(this.currentSubItems))
      this.subItemDialogVisible = false
      this.$message.success('子项保存成功')
    },

    // 添加子项
    addSubItem() {
      const maxId = this.currentSubItems.length > 0
        ? Math.max(...this.currentSubItems.map(item => Number(item.id) || 0))
        : 0
      const newItem = {
        id: maxId + 1,
        name: '',
        key: '',
        type: '',
        description: '',
        children: [],
        supportLink: false,
        required: false,
        multiple: false,
        hidden: false,
        imageCheck: null
      }
      this.currentSubItems.push(newItem)
    },

    // 同级 key 是否重复（仅在本层 configItems 内比较）
    isDuplicateKey(row) {
      if (!row || !row.key) return false
      const siblings = this.configItems
      return siblings.filter(item => item.key && item.key === row.key).length > 1
    },

    // 当前行是否为分类选择类型
    isCategoryItem(type) {
      return isCategoryType(type)
    },

    // 打开图片限制弹窗
    openImageCheckDialog(item) {
      this.currentImageCheckItem = item
      const src = item.imageCheck || {}
      this.currentImageCheck = {
        width: Number(src.width) || 0,
        height: Number(src.height) || 0
      }
      this.imageCheckDialogVisible = true
    },

    // 保存图片限制
    saveImageCheck() {
      const c = this.currentImageCheck
      const hasLimit = c.width || c.height
      if (hasLimit) {
        this.$set(this.currentImageCheckItem, 'imageCheck', { ...c })
      } else {
        this.$set(this.currentImageCheckItem, 'imageCheck', null)
      }
      this.imageCheckDialogVisible = false
      this.$message.success('图片限制已保存')
    },

    // 清除图片限制
    clearImageCheck() {
      this.$set(this.currentImageCheckItem, 'imageCheck', null)
      this.imageCheckDialogVisible = false
      this.$message.success('已清除图片限制')
    },

    // 删除子项
    removeSubItem(index) {
      this.$confirm('确定要删除这个子项吗？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        this.currentSubItems.splice(index, 1)
        this.$message.success('删除成功')
      }).catch(() => {
        // 取消删除
      })
    },


    // 处理类型变化
    handleTypeChange(item, index) {
      if (item.type === 'list' || item.type === 'group') {
        // 列表/字段组合类型需要 children 子项定义
        if (!item.children) {
          this.$set(item, 'children', [])
        }
      } else {
        // 其他类型移除 children 属性
        if (item.children) {
          this.$delete(item, 'children')
        }
      }
      // 非 image 类型清理图片限制
      if (item.type !== 'image' && item.imageCheck) {
        this.$set(item, 'imageCheck', null)
      }
      // 非分类类型清理多选开关
      if (!isCategoryType(item.type) && item.multiple) {
        this.$set(item, 'multiple', false)
      }
    },


    // 删除配置项
    removeConfigItem(index) {
      this.$emit('remove-item', index)
    },

    // 删除子项（支持两种调用方式）
    removeSubItem(indexOrParentIndex, childIndex) {
      if (childIndex !== undefined) {
        // 两个参数：主表格中的删除子项
        if (this.configItems[indexOrParentIndex] && this.configItems[indexOrParentIndex].children) {
          this.configItems[indexOrParentIndex].children.splice(childIndex, 1)
        }
      } else {
        // 一个参数：弹窗中的删除子项
        this.$confirm('确定要删除这个子项吗？', '提示', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning'
        }).then(() => {
          this.currentSubItems.splice(indexOrParentIndex, 1)
          this.$message.success('删除成功')
        }).catch(() => {
          // 取消删除
        })
      }
    },

    // 添加子项到父项
    addSubItemToParent(parentIndex, data) {
      // 传递给上级处理
      this.$emit('add-item', { parentIndex, ...data })
    },

    // 处理弹窗内的添加子项事件
    handleDialogAddItem(data) {
      // 弹窗内的递归组件会自己处理子项添加，这里不需要特殊处理
      console.log('弹窗内添加子项:', data)
    },

    // 处理表格拖拽排序
    handleTableSort(data, event) {
      
      // 更新每个项目的 sortIndex 字段
      const updatedData = data.map((item, index) => ({
        ...item,
        sortIndex: index + 1, // 从1开始的排序索引
        _sortUpdated: true // 标记为已更新排序
      }))
      
      // 触发排序完成事件，供父组件处理
      this.$emit('sort-data', {
        data: updatedData,
        oldIndex: event.oldIndex,
        newIndex: event.newIndex,
        movedItem: event.movedItem,
        needSave: true // 标识需要保存到后端
      })
      
    },

    // 处理子项拖拽排序
    handleSubItemSort(sortEvent) {
      
      // 更新当前子项数据
      this.currentSubItems = sortEvent.data.map((item, index) => ({
        ...item,
        sortIndex: index + 1,
        _sortUpdated: true
      }))
      
    },

    // 处理输入框键盘事件 - 只阻止删除键冒泡到 el-tabs
    handleInputKeydown(event) {
      // 只阻止删除键（Backspace 和 Delete）的冒泡，允许正常的输入操作
      if (event.key === 'Backspace' || event.key === 'Delete') {
        event.stopPropagation()
      }
    }
  }
}
</script>

<style scoped>
.config-item-table {
  width: 100%;
}

.nested-table {
  border-left: 3px solid #e4e7ed;
  padding-left: 10px;
}

.nested-table .config-table {
  border: 1px solid #e4e7ed;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
}

.nested-table .config-table th {
  background-color: #f8f9fa;
  font-size: 13px;
}

.sub-list-container {
  margin-top: 20px;
}

.sub-list {
  background: #f8f9fa;
  border: 1px solid #e9ecef;
  border-radius: 4px;
  padding: 15px;
  margin-left: 20px;
}

.sub-list-header {
  margin-bottom: 15px;
  padding-bottom: 10px;
  border-bottom: 1px solid #dee2e6;
}

.sub-list-header h4 {
  margin: 0;
  color: #495057;
  font-size: 14px;
  font-weight: 600;
}

.table-form-item {
  margin-bottom: 0;
}

.table-form-item /deep/.el-form-item__content {
  line-height: normal;
  margin-left: 0!important;
}

.table-form-item .el-form-item__error {
  position: static;
  padding-top: 2px;
}

.table-manage-btn {
  color: #409eff;
  padding: 0;
  margin-right: 8px;
}

.table-manage-btn:hover {
  color: #409eff;
  background: rgba(64, 158, 255, 0.1);
}

.table-add-btn {
  color: #67c23a;
  padding: 0;
  margin-right: 8px;
}

.table-add-btn:hover {
  color: #67c23a;
  background: rgba(103, 194, 58, 0.1);
}

.table-delete-btn {
  color: #f56c6c;
  padding: 0;
}

.table-delete-btn:hover {
  color: #f56c6c;
  background: rgba(245, 108, 108, 0.1);
}

.config-table {
  margin-bottom: 10px;
}

/* 递归层级样式 */
.sub-list .sub-list {
  margin-left: 10px;
  background: #ffffff;
  border-color: #d6d8db;
}

.sub-list .sub-list .sub-list {
  background: #f8f9fa;
  border-color: #e9ecef;
}

/* 弹窗样式 */
.sub-item-dialog .el-dialog__body {
  padding: 20px;
}

.dialog-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
  padding-bottom: 10px;
  border-bottom: 1px solid #e4e7ed;
}

.item-count {
  color: #909399;
  font-size: 14px;
}

.sub-item-table {
  margin-bottom: 20px;
}

.dialog-footer {
  text-align: right;
}

.dialog-footer .el-button {
  margin-left: 10px;
}

/* 弹窗内递归表格样式 */
.dialog-table-container {
  max-height: 500px;
  overflow-y: auto;
}

.dialog-nested-table {
  background: #fff;
}

.dialog-nested-table .config-table {
  font-size: 13px;
}

.dialog-nested-table .nested-table {
  background: rgba(248, 249, 250, 0.3);
  border-left-color: #67c23a;
  margin-top: 10px;
}

/* 拖拽相关样式 */
.drag-handle {
  cursor: move !important;
  font-size: 16px;
  color: #909399;
  transition: color 0.3s;
}

.drag-handle:hover {
  color: #409eff;
}

/* 拖拽过程中的样式 */
.sortable-ghost {
  opacity: 0.5;
  background: #f5f7fa;
}

.sortable-chosen {
  background: #ecf5ff;
}

.sortable-drag {
  background: #ffffff;
  box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
  border: 1px solid #409eff;
}

/* 拖拽手柄列样式 */
.el-table .drag-handle {
  padding: 0 !important;
}

.el-table td.drag-handle {
  cursor: move;
  user-select: none;
}

.el-table td.drag-handle:hover {
  background-color: #f5f7fa;
}

/* 拖拽时禁用文本选择 */
.config-table.sortable-fallback {
  user-select: none;
}

/* 拖拽提示样式 */
.drag-tip {
  font-size: 12px;
  color: #909399;
  margin-top: 5px;
  text-align: center;
}

/* 选项配置弹窗样式 */
.options-dialog .el-dialog__body {
  padding: 20px;
}

.options-table {
  margin-bottom: 20px;
}

.options-table .el-table__body-wrapper {
  max-height: 500px;
  overflow-y: auto;
}

.preview-cell {
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: 40px;
}

.preview-image {
  max-width: 100px;
  max-height: 100px;
  object-fit: cover;
  border-radius: 4px;
  border: 1px solid #e4e7ed;
}

.preview-text {
  max-width: 100px;
  max-height: 100px;
  overflow: hidden;
  text-overflow: ellipsis;
  display: -webkit-box;
  -webkit-line-clamp: 3;
  -webkit-box-orient: vertical;
  font-size: 12px;
  color: #606266;
  text-align: center;
  padding: 5px;
}

.no-preview {
  color: #c0c4cc;
  font-size: 12px;
}

.preview-hint {
  color: #c0c4cc;
  font-size: 12px;
  font-style: italic;
}

.load-error {
  color: #f56c6c;
  font-size: 12px;
}

.image-upload-container {
  display: flex;
  flex-direction: column;
  align-items: center;
}

.image-upload-container :deep(.con) {
  margin: 0 auto;
}

/* Key 同级重复提示 */
.key-cell {
  position: relative;
}
.key-cell .key-duplicate /deep/ .el-input__inner,
.key-cell .key-duplicate .el-input__inner {
  border-color: #f56c6c;
}
.key-duplicate-tip {
  margin-top: 4px;
  font-size: 12px;
  color: #f56c6c;
  line-height: 1.2;
}

/* 图片限制弹窗 */
.image-check-dialog .el-dialog__body {
  padding: 16px 20px;
}
.image-check-tip {
  margin-bottom: 14px;
  padding: 8px 10px;
  font-size: 12px;
  color: #909399;
  background: #f5f7fa;
  border-radius: 4px;
  line-height: 1.5;
}
.image-check-form .el-input-number {
  width: 160px;
}
.image-check-unit {
  margin-left: 6px;
  font-size: 12px;
  color: #909399;
}
</style>
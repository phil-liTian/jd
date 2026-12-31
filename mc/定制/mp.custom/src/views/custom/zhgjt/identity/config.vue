<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
        <div class="act">
          <el-button
            v-if="checkPermission('IdentityDisplayConfig')"
            type="primary"
            size="small"
            icon="el-icon-plus"
            :loading="addLoading"
            @click="handleAdd"
          >新增身份</el-button>
          <el-button
            v-if="checkPermission('IdentityDisplayConfig')"
            type="success"
            size="small"
            :loading="saveLoading"
            @click="handleSave"
          >保存配置</el-button>
        </div>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-table v-loading="loading" :data="configList" border style="width: 100%">
            <el-table-column prop="identityTypeCode" label="身份编码" width="180" align="center" />
            <el-table-column prop="identityTypeName" label="身份名称" width="180" align="center" />

            <el-table-column label="Icon" width="260" align="center">
              <template slot-scope="scope">
                <div class="icon-cell">
                  <img
                    v-if="scope.row.icon"
                    :src="formatImgUrl(scope.row.icon)"
                    class="icon-preview-img"
                  />
                  <el-button type="text" size="small" icon="el-icon-edit" @click="openIconDialog(scope.row)">
                    {{ scope.row.icon ? '重新生成' : '生成图标' }}
                  </el-button>
                </div>
              </template>
            </el-table-column>

            <el-table-column label="是否展示" width="120" align="center">
              <template slot-scope="scope">
                <el-switch v-model="scope.row.isDisplay" active-color="#13ce66" inactive-color="#ff4949" />
              </template>
            </el-table-column>

            <el-table-column label="展示权重" width="190" align="center">
              <template slot-scope="scope">
                <el-input-number
                  v-model="scope.row.displayWeight"
                  :min="1"
                  :max="99"
                  :disabled="!scope.row.isDisplay"
                  size="small"
                  controls-position="right"
                  style="width: 120px"
                />
              </template>
            </el-table-column>

            <el-table-column label="跳转链接" min-width="300" align="left">
              <template slot-scope="scope">
                <custom-system
                  v-model="scope.row.jumpLink"
                ></custom-system>
              </template>
            </el-table-column>

            <el-table-column label="操作" width="100" align="center">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  @click="handleDelete(scope.$index, scope.row)"
                >删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
      </div>
    </div>

    <el-dialog title="选择身份类型" :visible.sync="dialogVisible" width="600px" append-to-body>
      <div style="margin-bottom: 15px">
        <el-input
          placeholder="搜索身份编码/名称"
          v-model="searchKeyword"
          size="small"
          clearable
          prefix-icon="el-icon-search"
          style="width: 100%"
        />
      </div>
      <el-table
        :data="filteredAvailableTypes"
        height="300"
        @selection-change="handleSelectionChange"
        border
      >
        <el-table-column type="selection" width="55" align="center" :selectable="checkSelectable" />
        <el-table-column prop="code" label="身份编码" align="center" />
        <el-table-column prop="name" label="身份名称" align="center" />
        <el-table-column label="状态" width="80" align="center">
          <template slot-scope="scope">
            <span v-if="isAlreadyAdded(scope.row)" style="color: #999">已添加</span>
          </template>
        </el-table-column>
      </el-table>
      <span slot="footer">
        <el-button size="small" @click="dialogVisible = false">取 消</el-button>
        <el-button type="primary" size="small" @click="handleConfirmAdd" :disabled="selectedTypes.length === 0">确 定</el-button>
      </span>
    </el-dialog>

    <el-dialog title="生成图标" :visible.sync="iconDialogVisible" width="520px" append-to-body>
      <div class="icon-dialog-body">
        <div class="icon-dialog-row">
          <label>背景色</label>
          <el-color-picker v-model="iconEdit.bgColor" size="small" />
        </div>
        <div class="icon-dialog-row">
          <label>文字色</label>
          <el-color-picker v-model="iconEdit.textColor" size="small" />
        </div>
        <div class="icon-dialog-row">
          <label>文字</label>
          <el-input v-model="iconEdit.text" size="small" placeholder="请输入文字" style="width: 200px" />
        </div>
        <div class="icon-dialog-preview">
          <span class="icon-tag-preview" :style="{ backgroundColor: iconEdit.bgColor || '#FF722A', color: iconEdit.textColor || '#FFFFFF' }">
            {{ iconEdit.text || '预览' }}
          </span>
        </div>
      </div>
      <span slot="footer">
        <el-button size="small" @click="iconDialogVisible = false">取 消</el-button>
        <el-button type="primary" size="small" :loading="iconGenerating" @click="handleGenerateIcon">生成图片</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { mapGetters } from 'vuex'
import { UpLoad } from '@/api/upload'
import { parseFilePath, formatImgUrlV2 } from '@/utils'
import customSystem from '@/components/customSystem/customSystem'
import {
  getIdentityDisplayConfigList,
  saveIdentityDisplayConfig,
  deleteIdentityDisplayConfig,
  getAvailableIdentityTypes
} from '@/api/custom/zhgjt/identity-display-api'

export default {
  name: 'IdentityDisplayConfig',
  components: {
    customSystem
  },
  data() {
    return {
      loading: false,
      saveLoading: false,
      addLoading: false,
      configList: [],
      dialogVisible: false,
      availableTypes: [],
      selectedTypes: [],
      searchKeyword: '',
      iconDialogVisible: false,
      iconGenerating: false,
      iconEditRow: null,
      iconEdit: {
        bgColor: '#FF722A',
        textColor: '#FFFFFF',
        text: ''
      }
    }
  },
  computed: {
    ...mapGetters(['mallId']),
    filteredAvailableTypes() {
      if (!this.searchKeyword) {
        return this.availableTypes
      }
      const keyword = this.searchKeyword.toLowerCase()
      return this.availableTypes.filter(
        item =>
          (item.code && item.code.toLowerCase().includes(keyword)) ||
          (item.name && item.name.toLowerCase().includes(keyword))
      )
    }
  },
  created() {
    this.fetchConfig()
  },
  methods: {
    async fetchConfig() {
      this.loading = true
      try {
        const res = await getIdentityDisplayConfigList({})
        if (res.d && res.d.bizCode === 1) {
          const list = res.d.data.list || []
          console.log('后端返回的身份配置原始数据:', list[0])
          this.configList = list.map(item => {
            const rawJumpLink = item.jumpLink || item.JumpLink || ''
            const rawJumpSysId = item.jumpSysId || item.JumpSysId || ''
            if (typeof rawJumpLink === 'string' || !item.jumpLink) {
              item.jumpLink = {
                Url: rawJumpLink || '',
                SysId: rawJumpSysId || '',
                ResDesc: '',
                CmsType: 0
              }
            }
            item.icon = item.icon || item.Icon || ''
            item.iconBgColor = item.iconBgColor || item.IconBgColor || '#FF722A'
            item.iconTextColor = item.iconTextColor || item.IconTextColor || '#FFFFFF'
            item.iconText = item.iconText || item.IconText || item.identityTypeName || ''
            item._iconLoading = false
            return item
          })
        }
      } finally {
        this.loading = false
      }
    },
    async handleAdd() {
      this.addLoading = true
      try {
        const res = await getAvailableIdentityTypes({})
        if (res.d && res.d.bizCode === 1) {
          this.availableTypes = res.d.data || []
          if (this.availableTypes.length === 0) {
            this.$message.warning('没有可用的身份类型')
            return
          }
          const hasAvailable = this.availableTypes.some(t => !t.isConfigured)
          if (!hasAvailable) {
            this.$message.warning('所有身份类型均已添加')
            return
          }
          this.searchKeyword = ''
          this.dialogVisible = true
        }
      } finally {
        this.addLoading = false
      }
    },
    handleSelectionChange(val) {
      this.selectedTypes = val
    },
    isAlreadyAdded(row) {
      return row.isConfigured === true || this.configList.some(item => item.identityTypeCode === row.code)
    },
    checkSelectable(row, index) {
      return !this.isAlreadyAdded(row)
    },
    handleConfirmAdd() {
      for (const type of this.selectedTypes) {
        this.configList.push({
          identityTypeCode: type.code,
          identityTypeName: type.name,
          icon: '',
          iconBgColor: '#FF722A',
          iconTextColor: '#FFFFFF',
          iconText: type.name,
          _iconLoading: false,
          isDisplay: false,
          displayWeight: 99,
          jumpLink: { Url: '', SysId: '', ResDesc: '', CmsType: 0 }
        })
      }
      this.dialogVisible = false
      this.selectedTypes = []
    },
    handleDelete(index, row) {
      if (row.id) {
        this.$confirm('确认删除该身份配置？', '提示', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning'
        }).then(async () => {
          const res = await deleteIdentityDisplayConfig({ ID: row.id })
          if (res.d && res.d.bizCode === 1) {
            this.$message.success('删除成功')
            this.fetchConfig()
          }
        }).catch(() => {})
      } else {
        this.configList.splice(index, 1)
      }
    },
    async handleSave() {
      if (this.configList.length === 0) {
        this.$message.warning('请至少添加一条配置')
        return
      }
      const displayItems = this.configList.filter(item => item.isDisplay)
      for (const item of displayItems) {
        if (item.displayWeight == null) {
          this.$message.warning(`「${item.identityTypeName}」未设置展示权重`)
          return
        }
      }

      const loadingItems = this.configList.filter(item => item._iconLoading)
      if (loadingItems.length > 0) {
        this.$message.warning('有图标正在生成中，请稍后再保存')
        return
      }

      this.saveLoading = true
      try {
        const payload = {
          ConfigList: this.configList.map(item => ({
            IdentityTypeCode: item.identityTypeCode,
            IdentityTypeName: item.identityTypeName,
            Icon: item.icon || '',
            IsDisplay: item.isDisplay,
            JumpLink: (item.jumpLink && item.jumpLink.Url) || '',
            JumpSysId: (item.jumpLink && item.jumpLink.SysId) || '',
            DisplayWeight: item.displayWeight || 99
          }))
        }
        console.log('保存请求载荷:', JSON.stringify(payload, null, 2))
        const res = await saveIdentityDisplayConfig(payload)
        if (res.d && res.d.bizCode === 1) {
          this.$message.success('保存成功')
          this.fetchConfig()
        }
      } finally {
        this.saveLoading = false
      }
    },
    measureTextWidth(text, fontSize) {
      const span = document.createElement('span')
      span.style.cssText = `font:${fontSize}px "PingFang SC","Microsoft YaHei","Helvetica Neue",Arial,sans-serif;visibility:hidden;position:absolute;white-space:nowrap;`
      span.textContent = text
      document.body.appendChild(span)
      const width = span.offsetWidth
      document.body.removeChild(span)
      return width
    },
    async generateIconCanvas(bgColor, textColor, text) {
      const padding = 10
      const height = 36
      const fontSize = 20
      const radius = 18
      const scale = 2
      const textWidth = this.measureTextWidth(text, fontSize)
      const w = (textWidth + padding * 2) * scale
      const h = height * scale
      const r = radius * scale
      const canvas = document.createElement('canvas')
      const ctx = canvas.getContext('2d')
      canvas.width = w
      canvas.height = h
      const fontStr = `${fontSize * scale}px "PingFang SC", "Microsoft YaHei", "Helvetica Neue", Arial, sans-serif`
      ctx.font = fontStr
      ctx.fillStyle = bgColor
      ctx.beginPath()
      ctx.moveTo(r, 0)
      ctx.lineTo(w - r, 0)
      ctx.arcTo(w, 0, w, r, r)
      ctx.lineTo(w, h - r)
      ctx.arcTo(w, h, w - r, h, r)
      ctx.lineTo(r, h)
      ctx.arcTo(0, h, 0, h - r, r)
      ctx.lineTo(0, r)
      ctx.arcTo(0, 0, r, 0, r)
      ctx.closePath()
      ctx.fill()
      ctx.fillStyle = textColor
      ctx.textBaseline = 'middle'
      ctx.textAlign = 'left'
      ctx.fillText(text, padding * scale, canvas.height / 2)
      return canvas.toDataURL('image/png')
    },
    async uploadIconImage(base64) {
      const arr = base64.split(',')
      const mime = arr[0].match(/:(.*?);/)[1]
      const bstr = atob(arr[1])
      let n = bstr.length
      const u8arr = new Uint8Array(n)
      while (n--) {
        u8arr[n] = bstr.charCodeAt(n)
      }
      const file = new File([u8arr], 'icon.png', { type: mime })
      const formdata = new FormData()
      formdata.append('file', file)
      formdata.append('folder', 'sp_mall')
      formdata.append('UpLoadFileType', 1)
      const res = await UpLoad(formdata)
      return parseFilePath(res.filePath, 'upload').path
    },
    formatImgUrl(path) {
      return formatImgUrlV2(path)
    },
    async handleIconChange(row) {
      if (!row.iconText) {
        this.$set(row, 'icon', '')
        return
      }
      const bgColor = row.iconBgColor || '#FF722A'
      const textColor = row.iconTextColor || '#FFFFFF'
      this.$set(row, '_iconLoading', true)
      try {
        const base64 = await this.generateIconCanvas(bgColor, textColor, row.iconText)
        const path = await this.uploadIconImage(base64)
        this.$set(row, 'icon', path)
      } catch (err) {
        this.$message.error('图标生成失败')
        console.error(err)
      } finally {
        this.$set(row, '_iconLoading', false)
      }
    },
    openIconDialog(row) {
      this.iconEditRow = row
      this.iconEdit = {
        bgColor: row.iconBgColor || '#FF722A',
        textColor: row.iconTextColor || '#FFFFFF',
        text: row.iconText || row.identityTypeName || ''
      }
      this.iconDialogVisible = true
    },
    async handleGenerateIcon() {
      if (!this.iconEdit.text) {
        this.$message.warning('请输入文字')
        return
      }
      this.iconGenerating = true
      try {
        const base64 = await this.generateIconCanvas(this.iconEdit.bgColor, this.iconEdit.textColor, this.iconEdit.text)
        const path = await this.uploadIconImage(base64)
        const row = this.iconEditRow
        this.$set(row, 'icon', path)
        this.$set(row, 'iconBgColor', this.iconEdit.bgColor)
        this.$set(row, 'iconTextColor', this.iconEdit.textColor)
        this.$set(row, 'iconText', this.iconEdit.text)
        this.$message.success('图标生成成功')
        this.iconDialogVisible = false
      } catch (err) {
        this.$message.error('图标生成失败')
        console.error(err)
      } finally {
        this.iconGenerating = false
      }
    }
  }
}
</script>

<style scoped>
.icon-cell {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 6px;
}
.icon-dialog-body {
  display: flex;
  flex-direction: column;
  gap: 16px;
}
.icon-dialog-row {
  display: flex;
  align-items: center;
  gap: 12px;
}
.icon-dialog-row label {
  width: 60px;
  text-align: right;
  font-size: 14px;
  color: #606266;
}
.icon-dialog-preview {
  display: flex;
  justify-content: center;
  padding: 12px 0;
  border-top: 1px solid #ebeef5;
}
.icon-preview-img {
  max-height: 36px;
  max-width: 200px;
}
.icon-tag-preview {
  display: inline-flex;
  align-items: center;
  height: 36px;
  padding: 0 10px;
  font-size: 20px;
  border: 1px solid #e4e7ed;
  border-radius: 18px;
}
.act {
  margin-top: 0;
}
</style>

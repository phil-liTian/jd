<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
        <span class="text-btn act" @click="goBack"><i class="el-icon-back"></i>返回列表</span>
      </div>
      <div class="mg-con-box">
        <div class="mg-operation-box">
          <el-button v-if="checkPermission('XTD3RightsCategoryManage')" size="small" type="primary" plain icon="el-icon-plus" @click="handleAdd">新增分类</el-button>
        </div>
        <div class="mg-result-box">
          <el-table v-loading="loading" :data="list" stripe style="width: 100%">
            <el-table-column prop="id" label="ID" width="80" align="center" />
            <el-table-column prop="name" label="分类名称" min-width="140" />
            <el-table-column label="Icon" width="100">
              <template slot-scope="{ row }">
                <el-image v-if="previewIcon(row)" :src="formatImgUrl(previewIcon(row), 48, 48)" fit="cover" class="icon-thumb" />
                <span v-else class="text-muted">无</span>
              </template>
            </el-table-column>
            <el-table-column label="图片配置" width="110">
              <template slot-scope="{ row }">
                <el-tag v-if="row.icons && row.icons.length" size="mini" type="warning">按卡级</el-tag>
                <el-tag v-else-if="row.icon" size="mini" type="success">统一图</el-tag>
                <span v-else class="text-muted">无</span>
              </template>
            </el-table-column>
            <el-table-column prop="sort" label="权重" width="90" />
            <el-table-column label="状态" width="100">
              <template slot-scope="{ row }">
                <el-tag :type="row.status === 1 ? 'success' : 'info'">{{ row.status === 1 ? '启用' : '停用' }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="220" fixed="right">
              <template slot-scope="{ row }">
                <el-button v-if="checkPermission('XTD3RightsCategoryManage')" type="text" size="small" @click="handleEdit(row)">编辑</el-button>
                <el-button v-if="checkPermission('XTD3RightsCategoryManage')" type="text" size="small" @click="handleToggleStatus(row)">{{ row.status === 1 ? '停用' : '启用' }}</el-button>
                <el-button v-if="checkPermission('XTD3RightsCategoryManage')" type="text" size="small" class="btn-danger" @click="handleDelete(row)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
      </div>
    </div>

    <!-- 新增/编辑弹窗 -->
    <el-dialog :title="form.id ? '编辑分类' : '新增分类'" :visible.sync="dialogVisible" width="560px" append-to-body>
      <el-form ref="form" :model="form" :rules="rules" label-width="90px">
        <el-form-item label="分类名称" prop="name">
          <el-input v-model="form.name" placeholder="请输入分类名称" maxlength="20" show-word-limit />
        </el-form-item>
        <el-form-item label="权重" prop="sort">
          <el-input-number v-model="form.sort" :min="0" :controls="false" placeholder="数字越大越靠前" />
        </el-form-item>
        <el-form-item label="状态" prop="status">
          <el-radio-group v-model="form.status">
            <el-radio :label="1">启用</el-radio>
            <el-radio :label="0">停用</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="Icon">
          <el-radio-group v-model="iconConfigMode" class="radio-group-mb">
            <el-radio label="single">统一图</el-radio>
            <el-radio label="byLevel">按卡级</el-radio>
          </el-radio-group>
          <div v-if="iconConfigMode === 'single'" class="icon-upload-box">
            <custom-upload :ShowSty="{ width: 100, height: 100 }" :height="100" :width="100" fKey="icon" v-model="form" />
          </div>
          <el-tabs v-else v-model="activeIconTab" type="border-card">
            <el-tab-pane
              v-for="(item, idx) in form.icons"
              :key="item.CardLevelID"
              :name="'' + item.CardLevelID"
              :label="cardLevelTitle(item.CardLevelID, idx)"
            >
              <div class="icon-upload-box">
                <custom-upload :ShowSty="{ width: 100, height: 100 }" :height="100" :width="100" fKey="Image" :value="item" />
              </div>
            </el-tab-pane>
          </el-tabs>
          <div class="form-tip">图标尺寸需为 100 * 100 像素</div>
        </el-form-item>
      </el-form>
      <div slot="footer">
        <el-button @click="dialogVisible = false">取 消</el-button>
        <el-button type="primary" :loading="submitting" @click="handleSubmit">保 存</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { queryCategoryList, saveCategory, changeCategoryStatus, deleteCategory } from '@/api/xtd3-rights-api'
import { getMemberCardConfig } from '@/api/common'
import { formatImgUrl } from '@/utils'
import customUpload from '@/components/customUploadV2'

export default {
  name: 'XTD3RightsCategory',
  components: { customUpload },
  data() {
    return {
      loading: false,
      submitting: false,
      list: [],
      dialogVisible: false,
      cardLevels: [],
      iconConfigMode: 'single',
      activeIconTab: '',
      form: this.defaultForm(),
      rules: {
        name: [{ required: true, message: '请输入分类名称', trigger: 'blur' }],
        status: [{ required: true, message: '请选择状态', trigger: 'change' }]
      }
    }
  },
  created() {
    this.fetchList()
    this.loadCardLevels()
  },
  methods: {
    formatImgUrl,
    defaultForm() {
      return { id: 0, name: '', icon: null, icons: [], sort: 0, status: 1 }
    },
    // 列表预览图标：优先取第一个按卡级图片，回退统一 icon
    previewIcon(row) {
      if (row.icons && row.icons.length) {
        const hit = row.icons.find(i => i.image)
        if (hit) return hit.image
      }
      return row.icon
    },
    cardLevelTitle(code, idx) {
      const hit = this.cardLevels.find(c => String(c.ID) === String(code))
      return hit ? hit.Title : `卡级${idx + 1}`
    },
    async loadCardLevels() {
      try {
        const res = await getMemberCardConfig({})
        if (res.d && res.d.bizCode === 1) {
          this.cardLevels = res.d.data || []
        }
      } catch (e) {}
    },
    // 按当前卡级字典初始化 form.icons（保留已存在的图片）
    syncIcons() {
      const existed = this.form.icons || []
      this.form.icons = this.cardLevels.map(c => {
        const hit = existed.find(item => String(item.CardLevelID) === String(c.ID))
        return hit || { CardLevelID: c.ID, Image: null }
      })
      if (!this.form.icons.find(item => String(item.CardLevelID) === this.activeIconTab)) {
        this.activeIconTab = this.form.icons[0] ? '' + this.form.icons[0].CardLevelID : ''
      }
    },
    async fetchList() {
      this.loading = true
      try {
        const res = await queryCategoryList({})
        if (res.d && res.d.bizCode === 1) {
          this.list = res.d.data.list || []
        } else {
          this.$message.error(res.d ? res.d.msg : '查询失败')
        }
      } finally {
        this.loading = false
      }
    },
    handleAdd() {
      this.form = this.defaultForm()
      this.iconConfigMode = 'single'
      this.syncIcons()
      this.dialogVisible = true
      this.$nextTick(() => this.$refs.form && this.$refs.form.clearValidate())
    },
    handleEdit(row) {
      const icons = (row.icons || []).map(i => ({ CardLevelID: i.cardLevelID, Image: i.image }))
      this.form = { id: row.id, name: row.name, icon: row.icon, icons, sort: row.sort, status: row.status }
      // 回显模式：有按卡级图片 → byLevel，否则 single
      const hasLevelImg = icons.some(i => i.Image)
      this.iconConfigMode = hasLevelImg ? 'byLevel' : 'single'
      this.syncIcons()
      this.dialogVisible = true
      this.$nextTick(() => this.$refs.form && this.$refs.form.clearValidate())
    },
    handleSubmit() {
      this.$refs.form.validate(async valid => {
        if (!valid) return
        // 组装 payload：统一图模式只传 icon；按卡级模式只传 icons
        const payload = {
          ID: this.form.id,
          Name: this.form.name,
          Sort: this.form.sort,
          Status: this.form.status,
          Icon: this.iconConfigMode === 'single' ? this.form.icon : null,
          Icons: this.iconConfigMode === 'byLevel'
            ? this.form.icons
                .filter(i => i.Image)
                .map(i => ({ CardLevelID: i.CardLevelID, Image: i.Image }))
            : null
        }
        this.submitting = true
        try {
          const res = await saveCategory(payload)
          if (res.d && res.d.bizCode === 1) {
            this.$message.success('保存成功')
            this.dialogVisible = false
            this.fetchList()
          } else {
            this.$message.error(res.d ? res.d.msg : '保存失败')
          }
        } finally {
          this.submitting = false
        }
      })
    },
    handleToggleStatus(row) {
      const target = row.status === 1 ? 0 : 1
      const text = target === 1 ? '启用' : '停用'
      this.$confirm(`确认${text}分类「${row.name}」？`, '提示', { type: 'warning' })
        .then(async () => {
          const res = await changeCategoryStatus({ ID: row.id, Status: target })
          if (res.d && res.d.bizCode === 1) {
            this.$message.success(`${text}成功`)
            this.fetchList()
          } else {
            this.$message.error(res.d ? res.d.msg : '操作失败')
          }
        })
        .catch(() => {})
    },
    handleDelete(row) {
      this.$confirm(`确认删除分类「${row.name}」？删除后不可恢复。`, '提示', { type: 'warning' })
        .then(async () => {
          const res = await deleteCategory({ ID: row.id })
          if (res.d && res.d.bizCode === 1) {
            this.$message.success('删除成功')
            this.fetchList()
          } else {
            this.$message.error(res.d ? res.d.msg : '删除失败')
          }
        })
        .catch(() => {})
    },
    goBack() {
      this.$router.push({ path: '/a/custom/xtd/rightsList', query: this.$route.query })
    }
  }
}
</script>

<style scoped>
.icon-thumb {
  width: 48px;
  height: 48px;
  border-radius: 4px;
  vertical-align: middle;
}
.text-muted {
  color: #909399;
  font-size: 13px;
}
.form-tip {
  font-size: 12px;
  color: #909399;
  margin-top: 4px;
  line-height: 1.5;
}
.btn-danger {
  color: #f56c6c;
}
.radio-group-mb {
  display: block;
  margin-bottom: 10px;
}
.el-radio-group{
  margin-top: 10px;

}
.icon-upload-box {
  display: flex;
  justify-content: center;
  padding: 8px 0;
}
</style>

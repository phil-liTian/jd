<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box" v-if="!loading">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-table :data="tableData" border style="width: 100%">
          <el-table-column label="名称" prop="name" min-width="160" />
          <el-table-column label="图标" min-width="160" align="center">
            <template slot-scope="{ row }">
              <img
                v-if="row.icon"
                :src="formatImgUrl(row.icon, 60, 60)"
                style="height: 60px; max-width: 120px; object-fit: contain"
              />
              <span v-else style="color: #ccc">暂无图标</span>
            </template>
          </el-table-column>
          <el-table-column label="跳转地址" prop="url" min-width="200" show-overflow-tooltip />
          <el-table-column label="排序" min-width="120" align="center">
            <template slot-scope="{ $index }">
              <el-button type="primary" icon="el-icon-top" circle :disabled="$index == 0"
                @click="moveUp($index)"></el-button>
              <el-button type="primary" icon="el-icon-bottom" circle
                :disabled="$index == tableData.length - 1"
                @click="moveDown($index)"></el-button>
            </template>
          </el-table-column>
          <el-table-column label="操作" min-width="120">
            <template slot-scope="{ row }">
              <el-button type="text" @click="handleEdit(row)">编辑</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
    </div>

    <!-- 编辑弹框 -->
    <el-dialog
      :title="'编辑 - ' + (editForm.name || '')"
      :visible.sync="dialogVisible"
      width="560px"
      @close="handleDialogClose"
    >
      <el-form
        ref="editFormRef"
        :model="editForm"
        :rules="editRules"
        label-width="80px"
      >
        <el-form-item label="名称" prop="name">
          <el-input
            v-model="editForm.name"
            placeholder="请输入名称（最多10字）"
            maxlength="10"
            show-word-limit
            style="width: 360px"
          />
        </el-form-item>
        <el-form-item label="图标">
          <customUpload
            :value="editForm"
            fKey="icon"
            :check="false"
            :width="100"
            :height="100"
          />
        </el-form-item>
        <el-form-item label="跳转地址" prop="url">
          <el-input
            v-model="editForm.url"
            placeholder="请输入跳转地址"
            style="width: 360px"
          />
        </el-form-item>
      </el-form>
      <span slot="footer">
        <el-button @click="dialogVisible = false">取 消</el-button>
        <el-button type="primary" :loading="saving" @click="handleSave">保 存</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { getHomePageConfig, saveHomePageConfig } from '@/api/njgh-api'
import customUpload from '@/components/customUpload/index.vue'
import { formatImgUrl } from '@/utils'

// 固定3个功能入口配置，与 navButtons 数组一一对应（index 0/1/2）
const ENTRY_CONFIG = [
  { defaultName: '预约参观', defaultSort: 3 },
  { defaultName: '来宾楼简介', defaultSort: 2 },
  { defaultName: '壁画空间', defaultSort: 1 }
]

export default {
  name: 'NJGHHomePageConfig',
  components: { customUpload },
  data() {
    return {
      loading: false,
      saving: false,
      tableData: [],
      dialogVisible: false,
      editIndex: -1,
      editForm: {
        name: '',
        icon: '',
        url: ''
      },
      editRules: {
        name: [{ required: true, message: '名称不能为空', trigger: 'blur' }]
      }
    }
  },
  created() {
    this.fetchConfig()
  },
  methods: {
    formatImgUrl(path, w, h) {
      return formatImgUrl(path, w, h)
    },
    async fetchConfig() {
      this.loading = true
      try {
        const mallID = this.$store.getters.mallID
        const res = await getHomePageConfig({ mallID })
        let buttons = []
        if (res && res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          try {
            const config = JSON.parse(res.d.data)
            if (Array.isArray(config.navButtons) && config.navButtons.length > 0) {
              buttons = config.navButtons
            }
          } catch (e) {
            // 解析失败，使用默认值
          }
        }
        this.tableData = ENTRY_CONFIG.map((entry, index) => {
          const btn = buttons[index] || {}
          return {
            name: btn.name || entry.defaultName,
            icon: btn.icon || '',
            url: btn.url || '',
            sort: entry.defaultSort,
            index
          }
        })
      } catch (e) {
        this.$message.error('获取配置失败')
      } finally {
        this.loading = false
      }
    },
    moveUp(index) {
      this.tableData[index] = this.tableData.splice(index - 1, 1, this.tableData[index])[0]
      this.reindex()
      this.saveAll()
    },
    moveDown(index) {
      this.tableData[index] = this.tableData.splice(index + 1, 1, this.tableData[index])[0]
      this.reindex()
      this.saveAll()
    },
    reindex() {
      this.tableData.forEach((row, i) => { row.index = i })
    },
    async saveAll() {
      try {
        const mallID = this.$store.getters.mallID
        const navButtons = this.tableData.map(row => ({ name: row.name, icon: row.icon, url: row.url }))
        const res = await saveHomePageConfig({ mallID, navButtons })
        if (res && res.m == 1 && res.d && res.d.bizCode == 1) {
          this.$message.success('排序保存成功')
        } else {
          this.$message.error((res && res.d && res.d.msg) || '保存失败')
        }
      } catch (e) {
        this.$message.error('保存失败')
      }
    },
    handleEdit(row) {
      this.editIndex = row.index
      this.editForm = {
        name: row.name,
        icon: row.icon,
        url: row.url
      }
      this.dialogVisible = true
      this.$nextTick(() => {
        this.$refs.editFormRef && this.$refs.editFormRef.clearValidate()
      })
    },
    handleDialogClose() {
      this.$refs.editFormRef && this.$refs.editFormRef.clearValidate()
    },
    handleSave() {
      this.$refs.editFormRef.validate(async valid => {
        if (!valid) return
        this.saving = true
        try {
          const mallID = this.$store.getters.mallID
          // 用当前 tableData 构造完整 navButtons，替换编辑行
          const navButtons = this.tableData.map((row, i) => {
            if (i === this.editIndex) {
              return {
                name: this.editForm.name,
                icon: this.editForm.icon,
                url: this.editForm.url
              }
            }
            return { name: row.name, icon: row.icon, url: row.url }
          })
          const res = await saveHomePageConfig({ mallID, navButtons })
          if (res && res.m == 1 && res.d && res.d.bizCode == 1) {
            this.$message.success('保存成功')
            this.dialogVisible = false
            await this.fetchConfig()
          } else {
            this.$message.error((res && res.d && res.d.msg) || '保存失败')
          }
        } catch (e) {
          this.$message.error('保存失败')
        } finally {
          this.saving = false
        }
      })
    }
  }
}
</script>
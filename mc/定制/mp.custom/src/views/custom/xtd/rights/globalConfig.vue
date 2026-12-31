<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
        <span class="text-btn act" @click="goBack"><i class="el-icon-back"></i>返回列表</span>
      </div>
      <div class="mg-con-box">
        <div class="mg-operation-box">
          <el-button v-if="checkPermission('XTD3RightsGlobalConfigManage')" size="small" type="primary" plain :loading="submitting" @click="handleSubmit">一键保存</el-button>
        </div>
        <div class="mg-result-box">
          <el-table v-loading="loading" :data="list" stripe style="width: 100%">
            <el-table-column prop="cardLevelName" label="卡级" width="160" />
            <el-table-column label="背景图" min-width="220">
              <template slot-scope="{ row }">
                <custom-upload :ShowSty="{ width: 160, height: 90 }" :height="0" :width="750" fKey="backgroundImage" v-model="row" />
                <div class="form-tip">宽度需为 750 像素，高度不限</div>
              </template>
            </el-table-column>
            <el-table-column label="预览" width="200">
              <template slot-scope="{ row }">
                <el-image v-if="row.backgroundImage" :src="formatImgUrl(row.backgroundImage, 160, 90)" fit="cover" class="preview-img" />
                <span v-else class="text-muted">未配置</span>
              </template>
            </el-table-column>
          </el-table>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getCardLevelBg, saveCardLevelBg } from '@/api/xtd3-rights-api'
import { getMemberCardConfig } from '@/api/common'
import { formatImgUrl } from '@/utils'
import customUpload from '@/components/customUploadV2'

export default {
  name: 'XTD3RightsGlobalConfig',
  components: { customUpload },
  data() {
    return {
      loading: false,
      submitting: false,
      cardLevels: [],
      list: []
    }
  },
  created() {
    this.loadCardLevels()
  },
  methods: {
    formatImgUrl,
    async loadCardLevels() {
      const res = await getMemberCardConfig({})
      if (res.d && res.d.bizCode === 1) {
        this.cardLevels = res.d.data || []
      }
      this.fetchData()
    },
    async fetchData() {
      this.loading = true
      try {
        const res = await getCardLevelBg({})
        if (res.d && res.d.bizCode === 1) {
          const saved = res.d.data.list || []
          const savedMap = {}
          saved.forEach(item => { savedMap[String(item.cardLevelID)] = item.backgroundImage || null })
          this.list = this.cardLevels.map(c => ({
            cardLevelID: c.ID,
            cardLevelName: c.Title,
            backgroundImage: savedMap[String(c.ID)] || null
          }))
        } else {
          this.$message.error(res.d ? res.d.msg : '查询失败')
        }
      } finally {
        this.loading = false
      }
    },
    async handleSubmit() {
      this.submitting = true
      try {
        const res = await saveCardLevelBg({
          List: this.list.map(item => ({
            CardLevelID: item.cardLevelID,
            BackgroundImage: item.backgroundImage
          }))
        })
        if (res.d && res.d.bizCode === 1) {
          this.$message.success('保存成功')
          this.fetchData()
        } else {
          this.$message.error(res.d ? res.d.msg : '保存失败')
        }
      } finally {
        this.submitting = false
      }
    },
    goBack() {
      this.$router.push({ path: '/a/custom/xtd/rightsList', query: this.$route.query })
    }
  }
}
</script>

<style scoped>
.form-tip {
  font-size: 12px;
  color: #909399;
  margin-top: 4px;
  line-height: 1.5;
}
.text-muted {
  color: #909399;
  font-size: 13px;
}
.preview-img {
  width: 160px;
  height: 90px;
  border-radius: 4px;
}
</style>

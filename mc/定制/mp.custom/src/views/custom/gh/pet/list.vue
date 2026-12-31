<template>
  <div class="app-container">
    <el-row :gutter="24" class="entry-row">
      <el-col :span="8">
        <el-card shadow="hover" class="entry-card" @click.native="navigateTo('breed')">
          <div class="entry-card-content">
            <div class="entry-icon entry-icon--blue">
              <i class="el-icon-menu"></i>
            </div>
            <div>
              <div class="entry-title">宠物品种维护</div>
              <div class="entry-desc">管理支持认证的猫狗品种字典</div>
            </div>
          </div>
        </el-card>
      </el-col>
      <el-col :span="8">
        <el-card shadow="hover" class="entry-card" @click.native="navigateTo('tagConfig')">
          <div class="entry-card-content">
            <div class="entry-icon entry-icon--green">
              <i class="el-icon-price-tag"></i>
            </div>
            <div>
              <div class="entry-title">宠物标签预设</div>
              <div class="entry-desc">管理供 C 端用户添加宠物时选择的标签库</div>
            </div>
          </div>
        </el-card>
      </el-col>
      <el-col :span="8">
        <el-card shadow="hover" class="entry-card" @click.native="navigateTo('agreement')">
          <div class="entry-card-content">
            <div class="entry-icon entry-icon--purple">
              <i class="el-icon-document"></i>
            </div>
            <div>
              <div class="entry-title">服务协议管理</div>
              <div class="entry-desc">配置用户认证前的宠物管理服务协议</div>
            </div>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <el-card>
      <div slot="header" class="list-header">
        <span class="header-title">宠物认证列表</span>
        <div class="header-actions">
          <el-button v-if="checkPermission('GHPETExport')" size="small" icon="el-icon-download" @click="handleExport">批量导出</el-button>
          <el-input v-model="searchPhone" size="small" placeholder="手机号" clearable class="search-input-sm" @keyup.enter.native="handleSearch" />
          <el-input v-model="searchCardNo" size="small" placeholder="会员卡号" clearable class="search-input-sm" @keyup.enter.native="handleSearch" />
          <el-input v-model="searchPetName" size="small" placeholder="宠物名称" clearable class="search-input-sm" @keyup.enter.native="handleSearch" />
          <el-button size="small" type="primary" icon="el-icon-search" @click="handleSearch">搜索</el-button>
        </div>
      </div>

      <el-table v-loading="loading" :data="petList" border class="full-table">
        <el-table-column prop="id" label="宠物ID" width="100" />
        <el-table-column prop="userName" label="会员姓名" min-width="100" />
        <el-table-column prop="phone" label="会员手机" min-width="120" />
        <el-table-column prop="cardNo" label="会员卡号" min-width="120" />
        <el-table-column prop="petName" label="宠物昵称" min-width="100" />
        <el-table-column prop="type" label="宠物种族" width="90">
          <template slot-scope="scope">
            {{ { dog: '狗狗', cat: '猫咪', other: '其他' }[scope.row.type] || scope.row.type }}
          </template>
        </el-table-column>
        <el-table-column prop="breedName" label="宠物品种" min-width="120" />
        <el-table-column prop="weight" label="体重(kg)" width="90">
          <template slot-scope="scope">
            {{ scope.row.weight != null ? scope.row.weight : '-' }}
          </template>
        </el-table-column>
        <el-table-column prop="age" label="年龄" width="80">
          <template slot-scope="scope">
            {{ scope.row.ageText }}
          </template>
        </el-table-column>
        <el-table-column prop="createTime" label="认证时间" min-width="170" />
        <el-table-column prop="status" label="认证状态" width="100">
          <template slot-scope="scope">
            <span :class="'status-' + scope.row.status">
              {{ { 0: '已解除', 1: '已认证', 2: '已删除' }[scope.row.status] || '未知' }}
            </span>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="100">
          <template slot-scope="scope">
            <el-button type="text" size="small" @click="handleDetail(scope.row)">查看详情</el-button>
          </template>
        </el-table-column>
      </el-table>

      <el-pagination class="pagination" :current-page="pagination.pageIndex" :page-size="pagination.pageSize"
        :total="pagination.total" layout="total, sizes, prev, pager, next" @current-change="handlePageChange"
        @size-change="handleSizeChange" />
    </el-card>

    <!-- 宠物详情弹窗 -->
    <el-dialog title="宠物详情" :visible.sync="detailVisible" width="640px" top="40px">
      <div class="detail-wrap">
        <template v-if="detailInfo">
          <div class="detail-section-title">会员信息</div>
          <el-descriptions :column="2" border size="small">
            <el-descriptions-item label="会员姓名">{{ detailInfo.userName || '-' }}</el-descriptions-item>
            <el-descriptions-item label="会员手机">{{ detailInfo.phone || '-' }}</el-descriptions-item>
            <el-descriptions-item label="会员卡号">{{ detailInfo.cardNo || '-' }}</el-descriptions-item>
            <el-descriptions-item label="认证时间">{{ detailInfo.createTime || '-' }}</el-descriptions-item>
            <el-descriptions-item label="认证状态">
              <span :class="'status-' + detailInfo.status">
                {{ { 0: '已解除', 1: '已认证', 2: '已删除' }[detailInfo.status] || '未知' }}
              </span>
            </el-descriptions-item>
          </el-descriptions>

          <div class="detail-section-title">宠物信息</div>
          <el-descriptions :column="2" border size="small">
            <el-descriptions-item label="宠物ID">{{ detailInfo.id || '-' }}</el-descriptions-item>
            <el-descriptions-item label="宠物昵称">{{ detailInfo.petName || '-' }}</el-descriptions-item>
            <el-descriptions-item label="宠物种族">
              {{ { dog: '狗狗', cat: '猫咪', other: '其他' }[detailInfo.type] || detailInfo.type || '-' }}
            </el-descriptions-item>
            <el-descriptions-item label="宠物品种">{{ detailInfo.breedName || '-' }}</el-descriptions-item>
            <el-descriptions-item label="体重(kg)">{{ detailInfo.weight != null ? detailInfo.weight : '-' }}</el-descriptions-item>
            <el-descriptions-item label="年龄">{{ detailInfo.ageText }}</el-descriptions-item>
            <el-descriptions-item label="性别">{{ { male: '公', female: '母', boy: '公', girl: '母' }[detailInfo.gender] || detailInfo.gender || '-' }}</el-descriptions-item>
            <el-descriptions-item label="标签" :span="2">
              <template v-if="detailInfo.tagNames && detailInfo.tagNames.length">
                <el-tag v-for="tag in detailInfo.tagNames" :key="tag" size="small" class="detail-tag">{{ tag }}</el-tag>
              </template>
              <span v-else>-</span>
            </el-descriptions-item>
          </el-descriptions>

          <template v-if="detailInfo.avatar">
            <div class="detail-section-title">宠物照片</div>
            <div class="detail-images">
              <el-image
                :src="petAvatarUrl(detailInfo.avatar, 120, 120)"
                :preview-src-list="[petAvatarUrl(detailInfo.avatar, 0, 0)]"
                class="detail-image-item"
                fit="cover"
              />
            </div>
          </template>
        </template>
      </div>
      <span slot="footer">
        <el-button @click="detailVisible = false">关闭</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { queryPetList, exportPetList, getPetTagList } from '@/api/gh-pet-api'
import { formatImgUrl } from '@/utils'
import { mapGetters } from 'vuex'

export default {
  name: 'GHPetList',
  computed: {
    ...mapGetters(['mallId'])
  },
  data() {
    return {
      loading: false,
      petList: [],
      tagMap: {},
      searchPhone: '',
      searchCardNo: '',
      searchPetName: '',
      pagination: { pageIndex: 1, pageSize: 20, total: 0 },
      detailVisible: false,
      detailInfo: null
    }
  },
  created() {
    this.loadTags()
    this.fetchList()
  },
  methods: {
    formatImgUrl,
    petAvatarUrl(avatar, width, height) {
      if (!avatar) return ''
      const path = /sp_/.test(avatar) ? avatar : `sp_mall/${avatar}`
      return formatImgUrl(path, width, height)
    },
    async loadTags() {
      try {
        const res = await getPetTagList({})
        if (res.d && res.d.bizCode === 1) {
          const map = {}
          ;(res.d.data.list || []).forEach(t => { map[String(t.id)] = t.name })
          this.tagMap = map
        }
      } catch (e) {}
    },
    navigateTo(page) {
      this.$router.push({ path: `/a/custom/gh/pet/${page}`, query: this.$route.query })
    },
    async fetchList() {
      this.loading = true
      try {
        const res = await queryPetList({
          Phone: this.searchPhone || undefined,
          CardNo: this.searchCardNo || undefined,
          PetName: this.searchPetName || undefined,
          PageIndex: this.pagination.pageIndex,
          PageSize: this.pagination.pageSize
        })
        if (res.d && res.d.bizCode === 1) {
          const data = res.d.data
          const currentYear = new Date().getFullYear()
          this.petList = (data.list || []).map(pet => {
            let ageText = '未知'
            if (pet.birthday) {
              const age = currentYear - parseInt(pet.birthday.split('-')[0])
              ageText = age >= 0 ? age + '岁' : '未知'
            }
            return { ...pet, ageText }
          })
          this.pagination.total = data.total || 0
        }
      } finally {
        this.loading = false
      }
    },
    handleSearch() {
      this.pagination.pageIndex = 1
      this.fetchList()
    },
    handlePageChange(page) {
      this.pagination.pageIndex = page
      this.fetchList()
    },
    handleSizeChange(size) {
      this.pagination.pageSize = size
      this.pagination.pageIndex = 1
      this.fetchList()
    },
    async handleExport() {
      try {
        const res = await exportPetList({
          Phone: this.searchPhone || undefined,
          CardNo: this.searchCardNo || undefined,
          PetName: this.searchPetName || undefined
        })
        const alreadyExported = res.d && res.d.msg === '5分钟内已下载过,请去下载中心下载'
        if ((res.d && res.d.bizCode === 1) || alreadyExported) {
          const msg = res.d.bizCode === 1 ? '导出成功，是否前往下载中心下载？' : `${res.d.msg}，是否前往下载中心？`
          this.$confirm(msg, '提示', {
            confirmButtonText: '确定',
            cancelButtonText: '取消',
            type: 'warning'
          }).then(() => {
            window.open(`${process.env.VUE_APP_DownloadCenter}?mallID=${this.mallId}`)
          }).catch(() => {})
        } else {
          this.$message.info('暂无数据可导出')
        }
      } catch (e) {
        this.$message.error('导出失败')
      }
    },
    handleDetail(row) {
      const tagNames = (row.tags || []).map(id => this.tagMap[String(id)] || String(id)).filter(Boolean)
      this.detailInfo = { ...row, tagNames }
      this.detailVisible = true
    }
  }
}
</script>

<style scoped>
.app-container {
  min-height: calc(100vh - 90px);
  margin-top: 10px;
}

.entry-row {
  margin-bottom: 10px;
}

.entry-card {
  cursor: pointer;
  transition: box-shadow 0.3s;
}

.entry-card:hover {
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
}

.entry-card-content {
  display: flex;
  align-items: center;
  gap: 16px;
}

.entry-icon {
  width: 48px;
  height: 48px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 20px;
}

.entry-icon--blue {
  background: #ecf5ff;
  color: #409eff;
}

.entry-icon--green {
  background: #f0f9eb;
  color: #67c23a;
}

.entry-icon--purple {
  background: #f4ecff;
  color: #9b59b6;
}

.entry-title {
  font-size: 16px;
  font-weight: 500;
  color: #303133;
}

.entry-desc {
  font-size: 13px;
  color: #909399;
  margin-top: 4px;
}

.list-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.header-title {
  font-size: 16px;
  font-weight: 500;
}

.header-actions {
  display: flex;
  align-items: center;
  gap: 8px;
}

.search-input-sm {
  width: 150px;
}

.full-table {
  width: 100%;
}

.status-0 {
  color: #909399;
  font-weight: 500;
}

.status-1 {
  color: #67c23a;
  font-weight: 500;
}

.status-2 {
  color: #f56c6c;
  font-weight: 500;
}

.pagination {
  margin-top: 20px;
  text-align: right;
}

.detail-wrap {
  min-height: 120px;
}

.detail-section-title {
  font-size: 14px;
  font-weight: 600;
  color: #303133;
  margin: 16px 0 8px;
  padding-left: 8px;
  border-left: 3px solid #409eff;
}

.detail-section-title:first-child {
  margin-top: 0;
}

.detail-tag {
  margin-right: 6px;
  margin-bottom: 4px;
}

.detail-images {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
  margin-top: 4px;
}

.detail-image-item {
  width: 120px;
  height: 120px;
  border-radius: 4px;
  cursor: pointer;
}
</style>

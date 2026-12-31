<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <customTable
          ref="customTab"
          v-model="searchData"
          :SearchFun="getList"
          :hasSearchBtn="true"
          :PageSize="20"
        >
          <template #SearchContent>
            <el-form ref="form" label-width="100px" size="large">
              <el-row :gutter="20">
                <el-col :span="8">
                  <el-form-item label="权益名称：">
                    <el-input v-model="searchData.Name" placeholder="请输入权益名称" clearable></el-input>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="状态：">
                    <el-select v-model="searchData.Status" placeholder="请选择" clearable>
                      <el-option :value="1" label="启用"></el-option>
                      <el-option :value="0" label="停用"></el-option>
                    </el-select>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="展示期限：">
                    <el-select v-model="searchData.DisplayType" placeholder="请选择" clearable>
                      <el-option :value="1" label="长期"></el-option>
                      <el-option :value="2" label="时间段"></el-option>
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row :gutter="20">
                <el-col :span="8">
                  <el-form-item label="卡级：">
                    <el-select v-model="searchData.CardLevelID" placeholder="请选择" clearable filterable>
                      <el-option v-for="c in cardLevels" :key="c.ID" :value="c.ID" :label="c.Title"></el-option>
                    </el-select>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="分类：">
                    <el-select v-model="searchData.CategoryID" placeholder="请选择" clearable filterable>
                      <el-option v-for="c in categories" :key="c.id" :value="c.id" :label="c.name"></el-option>
                    </el-select>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="是否精选：">
                    <el-select v-model="searchData.IsFeatured" placeholder="请选择" clearable>
                      <el-option :value="true" label="精选"></el-option>
                      <el-option :value="false" label="非精选"></el-option>
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>
            </el-form>
          </template>

          <template #ActionBtn>
            <el-button v-if="checkPermission('XTD3RightsManage')" size="small" type="primary" plain @click="handleAdd">新增权益</el-button>
            <el-button size="small" type="primary" plain @click="goCategory">权益分类</el-button>
            <el-button size="small" type="primary" plain @click="goGlobalConfig">全局配置</el-button>
          </template>

          <template #TableContent>
            <el-table-column prop="id" label="ID" width="80" align="center"></el-table-column>
            <el-table-column prop="name" label="权益名称" min-width="140"></el-table-column>
            <el-table-column prop="categoryName" label="分类" min-width="110"></el-table-column>
            <el-table-column label="类型" width="100">
              <template slot-scope="{ row }">{{ row.type === 1 ? "海报" : (row.type === 3 ? "积分换礼" : "月月领券") }}</template>
            </el-table-column>
            <el-table-column label="状态" width="90">
              <template slot-scope="{ row }">
                <el-tag :type="row.status === 1 ? 'success' : 'info'">{{ row.status === 1 ? "启用" : "停用" }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="展示期限" min-width="200">
              <template slot-scope="{ row }">
                <span v-if="row.displayType === 1">长期</span>
                <span v-else>{{ row.startTime }} ~ {{ row.endTime }}</span>
              </template>
            </el-table-column>
            <el-table-column label="卡级" min-width="180">
              <template slot-scope="{ row }">
                <el-tag v-for="cl in cardLevelTags(row.cardLevels)" :key="cl" size="mini" class="card-level-tag">{{ cl }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="weight" label="权重" width="90"></el-table-column>
            <el-table-column label="是否精选" width="100">
              <template slot-scope="{ row }">
                <el-tag :type="row.isFeatured ? 'warning' : 'info'">{{ row.isFeatured ? '精选' : '非精选' }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="220" fixed="right">
              <template slot-scope="{ row }">
                <el-button v-if="checkPermission('XTD3RightsManage')" type="text" size="small" @click="handleEdit(row)">编辑</el-button>
                <el-button v-if="checkPermission('XTD3RightsManage')" type="text" size="small" :style="{ color: row.status === 1 ? '#F56C6C' : '#67C23A' }" @click="handleToggleStatus(row)">{{ row.status === 1 ? "停用" : "启用" }}</el-button>
                <el-button v-if="checkPermission('XTD3RightsManage')" type="text" size="small" :style="{ color: row.isFeatured ? '#E6A23C' : '#909399' }" @click="handleToggleFeatured(row)">{{ row.isFeatured ? "取消精选" : "设为精选" }}</el-button>
              </template>
            </el-table-column>
          </template>
        </customTable>
      </div>
    </div>
  </div>
</template>

<script>
import customTable from '@/components/customTableV2'
import { queryRightsPage, changeRightsStatus, changeRightsFeatured, queryCategoryList } from '@/api/xtd3-rights-api'
import { getMemberCardConfig } from '@/api/common'
import { mapGetters } from 'vuex'

export default {
  name: 'XTD3RightsList',
  components: { customTable },
  computed: {
    ...mapGetters(['mallId'])
  },
  data() {
    return {
      cardLevels: [],
      categories: [],
      searchData: {
        Name: '',
        Status: '',
        DisplayType: '',
        CardLevelID: '',
        CategoryID: '',
        IsFeatured: ''
      }
    }
  },
  created() {
    this.loadCardLevels()
    this.loadCategories()
  },
  methods: {
    cardLevelTags(codes) {
      if (!codes || !codes.length) return []
      return codes.map(code => {
        const c = this.cardLevels.find(x => String(x.ID) === String(code))
        return c ? c.Title : code
      })
    },
    async loadCardLevels() {
      try {
        const res = await getMemberCardConfig({})
        if (res.d && res.d.bizCode === 1) {
          this.cardLevels = res.d.data || []
        }
      } catch (e) {}
    },
    async loadCategories() {
      try {
        const res = await queryCategoryList({})
        if (res.d && res.d.bizCode === 1) {
          this.categories = res.d.data.list || []
        }
      } catch (e) {}
    },
    // customTableV2 数据源：返回 { m, d: { data: { data, totalCount } } }
    async getList(params) {
      try {
        const res = await queryRightsPage({
          Name: this.searchData.Name || undefined,
          Status: this.searchData.Status === '' ? undefined : this.searchData.Status,
          DisplayType: this.searchData.DisplayType === '' ? undefined : this.searchData.DisplayType,
          CardLevelID: this.searchData.CardLevelID || undefined,
          CategoryID: this.searchData.CategoryID === '' ? undefined : this.searchData.CategoryID,
          IsFeatured: this.searchData.IsFeatured === '' ? undefined : this.searchData.IsFeatured,
          PageIndex: params.pageIndex || 1,
          PageSize: params.pageSize || 20
        })
        if (res.d && res.d.bizCode === 1) {
          const data = res.d.data
          return { m: 1, d: { data: { data: data.list || [], totalCount: data.total || 0 } } }
        }
        this.$message.error(res.d ? res.d.msg : '查询失败')
        return { m: 0, d: { data: { data: [], totalCount: 0 } } }
      } catch (e) {
        this.$message.error('查询失败，请稍后重试')
        return { m: 0, d: { data: { data: [], totalCount: 0 } } }
      }
    },
    handleAdd() {
      // 剔除 query 中可能残留的 id，确保新增不携带 id
      const { id, ...query } = this.$route.query
      this.$router.push({ path: '/a/custom/xtd/rightsEdit', query })
    },
    handleEdit(row) {
      this.$router.push({ path: '/a/custom/xtd/rightsEdit', query: { ...this.$route.query, id: row.id } })
    },
    handleToggleStatus(row) {
      const target = row.status === 1 ? 0 : 1
      const text = target === 1 ? '启用' : '停用'
      this.$confirm(`确认${text}权益「${row.name}」？`, '提示', { type: 'warning' })
        .then(async () => {
          const res = await changeRightsStatus({ ID: row.id, Status: target })
          if (res.d && res.d.bizCode === 1) {
            this.$message.success(`${text}成功`)
            this.$refs.customTab.getList(1)
          } else {
            this.$message.error(res.d ? res.d.msg : '操作失败')
          }
        })
        .catch(() => {})
    },
    goCategory() {
      this.$router.push({ path: '/a/custom/xtd/rightsCategory', query: this.$route.query })
    },
    goGlobalConfig() {
      this.$router.push({ path: '/a/custom/xtd/rightsGlobalConfig', query: this.$route.query })
    },
    handleToggleFeatured(row) {
      const target = !row.isFeatured
      const text = target ? '设为精选' : '取消精选'
      this.$confirm(`确认${text}权益「${row.name}」？`, '提示', { type: 'warning' })
        .then(async () => {
          const res = await changeRightsFeatured({ ID: row.id, IsFeatured: target })
          if (res.d && res.d.bizCode === 1) {
            this.$message.success(`${text}成功`)
            this.$refs.customTab.getList()
          } else {
            this.$message.error(res.d ? res.d.msg : '操作失败')
          }
        })
        .catch(() => {})
    }
  }
}
</script>

<style scoped>
.card-level-tag {
  margin-right: 6px;
  margin-bottom: 4px;
}
.el-select {
  width: 100%;
}
</style>

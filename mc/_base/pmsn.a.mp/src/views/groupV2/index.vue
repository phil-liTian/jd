<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>项目组管理</h1>
      </div>
      <div class="mg-con-box" style="padding-left: 20px">
        <div class="mg-search-box">
          <el-form :inline="true" :model="searchData" size="small" class="search-form">
            <el-form-item label="关键字">
              <el-input
                v-model="searchData.keyword"
                placeholder="请输入项目组ID、项目组名称搜索"
                clearable包含项目
                style="width: 280px"
              />
            </el-form-item>
            <el-form-item label="包含项目">
              <el-select
                v-model="searchData.includeProjectId"
                filterable
                clearable
                placeholder="请选择"
                style="width: 200px"
              >projectOptions
                <el-option
                  v-for="p in projectOptions"
                  :key="p.value"
                  :label="p.label"
                  :value="p.value"
                />
              </el-select>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" icon="el-icon-search" plain round @click="searchFuc">搜索</el-button>
              <el-button plain round @click="resetSearch">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div v-if="checkPermission('OrganizationEdit')" class="mg-operation-box">
          <el-button type="primary" icon="el-icon-plus" plain @click="handleAdd">创建项目组</el-button>
        </div>
        <div class="mg-result-box hasloading">
          <LoadingArea v-show="table.listLoading" />
          <transition name="fade">
            <el-table v-if="table.pageData.length" :data="table.pageData" stripe border>
              <el-table-column
                v-for="col in staticColumns"
                :key="col.prop"
                :prop="col.prop"
                :label="col.label"
                :width="col.width"
                :min-width="col.minWidth"
                :align="col.align || 'left'"
                :formatter="col.formatter ? (row, c, val) => col.formatter(row) : undefined"
              />
              <el-table-column label="使用情况" width="100" align="center">
                <template slot-scope="{ row }">
                  <el-button type="text" size="small" @click="handleViewUsage(row)">查看</el-button>
                </template>
              </el-table-column>
              <el-table-column label="操作" width="120" align="center" fixed="right">
                <template slot-scope="{ row }">
                  <el-button type="text" size="small" @click="handleEdit(row)">编辑</el-button>
                </template>
              </el-table-column>
            </el-table>
          </transition>
          <EmptyArea v-show="!table.listLoading && !table.pageData.length" />
        </div>
        <div class="mg-pagination-box">
          <Pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="getPageList"
          />
        </div>
      </div>
    </div>

    <group-add :show.sync="showGroupEdit" :group-info="currentGroupInfo" @refresh="refreshList" />
    <description-modal :visible.sync="showDescriptionModal" :modal-data="descriptionModalData" />
  </div>
</template>

<script>
import { Message } from 'element-ui'
import {
  requestPostBusinessPoolPage,
  requestGetBusinessPoolDetail,
  requestGetBusinessPoolUsageDescriptions,
} from '@/api/organizationV2/businessPool'
import { requestGetProjectList } from '@/api/organizationV2/project'
import { groupTableColumns } from './data.config'
import GroupAdd from './components/GroupAdd.vue'
import DescriptionModal from './components/DescriptionModal.vue'
import Pagination from '@/components/Pagination/index.vue'

export default {
  name: 'GroupV2Index',
  components: { GroupAdd, DescriptionModal, Pagination },
  data() {
    return {
      searchData: { keyword: '', includeProjectId: '' },
      projectOptions: [],
      table: {
        pageIndex: 1,
        pageSize: 20,
        total: 0,
        pageData: [],
        listLoading: false,
      },
      showGroupEdit: false,
      currentGroupInfo: {},
      showDescriptionModal: false,
      descriptionModalData: {},
    }
  },
  computed: {
    staticColumns() {
      // 排除 slot 列（usage、action）
      return groupTableColumns.filter(c => !c.slotName)
    },
  },
  created() {
    this.fetchProjectOptions()
    this.getPageList()
  },
  methods: {
    async fetchProjectOptions() {
      try {
        const res = await requestGetProjectList({ pageNum: 1, pageSize: 1000 })
        const list = (res && (res.d && (res.d.list || res.d.data) || res.d)) || []
        this.projectOptions = (Array.isArray(list) ? list : []).map(p => ({
          label: p.name || p.projectName || p.pjName,
          value: p.id || p.projectId,
        }))
      } catch (e) {
        this.projectOptions = []
      }
    },
    async getPageList() {
      this.table.listLoading = true
      try {
        const params = {
          pageIndex: this.table.pageIndex,
          pageSize: this.table.pageSize,
          keyword: this.searchData.keyword,
        }
        if (this.searchData.includeProjectId) {
          params.includeProjectId = this.searchData.includeProjectId
        }
        const res = await requestPostBusinessPoolPage(params)
        const d = (res && res.d) || {}
        this.table.pageData = d.list || d.data || []
        this.table.total = d.total || d.totalCount || 0
      } catch (e) {
        this.table.pageData = []
        this.table.total = 0
      } finally {
        this.table.listLoading = false
      }
    },
    searchFuc() {
      this.table.pageIndex = 1
      this.getPageList()
    },
    resetSearch() {
      this.searchData.keyword = ''
      this.searchData.includeProjectId = ''
      this.table.pageIndex = 1
      this.getPageList()
    },
    handleAdd() {
      this.currentGroupInfo = {}
      this.showGroupEdit = true
    },
    async handleEdit(row) {
      try {
        const res = await requestGetBusinessPoolDetail(row.id)
        this.currentGroupInfo = (res && res.d) || row
        this.showGroupEdit = true
      } catch (e) {
        Message.error('获取项目组详情失败')
      }
    },
    async handleViewUsage(row) {
      try {
        const res = await requestGetBusinessPoolUsageDescriptions(row.id)
        this.descriptionModalData = { dataSource: (res && res.d) || [] }
        this.showDescriptionModal = true
      } catch (e) {
        Message.error('获取使用情况列表失败')
      }
    },
    refreshList() {
      this.getPageList()
    },
  },
}
</script>


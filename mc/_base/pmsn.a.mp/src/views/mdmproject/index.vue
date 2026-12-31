<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box mt20">
        <div class="mg-search-box">
          <el-form ref="form" :model="searchData" label-width="170px" size="large" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="名称：">
                  <el-input v-model="searchData.name" placeholder="请输入" clearable />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="类型：">
                  <el-select v-model="searchData.status" style="width: 100%" clearable placeholder="请选择账户类型" filterable>
                    <el-option v-for="item in statusTypes" :key="item.code" :label="item.desc" :value="item.code" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchFuc">查询</el-button>
              <el-button type="small" round @click="clearSearchFuc">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-result-box hasloading ">
          <LoadingArea v-show="table.listLoading" />
          <transition name="fade">
            <el-table v-if="table.pageData && table.pageData.length" ref="multipleTable" :data="table.pageData" stripe>
              <el-table-column prop="code" label="组织编号" />
              <el-table-column prop="name" label="组织名称" />
              <el-table-column prop="type" label="组织级别">
                <template slot-scope="scope">
                  <span v-if="scope.row.type === 10">集团</span>
                  <span v-if="scope.row.type === 20">区域</span>
                  <span v-if="scope.row.type === 30">项目</span>
                </template>
              </el-table-column>
              <el-table-column prop="sn" label="SN"></el-table-column>
              <el-table-column prop="parentCode" label="父级项目编码"></el-table-column>
              <el-table-column prop="parentName" label="父级项目名称"></el-table-column>
              <el-table-column prop="activeStatus" label="激活状态 ">
                <template slot-scope="scope">
                  <el-tag type="info" v-if="scope.row.activeStatus === -1">删除</el-tag>
                  <el-tag type="warning" v-if="scope.row.activeStatus === 0">待激活</el-tag>
                  <el-tag type="success" v-if="scope.row.activeStatus === 1">激活</el-tag>
                </template>
              </el-table-column>
              <el-table-column prop="operation" label="操作">
                <template slot-scope="scope">
                  <el-button v-if="scope.row.activeStatus == 0" type="text" size="small" @click="updateActiveStatusFn(scope.row)">激活</el-button>
                </template>
              </el-table-column>
            </el-table>
          </transition>
          <EmptyArea v-show="!table.listLoading && !table.pageData.length" />
        </div>
        <div class="mg-pagination-box">
          <el-pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            layout="total, prev, pager, next,jumper"
            :limit.sync="table.pageSize"
            :current-page.sync="table.pageIndex"
            @current-change="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import {
  getMdmOrganizationList, // 列表接口
  updateActiveStatus,
} from '@/api/mdmproject/index'
import { MessageBox } from 'element-ui'
export default {
  components: {},
  data() {
    return {
      searchData: {
        name: '',
        status: null,
      },
      statusTypes: [
        {
          code: 0,
          desc: '待激活',
        },
        {
          code: 1,
          desc: '激活',
        },
      ],
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 10,
        pageData: [
          // {
          //   "id": 1,
          //   "creatorId": 0,
          //   "creator": null,
          //   "createTime": null,
          //   "updatorId": 0,
          //   "updator": null,
          //   "updateTime": null,
          //   "status": 1,
          //   "code": "10500000",
          //   "name": "大悦城控股集团股份有限公司",
          //   "type": 10,
          //   "identification": "ERP1.0&ERP2.0",
          //   "parentCode": "0",
          //   "parentName": "0",
          //   "activeStatus": 0,
          //   "sn": "10500000"
          // }
        ],
        listLoading: false,
      },
    }
  },
  created() {
    this.getPageList()
  },
  methods: {
    searchFuc() {
      this.table.pageIndex = 1
      this.getPageList()
    },
    clearSearchFuc() {
      this.searchData = {
        name: '',
        status: null,
      }
    },
    async updateActiveStatusFn(row) {
      window.location.href = `/a/pms/mall/mallmanage/malladd?name=${row.name}&code=${row.code}&sn=${row.sn}&actId=${row.id}`
    },
    async getPageList() {
      let data = {
        typeVal: 30,
        status: this.searchData.status == 0 || this.searchData.status == 1 ? this.searchData.status : null,
        pageIndex: this.table.pageIndex,
        name: this.searchData.name,
        pageSize: this.table.pageSize,
      }
      this.LoadingArea = true
      try {
        let { m, e, d } = await getMdmOrganizationList(data)
        this.table.listLoading = false
        this.table.pageData = d.data
        this.table.total = d.totalCount
      } catch (e) {
        this.$message.error('获取列表失败')
        this.table.listLoading = false
      }
    },
    paginationFunc(page) {
      this.table.pageIndex = page
      this.getPageList()
    },
  },
}
</script>
<style>
.mt20 {
  margin-top: 20px;
}

.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}

.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}

.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}

.avatar {
  width: 120px;
  height: 120px;
  display: block;
}
</style>

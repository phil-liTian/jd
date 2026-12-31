<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="集团：">
                  <el-select
                    v-model="searchData.groupId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                    filterable
                    @change="onGroupChange"
                  >
                    <el-option
                      v-for="item in groupBriList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="商场：">
                  <el-select
                    v-model="searchData.mallId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                    filterable
                  >
                    <el-option
                      v-for="item in mallBriListFilter"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="属性：">
                  <el-select
                    v-model="searchData.projectType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="单项目" />
                    <el-option :value="2" label="集团" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="类型：">
                  <el-select
                    v-model="searchData.enType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="正式集团" />
                    <el-option :value="2" label="测试集团" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchFuc"
                >搜索</el-button
              >
              <el-button type="text" round @click="clearSearchFuc">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button
            v-if="checkPermission('MallGroupAdd')"
            plain
            size="small"
            type="primary"
            @click="editHandle"
            >新增集团</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table
            v-if="table.pageData && table.pageData.length"
            ref="multipleTable"
            :data="table.pageData"
            stripe
          >
            <el-table-column prop="id" label="ID" min-width="5%" />
            <el-table-column prop="projectConfigID" label="集团编号" min-width="10%" />
            <el-table-column prop="name" label="集团名称" min-width="15%" />
            <el-table-column prop="enType" label="集团类型" min-width="15%">
              <template slot-scope="scope">
                <span v-if="scope.row.enType == 2">测试集团</span>
                <span v-else>正式集团</span>
              </template>
            </el-table-column>
            <el-table-column
              :show-overflow-tooltip="true"
              prop="mallNames"
              label="集团下属商场"
              min-width="30%"
            />
            <el-table-column prop="updator" label="最近修改" min-width="30%">
              <template slot-scope="scope">
                <div v-html="scope.row.updator + ';' + scope.row.updateTime" />
              </template>
            </el-table-column>
            <el-table-column prop="operation" label="操作" min-width="10%">
              <template slot-scope="scope">
                <el-button type="text" size="small" @click="manageHandle(scope.row)"
                  >管理</el-button
                >
                <el-button
                  v-if="checkPermission('MallGroupEdit')"
                  type="text"
                  size="small"
                  @click="editHandle(scope.row)"
                  >基础配置</el-button
                >
              </template>
            </el-table-column>
          </el-table>
          <EmptyArea v-show="!this.table.listLoading && !this.table.pageData.length" />
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import EmptyArea from "@/components/MP/empty";
import { getGroupPageList, getGroupBriList } from "@/api/group/groupapi";
import { getMallBriList } from "@/api/mall/mallapi";
export default {
  components: { Pagination, EmptyArea },
  data() {
    return {
      searchData: {
        projectType: 2
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 10,
        pageData: [],
        listLoading: true
      },
      groupBriList: [],
      mallBriList: [],
      mallBriListFilter: []
    };
  },
  created() {
    this.searchFuc();
    this.getGroupBriList();
    this.getMallBriList();
  },
  methods: {
    //初始化查询
    async searchFuc() {
      this.table.pageIndex = 1;
      this.table.pageData = [];
      this.getPageList();
    },
    //翻页
    paginationFunc(page) {
      this.table.pageIndex = page.page;
      this.getPageList();
    },
    //查询集团列表
    async getPageList() {
      const requestData = {
        pageIndex: this.table.pageIndex,
        pageSize: this.table.pageSize,
        groupId: this.searchData.groupId,
        mallId: this.searchData.mallId,
        projectType: this.searchData.projectType,
        enType: this.searchData.enType
      };
      this.table.listLoading = true;
      try {
        const res = await getGroupPageList(requestData);
        if (res.d && res.d.data) {
          this.table.pageData = res.d.data.data;
          this.table.total = res.d.data.totalCount;
        } else {
          this.table.total = 0;
        }
      } catch (e) {
        this.table.listLoading = false;
        this.table.pageData = [];
        this.table.total = 0;
      }
      this.table.listLoading = false;
    },
    //清空查询条件
    async clearSearchFuc() {
      this.searchData = {};
      this.onGroupChange();
    },
    addHandle() {},
    //加载集团下拉框
    async getGroupBriList() {
      try {
        const res = await getGroupBriList();
        if (res.m === 1) {
          this.groupBriList = res.d.data;
        }
      } catch (e) {
        this.groupBriList = [];
      }
    },
    //加载商场下拉框
    async getMallBriList() {
      try {
        const res = await getMallBriList();
        if (res.m === 1) {
          this.mallBriList = res.d.data;
          this.mallBriListFilter = res.d.data;
        }
      } catch (e) {
        this.mallBriList = [];
        this.mallBriListFilter = [];
      }
    },
    onGroupChange(e) {
      if (this.mallBriList && e > 0) {
        this.mallBriListFilter = this.mallBriList.filter(obj => {
          return obj.groupID == e;
        });
      } else {
        this.mallBriListFilter = this.mallBriList;
      }
    },
    editHandle(row) {
      if (row.id) {
        this.$router.push({
          name: "groupEdit",
          query: { id: row.id }
        });
      } else {
        this.$router.push({
          name: "groupAdd"
        });
      }
    },
    manageHandle(row) {
      if (row.projectType == 2) {
        this.$router.push({ name: "groupManage", query: { mgroupID: row.id } });
      }
      if (row.projectType == 1) {
        var defaultMallId = row.mallIdList ? row.mallIdList[0] : null;
        if (defaultMallId) {
          //location.href = "https://" + this.getEnvirement() + ".mallcoo.cn/Mall?mallID=" + defaultMallId;
          //window.open(process.env.VUE_APP_ROOT + "Mall?mallID=" + defaultMallId);
          window.open(`${process.env.VUE_APP_ROOT}a/home/mall/index?mallID=${defaultMallId}`);
        } else {
          this.$router.push({ name: "groupManage", query: { mgroupID: row.id } });
        }
      }
    },
    getEnvirement() {
      var host = location.host;
      if (host.indexOf("mp-t.mallcoo.cn") >= 0) {
        return "mp-t";
      }
      if (host.indexOf("mp-p.mallcoo.cn") >= 0) {
        return "mp-p";
      }
      return "mp";
    }
  }
};
</script>
<style>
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
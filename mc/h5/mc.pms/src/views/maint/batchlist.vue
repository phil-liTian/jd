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
                <el-form-item label="集团">
                  <el-select
                    v-model="searchData.groupId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择集团"
                    filterable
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
                <el-form-item label="项目">
                  <el-select
                    v-model="searchData.mallId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择项目"
                    filterable
                  >
                    <el-option
                      v-for="item in mallBriList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="BI项目组">
                  <el-select
                    v-model="searchData.projectId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择BI项目组"
                    filterable
                  >
                    <el-option
                      v-for="item in projectBriList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="申请人">
                  <el-input
                    v-model="searchData.applyUser"
                    placeholder="请输入"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="申请时间">
                  <el-date-picker
                    v-model="searchData.applyDate"
                    type="daterange"
                    range-separator="至"
                    style="width: 100%"
                    value-format="yyyy-MM-dd"
                    @change="onDateChane"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="审核状态">
                  <el-select
                    v-model="searchData.approveStatus"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="待审核"></el-option>
                    <el-option :value="2" label="通过"></el-option>
                    <el-option :value="3" label="驳回"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="操作类型">
                  <el-select
                    v-model="searchData.actionType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="续保"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchFuc"
                >查询</el-button
              >
              <el-button type="text" round @click="clearSearchData">重置</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-result-box">
          <el-table stripe v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="useType" label="操作类型" width="150">
              <template slot-scope="scope">
                <span v-if="scope.row.actionType == 1">续保</span>
              </template>
            </el-table-column>
            <el-table-column prop="mallId" label="项目ID" width="100">
              <template slot-scope="scope">
                <div v-html="scope.row.mallId > 0 ? scope.row.mallId : '-'" />
              </template>
            </el-table-column>
            <el-table-column prop="mallName" label="项目名称" width="150" />
            <el-table-column prop="groupId" label="集团ID" width="100">
              <template slot-scope="scope">
                <div v-html="scope.row.groupId > 0 ? scope.row.groupId : '-'" />
              </template>
            </el-table-column>
            <el-table-column prop="groupName" label="集团名称" width="150" />
            <el-table-column prop="projectId" label="BI项目组ID" width="100">
              <template slot-scope="scope">
                <div v-html="scope.row.projectId > 0 ? scope.row.projectId : '-'" />
              </template>
            </el-table-column>
            <el-table-column prop="projectName" label="BI项目组名称" width="150" />

            <el-table-column prop="creater" label="申请人" width="150" />
            <el-table-column prop="createTime" label="申请时间" width="150" />
            <el-table-column prop="remark" label="备注" width="150" />
            <el-table-column prop="contractDays" label="使用周期" width="150" />
            <el-table-column prop="amount" label="付费金额" width="150">
              <template slot-scope="scope">
                <div v-html="scope.row.amount > 0 ? scope.row.amount : '-'" />
              </template>
            </el-table-column>
            <el-table-column prop="contractNo" label="合同编号" width="150" />
            <el-table-column prop="approver" label="审核人" width="150" />
            <el-table-column prop="approveTime" label="审核时间" width="150" />
            <el-table-column prop="approveStatus" label="状态" width="150" fixed="right">
              <template slot-scope="scope">
                <span v-if="scope.row.approveStatus == 1">待审核</span>
                <span v-if="scope.row.approveStatus == 2">通过</span>
                <span v-if="scope.row.approveStatus == 3">驳回</span>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="200" fixed="right">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.approveStatus == 1 && checkPermission('ApproveMaint')"
                  @click="$router.push({ name: 'approve', query: { batchId: scope.row.id } })"
                  >审核</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <Pagination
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
import { getMaintBatchPageList } from "@/api/maintbatch";
import { getMallBriList, getGroupBriList, getProjectBriList, getBasicData } from "@/api/service";
import { getProductBriList } from "@/api/product";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {},
      mallBriList: [],
      groupBriList: [],
      projectBriList: [],
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: false
      }
    };
  },
  created() {
    this.LoadSelectData();
    this.getList();
  },
  methods: {
    //加载下拉框数据
    LoadSelectData() {
      //加载商场下拉数据
      getMallBriList().then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.mallBriList = res.d.data;
        }
      });
      //加载集团下拉数据
      getGroupBriList().then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.groupBriList = res.d.data;
        }
      });
      // 加载项目下拉数据
      getProjectBriList().then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.projectBriList = res.d.data;
        }
      });
    },
    searchFuc() {
      this.table.pageData = [];
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.getList();
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
    clearSearchData() {
      this.searchData = {};
      this.searchFuc();
    },
    onDateChane(val) {
      this.searchData.applyStart = val[0] + " 00:00:00";
      this.searchData.applyEnd = val[1] + " 23:59:59";
    },
    getList() {
      var req = {
        ...this.searchData,
        ...{ pageSize: this.table.pageSize, pageIndex: this.table.pageIndex }
      };
      getMaintBatchPageList(req).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.table.pageData = res.d.data.data;
          this.table.total = res.d.data.totalCount;
        }
      });
      this.table.listLoading = false;
    }
  }
};
</script>
<style lang="scss" scoped>
::v-deep .el-table__expanded-cell[class*="cell"] {
  padding: 12px;
}
::v-deep .el-table__expand-icon {
  background: url("../../assets/icon-pluls.png") center center no-repeat;
  .el-icon-arrow-right {
    &::before {
      display: none;
    }
  }
}
::v-deep .el-table__expand-icon--expanded {
  transform: rotate(0deg);
  background: url("../../assets/icon-minus.png") center center no-repeat;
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
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pm-con">
        <div class="mg-search-box">
          <el-form
            ref="searchDataRef"
            :model="searchData"
            label-width="150px"
            size="large"
            class="search-form"
          >
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="活动标识">
                  <el-input
                    v-model="searchData.activityId"
                    style="width: 80%"
                    placeholder="请输入活动标识ID"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input
                    v-model="searchData.mobile"
                    style="width: 80%"
                    placeholder="请输入手机号"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员卡号">
                  <el-input
                    v-model="searchData.cardNo"
                    style="width: 80%"
                    placeholder="请输入会员卡号号"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="search" round @click="searchFuc">查询</el-button>
              <el-button size="small" round @click="resetSearchData">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <!-- <el-button
            plain
            size="small"
            v-if="
              table.pageData.length && checkPermission('HJ_ENERGY_TASK_ENERGY_DETAIL_LIST_EXPORT')
            "
            type="primary"
            @click="listExport"
            >导出明细</el-button
          > -->
        </div>
        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="recordNo" width="160" label="记录编号" />
            <el-table-column prop="activityId" width="160" label="活动ID" />
            <el-table-column prop="userId" width="160" label="用户ID" />
            <el-table-column prop="mobile" width="200" label="手机号" />
            <el-table-column prop="cardNo" width="160" label="会员卡号" />
            <el-table-column prop="cardTitle" width="200" label="原会员卡级" />
            <el-table-column prop="cardTitleAfter" width="200" label="升级后卡级" />
            <el-table-column prop="memberLevel" width="160" label="朗廷会员等级" />
            <el-table-column prop="memberName" width="160" label="朗廷会员名称" />
            <!-- <el-table-column prop="isUpdateCardLevel" width="200" label="是否调整卡级成功">
                  <template slot-scope="{ row }">
              {{ row.isUpdateCardLevel ? "是" : "否" }}
            </template>
            </el-table-column> -->

            <el-table-column prop="createTime" width="200" label="创建时间" />
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <Pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFuncOrder"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { GetActivityRecordList } from "@/api/xtd-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination },
  computed: { ...mapGetters(["mallId"]) },
  data() {
    return {
      searchData: {
        activityId: "",
        cardNo: "",
        mobile: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: false,
        emptyShow: false
      }
    };
  },
  methods: {
    paginationFuncOrder(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.getList();
    },
    searchFuc() {
      this.table.pageIndex = 1;
      this.getList();
    },
    resetSearchData() {
      this.searchData.activityId = "";
      this.searchData.cardNo = "";
      this.searchData.mobile = "";
      this.searchFuc();
    },
    getList() {
      this.table.emptyShow = false;
      this.table.listLoading = true;
      var req = {
        ...this.searchData,
        ...{ pageSize: this.table.pageSize, pageIndex: this.table.pageIndex }
      };
      GetActivityRecordList(req).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.table.pageData = res.d.data.data;
          this.table.total = res.d.data.totalCount;
        }
        this.table.listLoading = false;
      });
    }
  },
  mounted() {
    this.getList();
  }
};
</script>
<style scoped></style>

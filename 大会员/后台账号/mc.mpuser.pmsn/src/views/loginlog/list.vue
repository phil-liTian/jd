<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="searchData" size="large" :model="searchData" label-width="170px" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="商场名称">
                  <el-select v-model="searchData.mallId" style="width: 100%" clearable placeholder="请选择" filterable>
                    <el-option v-for="item in mallIds" :key="item.id" :label="'[' + item.id + ']' + item.name"
                      :value="item.id" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="账号ID">
                  <el-input v-model="searchData.userId" clearable type="number" placeholder="请输入用户完整ID" min="0" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="账号名称">
                  <el-input v-model="searchData.userName" clearable placeholder="用户名、昵称、真实姓名" />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="记录时间">
                  <el-date-picker v-model="searchData.date" :clearable="false" type="daterange" range-separator="至"
                    style="width: 100%" value-format="yyyy-MM-dd" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="操作类型">
                  <el-select v-model="searchData.logType" style="width: 100%" clearable placeholder="请选择">
                    <el-option :value="1" label="登录" />
                    <el-option :value="2" label="登出" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" :disabled="table.listLoading" icon="el-icon-search" round
                @click="searchFuc">搜索</el-button>
              <!-- <el-button size="small" type="text" round @click="clearSearchFuc">清空</el-button> -->
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-result-box hasloading">
          <LoadingArea v-show="table.listLoading" />
          <transition name="fade">
            <el-table v-if="table.pageData && table.pageData.length" ref="multipleTable" :data="table.pageData" stripe>
              <el-table-column prop="userId" label="账号ID" min-width="5%" />
              <el-table-column prop="name" label="账号" min-width="8%" />
              <el-table-column prop="nickName" label="昵称" min-width="8%" />
              <el-table-column prop="realName" label="真实姓名" min-width="8%" />
              <el-table-column prop="mobile" label="手机号" min-width="8%" />
              <el-table-column prop="userType" label="用户类型" min-width="8%">
                <template slot-scope="scope">{{
                  convertUserType(scope.row.userType)
                }}</template>
              </el-table-column>
              <el-table-column prop="mallIdList" label="商场ID" min-width="8%">
                <template slot-scope="scope">{{
                  getMallIdList(scope.row.mallIdList)
                }}</template>
              </el-table-column>
              <el-table-column prop="mallName" label="商场名称" min-width="15%" />
              <el-table-column prop="logType" label="操作" min-width="5%">
                <template slot-scope="scope">
                  <span :class="scope.row.logType == 1 ? 'status-green' : 'status-orange'
                    ">{{ scope.row.logType == 1 ? "登录" : "登出" }}</span>
                </template>
              </el-table-column>
              <el-table-column prop="loginTime" label="记录时间" min-width="10%" />
              <el-table-column prop="loginIp" label="IP地址" min-width="8%" />
            </el-table>
          </transition>
          <EmptyArea v-show="!table.listLoading && !table.pageData.length" />
        </div>

        <div class="mg-pagination-box">
          <el-pagination v-show="table.total > 0" :total="table.total" :page.sync="table.pageIndex"
            :limit.sync="table.pageSize" layout="total, prev, pager, next,jumper" @current-change="paginationFunc" />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getMallListApi } from "@/api/authconfig/login";
import { getPageListApi } from "@/api/loginlog/login";

export default {
  data () {
    return {
      form: {},
      searchData: {
        date: []
      },
      formData: {}, // 表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      mallIds: [],
    };
  },
  created () {
    if (this.$store.getters.userType === 3) {
      this.$router.push({
        name: "noauth",
      });
    }
    this.getMallList();
    this.setCurrentMonthDateRange();
    this.getPageList();
  },
  mounted () {
    // this.getActivity()
  },
  methods: {
    clearTime () {
      this.searchData.date = [

      ];
    },
    setCurrentMonthDateRange () {
      const now = new Date();
      const startOfMonth = new Date(now.getFullYear(), now.getMonth(), 1);
      const endOfMonth = new Date(now.getFullYear(), now.getMonth() + 1, 0);
      console.log(startOfMonth, endOfMonth)
      this.searchData.date = [
        this.getYearMonthDay(startOfMonth),
        this.getYearMonthDay(endOfMonth)
      ];
    },
    getYearMonthDay (date) {
      const year = date.getFullYear();
      const month = date.getMonth() + 1; // 月份从0开始,所以要加1
      const day = date.getDate();
      return `${year}-${month.toString().padStart(2, '0')}-${day.toString().padStart(2, '0')}`;
    },
    getMallIdList (list) {
      let mallIds = "";
      if (list && list.length > 0) {
        list.forEach((item) => {
          if (mallIds) {
            mallIds = mallIds + "," + item;
          } else {
            mallIds = item;
          }
        });
      }
      return mallIds;
    },
    onSubmit () { },
    handleAvatarSuccess () { },
    async getPageList () {
      const requestData = {
        pageIndex: this.table.pageIndex,
        pageSize: this.table.pageSize,
        mallId: this.searchData.mallId,
        userId: this.searchData.userId,
        userName: this.searchData.userName,
        logType: this.searchData.logType,
        startTime: this.searchData.date[0],
        endTime: this.searchData.date[1]
      };
      this.table.listLoading = true;
      try {
        const res = await getPageListApi(requestData);
        if (res.d) {
          this.table.pageData = res.d.data;
          this.table.total = res.d.totalCount;
        }
      } catch (e) {
        this.table.listLoading = false;
        this.table.pageData = [];
        this.table.total = 0;
      }
      this.table.listLoading = false;
    },
    async searchFuc () {
      this.table.pageIndex = 1;
      this.table.pageSize = 10;
      this.table.pageData = [];
      this.getPageList();
    },
    async clearSearchFuc () {
      // this.$refs["searchData"].resetFields();
      this.searchData = {};
      //   this.$nextTick(() => {
      //     this.$refs["searchData"].resetFields();
      //   });
    },
    paginationFunc (currentpage) {
      this.table.pageIndex = currentpage;
      this.getPageList();
    },
    async getMallList () {
      try {
        const res = await getMallListApi();
        if (res.d) {
          this.mallIds = res.d;
        }
      } catch (e) {
        this.mallIds = [];
      }
    },
    convertUserType (satus) {
      switch (satus) {
        case 1:
          return "内部用户";
        case 2:
          return "单商场用户";
        case 3:
          return "单商家用户";
        case 4:
          return "多商场用户";
        case 5:
          return "连锁商户用户";
        case 6:
          return "运营用户";
        case 7:
          return "供应商用户";
        case 8:
          return "集团商场用户";
        default:
          return "未知";
      }
    },
  },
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

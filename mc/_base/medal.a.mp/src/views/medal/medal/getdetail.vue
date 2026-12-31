<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="100px" size="large">
            <el-row :gutter="0">
              <el-col :span="5">
                <el-form-item label="用户ID">
                  <el-input
                    v-model="searchData.userID"
                    placeholder="请输入用户ID"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="5">
                <el-form-item label="会员卡号">
                  <el-input
                    v-model="searchData.mallCardNo"
                    placeholder="请输入会员卡号"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="5">
                <el-form-item label="手机号">
                  <el-input
                    v-model="searchData.mobile"
                    placeholder="请输入手机号"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="9">
                <el-form-item label="获取时间">
                  <el-date-picker
                    v-model="searchData.getTime"
                    type="datetimerange"
                    range-separator="~"
                    start-placeholder="开始时间"
                    end-placeholder="结束时间"
                    style="width: 100%"
                    value-format="yyyy-MM-dd HH:mm:ss"
                    :clearable="false"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24"> </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList">搜索</el-button>
              <el-button size="small" round @click="exprot">Excel导出</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="this.table.pageData"
            ref="multipleTable"
            stripe
          >
            <el-table-column prop="userID" label="用户ID" width="120"></el-table-column>
            <el-table-column prop="mallCardNo" label="会员卡号" width="170"></el-table-column>
            <el-table-column prop="mobile" label="手机号" width="140"></el-table-column>
            <el-table-column prop="createTime" label="获取时间" width="180"></el-table-column>
            <el-table-column label="勋章类型" width="130">
              <template>
                {{ convertmedalType(this.$route.query.type) }}
              </template>
            </el-table-column>
            <el-table-column prop="medalName" label="勋章名称" :show-overflow-tooltip="true">
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.totalCount > 0"
            :total="table.totalCount"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="pagination"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { getMedalAwardList,exportMedalAwardList } from "@/api/medal";
import { mapGetters } from "vuex";
import config from "@/utils/config";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {},
      table: {
        pageIndex: 1,
        pageSize: 10,
        totalCount: 0,
        pageData: [],
        listLoading: true
      }
    };
  },
  created() {
    this.getList();
  },
  computed: {
    ...mapGetters(["mallId", "mallInfo"])
  },
  mounted() {},
  methods: {
    onSubmit() {},
    convertmedalType(type) {
      if (type == 0) {
        return "标准勋章";
      } else if (type == 1) {
        return "升降级勋章";
      }
    },
    async getList() {
      this.table.listLoading = true;
      if (this.searchData.getTime != null) {
        this.searchData.startCreateTime = this.searchData.getTime[0];
        this.searchData.endCreateTime = this.searchData.getTime[1];
      } else {
        this.searchData.startCreateTime = null;
        this.searchData.endCreateTime = null;
      }
      this.searchData.medalID = this.$route.query.id;
      this.searchData.mallID = this.mallId;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      getMedalAwardList(this.searchData)
        .then(res => {
          this.table.listLoading = false;
          if (res.m) {
            this.table.pageData = res.d.data;
            this.table.totalCount = res.d.totalCount;
          } else {
            this.table.pageData = [];
            this.table.totalCount = 0;
          }
        })
        .catch(async () => {
          this.table.listLoading = false;
        });
    },
    async exprot() {
      if (this.searchData.getTime != null) {
        this.searchData.startCreateTime = this.searchData.getTime[0];
        this.searchData.endCreateTime = this.searchData.getTime[1];
      } else {
        this.searchData.startCreateTime = null;
        this.searchData.endCreateTime = null;
      }
      this.searchData.medalID = this.$route.query.id;
      this.searchData.mallID = this.mallId;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.searchData.type=this.$route.query.type;
      exportMedalAwardList(this.searchData)
        .then(res => {
          setTimeout(() => {
            window.open(
              `${config.local}a/home/export/mlist?mallID=${this.mallId}&groupID=6`
            );
          }, 500);
        })
        .catch(async () => {
          this.$message.error("网络错误");
        });
    },
    pagination(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    }
  }
};
</script>
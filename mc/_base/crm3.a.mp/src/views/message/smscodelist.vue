<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div class="pg-search-box">
          <el-form
            ref="form"
            class="search-form"
            size="large"
            label-width="170px"
            :rules="rules"
            :model="form"
          >
            <el-row>
              <el-col :span="8">
                <el-form-item label="手机号" prop="mobile">
                  <el-input v-model="form.mobile" placeholder="请输入手机号" clearable />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item>
                  <el-button size="small" icon="el-icon-search" round @click="searchHandle()"
                    >搜索</el-button
                  >
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>

        <div v-if="checkPermission('BonusPreClearingList')" class="btns-box" />
        <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <el-table v-if="tableData.length" ref="table" :data="tableData" stripe>
              <el-table-column prop="id" label="编号" width="100px" />
              <el-table-column
                v-if="pageType == 1"
                prop="projectName"
                label="开卡商场"
                width="220px"
              >
                <template slot-scope="scope">
                  <span>{{ scope.row.projectName == null ? "--" : scope.row.projectName }}</span>
                </template>
              </el-table-column>
              <el-table-column prop="mobile" label="手机号码" width="150px" />
              <el-table-column prop="content" label="短信内容" />
              <el-table-column prop="sendResult" label="发送结果" width="140px" />
              <el-table-column prop="smsType" label="短信类型" width="120px">
                <template slot-scope="scope">
                  <span>{{ smsCodeType[scope.row.smsType] }}</span>
                </template>
              </el-table-column>
              <el-table-column prop="code" label="验证码" width="120px" />
              <el-table-column prop="createTime" label="发送时间" width="180px" />
            </el-table>
          </transition>
          <EmptyArea v-show="!loading && !tableData.length" />
        </div>

        <div v-if="total" class="pg-pagination-box">
          <el-pagination
            :current-page.sync="pageIndex"
            :page-size="pageSize"
            layout="total, prev, pager, next"
            :total="total"
            @current-change="handleCurrentChange"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getSmsCodeList } from "@/api/message/index";
import { smsCodeType } from "@/utils/enum";

export default {
  name: "",
  props: {},
  data() {
    return {
      pageType: 1, // 页面类型 1：集团层，2：项目层
      smsCodeType,
      form: {
        mobile: ""
      },
      prePageIndex: 1,
      pageIndex: 1,
      pageSize: 10,
      total: 0,
      loading: true,
      tableData: [],
      rules: {}
    };
  },
  computed: {},
  watch: {},
  activated() {
    this.getList();
  },
  created() {},
  mounted() {
    this.pageType = this.$route.query.projectId > 0 ? 2 : 1;
    this.getList();
  },
  methods: {
    searchHandle() {
      this.pageIndex = 1;
      this.prePageIndex = 1;
      this.total = 0;
      this.tableData = [];
      this.loading = true;
      this.getList();
    },
    getList(data) {
      const { groupId, projectId } = this.$route.query;
      let { pageIndex, pageSize, prePageIndex } = this,
        submitdata = {
          ...this.form,
          groupId: Number(groupId),
          projectId: Number(projectId),
          pageIndex,
          pageSize,
          prePageIndex
        };
      data = data || submitdata;
      getSmsCodeList(data)
        .then(res => {
          this.loading = false;
          if (res && res.bizCode == 1) {
            this.tableData = res.data.list;
            this.total = res.data.totalCount;
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(error => {
          this.loading = false;
        });
    },
    handleCurrentChange(currentpage) {
      this.pageIndex = currentpage;
      this.prePageIndex = currentpage;
      this.loading = true;
      this.getList();
    }
  }
};
</script>
<style scoped>
</style>

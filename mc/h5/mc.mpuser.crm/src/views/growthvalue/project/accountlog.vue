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
            label-width="170px"
            size="large"
            class="search-form"
            :rules="rules"
            :model="searchData"
          >
            <el-row :gutter="20">
              <el-col :span="8">
                <el-form-item label="用户" prop="keyword">
                  <el-input
                    v-model="searchData.keyword"
                    autocomplete="off"
                    placeholder="手机号/会员卡号"
                    maxlength="50"
                    clearable
                    @input="inputHandle"
                  />
                </el-form-item>
              </el-col>
              <!-- <el-col :span="8">
                <el-form-item label="会员池">
                  <el-select
                    v-model="searchData.memberPoolId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option
                      v-for="item in poolsOptions"
                      :key="item.id"
                      :label="item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col> -->
            </el-row>

            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchHandle"
                >搜索</el-button
              >
            </el-form-item>
          </el-form>
        </div>

        <div class="pg-operation-box">
          <el-button
            v-if="checkPermission('GvUserAccountProjectExport')"
            icon="el-icon-download"
            plain
            size="small"
            type="primary"
            @click="exportHandle"
            >导出</el-button
          >
        </div>
        
        <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <el-table v-if="tableData.length" ref="multipleTable" :data="tableData" stripe>
              <el-table-column prop="mobile" label="手机号" />
              <el-table-column prop="cardNo" label="会员卡号" />
              <el-table-column prop="memberPoolId" label="会员池ID" />
              <el-table-column prop="memberPoolName" label="会员池名称" />
              <el-table-column prop="consumeGrowthValue" label="消费成长值" />
              <el-table-column label="不动产成长值" :formatter="(row) => row.isAssetAccount === 1 ? row.assetGrowthValue : '-'" />
              <el-table-column label="更新时间" prop="updateTime" width="160" />
            </el-table>
          </transition>
          <EmptyArea v-show="!loading && !tableData.length" />
        </div>
        <div v-if="total" class="pg-pagination-box">
          <el-pagination
            :current-page.sync="currentPage"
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
import { mapGetters } from "vuex";
import { getAccounts, exportProjectAccounts } from "@/api/growthvalue/index";
import { getGroupPool } from "@/api/project";
import { statusClass } from "@/utils/enum";

export default {
  name: "GvAccountList",
  data() {
    return {
      searchData: {
        memberPoolId: "",
        keyword: ""
      },
      rules: {
        keyword: [{ required: false, message: "请输入手机号/会员卡号", trigger: "focus" }]
      },
      poolsOptions: [],
      prePageIndex: 1,
      pageIndex: 1,
      pageSize: 10,
      currentPage: 1,
      total: 0,
      loading: true,
      tableData: [],
      statusClass,
      bizStatusMap: {
        0: "未设置",
        1: "正常",
        2: "冻结",
        3: "删除"
      }
    };
  },
  activated() {
    this.getMemberpoolsList();
  },
  mounted() {
    this.getMemberpoolsList();
  },
  computed: {
    // 获取groupId
    ...mapGetters(["groupId", "projectId"])
  },
  methods: {
    inputHandle(val) {
      // 输入处理逻辑
    },
    getMemberpoolsList() {
      const { groupId } = this,
        data = { groupId };
      getGroupPool(data)
        .then(res => {
          if (res && res.bizCode == 1) {
            this.poolsOptions = res.data.filter(f => f.businessType == 1 || f.businessType == 3);
            this.getAccounts();
          }
        })
        .catch(res => {});
    },
    searchHandle() {
      this.$refs.form.validate(valid => {
        if (!valid) {
          return false;
        }
        this.total = 0;
        this.loading = true;
        this.tableData = [];
        this.prePageIndex = 1;
        this.pageIndex = 1;
        this.currentPage = 1;
        this.getAccounts();
      });
    },

    async getAccounts() {
        let { prePageIndex, pageIndex, pageSize, searchData } = this,
          submitdata = {
            ...searchData,
            groupId: this.$store.getters.groupId,
            projectId: this.$store.getters.projectId,
            prePageIndex,
            pageIndex,
            pageSize
          };

        let res = await getAccounts(submitdata);
        
        // 由于request拦截器已经处理了响应，直接使用返回的数据
        let { bizCode, data, msg } = res || {};
        let { list, totalCount } = data || {};
        
        if (bizCode != 1) {
          this.$message({
            message: msg || "请求失败",
            type: "warning"
          });
        }
        this.loading = false;
        this.total = totalCount || 0;
        this.tableData = list || [];
    },

    handleCurrentChange(currentpage) {
      this.pageIndex = currentpage;
      this.prePageIndex = currentpage;
      this.loading = true;
      this.getAccounts();
    },
    exportHandle() {
      this.$showExport
        .show({
          totalNum: -1
        })
        .then(res => {
          if (res.type) {
            this.exportAccounts(res.type);
          }
        });
    },
    async exportAccounts(exportCount) {
      let { pageIndex, searchData, groupId, projectId} = this,
        submitdata = {
          ...searchData,
          pageIndex,
          pageSize: exportCount,
          groupId,
          projectId
        };
      let res = await exportProjectAccounts(submitdata),
        { bizCode, data, msg } = res || {};
      if (bizCode == 1) {
        if (data) {
          const that = this,
            { groupId } = this;
          this.$confirm("任务生成成功, 是否前往下载中心?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "success"
          })
            .then(() => {
              that.$router.push({
                name: "exportList",
                query: { orgId: groupId }
              });
            })
            .catch(() => {});
        } else {
          this.$message({
            message: msg,
            type: "warning",
            onClose: () => {}
          });
        }
      }
    }
  }
};
</script>

<style lang="scss" scoped>
::v-deep.el-input-number .el-input__inner {
  text-align: left;
}
</style>
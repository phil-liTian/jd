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
                <el-form-item label="积分池" prop="bonusPoolId">
                  <el-select
                    v-model="form.bonusPoolId"
                    style="width: -webkit-fill-available"
                    filterable
                    clearable
                  >
                    <el-option
                      v-for="item in bonusPoolList"
                      :key="item.id"
                      :value="item.id"
                      value-key="id"
                      :label="item.name"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="导出日期" prop="createTime">
                  <el-date-picker
                    v-model="form.createTime"
                    clearable
                    type="daterange"
                    range-separator="至"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    :default-time="['00:00:00', '23:59:59']"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item>
                  <el-button
                    size="small"
                    icon="el-icon-search"
                    round
                    @click="searchHandle()"
                  >搜索</el-button>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>

        <div v-if="checkPermission('BonusPreClearingList')" class="btns-box" />
        <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <el-table v-if="tableData.length" ref="multipleTable" :data="tableData" stripe>
              <el-table-column prop="id" label="导出编号" min-width="100" />
              <el-table-column prop="creater" label="导出账号" min-width="160" />
              <el-table-column prop="bonusPoolName" label="积分池" min-width="160">
                <template
                  slot-scope="{ row }"
                >{{ row.bonusPoolName }} ({{ row.bonusPoolId }})</template>
              </el-table-column>
              <el-table-column prop="beginTime" label="统计时间" min-width="200">
                <template slot-scope="{ row }">{{
                  row.createrType == 2
                    ? "按积分清零规则清零时间点分段统计"
                    : "统计" + row.endTime + "前过期的积分"
                }}</template>
              </el-table-column>
              <el-table-column prop="createTime" label="导出时间" min-width="160" />
              <el-table-column prop="createrStatus" label="状态" min-width="140">
                <template slot-scope="scope">
                  <span :class="reportStatusClass[scope.row.createrStatus]">
                    {{ reportStatus[scope.row.createrStatus] }}
                  </span>
                </template>
              </el-table-column>
              <el-table-column label="操作" min-width="140" fixed="right">
                <template slot-scope="scope">
                  <el-button
                    v-if="checkPermission('BonusPreClearingList') && scope.row.createrStatus == 3"
                    type="text"
                    size="small"
                    @click="download(scope.row.id)"
                  >下载</el-button>
                </template>
              </el-table-column>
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
import { getGroupPool } from "@/api/project/index";
import { parseTime } from "@/utils/index";
import { getBonusClearList, addBonusPreClearingExportTask } from "@/api/report/index";
import { reportStatus, reportStatusClass } from "@/utils/enum";

const formSource = {
  bonusPoolId: "",
  createTime: ""
};
export default {
  data() {
    return {
      bonusPoolList: [],
      form: { ...formSource },
      rules: {},
      prePageIndex: 1,
      pageIndex: 1,
      pageSize: 10,
      currentPage: 1,
      total: 0,
      loading: true,
      tableData: [],
      reportStatus,
      reportStatusClass
    };
  },
  activated() {
    this.getList();
  },
  created() {},
  computed: {
    ...mapGetters(["groupId"])
  },
  mounted() {
    this.getGroupPool();
    this.getList();
  },
  methods: {
    // 获取集团下面的业务池
    getGroupPool() {
      const { groupId } = this;
      getGroupPool({ groupId }).then(res => {
        let { data = [] } = res || {};
        data = data.filter(item => {
          // 2是积分池
          return item.businessType == 2 || item.businessType == 3;
        });
        this.bonusPoolList = data;
      });
    },
    getList(data) {
      let { pageIndex, pageSize, currentPage, prePageIndex, groupId } = this,
        submitdata = {
          ...this.form,
          groupId,
          pageIndex,
          pageSize,
          currentPage,
          prePageIndex
        };
      data = data || submitdata;
      getBonusClearList(data)
        .then(res => {
          this.loading = false;
          if (res && res.bizCode == 1) {
            this.tableData = res.data.list;
            this.total = res.data.totalCount;
          }
        })
        .catch(error => {
          this.loading = false;
        });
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

        const createTimeStart =
          this.form.createTime && this.form.createTime[0]
            ? parseTime(this.form.createTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
            : "";
        const createTimeEnd =
          this.form.createTime && this.form.createTime[1]
            ? parseTime(this.form.createTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
            : "";

        let { pageIndex, pageSize, currentPage, prePageIndex, groupId } = this,
          data = {
            bonusPoolId: this.form.bonusPoolId,
            createTimeStart,
            createTimeEnd,
            pageIndex,
            pageSize,
            currentPage,
            prePageIndex,
            groupId
          };

        this.getList(data);
      });
    },
    handleCurrentChange(currentpage) {
      this.pageIndex = currentpage;
      this.prePageIndex = currentpage;
      this.loading = true;
      this.getList();
    },
    parseTime(time) {
      return parseTime(time, "{y}-{m}-{d}");
    },
    // 下载
    download(id) {
      addBonusPreClearingExportTask({
        reportId: id
      })
        .then(res => {
          if (res && res.bizCode == 1) {
            const that = this,
              { groupId } = this;
            this.$confirm("任务生成成功, 是否前往下载中心?", "提示", {
              confirmButtonText: "确定",
              cancelButtonText: "取消",
              type: "info"
            }).then(() => {
              const appId = that.$route.query.appId;
              that.$router.push({
                name: "exportList",
                query: { orgId: groupId, appId }
              });
            });
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(error => {
          this.$message.error(error.msg);
        });
    }
  }
};
</script>
<style scoped>
</style>

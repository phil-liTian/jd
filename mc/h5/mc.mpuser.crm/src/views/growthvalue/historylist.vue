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
                <el-form-item label="手机号" prop="keyword">
                  <el-input
                    v-model="searchData.keyword"
                    autocomplete="off"
                    placeholder="手机号"
                    maxlength="50"
                    clearable
                    @input="inputHandle"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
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
              </el-col>
            
              <el-col :span="8">
                <el-form-item label="变动时间" prop="createTime">
                  <el-date-picker
                    v-model="searchData.createTime"
                    type="datetimerange"
                    range-separator="至"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    :default-time="['00:00:00', '23:59:59']"
                    align="right"
                    style="width: 100%"
                    :picker-options="pickerOptions"
                  />
                </el-form-item>
              </el-col>

               <el-col :span="8">
                <el-form-item label="变动类型">
                  <el-select
                    v-model="searchData.changeType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="消费" />
                    <el-option :value="2" label="不动产" />
                    <el-option :value="3" label="过期-消费" />
                    <el-option :value="4" label="过期-不动产" />
                    <el-option :value="5" label="退回-消费" />
                    <el-option :value="6" label="退回-不动产" />
                  </el-select>
                </el-form-item>
              </el-col>

               <el-col :span="8">
                <el-form-item label="消费场景">
                  <el-select
                    v-model="searchData.consumeScene"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option
                      v-for="item in consumeScenes"
                      :key="item.label"
                      :label="item.label"
                      :value="item.value"
                    />
                  </el-select>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="过期时间" prop="expireTime">
                  <el-date-picker
                    v-model="searchData.expireTime"
                    type="datetimerange"
                    range-separator="至"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    :default-time="['00:00:00', '23:59:59']"
                    align="right"
                    style="width: 100%"
                    :picker-options="pickerOptions"
                  />
                </el-form-item>
              </el-col>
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
            v-if="checkPermission('GvUserHistoryGroupExport') && total"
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
              <el-table-column prop="projectName" label="项目名称"/>
              <el-table-column prop="mobile" label="手机号" />
              <el-table-column prop="cardNo" label="会员卡号"/>
              <el-table-column prop="memberPoolId" label="会员池ID"/>
              <el-table-column prop="memberPoolName" label="会员池名称"/>
              <el-table-column label="变动类型">
                <template slot-scope="scope">
                  {{ changeTypeEnum[scope.row.changeType] }}
                </template>
              </el-table-column>
              <el-table-column prop="growthValue" label="变动成长值"/>
              <el-table-column prop="createTime" label="变动时间"/>
              <el-table-column prop="expireTime" label="过期时间"/>
              <el-table-column prop="consumeSceneName" label="消费场景"/>
              <el-table-column prop="ruleName" label="规则名称"/>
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
import { getHistorys, exportGroupHistory} from "@/api/growthvalue/index";
import { getDictionaryCode } from "@/api/dictionary";
import { getGroupPool } from "@/api/project";
import { statusClass } from "@/utils/enum";
import { parseTime } from "@/utils/index";

export default {
  name: "GvHistoryList",
  data() {
    // 获取最近三个月的时间范围（精确到90天）
    const now = new Date();
    const startOfDay = new Date(now.getFullYear(), now.getMonth(), now.getDate(), 0, 0, 0);
    const threeMonthsAgo = new Date(startOfDay.getTime() - 90 * 24 * 60 * 60 * 1000); // 90天前
    const endOfDay = new Date(now.getFullYear(), now.getMonth(), now.getDate(), 23, 59, 59);
    
    return {
      searchData: {
        keyword: "",
        memberPoolId: "",
        changeType: "",
        createTimeStart: "",
        createTimeEnd: "",
        createTime: [threeMonthsAgo, endOfDay],
        expireTimeStart: "",
        expireTimeEnd: "",
        expireTime: "",
        consumeScene: null
      },
      rules: {},
      poolsOptions: [],
      consumeScenes: [],
      prePageIndex: 1,
      pageIndex: 1,
      pageSize: 10,
      currentPage: 1,
      total: 0,
      loading: true,
      tableData: [],
      statusClass,
      pickerMinDate: null,
      pickerMaxDate: null,
      day90: 90 * 24 * 3600 * 1000,
      datePickLimit: true,
      pickerOptions: {
        onPick: ({ maxDate, minDate }) => {
          if (minDate && this.pickerMinDate) {
            this.pickerMinDate = null;
          } else if (minDate) {
            this.pickerMinDate = minDate.getTime();
          }
        },
        disabledDate: time => {
          if (this.pickerMinDate && this.datePickLimit) {
            return (
              time.getTime() > this.pickerMinDate + this.day90 ||
              time.getTime() < this.pickerMinDate - this.day90
            );
          }
          return false;
        }
      },
      // 变动类型枚举
      changeTypeEnum: {
        1: '消费',
        2: '不动产',
        3: '过期-消费',
        4: '过期-不动产',
        5: '退回-消费',
        6: '退回-不动产'
      },
      // 逻辑状态枚举
      bizStatusEnum: {
        0: '未设置',
        1: '正常',
        2: '冻结',
        3: '删除'
      }
    };
  },
  activated() {
    this.getMemberpoolsList();
  },
  mounted() {
    this.getMemberpoolsList();
    this.getConsumeScenes();
  },
  computed: {
    ...mapGetters(["groupId"])
  },
  methods: {
    getConsumeScenes(){
      getDictionaryCode(999)
        .then(res => {
          if (res && res.bizCode == 1) {
            this.consumeScenes = res.data;
          }
        })
        .catch(res => {});
    },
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
            this.getHistoryList();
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
        this.getHistoryList();
      });
    },
    async getHistoryList() {
      const createTimeStart =
        this.searchData.createTime && this.searchData.createTime[0]
          ? parseTime(this.searchData.createTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const createTimeEnd =
        this.searchData.createTime && this.searchData.createTime[1]
          ? parseTime(this.searchData.createTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      
      const expireTimeStart =
        this.searchData.expireTime && this.searchData.expireTime[0]
          ? parseTime(this.searchData.expireTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const expireTimeEnd =
        this.searchData.expireTime && this.searchData.expireTime[1]
          ? parseTime(this.searchData.expireTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";

      let { prePageIndex, pageIndex, pageSize, searchData, groupId } = this,
        submitdata = {
          ...searchData,
          createTimeStart,
          createTimeEnd,
          expireTimeStart,
          expireTimeEnd,
          groupId: this.$store.getters.groupId,
          prePageIndex,
          pageIndex,
          pageSize
        };

      let res = await getHistorys(submitdata),
        { bizCode, data, msg } = res || {},
        { list, totalCount } = data || {};
      if (bizCode != 1) {
        this.$message({
          message: msg,
          type: "warning"
        });
      }
      this.loading = false;
      this.total = totalCount;
      this.tableData = list || [];
    },
    handleCurrentChange(currentpage) {
      this.pageIndex = currentpage;
      this.prePageIndex = currentpage;
      this.loading = true;
      this.getHistoryList();
    },
    exportHandle() {
      this.$showExport
        .show({
          totalNum: -1
        })
        .then(res => {
          if (res.type) {
            this.exportHistorys(res.type);
          }
        });
    },
    async exportHistorys(exportCount) {
      const createTimeStart =
        this.searchData.createTime && this.searchData.createTime[0]
          ? parseTime(this.searchData.createTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const createTimeEnd =
        this.searchData.createTime && this.searchData.createTime[1]
          ? parseTime(this.searchData.createTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      
      const expireTimeStart =
        this.searchData.expireTime && this.searchData.expireTime[0]
          ? parseTime(this.searchData.expireTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const expireTimeEnd =
        this.searchData.expireTime && this.searchData.expireTime[1]
          ? parseTime(this.searchData.expireTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";

      let { pageIndex, pageSize, searchData, groupId, projectId } = this,
        submitdata = {
          ...searchData,
          pageIndex,
          pageSize: exportCount,
          groupId: this.$store.getters.groupId,
          projectId: this.$store.getters.projectId,
          createTimeStart,
          createTimeEnd,
          expireTimeStart,
          expireTimeEnd
        };
      
      let res = await exportGroupHistory(submitdata),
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
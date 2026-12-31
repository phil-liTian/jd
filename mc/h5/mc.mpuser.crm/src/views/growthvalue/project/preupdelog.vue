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
              <el-col :span="8">
                <el-form-item label="执行时间" prop="runTime">
                  <el-date-picker
                    v-model="searchData.runTime"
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
            <el-row :gutter="20">
              <el-col :span="8">
                <el-form-item label="是否降级">
                  <el-select
                    v-model="searchData.gradeType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="升级" />
                    <el-option :value="2" label="降级" />
                    <el-option :value="3" label="保级" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="当前等级">
                  <el-select
                    v-model="searchData.currentCardTypeId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option-group
                      v-for="item in membercard"
                      :key="item.memberPoolId"
                      :label="item.memberPoolName"
                    >
                      <el-option
                        v-for="card in item.memberCardConfigs"
                        :key="card.id"
                        :label="card.title"
                        :value="card.id"
                      />
                    </el-option-group>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="预定级卡级">
                  <el-select
                    v-model="searchData.afterId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option-group
                      v-for="item in membercard"
                      :key="item.memberPoolId"
                      :label="item.memberPoolName"
                    >
                      <el-option
                        v-for="card in item.memberCardConfigs"
                        :key="card.id"
                        :label="card.title"
                        :value="card.id"
                      />
                    </el-option-group>
                  </el-select>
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
            v-if="checkPermission('GvPreUpdeProjectExport')"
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
              <el-table-column prop="mobile" label="手机号"/>
              <el-table-column prop="cardNo" label="会员卡号"/>
              <el-table-column prop="memberPoolId" label="会员池ID"/>
              <el-table-column label="会员池名称" min-width="90">
                <template slot-scope="scope">
                  {{ scope.row.memberPoolName
                  }}{{ scope.row.memberPoolId ? "(" + scope.row.memberPoolId + ")" : "" }}
                </template>
              </el-table-column>
              <el-table-column prop="consumeExpireGrowthValue" label="到期后可用成长值（消费)" min-width="185" />
              <el-table-column prop="consumeTitleAfter" label="到期后消费定级" />
              <el-table-column label="到期后可用成长值(不动产)" min-width="185">
                <template slot-scope="scope">
                  {{ scope.row.isAssetAccount !== null && scope.row.isAssetAccount === 1 ? scope.row.assetExpireGrowthValue : '-' }}
                </template>
              </el-table-column>
              <el-table-column label="到期后不动产定级" min-width="90">
                <template slot-scope="scope">
                  {{ scope.row.isAssetAccount !== null && scope.row.isAssetAccount === 1 ? scope.row.assetTitleAfter : '-' }}
                </template>
              </el-table-column>
              <el-table-column prop="currentTitle" label="当前卡级"  />
              <el-table-column prop="endTime" label="卡级有效期" min-width="90"/>
              <el-table-column label="预定级类型" >
                <template slot-scope="scope">
                  {{ currentRatingEnum[scope.row.currentRating] }}
                </template>
              </el-table-column>
              <el-table-column prop="titleAfter" label="预定级卡级" />
              <el-table-column label="预计执行" >
                <template slot-scope="scope">
                  {{ gradeTypeEnum[scope.row.gradeType] }}
                </template>
              </el-table-column>
              <el-table-column label="执行时间" prop="runTime" />
              <el-table-column label="更新时间" prop="updateTime" />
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
import { getPreupdeList, exportProjectPreupdeList } from "@/api/growthvalue/index";
import { getMemberCard } from "@/api/user/index";
import { getGroupPool } from "@/api/project";
import { parseTime } from "@/utils/index";

export default {
  name: "PreupdeList",
  data() {
    return {
      searchData: {
        keyword: "",
        memberPoolId: "",
        runTimeStart: "",
        runTimeEnd: "",
        runTime: "",
        gradeType: "",
        currentCardTypeId: "",
        afterId: ""
      },
      rules: {},
      poolsOptions: [],
      prePageIndex: 1,
      pageIndex: 1,
      pageSize: 10,
      currentPage: 1,
      total: 0,
      loading: true,
      tableData: [],
      membercard: [],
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
      // 枚举定义
      currentRatingEnum: {
        0: "未设置",
        1: "消费",
        2: "不动产"
      },
      gradeTypeEnum: {
        0: "未设置",
        1: "升级",
        2: "降级",
        3: "保级"
      }
    };
  },
  activated() {
    this.getMemberpoolsList();
    this.getMemberCard();
  },
  mounted() {
    this.getMemberpoolsList();
    this.getMemberCard();
  },
  computed: {
    ...mapGetters(["groupId", "projectId"])
  },
  methods: {
    getMemberpoolsList() {
      const { groupId } = this,
        data = { groupId };
      getGroupPool(data)
        .then(res => {
          if (res && res.bizCode == 1) {
            this.poolsOptions = res.data.filter(f => f.businessType == 1 || f.businessType == 3);
            this.getPreupdeList();
          }
        })
        .catch(res => {});
    },
    // 获取会员卡等级
    getMemberCard() {
      const groupId = this.groupId;
      const projectId = this.$store.getters.projectId;
      getMemberCard({ groupId, projectId }).then(res => {
        const { data } = res || {};
        this.membercard = data;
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
        this.getPreupdeList();
      });
    },
    async getPreupdeList() {
      const runTimeStart =
        this.searchData.runTime && this.searchData.runTime[0]
          ? parseTime(this.searchData.runTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const runTimeEnd =
        this.searchData.runTime && this.searchData.runTime[1]
          ? parseTime(this.searchData.runTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";

      let { prePageIndex, pageIndex, pageSize, searchData, groupId } = this,
        submitdata = {
          ...searchData,
          runTimeStart,
          runTimeEnd,
          groupId: this.$store.getters.groupId,
          projectId: this.$store.getters.projectId,
          prePageIndex,
          pageIndex,
          pageSize
        };

      let res = await getPreupdeList(submitdata),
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
      this.getPreupdeList();
    },
    exportHandle() {
      this.$showExport
        .show({
          totalNum: -1
        })
        .then(res => {
          if (res.type) {
            this.exportPreupdeList(res.type);
          }
        });
    },
    async exportPreupdeList(exportCount) {
      const runTimeStart =
        this.searchData.runTime && this.searchData.runTime[0]
          ? parseTime(this.searchData.runTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const runTimeEnd =
        this.searchData.runTime && this.searchData.runTime[1]
          ? parseTime(this.searchData.runTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";

      let { pageIndex, searchData, groupId, projectId} = this,
        submitdata = {
          ...searchData,
          pageIndex,
          pageSize: exportCount,
          groupId,
          projectId,
          runTimeStart,
          runTimeEnd
        };
      
      let res = await exportProjectPreupdeList(submitdata),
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
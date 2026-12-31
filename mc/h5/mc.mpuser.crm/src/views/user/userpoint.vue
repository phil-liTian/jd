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
              <!-- <el-col :span="8">
                <el-form-item label="用户ID" prop="userId">
                  <el-input
                    v-model="searchData.userId"
                    autocomplete="off"
                    maxlength="20"
                    placeholder="请输入用户ID"
                    clearable
                    @input="inputHandle"
                  />
                </el-form-item>
              </el-col> -->
              <el-col :span="8">
                <el-form-item label="手机号" prop="mobile">
                  <el-input
                    v-model="searchData.mobile"
                    clearable
                    maxlength="20"
                    autocomplete="off"
                    placeholder="请输入手机号"
                    @input="inputHandle"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="积分池">
                  <el-select
                    v-model="searchData.bonusPoolId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option
                      v-for="item in bonusPools"
                      :key="item.id"
                      :value="item.id"
                      :label="item.name"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="剩余可用积分">
                  <div style="display: flex; width: 100%">
                    <el-input-number
                      v-model="searchData.bonusStart"
                      clearable
                      :min="0"
                      :controls="false"
                    />
                    <span class="mg-l-10 mg-r-10">到</span>
                    <el-input-number
                      v-model="searchData.bonusEnd"
                      clearable
                      :min="0"
                      :controls="false"
                    />
                  </div>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="注册时间" prop="createTime">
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
            </el-row>

            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchHandle"
                >搜索</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div v-if="checkPermission('UserBonusListExport') && total" class="pg-operation-box">
          <el-button icon="el-icon-download" plain size="small" type="primary" @click="exportHandle"
            >导出</el-button
          >
        </div>
        <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <el-table
              v-if="tableData.length"
              ref="multipleTable"
              v-loading="loading"
              :data="tableData"
              stripe
            >
              <!-- <el-table-column prop="userId" label="用户ID" /> -->
              <el-table-column prop="mobile" label="手机号" />
              <el-table-column label="积分池ID" prop="bonusPoolId" />
              <el-table-column label="积分池名称" prop="bonusPoolName" />
              <el-table-column label="剩余可用积分">
                <template slot-scope="scope">
                  <span>{{ scope.row.bonus }}</span>
                </template>
              </el-table-column>
              <el-table-column label="即将清零积分" prop="clearBonus" />
              <el-table-column label="清零时间" prop="clearTime" min-width="100" />
              <el-table-column label="注册时间" prop="createTime" min-width="100" />
              <el-table-column label="更新时间" prop="updateTime" min-width="100" />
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
import { getPoints, exportPoints } from "@/api/user/index";
import { getGroupPool } from "@/api/project/index";
import { validateUserId } from "@/utils/validate";
import { parseTime, validTime } from "@/utils/index";

export default {
  data() {
    const checkCreateTime = (rule, value, callback) => {
      if (this.searchData.userId || this.searchData.mobile || this.esSearch) {
        callback();
      } else {
        if (value) {
          callback();
        } else {
          callback(new Error("请输入"));
        }
      }
    };
    return {
      searchData: {
        userId: "",
        mobile: "",
        bonusPoolId: "",
        bonusStart: undefined,
        bonusEnd: undefined,
        createTime: ""
      },
      rules: {
        mobile: [{ required: false, message: "请输入手机号", trigger: "foucus" }],
        userId: [{ validator: validateUserId, trigger: "foucus" }],
        createTime: [{ validator: checkCreateTime, trigger: "blur" }]
      },
      lastId: null,
      prePageIndex: 1,
      pageIndex: 1,
      pageSize: 10,
      currentPage: 1,
      total: 0,
      loading: true,
      bonusPools: [],
      tableData: [],
      pickerMinDate: null,
      pickerMaxDate: null,
      day31: 31 * 24 * 3600 * 1000,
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
          if (this.pickerMinDate && this.datePickLimit && !this.esSearch) {
            return (
              time.getTime() > this.pickerMinDate + this.day31 ||
              time.getTime() < this.pickerMinDate - this.day31
            );
          }
          return false;
        }
      }
    };
  },
  mounted() {
    this.initCreateTimeRange();
    this.getGroupPool();
    this.getPoints();
  },
  computed: {
    ...mapGetters(["groupId", "esSearch"]),
    dataSource() {
      return dataSource;
    },
    originSystem() {
      return originSystem;
    }
  },
  methods: {
    inputHandle(val) {
      if (!this.esSearch) {
        if (val && val != "") {
          this.datePickLimit = false;
          this.searchData.createTime = null;
        } else {
          this.initCreateTimeRange();
          this.datePickLimit = true;
        }
      }
    },
    // 初始化开卡时间范围为31天
    initCreateTimeRange() {
      if (!this.esSearch) {
        const dayEnd = new Date(
          new Date(new Date().toLocaleDateString()).getTime() + 24 * 60 * 60 * 1000 - 1
        );
        const dayStart = new Date(
          new Date(new Date().toLocaleDateString()).setDate(dayEnd.getDate() - 31)
        );
        this.searchData.createTime = [dayStart, dayEnd];
      } else {
        this.datePickLimit = false;
      }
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
        this.lastId = null;
        this.getPoints();
      });
    },
    getPoints() {
      const createTimeStart =
        this.searchData.createTime && this.searchData.createTime[0]
          ? parseTime(this.searchData.createTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const createTimeEnd =
        this.searchData.createTime && this.searchData.createTime[1]
          ? parseTime(this.searchData.createTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";

      let { groupId } = this,
        { lastId, pageIndex, pageSize, prePageIndex, searchData } = this,
        submitdata = {
          ...searchData,
          lastId,
          pageIndex,
          prePageIndex,
          pageSize,
          groupId,
          createTimeStart,
          createTimeEnd
        };

      getPoints(submitdata).then(res => {
        let { bizCode, data, msg } = res || {},
          { list = [], totalCount } = data || {};

        this.total = totalCount;
        this.tableData = list;
        this.loading = false;
        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning"
          });
        }
      });
    },
    handleCurrentChange(currentpage) {
      this.prePageIndex = this.pageIndex;
      this.pageIndex = currentpage;
      if (this.pageIndex > this.prePageIndex) {
        this.lastId = this.tableData ? this.tableData[this.tableData.length - 1].id : null;
      }
      if (this.pageIndex < this.prePageIndex) {
        this.lastId = this.tableData ? this.tableData[0].id : null;
      }
      this.loading = true;

      this.getPoints();
    },
    createMember() {
      this.$router.push({
        name: "addGroup"
      });
    },
    // 获取集团下面的业务池
    getGroupPool() {
      const { groupId } = this;
      getGroupPool({ groupId }).then(res => {
        let { data = [] } = res || {};
        data = data.filter(item => {
          // 2是积分池
          return item.businessType == 2 || item.businessType == 3;
        });
        this.bonusPools = data;
      });
    },
    // 开始积分
    pointStartHandle(res) {
      const { bonusEnd } = this.searchData,
        startage = Number(res);
      if (startage >= bonusEnd) {
        const endage = startage + 1;
        this.searchData.bonusEnd = endage;
      }
    },
    // 结束积分
    pointEndHandle(res) {
      const { bonusStart } = this.searchData,
        endage = Number(res);
      if (endage <= bonusStart) {
        const startage = endage - 1 > 0 ? endage - 1 : 0;
        this.searchData.bonusStart = startage;
      }
    },
    exportHandle() {
      this.$showExport
        .show({
          totalNum: -1
        })
        .then(res => {
          if (res.type) {
            this.exportPoints(res.type);
          }
        });
    },
    async exportPoints(exportCount) {

      const createTimeStart =
        this.searchData.createTime && this.searchData.createTime[0]
          ? parseTime(this.searchData.createTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const createTimeEnd =
        this.searchData.createTime && this.searchData.createTime[1]
          ? parseTime(this.searchData.createTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";

      let { pageIndex, pageSize, searchData, groupId } = this,
        submitdata = {
          ...searchData,
          pageIndex,
          pageSize: exportCount,
          groupId,
          createTimeStart,
          createTimeEnd,
        };
      let res = await exportPoints(submitdata),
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

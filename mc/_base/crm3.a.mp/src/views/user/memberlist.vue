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
                    v-model.number="searchData.userId"
                    oninput="value=value.replace(/^\.+|[^\d.]/g,'')"
                    autocomplete="off"
                    placeholder="请输入用户ID"
                    maxlength="15"
                    clearable
                    style="width: 100%"
                    @input="inputHandle"
                  />
                </el-form-item>
              </el-col> -->
              <el-col :span="8">
                <el-form-item label="会员卡号" prop="cardNo">
                  <el-input
                    v-model="searchData.cardNo"
                    autocomplete="off"
                    placeholder="请输入会员卡号"
                    maxlength="20"
                    clearable
                    @input="inputHandle"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="开卡来源项目" prop="sourceProjectId">
                  <el-select
                    v-model="searchData.sourceProjectId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option
                      v-for="item in projects"
                      :key="item.id"
                      :label="item.name"
                      :value="item.id"
                    />
                  </el-select>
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
            </el-row>
            <el-row :gutter="20">
              <el-col :span="8">
                <el-form-item label="手机号" prop="mobile">
                  <el-input
                    v-model="searchData.mobile"
                    autocomplete="off"
                    placeholder="请输入手机号"
                    maxlength="30"
                    clearable
                    @input="inputHandle"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    v-model.number="searchData.bizStatus"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="正常" />
                    <el-option :value="2" label="冻结" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员卡等级">
                  <el-select
                    v-model="searchData.memberCardConfigId"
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
            <el-row :gutter="20">
              <el-col :span="8"  v-if="false">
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
                <el-form-item label="开卡时间" prop="createTime">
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
        <div
          v-if="checkPermission('MemberInsert') || checkPermission('MemberInsertWithCardNo')"
          class="pg-operation-box"
        >
          <!-- <el-button
            v-if="checkPermission('MemberInsert')"
            type="primary"
            plain
            @click="createMember(1)"
          >新增会员</el-button> -->
          <!-- <el-button
            type="primary"
            plain
            @click="createMember(2)"
            v-if="checkPermission('MemberInsertWithCardNo')"
          >新增会员(指定卡号)</el-button>-->
          <el-button
            v-if="checkPermission('GroupMemberListExport') && total"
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
              <!-- <el-table-column prop="userId" label="用户ID" width="80" /> -->
              <el-table-column prop="mobile" label="手机号" width="150" />
              <el-table-column label="会员卡号" prop="cardNo" min-width="150" />
              <el-table-column label="状态" width="100">
                <template slot-scope="scope">
                  <span :class="statusClass[scope.row.bizStatus]">
                    {{ bizStatus[scope.row.bizStatus] }}
                  </span>
                </template>
              </el-table-column>
              <el-table-column label="开卡时间" prop="createTime" width="150" />
              <el-table-column label="会员池" width="220">
                <template slot-scope="scope">
                  {{ scope.row.memberPoolName
                  }}{{ scope.row.memberPoolId ? "(" + scope.row.memberPoolId + ")" : "" }}
                </template>
              </el-table-column>
              <el-table-column label="会员等级" prop="title" width="100" />
              <el-table-column
                v-if="businessPoolType == 1 || businessPoolType == 3"
                label="可用积分"
                prop="bonus"
                width="120"
              />
              <el-table-column label="开卡来源项目" prop="projectName" width="220" />
              <el-table-column label="来源系统" width="150">
                <template slot-scope="scope">
                  {{ originSystem[scope.row.originSystem] }}
                </template>
              </el-table-column>
              <el-table-column label="来源平台" width="150">
                <template slot-scope="scope">
                  {{ dataSource[scope.row.datasource] }}
                </template>
              </el-table-column>
              <el-table-column label="最后更新时间" prop="updateTime" width="150" />
              <el-table-column label="操作" fixed="right" width="80">
                <template slot-scope="scope">
                  <el-button
                    v-if="checkPermission('MemberList')"
                    type="text"
                    size="small"
                    @click="
                      showMember(
                        scope.row.userId,
                        scope.row.id,
                        scope.row.groupId,
                        scope.row.projectId
                      )
                    "
                    >查看</el-button
                  >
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
import { getMembers, getMemberCard, exportMembers } from "@/api/user/index";
import { getBaseSettings } from "@/api/memberpool/index";
import { getGroupPool, getGroupProjects } from "@/api/project";
import { bizStatus, dataSource, originSystem, statusClass } from "@/utils/enum";
import { parseTime, validTime } from "@/utils/index";

export default {
  name: "MemberCardList",
  data() {
    const checkCreateTime = (rule, value, callback) => {
      if (
        this.searchData.userId ||
        this.searchData.mobile ||
        this.searchData.cardNo ||
        this.esSearch
      ) {
        callback();
      } else {
        if (value) {
          callback();
        } else {
          // callback(new Error("请输入开卡时间"));
          callback();
        }
      }
    };
    return {
      searchData: {
        mobile: "",
        bizStatus: "",
        memberCardConfigId: "",
        memberPoolId: "",
        userId: undefined,
        cardNo: "",
        sourceProjectId: "",
        createTimeStart: "",
        createTimeEnd: "",
        createTime: ""
      },
      rules: {
        mobile: [{ required: false, message: "请输入手机号", trigger: "foucus" }],
        createTime: [{ validator: checkCreateTime, trigger: "blur" }]
      },
      poolsOptions: [],
      prePageIndex: 1,
      pageIndex: 1,
      pageSize: 10,
      currentPage: 1,
      total: 0,
      loading: true,
      tableData: [],
      membercard: [],
      statusClass,
      bizStatus,
      projects: [], // 集团下的项目集合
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
  beforeRouteLeave(to, from, next) {
    if (to.name == "detailMember") {
      this.$store.dispatch("app/cacheComponent", [from.name]);
    } else {
      this.$store.dispatch("app/cacheComponent", []);
    }

    next();
  },
  activated() {
    if (Number(this.$route.query.memberPoolId)) {
      this.searchData.memberPoolId = Number(this.$route.query.memberPoolId);
    }
    this.getGroupProjectInfo();
    this.getMemberpoolsList();
    this.getMemberCard();
  },
  mounted() {
    if (Number(this.$route.query.memberPoolId)) {
      this.searchData.memberPoolId = Number(this.$route.query.memberPoolId);
    }
    this.getGroupProjectInfo();
    this.getMemberpoolsList();
    this.getMemberCard();
    this.getGroupProjects();

    this.initCreateTimeRange();
  },
  computed: {
    dataSource() {
      return dataSource;
    },
    originSystem() {
      return originSystem;
    },
    ...mapGetters(["groupId", "esSearch"])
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
    getMemberpoolsList() {
      const { groupId } = this,
        data = { groupId };
      getGroupPool(data)
        .then(res => {
          if (res && res.bizCode == 1) {
            this.poolsOptions = res.data.filter(f => f.businessType == 1 || f.businessType == 3);
            this.getMembers();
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
    // 获取集团下的项目集合
    getGroupProjects() {
      getGroupProjects({ groupId: this.groupId }).then(res => {
        const { data } = res || {};
        this.projects = data;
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
        this.getMembers();
      });
    },
    async getMembers() {
      const createTimeStart =
        this.searchData.createTime && this.searchData.createTime[0]
          ? parseTime(this.searchData.createTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const createTimeEnd =
        this.searchData.createTime && this.searchData.createTime[1]
          ? parseTime(this.searchData.createTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";

      let { prePageIndex, pageIndex, pageSize, searchData, groupId } = this,
        submitdata = {
          ...searchData,
          createTimeStart,
          createTimeEnd,
          groupId: Number(groupId),
          prePageIndex,
          pageIndex,
          pageSize
        };

      let res = await getMembers(submitdata),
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
      this.getMembers();
    },
    // 新增会员
    createMember(addType) {
      const groupId = this.groupId;
      this.$router.push({
        name: "addMember",
        query: { orgId: groupId, addType }
      });
    },
    // 查看会员详情
    showMember(userId, memberId, groupId, projectId) {
      this.$router.push({
        name: "detailMember",
        query: { userId, memberId, orgId: groupId, projectId }
      });
    },
    getGroupProjectInfo() {
      const groupId = this.groupId;
      getBaseSettings({ groupId }).then(res => {
        let { bizCode, data, msg } = res || {},
          { businessPoolType } = data || {};
        this.businessPoolType = businessPoolType;
      });
    },
    exportHandle() {
      this.$showExport
        .show({
          totalNum: -1
        })
        .then(res => {
          if (res.type) {
            this.exportMembers(res.type);
          }
        });
    },
    async exportMembers(exportCount) {

      const createTimeStart =
        this.searchData.createTime && this.searchData.createTime[0]
          ? parseTime(this.searchData.createTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const createTimeEnd =
        this.searchData.createTime && this.searchData.createTime[1]
          ? parseTime(this.searchData.createTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";

      let { pageIndex, pageSize, searchData, groupId, projectId } = this,
        submitdata = {
          ...searchData,
          pageIndex,
          pageSize: exportCount,
          groupId,
          projectId,
          createTimeStart,
          createTimeEnd
        };
      let res = await exportMembers(submitdata),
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

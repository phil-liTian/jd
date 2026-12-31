<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div v-show="!searchNumber" class="pg-search-box">
          <el-form
            ref="form"
            class="search-form"
            size="large"
            label-width="170px"
            :rules="rules"
            :model="searchData"
          >
            <el-row :gutter="20">
              <el-col :span="8">
                <el-form-item label="用户ID">
                  <el-input
                    v-model="searchData.userId"
                    oninput="value=value.replace(/^\.+|[^\d.]/g,'')"
                    maxlength="15"
                    placeholder="请输入用户ID"
                    clearable
                    :controls="false"
                    :precision="0"
                    style="width: 100%"
                    @input="inputHandle"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员卡号">
                  <el-input
                    v-model="searchData.cardNo"
                    maxlength="20"
                    placeholder="请输入会员卡号"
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
                      v-for="item in groupProjects"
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
                    maxlength="30"
                    placeholder="请输入手机号"
                    clearable
                    @input="inputHandle"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    v-model="searchData.bizStatus"
                    style="width: 100%"
                    clearable
                    filterable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="正常" />
                    <el-option :value="2" label="冻结" />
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
            <el-row>
              <el-col :span="8">
                <el-form-item>
                  <el-button size="small" icon="el-icon-search" round @click="searchHandle()">
                    搜索
                  </el-button>
                  <el-button type="text" size="small" @click="seniorHandle"> 高级筛选 </el-button>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>
        <div v-if="searchNumber" class="pg-search-box pd-l-20 pd-b-20">
          <span class="pg-search-num mg-r-10"> 当前有{{ searchNumber }}个搜索条件 </span>
          <el-button type="info" icon="el-icon-delete-solid" round @click="clearHandle">
            清空
          </el-button>
          <el-button type="text" size="small" @click="isShow = true"> 高级选项 </el-button>
        </div>
        <div
          v-if="checkPermission('MemberInsert') || checkPermission('MemberInsertWithCardNo')"
          class="btns-box"
        >
          <el-button
            v-if="checkPermission('MemberInsert')"
            size="small"
            type="primary"
            plain
            @click="$router.push(`/member/add?groupId=${groupId}&projectId=${projectId}`)"
          >
            新增会员
          </el-button>
          <!-- <el-button
            size="small"
            type="primary"
            plain
            v-if="checkPermission('MemberInsertWithCardNo')"
            @click="
              $router.push(
                `/member/add?groupId=${groupId}&projectId=${projectId}&addType=2`
              )
            "
          >新增会员(指定卡号)</el-button> -->
          <el-button
            v-if="checkPermission('ProjectMemberListExport') && total"
            icon="el-icon-download"
            plain
            size="small"
            type="primary"
            @click="exportHandle"
          >
            导出
          </el-button>
          <el-button
            v-if="checkPermission('MemberFreezeReasonConfig')"
            icon="el-icon-setting"
            plain
            size="small"
            type="primary"
            @click="toFreezeReasonPage"
          >
            配置冻结备注
          </el-button>
        </div>
        <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <el-table v-if="tableData.length" ref="multipleTable" :data="tableData" stripe>
              <el-table-column prop="userId" label="用户ID" min-width="140" />
              <el-table-column prop="mobile" label="手机号" min-width="140" />
              <el-table-column prop="cardNo" label="会员卡号" min-width="160" />
              <el-table-column prop="bizStatus" label="会员状态" min-width="140">
                <template slot-scope="scope">
                  <span :class="statusClass[scope.row.bizStatus]">
                    {{ bizStatus[scope.row.bizStatus] }}
                  </span>
                </template>
              </el-table-column>
              <el-table-column prop="title" label="卡等级" min-width="140" />
              <el-table-column prop="bonus" label="积分" min-width="140" />
              <el-table-column prop="createTime" label="开卡时间" min-width="160" />
              <el-table-column prop="projectName" label="开卡来源项目" min-width="140" />
              <el-table-column label="来源系统" min-width="140">
                <template slot-scope="scope">
                  {{ originSystem[scope.row.originSystem] }}
                </template>
              </el-table-column>
              <el-table-column label="来源平台" min-width="140">
                <template slot-scope="scope">
                  {{ dataSource[scope.row.datasource] }}
                </template>
              </el-table-column>
              <el-table-column label="最后更新时间" prop="updateTime" min-width="160" />
              <el-table-column label="操作" min-width="140" fixed="right">
                <template slot-scope="scope">
                  <el-button
                    v-if="checkPermission('MemberDetail')"
                    type="text"
                    size="small"
                    @click="
                      showMember(scope.row.userId, scope.row.id, scope.row.groupId, projectId)
                    "
                  >
                    查看
                  </el-button>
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
    <el-drawer
      ref="drawer"
      size="500px"
      title="会员列表-高级筛选"
      :before-close="handleClose"
      :visible.sync="isShow"
      direction="rtl"
      custom-class="demo-drawer"
    >
      <div slot="title" class="demo-title">会员列表-高级筛选</div>
      <div class="demo-drawer__content" :style="{ height: contentHeight + 'px' }">
        <el-form
          ref="filterform"
          :rules="rules2"
          :model="form"
          size="large"
          label-width="160px"
          class="drawer-form"
        >
          <p class="line-tag mg-b-20">会员卡信息</p>
          <el-form-item label="会员卡号">
            <el-input v-model="form.cardNo" autocomplete="off" clearable @input="inputHandle" />
          </el-form-item>
          <el-form-item label="手机号" prop="mobile">
            <el-input v-model="form.mobile" autocomplete="off" clearable @input="inputHandle" />
          </el-form-item>
          <el-form-item label="状态">
            <el-select
              v-model="form.bizStatus"
              style="width: 100%"
              clearable
              filterable
              placeholder="请选择"
            >
              <el-option :value="1" label="正常" />
              <el-option :value="2" label="冻结" />
            </el-select>
          </el-form-item>

          <el-form-item label="会员等级">
            <el-select
              v-model="form.memberCardConfigId"
              clearable
              placeholder="请选择"
              style="width: 100%"
            >
              <el-option
                v-for="item in memberLevelOpt"
                :key="item.value"
                :value="item.value"
                :label="item.label"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="积分值">
            <div class="flex-box">
              <el-input-number
                v-model="form.bonusStart"
                controls-position="right"
                :min="0"
                clearable
              />
              <span class="mg-l-5 mg-r-5">到</span>
              <el-input-number
                v-model="form.bonusEnd"
                controls-position="right"
                :min="0"
                clearable
              />
            </div>
          </el-form-item>
          <el-form-item label="开卡时间" prop="createTime">
            <el-date-picker
              v-model="form.createTime"
              clearable
              style="width: 100%"
              value-format="yyyy-MM-dd HH:mm:ss"
              type="datetimerange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              :default-time="['00:00:00', '23:59:59']"
              @change="createTimeHandle"
            />
          </el-form-item>
          <el-form-item label="开卡来源项目">
            <el-select
              v-model="form.sourceProjectId"
              clearable
              placeholder="请选择来源项目"
              style="width: 100%"
            >
              <el-option
                v-for="item in groupProjects"
                :key="item.id"
                :value="item.id"
                :label="item.name"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="开卡来源系统">
            <el-select
              v-model="form.originSystem"
              clearable
              placeholder="请选择开卡来源系统"
              style="width: 100%"
            >
              <el-option
                v-for="item in originSystemFilter"
                :key="item[0]"
                :value="item[0]"
                :label="item[1]"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="开卡来源平台">
            <el-select
              v-model="form.dataSource"
              placeholder="请选开卡来源平台"
              clearable
              style="width: 100%"
            >
              <el-option
                v-for="item in dataSourceFilter"
                :key="item[0]"
                :value="item[0]"
                :label="item[1]"
              />
            </el-select>
          </el-form-item>

          <p class="line-tag mg-b-20">其他</p>
          <el-form-item label="最近修改时间">
            <el-date-picker
              v-model="form.updateTime"
              clearable
              style="width: 100%"
              value-format="yyyy-MM-dd HH:mm:ss"
              type="daterange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              :default-time="['00:00:00', '23:59:59']"
              @change="updateTimeHandle"
            />
          </el-form-item>
        </el-form>
      </div>
      <div class="demo-drawer__footer pd-r-20">
        <el-button type="primary" size="medium" @click="confirmHandle"> 确 定 </el-button>
        <el-button size="medium" @click="cancelHandle">取 消</el-button>
      </div>
    </el-drawer>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { getGroupProjects } from "@/api/project/index";
import {
  getMembersList,
  getBaseSettings,
  getMemberCardLevel,
  exportMembers
} from "@/api/memberpool";
import { bizStatus, statusClass, originSystem, dataSource } from "@/utils/enum";
import { parseTime, validTime } from "@/utils/index";

const searchDataSource = {
  cardNo: "",
  mobile: "",
  bizStatus: "",
  createTime: ""
};
const formSource = {
  memberCardConfigId: "",
  bonusStart: undefined,
  bonusEnd: undefined,
  createTimeStart: "",
  createTimeEnd: "",
  sourceProjectId: "",
  originSystem: "",
  dataSource: "",
  updateTimeStart: "",
  updateTimeEnd: "",
  createTime: ["", ""],
  updateTime: ["", ""],
  userId: "",
  cardNo: ""
};
// 项目层的会员列表
export default {
  name: "MemberList",
  data() {
    const checkCreateTime = (rule, value, callback) => {
      if (this.searchData.userId || this.searchData.mobile || this.searchData.cardNo) {
        callback();
      } else {
        if (value) {
          callback();
        } else {
          callback(new Error("请输入开卡时间"));
        }
      }
    };
    const checkCreateTimeV2 = (rule, value, callback) => {
      if (this.form.userId || this.form.mobile || this.form.cardNo) {
        callback();
      } else {
        if (value) {
          callback();
        } else {
          callback(new Error("请输入开卡时间"));
        }
      }
    };
    return {
      searchData: { ...searchDataSource },
      rules: {
        mobile: [{ required: false, message: "请输入手机号", trigger: "foucus" }],
        createTime: [{ validator: checkCreateTime, trigger: "blur" }]
      },
      rules2: {
        createTime: [{ validator: checkCreateTimeV2, trigger: "blur" }]
      },
      form: { ...formSource },
      searchNumber: 0,
      prePageIndex: 1,
      pageIndex: 1,
      pageSize: 10,
      currentPage: 1,
      total: 0,
      loading: true,
      tableData: [],
      isShow: false,
      userActiveProjects: [],
      groupProjects: [],
      bizStatus,
      originSystem,
      dataSource,
      statusClass,
      dataSourceFilter: Object.entries(dataSource),
      originSystemFilter: Object.entries(originSystem),
      contentHeight: window.innerHeight - 150,
      memberLevelOpt: [],
      memberLevelOptVal: {},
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
          if (this.pickerMinDate && this.datePickLimit) {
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
    if (to.name == "memberDetail") {
      this.$store.dispatch("app/cacheComponent", [from.name]);
    } else {
      this.$store.dispatch("app/cacheComponent", []);
    }

    next();
  },
  created() {
    this.initCreateTimeRange();
  },
  activated() {
    this.getGroupProjects();
    this.getList();
    this.getBaseSettings();
  },
  mounted() {
    this.getGroupProjects();
    this.getList();
    this.getBaseSettings();
  },
  computed: {
    ...mapGetters(["groupId", "projectId"])
  },
  methods: {
    inputHandle(val) {
      if (val && val != "") {
        this.datePickLimit = false;
        this.searchData.createTime = null;
        this.form.createTime = null;
      } else {
        this.initCreateTimeRange();
        this.datePickLimit = true;
      }
    },
    // 初始化开卡时间范围为31天
    initCreateTimeRange() {
      const dayEnd = new Date(
        new Date(new Date().toLocaleDateString()).getTime() + 24 * 60 * 60 * 1000 - 1
      );
      const dayStart = new Date(
        new Date(new Date().toLocaleDateString()).setDate(dayEnd.getDate() - 31)
      );
      this.searchData.createTime = [dayStart, dayEnd];
      this.form.createTime = [dayStart, dayEnd];
    },
    seniorHandle() {
      this.form = { ...this.form, ...this.searchData };
      this.isShow = true;
    },
    getBaseSettings() {
      const { groupId, projectId } = this;
      getBaseSettings({
        groupId,
        projectId
      }).then(res => {
        if (res && res.bizCode == 1) {
          const data = res.data || {};
          const memberPoolId = data.memberPoolId || "";
          if (!memberPoolId) {
            return;
          }
          this.getMemberCardLevel(memberPoolId);
        }
      });
    },
    getMemberCardLevel(memberPoolId) {
      getMemberCardLevel({ businessPoolId: memberPoolId }).then(res => {
        if (res && res.bizCode == 1 && res.data && res.data.length) {
          const obj = {};
          this.memberLevelOpt = res.data.map(m => {
            obj[m.id] = m.title;
            return {
              label: m.title,
              value: m.id
            };
          });
          this.memberLevelOptVal = obj;
        }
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
          this.searchData.createTime && this.searchData.createTime[0]
            ? parseTime(this.searchData.createTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
            : "";
        const createTimeEnd =
          this.searchData.createTime && this.searchData.createTime[1]
            ? parseTime(this.searchData.createTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
            : "";

        let { pageIndex, pageSize, currentPage, prePageIndex, groupId, projectId } = this,
          data = {
            ...this.searchData,
            groupId,
            projectId,
            pageIndex,
            pageSize,
            currentPage,
            prePageIndex,
            createTimeStart,
            createTimeEnd
          };
        this.form = { ...formSource };
        this.getList(data);
      });
    },
    getList(data) {
      const searchData = this.searchNumber > 0 ? { ...this.form } : { ...this.searchData };
      const createTimeStart =
        searchData.createTime && searchData.createTime[0]
          ? parseTime(searchData.createTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const createTimeEnd =
        searchData.createTime && searchData.createTime[1]
          ? parseTime(searchData.createTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";

      let { pageIndex, pageSize, currentPage, prePageIndex, groupId, projectId } = this,
        submitdata = {
          ...searchData,
          groupId,
          projectId,
          pageIndex,
          pageSize,
          currentPage,
          prePageIndex,
          createTimeStart,
          createTimeEnd
        };
      if (this.isShow) {
        submitdata = { ...this.form };
      }
      data = data || submitdata;

      getMembersList(data)
        .then(res => {
          this.loading = false;
          if (res && res.bizCode == 1) {
            this.tableData = res.data.list;
            this.total = res.data.totalCount;
          }
        })
        .catch(err => {
          this.loading = false;
        });
    },
    clearHandle() {
      this.searchNumber = 0;
      this.searchData = { ...searchDataSource };
      this.form = { ...formSource };
      this.initCreateTimeRange();
      this.searchHandle();
    },
    createTimeHandle(res) {
      if (res) {
        this.form.createTimeStart = res[0] || "";
        this.form.createTimeEnd = res[1] || "";
      } else {
        this.form.createTimeStart = "";
        this.form.createTimeEnd = "";
      }
    },
    updateTimeHandle(res) {
      this.form.updateTimeStart = res[0] || "";
      this.form.updateTimeEnd = res[1] || "";
    },
    getGroupProjects() {
      const groupId = this.groupId;
      getGroupProjects({ groupId }).then(res => {
        const { data } = res || {};
        this.groupProjects = data;
      });
    },
    handleClose() {
      this.isShow = false;
    },
    handleCurrentChange(currentpage) {
      this.pageIndex = currentpage;
      this.prePageIndex = currentpage;
      this.loading = true;

      this.getList();
    },
    cancelHandle() {
      // this.form = { ...formSource };
      this.handleClose();
    },
    // 高级查询
    confirmHandle() {
      this.$refs.filterform.validate(valid => {
        if (!valid) {
          return false;
        }
        this.form.createTimeStart =
          this.form.createTime && this.form.createTime[0]
            ? parseTime(this.form.createTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
            : "";
        this.form.createTimeEnd =
          this.form.createTime && this.form.createTime[1]
            ? parseTime(this.form.createTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
            : "";

        this.handleClose();
        this.calHandle();

        this.total = 0;
        this.loading = true;
        this.tableData = [];
        this.prePageIndex = 1;
        this.pageIndex = 1;
        this.currentPage = 1;

        let { pageIndex, pageSize, currentPage, prePageIndex, groupId, projectId } = this,
          data = {
            ...this.form,
            groupId,
            projectId,
            pageIndex,
            pageSize,
            currentPage,
            prePageIndex
          };
        this.getList(data);
      });
    },
    calHandle() {
      let { form } = this,
        number = 0,
        arr = [],
        barfirst = ["createTime", "updateTime"],
        barsec = [];
      arr = barfirst.concat(barsec);

      for (const prop in form) {
        if (
          form[prop] !== "" &&
          form[prop] !== null &&
          form[prop] !== undefined &&
          !arr.includes(prop)
        ) {
          number++;
        }
      }

      this.searchNumber = number;
    },
    showMember(userId, memberId, groupId, projectId) {
      this.$router.push({
        name: "memberDetail",
        query: { userId, memberId, groupId, projectId }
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
      // let { pageIndex, pageSize, searchData, groupId, projectId } = this,
      //   submitdata = {
      //     ...searchData,
      //     pageIndex,
      //     pageSize: exportCount,
      //     groupId,
      //     projectId,
      //   };
      const searchData = this.searchNumber > 0 ? { ...this.form } : { ...this.searchData };
      const createTimeStart =
        searchData.createTime && searchData.createTime[0]
          ? parseTime(searchData.createTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const createTimeEnd =
        searchData.createTime && searchData.createTime[1]
          ? parseTime(searchData.createTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";

      let { pageIndex, pageSize, currentPage, prePageIndex, groupId, projectId } = this,
        submitdata = {
          ...searchData,
          ...this.form,
          groupId,
          projectId,
          pageIndex,
          pageSize: exportCount,
          currentPage,
          prePageIndex,
          createTimeStart,
          createTimeEnd
        };
      let res = await exportMembers(submitdata),
        { bizCode, data, msg } = res || {};
      if (bizCode == 1) {
        if (data) {
          let that = this,
            { groupId, projectId } = this;
          this.$confirm("任务生成成功, 是否前往下载中心?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "success"
          })
            .then(() => {
              that.$router.push({
                name: "exportList",
                query: { groupId, projectId }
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
    },
    // 跳转到会员冻结原因配置页面
    toFreezeReasonPage() {
      this.$router.push({
        name: "freezeReasonList",
        query: { groupId: this.groupId, projectId: this.projectId }
      });
    }
  }
};
</script>

<style lang="scss" scoped>
.demo-drawer__content {
  height: 800px;
  overflow-y: scroll;
  width: 100%;
  overflow: hidden;
  padding-right: 10px;
}
.demo-drawer__footer {
  text-align: right;
}
.pg-search-num {
  color: #909399;
}
.demo-title {
  font-size: 18px;
  color: #444;
}
::v-deep.birthMonthDay-Select {
  .el-icon-d-arrow-left,
  .el-icon-d-arrow-right {
    display: none;
  }
}
::v-deep.el-input-number .el-input__inner {
  text-align: left;
}
.wd-180 {
  width: 180px;
}
.flex-box {
  display: flex;
  justify-content: space-between;
}
.btns {
  padding: 20px;
}
.drawer-form {
  ::v-deep .el-form-item__content {
    width: 300px;
  }
}
</style>

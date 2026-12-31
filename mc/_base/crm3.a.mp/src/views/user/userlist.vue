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
            label-width="170px"
            size="large"
            class="search-form"
            :rules="rules"
            :model="searchData"
          >
            <el-row :gutter="20">
              <el-col :span="8">
                <el-form-item label="手机号" prop="mobile">
                  <el-input
                    v-model="searchData.mobile"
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
                <el-form-item label="黑名单/白名单">
                  <el-select
                    v-model="searchData.blackOrWhite"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="黑名单" />
                    <el-option :value="2" label="白名单" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="注册时间" prop="createTime">
                  <el-date-picker
                    v-model="searchData.createTime"
                    type="datetimerange"
                    value-format="yyyy-MM-dd HH:mm:ss"
                    range-separator="至"
                    start-placeholder="开始时间"
                    end-placeholder="结束时间"
                    :default-time="['00:00:00', '23:59:59']"
                    align="right"
                    style="width: 100%"
                    :picker-options="pickerOptions"
                    @change="createTimeHandle"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchHandle">
                搜索
              </el-button>
              <el-button type="text" size="small" @click="seniorHandle">高级筛选</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div v-if="searchNumber" class="pg-search-box pd-l-20 pd-b-20">
          <span class="pg-search-num mg-r-10">当前有{{ searchNumber }}个搜索条件</span>
          <el-button type="info" icon="el-icon-delete-solid" round @click="clearHandle">
            清空
          </el-button>
          <el-button type="text" size="small" @click="isShow = true">高级选项</el-button>
        </div>
        <div v-if="checkPermission('UserListExport') && total" class="pg-operation-box">
          <el-button
            icon="el-icon-download"
            plain
            size="small"
            type="primary"
            @click="exportHandle"
          >
            导出
          </el-button>
        </div>
        <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <el-table v-if="tableData.length" ref="multipleTable" :data="tableData" stripe>
              <el-table-column prop="id" label="用户ID" width="80" />
              <el-table-column prop="mobile" label="手机号" width="120" />
              <el-table-column label="状态" prop="bizStatus" width="120">
                <template slot-scope="scope">
                  <span :class="statusClass[scope.row.bizStatus]">{{
                    bizStatus[scope.row.bizStatus]
                  }}</span>
                </template>
              </el-table-column>
              <el-table-column label="注册时间" width="170" prop="createTime" />
              <el-table-column label="激活项目" min-width="160">
                <template slot-scope="scope">{{
                  projectHandle(scope.row.activedProjects)
                }}</template>
              </el-table-column>
              <el-table-column label="来源系统" width="160">
                <template slot-scope="scope">{{ originSystem[scope.row.originSystem] }}</template>
              </el-table-column>
              <el-table-column label="来源平台" width="160">
                <template slot-scope="scope">{{ dataSource[scope.row.dataSource] }}</template>
              </el-table-column>
              <el-table-column label="最后更新时间" width="170" prop="updateTime" />
              <el-table-column label="操作" fixed="right" width="80">
                <template slot-scope="scope">
                  <el-button
                    v-if="checkPermission('UserList')"
                    type="text"
                    size="small"
                    @click="showUser(scope.row.id, scope.row.groupId, scope.row.projectId)"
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
      size="600px"
      title="用户列表-高级筛选"
      :before-close="handleClose"
      :visible.sync="isShow"
      direction="rtl"
      custom-class="demo-drawer"
    >
      <div slot="title" class="demo-title">用户列表-高级筛选</div>
      <div class="demo-drawer__content" :style="{ height: contentHeight + 'px' }">
        <el-form ref="filterform" :model="form" label-width="140px" size="large" :rules="rules">
          <p class="line-tag mg-b-20">用户信息</p>
          <el-form-item label="用户ID" prop="id">
            <el-input
              v-model="form.id"
              clearable
              autocomplete="off"
              class="wd-350"
              @input="inputHandle"
            />
          </el-form-item>
          <el-form-item label="手机号" prop="mobile">
            <el-input
              v-model="form.mobile"
              clearable
              autocomplete="off"
              class="wd-350"
              maxlength="30"
              @input="inputHandle"
            />
          </el-form-item>
          <el-form-item label="状态">
            <el-select v-model="form.bizStatus" clearable placeholder="请选择" class="wd-350">
              <el-option :value="1" label="正常" />
              <el-option :value="2" label="冻结" />
            </el-select>
          </el-form-item>
          <el-form-item label="特殊名单用户">
            <el-select v-model="form.blackOrWhite" placeholder="请选择" clearable class="wd-350">
              <el-option :value="2" label="黑名单" />
              <el-option :value="1" label="白名单" />
            </el-select>
          </el-form-item>
          <el-form-item label="注册时间" prop="createTime">
            <el-date-picker
              v-model="form.createTime"
              class="wd-350"
              type="datetimerange"
              value-format="yyyy-MM-dd HH:mm:ss"
              range-separator="至"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              :default-time="['00:00:00', '23:59:59']"
              @change="createTimeHandle"
            />
          </el-form-item>
          <el-form-item label="注册来源项目">
            <el-select
              v-model="form.registedProjectId"
              clearable
              placeholder="请选择来源项目"
              class="wd-350"
            >
              <el-option
                v-for="item in groupProjects"
                :key="item.id"
                :value="item.id"
                :label="item.name"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="激活项目">
            <el-select
              v-model="form.activatedProjectId"
              clearable
              placeholder="请选择激活项目"
              class="wd-350"
            >
              <el-option
                v-for="item in groupProjects"
                :key="item.id"
                :value="item.id"
                :label="item.name"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="注册来源系统">
            <el-select
              v-model="form.originSystem"
              clearable
              placeholder="请选择注册来源系统"
              class="wd-350"
            >
              <el-option
                v-for="item in originSystemFilter"
                :key="item[0]"
                :value="item[0]"
                :label="item[1]"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="注册来源平台">
            <el-select
              v-model="form.dataSource"
              clearable
              placeholder="请选注册来源平台"
              class="wd-350"
            >
              <el-option
                v-for="item in dataSourceFilter"
                :key="item[0]"
                :value="item[0]"
                :label="item[1]"
              />
            </el-select>
          </el-form-item>
          <p class="line-tag mg-b-20">用户资料</p>
          <el-form-item label="姓名">
            <el-input v-model="form.userName" autocomplete="off" class="wd-350" clearable />
          </el-form-item>
          <el-form-item label="性别">
            <el-select v-model="form.gender" placeholder="请选择性别" clearable class="wd-350">
              <el-option :value="1" label="男" />
              <el-option :value="2" label="女" />
            </el-select>
          </el-form-item>
          <el-form-item label="年龄">
            <el-input
              v-model.number="form.ageStart"
              type="number"
              class="wd-158"
              min="0"
              max="120"
              @change="ageStartHandle"
            />
            <span class="mg-l-10 mg-r-10">到</span>
            <el-input
              v-model.number="form.ageEnd"
              type="number"
              class="wd-158"
              min="0"
              max="120"
              @change="ageEndHandle"
            />
          </el-form-item>
          <el-form-item label="出生年份">
            <el-date-picker
              v-model="form.birthYearStart"
              type="year"
              placeholder="选择年"
              value-format="yyyy"
              class="wd-158"
              :picker-options="{ disabledDate: disabledDateHandle }"
              @change="yearStartHandle"
            />
            <span class="mg-l-10 mg-r-10">至</span>
            <el-date-picker
              v-model="form.birthYearEnd"
              type="year"
              value-format="yyyy"
              placeholder="选择年"
              class="wd-158"
              :picker-options="{ disabledDate: disabledDateHandle }"
              @change="yearEndHandle"
            />
          </el-form-item>
          <el-form-item label="出生日期">
            <el-date-picker
              v-model="form.birthMonthDay"
              type="daterange"
              range-separator="至"
              format="MM月dd日"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              popper-class="birthMonthDay-Select"
              @change="pickHandle"
            />
          </el-form-item>
          <el-form-item label="证件类型">
            <el-select
              v-model="form.credentialsType"
              clearable
              placeholder="请选证件类型"
              class="wd-350"
            >
              <el-option
                v-for="item in credentialsTypeFilter"
                :key="item[0]"
                :value="item[0]"
                :label="item[1]"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="证件号">
            <el-input v-model="form.credentials" clearable autocomplete="off" class="wd-350" />
          </el-form-item>
          <el-form-item label="学历">
            <el-select v-model="form.education" placeholder="请选择学历" clearable class="wd-350">
              <el-option
                v-for="item in educationFilter"
                :key="item[0]"
                :value="item[0]"
                :label="item[1]"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="婚姻状况">
            <el-select v-model="form.marital" clearable placeholder="请选择婚姻状况" class="wd-350">
              <el-option
                v-for="item in maritalFilter"
                :key="item[0]"
                :value="item[0]"
                :label="item[1]"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="是否有子女">
            <el-select
              v-model="form.hasChildren"
              clearable
              placeholder="请选择是否有子女"
              class="wd-350"
            >
              <el-option
                v-for="item in hasChildrenFilter"
                :key="item[0]"
                :value="item[0]"
                :label="item[1]"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="省市区" prop="city">
            <el-cascader
              ref="cascader"
              v-model="form.cityarea"
              class="wd-350"
              :props="props"
              clearable
              @change="selectCityHandle"
            />
          </el-form-item>
          <el-form-item label="职业">
            <el-input v-model="form.business" clearable autocomplete="off" class="wd-350" />
          </el-form-item>
          <el-form-item label="子女出生日期">
            <el-date-picker
              v-model="form.childBirthMonthDay"
              type="daterange"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              format="MM月dd日"
              popper-class="birthMonthDay-Select"
              @change="childBirthPickHandle"
            />
          </el-form-item>
          <p class="line-tag mg-b-20">其他</p>
          <el-form-item label="最近修改时间">
            <el-date-picker
              v-model="form.updateTime"
              class="wd-350"
              type="datetimerange"
              value-format="yyyy-MM-dd HH:mm:ss"
              range-separator="至"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              :default-time="['00:00:00', '23:59:59']"
              @change="updatePickHandle"
            />
          </el-form-item>
        </el-form>
      </div>
      <div class="demo-drawer__footer pd-r-20">
        <el-button type="primary" size="medium" @click="confirmHandle">确 定</el-button>
        <el-button size="medium" @click="cancelHandle">取 消</el-button>
      </div>
    </el-drawer>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { getUsers, getUserActiveProjects, exportUsers } from "@/api/user/index";
import { getCity, getGroupProjects } from "@/api/project/index";
import {
  bizStatus,
  originSystem,
  dataSource,
  education,
  credentialsType,
  marital,
  hasChildren,
  projectHandle,
  statusClass
} from "@/utils/enum";
import { validateUserId } from "@/utils/validate";
import { parseTime, validTime } from "@/utils/index";

const searchDataSource = {
    mobile: "",
    bizStatus: "",
    blackOrWhite: "",
    createTime: ""
  },
  formSource = {
    id: "",
    marital: "",
    education: "",
    credentials: "",
    credentialsType: "",
    createTimeStart: "",
    createTimeEnd: "",
    registedProjectId: "",
    activatedProjectId: "",
    originSystem: "",
    dataSource: "",
    userName: "",
    gender: "",
    ageStart: "",
    ageEnd: "",
    hasChildren: "",
    cityarea: "",
    business: "",
    birthYearStart: "",
    birthYearEnd: "",
    birthMonthDayStart: "",
    childBirthMonthDayStart: "",
    updateTimeStart: "",
    updateTimeEnd: "",
    province: "",
    provinceId: "",
    city: "",
    cityId: "",
    districts: "",
    districtsId: "",
    createTime: "", // 注册时间
    birthMonthDay: "", // 出生日期
    childBirthMonthDay: "", // 子女出生日期
    updateTime: "" // 最近修改时间
  };
export default {
  name: "UserList",
  data() {
    const checkCreateTime = (rule, value, callback) => {
      if (this.searchData.mobile || this.form.id || this.esSearch) {
        callback();
      } else {
        if (value) {
          callback();
        } else {
          callback(new Error("请输入注册时间"));
        }
      }
    };
    return {
      searchData: { ...searchDataSource },
      rules: {
        mobile: [{ required: false, message: "请输入手机号", trigger: "foucus" }],
        id: [{ validator: validateUserId, trigger: "foucus" }],
        createTime: [{ validator: checkCreateTime, trigger: "blur" }]
      },
      form: { ...formSource },
      searchNumber: 0,
      props: {
        value: "id",
        label: "name",
        lazy: true,
        lazyLoad(node, resolve) {
          const { value = 0, level } = node;
          getCity({ parentId: value, level }).then(result => {
            let data = result.data;
            data = data.map(item => {
              return { ...item, leaf: level >= 2 };
            });

            resolve(data);
          });
        }
      },
      lastId: null,
      prePageIndex: 1,
      pageIndex: 1,
      pageSize: 10,
      currentPage: 1,
      total: 0,
      loading: true,
      tableData: [],
      isShow: false,
      isAdvancedSearch: false,
      userActiveProjects: [],
      // 注册来源项目
      groupProjects: [],
      statusClass,
      bizStatus,
      originSystem,
      dataSource,
      hasChildrenFilter: Object.entries(hasChildren),
      maritalFilter: Object.entries(marital),
      educationFilter: Object.entries(education),
      credentialsTypeFilter: Object.entries(credentialsType),
      dataSourceFilter: Object.entries(dataSource),
      originSystemFilter: Object.entries(originSystem),
      contentHeight: window.innerHeight - 158,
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
    if (to.name == "detailUser") {
      this.$store.dispatch("app/cacheComponent", [from.name]);
    } else {
      this.$store.dispatch("app/cacheComponent", []);
    }

    next();
  },
  activated() {
    this.initCreateTimeRange();
    this.getGroupProjects();
    this.getUsers();
  },
  computed: {
    ...mapGetters(["groupId", "esSearch"])
  },
  mounted() {
    this.initCreateTimeRange();
    this.getGroupProjects();
    this.getUsers();

    // this.getUserActiveProjects();
  },
  methods: {
    inputHandle(val) {
      if (!this.esSearch) {
        if (val && val != "") {
          this.searchData.createTime = null;
          this.form.createTime = null;
          this.datePickLimit = false;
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
        this.form.createTime = [dayStart, dayEnd];
      } else {
        this.datePickLimit = false;
      }
    },
    seniorHandle() {
      this.form = { ...this.form, ...this.searchData };
      this.isShow = true;
    },
    // 查看用户详情
    showUser(userId, groupId, projectId) {
      this.$router.push({
        name: "detailUser",
        query: { userId, orgId: groupId }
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
      this.form.createTimeStart = (res && res[0]) || "";
      this.form.createTimeEnd = (res && res[1]) || "";
    },
    // 获取用户激活项目
    getUserActiveProjects() {
      const groupId = this.groupId;
      getUserActiveProjects({ groupId }).then(res => {
        const { data = [] } = res || [];
        this.userActiveProjects = data;
      });
    },
    // 获取注册来源项目
    getGroupProjects() {
      const groupId = this.groupId;
      getGroupProjects({ groupId }).then(res => {
        const { bizCode, data = [], msg } = res || {};
        if (bizCode !== 1 && msg) {
          this.$message({
            message: msg,
            type: "warning",
            onClose: () => {}
          });
        }
        this.groupProjects = data;
      });
    },
    // 选择省市区
    selectCityHandle(res) {
      const node = this.$refs.cascader.getCheckedNodes(),
        { path = [], pathLabels = [] } = node[0] || {},
        cityarea = {
          provinceId: path[0],
          cityId: path[1],
          districtsId: path[2],
          province: pathLabels[0],
          city: pathLabels[1],
          districts: pathLabels[2]
        };
      this.form = { ...this.form, ...cityarea };
    },
    // 禁止大于当前的年份
    disabledDateHandle(time) {
      const nowyear = new Date().getFullYear();
      return time.getFullYear() > nowyear;
    },
    // 出生日期
    pickHandle(res) {
      const startime = new Date(res[0]),
        endtime = new Date(res[1]),
        data = {
          birthMonthStart: startime.getMonth() + 1,
          birthMonthEnd: endtime.getMonth() + 1,
          birthDayStart: startime.getDate(),
          birthDayEnd: endtime.getDate()
        };

      this.form = { ...this.form, ...data };
    },
    // 子女出生日期
    childBirthPickHandle(res) {
      let data = {
        childBirthMonthStart: "",
        childBirthMonthEnd: "",
        childBirthDayStart: "",
        childBirthDayEnd: ""
      };
      if (!res) {
        return;
      }
      const startime = new Date(res[0]),
        endtime = new Date(res[1]);
      data = {
        childBirthMonthStart: startime.getMonth() + 1,
        childBirthMonthEnd: endtime.getMonth() + 1,
        childBirthDayStart: startime.getDate(),
        childBirthDayEnd: endtime.getDate()
      };

      this.form = { ...this.form, ...data };
    },
    // 最近修改时间
    updatePickHandle(res) {
      this.form.updateTimeStart = (res && res[0]) || "";
      this.form.updateTimeEnd = (res && res[1]) || "";
    },
    handleClose() {
      this.isShow = false;
    },
    cancelHandle() {
      // this.form = { ...formSource };
      this.handleClose();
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
        // this.isAdvancedSearch = false;

        const createTimeStart =
          this.searchData.createTime && this.searchData.createTime[0]
            ? parseTime(this.searchData.createTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
            : "";
        const createTimeEnd =
          this.searchData.createTime && this.searchData.createTime[1]
            ? parseTime(this.searchData.createTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
            : "";

        const { pageIndex, pageSize, currentPage, prePageIndex, groupId } = this,
          data = {
            ...this.searchData,
            pageIndex,
            pageSize,
            currentPage,
            prePageIndex,
            groupId,
            createTimeStart,
            createTimeEnd
          };

        this.form = { ...formSource };
        this.getUsers(data);
      });
    },
    async getUsers(submitdata) {
      const { lastId, pageIndex, pageSize, currentPage, prePageIndex, groupId } = this;

      const searchData = this.searchNumber > 0 ? { ...this.form } : { ...this.searchData };

      const createTimeStart =
        searchData.createTime && searchData.createTime[0]
          ? parseTime(searchData.createTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const createTimeEnd =
        searchData.createTime && searchData.createTime[1]
          ? parseTime(searchData.createTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";

      const defaultdata = {
        ...searchData,
        lastId,
        pageIndex,
        pageSize,
        currentPage,
        prePageIndex,
        groupId,
        createTimeStart,
        createTimeEnd
      };

      submitdata = submitdata || defaultdata;

      const res = await getUsers(submitdata),
        { bizCode, data, msg } = res || {},
        { list = [], totalCount } = data || {};

      if (bizCode !== 1 && msg) {
        this.$message({
          message: msg,
          type: "warning",
          onClose: () => {}
        });
      }

      this.loading = false;
      this.total = totalCount;
      this.tableData = list ? [...list] : [];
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

      this.getUsers();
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

        const { pageIndex, pageSize, currentPage, groupId, prePageIndex } = this,
          data = {
            ...this.form,
            pageIndex,
            pageSize,
            currentPage,
            prePageIndex,
            groupId
          };
        this.getUsers(data);
      });
    },
    calHandle() {
      const { form } = this,
        barfirst = [
          "createTime", // 注册时间
          "birthMonthDay", // 出生日期
          "childBirthMonthDay", // 子女出生日期
          "updateTime", // 最近修改时间
          "birthYearEnd",
          "ageEnd",
          // "createTimeEnd",
          // "updateTimeEnd",
          "birthMonthEnd",
          "birthDayEnd"
        ],
        barsec = [
          "birthDayStart",
          "birthDayEnd",
          "cityarea",
          "cityId",
          "districtsId",
          "province",
          "city",
          "districts",
          "childBirthMonthEnd",
          "childBirthDayStart",
          "childBirthDayEnd"
        ],
        arr = barfirst.concat(barsec);

      let number = 0;

      for (const prop in form) {
        if (form[prop] !== "" && form[prop] !== undefined && !arr.includes(prop)) {
          number++;
        }
      }

      this.searchNumber = number;
    },
    ageStartHandle(res) {
      const { ageEnd } = this.form,
        startage = Number(res);
      if (startage >= ageEnd) {
        const endage = startage + 1 > 120 ? 120 : startage + 1;
        this.form.ageEnd = endage;
      }
    },
    ageEndHandle(res) {
      const { ageStart } = this.form,
        endage = Number(res);
      if (endage <= ageStart) {
        const startage = endage - 1 > 0 ? endage - 1 : 0;
        this.form.ageStart = startage;
      }
    },
    // 结束年份选择
    yearEndHandle(year) {
      const { birthYearStart } = this.form,
        selectyear = Number(year);
      if (selectyear < Number(birthYearStart) || !birthYearStart) {
        this.form.birthYearStart = String(selectyear - 1);
      }
    },
    // 开始年份选择
    yearStartHandle(year) {
      const { birthYearEnd } = this.form,
        selectyear = Number(year);
      if (selectyear > Number(birthYearEnd)) {
        const nowyear = new Date().getFullYear(),
          endTime = selectyear + 1 > nowyear ? nowyear : selectyear + 1;
        this.form.birthYearEnd = String(endTime);
      }
    },
    exportHandle() {
      this.$showExport
        .show({
          totalNum: -1
        })
        .then(res => {
          if (res.type) {
            this.exportUsers(res.type);
          }
        });
    },
    async exportUsers(exportCount) {
      // const { pageIndex, searchData, groupId } = this,
      //   submitdata = {
      //     ...searchData,
      //     pageIndex,
      //     pageSize: exportCount,
      //     groupId,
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
      
      const { pageIndex, pageSize, currentPage, prePageIndex, groupId } = this;

      const submitdata = {
        ...searchData,
        ...this.form,
        pageIndex,
        pageSize: exportCount,
        currentPage,
        prePageIndex,
        groupId,
        createTimeStart,
        createTimeEnd
      };
      const res = await exportUsers(submitdata),
        { bizCode, data, msg } = res || {};
      if (bizCode === 1) {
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
    },
    projectHandle
  }
};
</script>
<style scoped lang="scss">
.demo-drawer__content {
  height: 800px;
  overflow-y: scroll;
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

.wd-158 {
  width: 158px;
}
</style>

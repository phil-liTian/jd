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
                <el-form-item label="会员卡号">
                  <el-input
                    v-model.number="searchData.cardNo"
                    autocomplete="off"
                    clearable
                    maxlength="20"
                    placeholder="请输入会员卡号"
                    @input="inputHandle"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号" prop="mobile">
                  <el-input
                    v-model="searchData.mobile"
                    autocomplete="off"
                    maxlength="30"
                    clearable
                    placeholder="请输入手机号"
                    @input="inputHandle"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="执行时间" prop="runTime">
                  <el-date-picker
                    v-model="searchData.runTime"
                    style="width: 100%"
                    clearable
                    type="datetimerange"
                    range-separator="至"
                    start-placeholder="开始时间"
                    end-placeholder="结束时间"
                    :default-time="['00:00:00', '23:59:59']"
                    :picker-options="pickerOptions"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="20">
              <el-col :span="8">
                <el-form-item label="是否降级">
                  <el-select
                    v-model="searchData.isDe"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="0" label="否" />
                    <el-option :value="1" label="是" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="当前等级">
                  <el-select
                    v-model="searchData.cardTypeBeforeId"
                    style="width: 100%"
                    placeholder="请选择"
                    clearable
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
                <el-form-item label="目标等级">
                  <el-select
                    v-model="searchData.cardTypeAfterId"
                    style="width: 100%"
                    placeholder="请选择"
                    clearable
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
            <el-row>
              <el-col :span="8">
                <el-form-item label="会员池">
                  <el-select
                    v-model="searchData.memberPoolId"
                    style="width: 100%"
                    placeholder="请选择"
                    clearable
                  >
                    <el-option
                      v-for="item in memberPools"
                      :key="item.id"
                      :value="item.id"
                      :label="item.name"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="开卡商场">
                  <el-select
                    v-model="searchData.projectId"
                    style="width: 100%"
                    placeholder="请选择"
                    clearable
                  >
                    <el-option
                      v-for="(item, index) in projectOptions"
                      :key="index"
                      :label="item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchHandle"
                >搜索</el-button
              >
              <QueryControll
                :biz-type="2"
                :get-month="updateMonth"
                style="display: inline; padding-left: 10px"
              />
            </el-form-item>
          </el-form>
        </div>
        <div class="pg-operation-box">
          <el-button
            v-if="checkPermission('DegradeProgressListExport') && total"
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
            <!-- <div class="pg-result-tip pd-10">
            <span class="tip-left">到执行时间后，如果会员池降级执行开关是开启的，会按照计算结果执行会员自动降/保级。</span>
            <span class="tip-right">
              当前待计算任务
              <span class="tip-number">4</span>条
            </span>
            </div>-->
            <el-table v-if="tableData.length" ref="multipleTable" :data="tableData" stripe>
              <el-table-column prop="memberPoolId" label="会员池ID" width="90px" />
              <el-table-column prop="memberPoolName" label="会员池名称" />
              <el-table-column label="会员卡号" prop="cardNo" />
              <el-table-column label="手机号" prop="mobile" />
              <el-table-column label="开卡商场" prop="projectName" />
              <el-table-column label="当前卡等级" prop="titleBefore" />
              <el-table-column label="保级进度">
                <template slot-scope="scope">
                  {{ scope.row.currentConditionValue }}/{{ scope.row.conditionValue
                  }}{{ deGradeCondition[scope.row.deGradeCondition] }}
                </template>
              </el-table-column>
              <el-table-column label="预计降级or保级">
                <template slot-scope="scope">
                  {{ scope.row.isDe == 1 ? "降级" + scope.row.titleAfter : "保级" }}
                </template>
              </el-table-column>
              <el-table-column label="执行时间" prop="runTime" />
              <el-table-column label="计算周期" width="160px">
                <template slot-scope="scope"
                  >{{ scope.row.startTime }}-{{ scope.row.endTime }}</template
                >
              </el-table-column>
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
import { getMemberPrede, getMemberCard, exportMemberDemotionList } from "@/api/user/index";
import { getGroupPool } from "@/api/project/index";
import { getProjectOptions } from "@/api/memberpool";
import { parseTime, validTime } from "@/utils/index";
// import { validateMobile } from "@/utils/validate";
import QueryControll from "@/components/user/querycontroll";

let _this = null;

export default {
   components: {
    QueryControll
  },
  data() {
    const checkRunTime = (rule, value, callback) => {
      if (this.searchData.mobile || this.searchData.cardNo || this.esSearch) {
        callback();
      } else {
        if (value) {
         // 将日期字符串转换为时间戳（若已是时间戳则无需转换）
          let runTimeStart = new Date(this.searchData.runTime[0]).getTime();
          let runTimeEnd = new Date(this.searchData.runTime[1]).getTime();

          let day32=this.day31 +  24 * 3600 * 1000
          if(runTimeEnd-runTimeStart > day32){
            callback(new Error("时间范围筛选过大，限1个月内"));
          }else{
            callback();
          }
        } else {
          callback(new Error("请输入执行时间"));
        }
      }
    };
    return {
      searchData: {
        cardNo: "",
        mobile: "",
        runTime: "",
        isDe: "",
        cardTypeBeforeId: "",
        cardTypeAfterId: "",
        memberPoolId: ""
      },
      rules: {
        mobile: [{ required: false, message: "请输入手机号", trigger: "foucus" }],
        runTime: [{ validator: checkRunTime, trigger: "blur" }]
      },
      memberPools: [],
      membercard: [],
      deGradeCondition: {
        1: "积分",
        2: "元",
        3: "次数",
        4: "积分"
      },
      prePageIndex: 1,
      pageIndex: 1,
      pageSize: 20,
      currentPage: 1,
      total: 0,
      loading: true,
      tableData: [],
      projectOptions: [],
      // 允许查询最近X个月的数据
      queryMonth: "",
      pickerMinDate: null,
      pickerMaxDate: null,
      day31: 31 * 24 * 3600 * 1000,
      datePickLimit: true,
      pickerOptions: {
        onPick: ({ maxDate, minDate }) => {
          if (minDate && _this.pickerMinDate) {
            _this.pickerMinDate = null;
          } else if (minDate) {
            _this.pickerMinDate = minDate.getTime();
          }
        },
        disabledDate(time) {
          if (_this.pickerMinDate && _this.datePickLimit && !_this.esSearch) {
            return (
              time.getTime() > _this.pickerMinDate + _this.day31 ||
              time.getTime() < _this.pickerMinDate - _this.day31 ||
              validTime(time, _this.queryMonth)
            );
          }
          return validTime(time, _this.queryMonth);
        }
      }
    };
  },
  created() {
    _this = this;
  },
  mounted() {
    
    this.initRunTimeRange();

    this.getMemberPrede();
    this.getMemberCard();
    this.getGroupPool();

  },
  computed: {
    ...mapGetters(["groupId"]),
    esSearch: function () {
      return false;
    },
  },
  methods: {

    inputHandle(val) {
      if (!this.esSearch) {
        if (val && val != "") {
          this.datePickLimit = false;
          this.searchData.runTime = null;
        } else {
          this.initRunTimeRange();
          this.datePickLimit = true;
        }
      }
    },
    // 初始化开卡时间范围为31天
    initRunTimeRange() {
      if (!this.esSearch) {
        const dayEnd = new Date(
          new Date(new Date().toLocaleDateString()).getTime() + 24 * 60 * 60 * 1000 - 1
        );
        const dayStart = new Date(
          new Date(new Date().toLocaleDateString()).setDate(dayEnd.getDate() - 31)
        );
        this.searchData.runTime = [dayStart, dayEnd];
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
        this.getMemberPrede();
      });
    },
    getMemberPrede() {
      let groupId = this.groupId,
        { pageIndex, pageSize, prePageIndex, searchData } = this,
        submitdata = {
          ...searchData,
          groupId,
          prePageIndex,
          pageIndex,
          pageSize
        };

      submitdata.runTimeStart =
        this.searchData.runTime && this.searchData.runTime[0]
          ? parseTime(this.searchData.runTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      submitdata.runTimeEnd =
        this.searchData.runTime && this.searchData.runTime[1]
          ? parseTime(this.searchData.runTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";

      getMemberPrede(submitdata).then(res => {
        let { bizCode, data, msg } = res || {},
          { list = [], totalCount = 0 } = data || {};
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
     updateMonth(month) {
      this.queryMonth = month;
    },
    handleCurrentChange(currentpage) {
      this.pageIndex = currentpage;
      this.prePageIndex = currentpage;
      this.loading = true;
      this.getMemberPrede();
    },
    // 获取会员卡等级
    getMemberCard() {
      const groupId = this.groupId;
      getMemberCard({ groupId }).then(res => {
        const { bizCode, data = [], msg } = res || {};
        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning"
          });
        }
        this.membercard = data;
      });
    },
    // 获取集团下面的业务池
    getGroupPool() {
      const groupId = this.groupId;
      getGroupPool({ groupId }).then(res => {
        let { bizCode, data = [], msg } = res || {};
        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning"
          });
        }
        data = data.filter(item => {
          return item.businessType == 1 || item.businessType == 3;
        });
        this.memberPools = data;
      });

      getProjectOptions({
        groupId: this.$store.getters.groupId
      })
        .then(res => {
          // console.log(res)
          if (res && res.bizCode == 1) {
            this.projectOptions = res.data;
          }
        })
        .catch(res => {});
    },
    // 开始积分
    pointStartHandle(res) {
      const { ageEnd } = this.searchData,
        startage = Number(res);
      if (startage >= ageEnd) {
        const endage = startage + 1;
        this.searchData.ageEnd = endage;
      }
    },
    // 结束积分
    pointEndHandle(res) {
      const { ageStart } = this.searchData,
        endage = Number(res);
      if (endage <= ageStart) {
        const startage = endage - 1 > 0 ? endage - 1 : 0;
        this.searchData.ageStart = startage;
      }
    },
    exportHandle() {
      this.$showExport
        .show({
          totalNum: this.total
        })
        .then(res => {
          if (res.type) {
            this.exportMemberDemotionList(res.type);
          }
        });
    },
    async exportMemberDemotionList(exportCount) {
      let { pageIndex, pageSize, searchData, groupId } = this,
        submitdata = {
          ...searchData,
          pageIndex,
          pageSize: exportCount,
          groupId
        };
        
      submitdata.runTimeStart =
        this.searchData.runTime && this.searchData.runTime[0]
          ? parseTime(this.searchData.runTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      submitdata.runTimeEnd =
        this.searchData.runTime && this.searchData.runTime[1]
          ? parseTime(this.searchData.runTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
          
      let res = await exportMemberDemotionList(submitdata),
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
                query: { groupId }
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

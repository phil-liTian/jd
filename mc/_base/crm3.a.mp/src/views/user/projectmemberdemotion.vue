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
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="执行时间">
                  <el-date-picker
                    v-model="searchData.runTime"
                    style="width: 100%"
                    clearable
                    type="datetimerange"
                    range-separator="至"
                    start-placeholder="开始时间"
                    end-placeholder="结束时间"
                    :default-time="['00:00:00', '23:59:59']"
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
            <!-- <el-row>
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
            </el-row> -->
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchHandle"
                >搜索</el-button
              >
            </el-form-item>
          </el-form>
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
import { getMemberPrede, getMemberCard } from "@/api/user/index";
import { getGroupPool } from "@/api/project/index";
import { getProjectOptions } from "@/api/memberpool";
import { parseTime, validTime } from "@/utils/index";
// import { validateMobile } from "@/utils/validate";

let _this = null;

export default {
  data() {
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
        mobile: [{ required: false, message: "请输入手机号", trigger: "foucus" }]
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
      pickerOptions: {
        disabledDate(time) {
          return validTime(time, _this.queryMonth);
        }
      }
    };
  },
  computed: {
    ...mapGetters(["groupId"]),
    ...mapGetters(["projectId"])
  },
  created() {
    _this = this;
  },
  mounted() {
    this.getMemberPrede();
    this.getMemberCard();
    this.getGroupPool();
  },
  methods: {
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
      const groupId = this.groupId;
      let { pageIndex, pageSize, prePageIndex, searchData } = this,
        submitdata = {
          ...searchData,
          groupId,
          prePageIndex,
          pageIndex,
          pageSize
        };

      submitdata.memberPoolId = this.$store.getters.projectInfo[this.projectId].memberPoolId;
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
    handleCurrentChange(currentpage) {
      this.pageIndex = currentpage;
      this.prePageIndex = currentpage;
      this.loading = true;
      this.getMemberPrede();
    },
    // 获取会员卡等级
    getMemberCard() {
      const groupId = this.groupId;
      const projectId = this.$store.getters.projectId;
      getMemberCard({ groupId, projectId }).then(res => {
        const { bizCode, data = [], msg } = res || {};
        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning"
          });
        }
        const memberPoolId = this.$store.getters.projectInfo[projectId].memberPoolId;
        const data2 = data.filter(t => t.memberPoolId == memberPoolId);
        this.membercard = data2;
      });
    },
    // 获取集团下面的业务池
    getGroupPool() { debugger;
      const groupId = this.groupId;
      const projectId = this.$store.getters.projectId;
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
            debugger;
            const memberPoolId = this.$store.getters.projectInfo[projectId].memberPoolId;
            const data2 = res.data.filter(t => t.memberPoolId == memberPoolId);
            this.projectOptions = data2;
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
    }
  }
};
</script>

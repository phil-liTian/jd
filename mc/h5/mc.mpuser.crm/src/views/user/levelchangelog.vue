<template>
  <div class="app-container">
    <div class="memberpool-list-main pg-box">
      <page-head name="升降级记录" />
      <el-form
        ref="form"
        v-model="formData"
        class="memberpool-search-form search-form"
        size="large"
        :rules="rules"
        :model="formData"
        label-width="170px"
      >
        <el-row>
          <el-col :span="8">
            <el-form-item label="会员池" prop="memberPoolId">
              <el-select
                v-model="formData.memberPoolId"
                placeholder="请选择"
                style="width: 100%"
                clearable
              >
                <el-option
                  v-for="(item, index) in poolsOptions"
                  :key="index"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="会员卡号" prop="cardNo">
              <el-input v-model="formData.cardNo" maxlength="20" placeholder="请输入" clearable @input="inputHandle"/>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="手机号" prop="mobile">
              <el-input v-model="formData.mobile" maxlength="30" placeholder="请输入" clearable @input="inputHandle"/>
            </el-form-item>
          </el-col>
        </el-row>

        <el-row>
          <el-col :span="8">
            <el-form-item label="变更方式" prop="gradeChangeType">
              <el-select
                v-model="formData.gradeChangeType"
                placeholder="请选择"
                style="width: 100%"
                clearable
              >
                <el-option
                  v-for="(item, index) in gradeChangeTypeOptions"
                  :key="index"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="变更前等级" prop="cardTypeBeforeId">
              <el-select
                v-model="formData.cardTypeBeforeId"
                placeholder="请选择"
                style="width: 100%"
                clearable
              >
                <el-option-group v-for="group in cardOptions" :key="group.id" :label="group.name">
                  <el-option
                    v-for="item in group.group"
                    :key="item.id"
                    :label="item.name"
                    :value="item.id"
                  />
                </el-option-group>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="变更后等级" prop="cardTypeAfterId">
              <el-select
                v-model="formData.cardTypeAfterId"
                placeholder="请选择"
                style="width: 100%"
                clearable
              >
                <el-option-group v-for="group in cardOptions" :key="group.id" :label="group.name">
                  <el-option
                    v-for="item in group.group"
                    :key="item.id"
                    :label="item.name"
                    :value="item.id"
                  />
                </el-option-group>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="8">
            <el-form-item label="等级变更时间" prop="createTime">
              <el-date-picker
                v-model="formData.createTime"
                style="width: 100%"
                clearable
                type="datetimerange"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                :default-time="['00:00:00', '23:59:59']"
                :picker-options="pickerOptions"
              />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="变更类型" prop="gradeType">
              <el-select
                v-model="formData.gradeType"
                placeholder="请选择"
                style="width: 100%"
                clearable
              >
                <el-option
                  v-for="(item, index) in gradeTypeOptions"
                  :key="index"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="8">
            <el-form-item label prop>
              <el-button :disabled="disabled" round size="small" icon="el-icon-search" @click="searchTable()"
                >搜索</el-button
              >
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <div
        v-if="checkPermission('GroupGradeRecordListExport') && table.total > 0"
        class="pg-operation-box"
      >
        <el-button icon="el-icon-download" plain size="small" type="primary" @click="exportHandle"
          >导出</el-button
        >
      </div>
      <div class="pg-result-box hasloading">
        <LoadingArea v-show="table.loading" />
        <transition name="fade">
          <el-table
            v-if="table.data && table.data.length"
            ref="multipleTable"
            :data="table.data"
            stripe
          >
            <el-table-column prop="memberPoolName" label="会员池" />
            <el-table-column prop="cardNo" label="会员卡号" />
            <el-table-column prop="mobile" label="手机号" />
            <el-table-column prop="gradeType" label="变更类型">
              <template slot-scope="{ row }">
                <span>{{ gradeTypeFilter(row.gradeType) }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="gradeChangeType" label="变更方式">
              <template slot-scope="{ row }">
                <span>{{ gradeChangeTypeFilter(row.gradeChangeType) }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="titleBefore" label="变更前等级" />
            <el-table-column prop="titleAfter" label="变更后等级" />
            <el-table-column prop="createTime" label="等级变更时间" width="160" />
            <el-table-column prop="remark" label="等级变更备注" />
            <el-table-column prop="expireTime" label="等级有效期" />
            <el-table-column prop="updater" label="操作人" />
          </el-table>
        </transition>
        <EmptyArea v-show="!table.loading && !table.data.length" />
      </div>
      <div class="pg-pagination-box">
        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="pageIndex"
          :limit.sync="pageSize"
          @pagination="pagination"
        />
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";

import {
  getGrouppoolsList,
  getCardListByGroup,
  getLevelChangeList,
  exportGroupGradeRecords
} from "@/api/logs";
import { parseTime } from "@/utils/index";
// import { validateMobile } from "@/utils/validate";

export default {
  name: "MemberpoolList",
  components: {
    Pagination
  },
  data() {
    const checkCreateTime = (rule, value, callback) => {
      if (this.formData.mobile || this.formData.cardNo) {
        callback();
      } else {
        if (value) {
          callback();
        } else {
          callback(new Error("请输入等级变更时间"));
        }
      }
    };
    return {
      formData: {
        memberPoolId: "",
        gradeChangeType: "",
        cardNo: "",
        mobile: "",
        cardTypeBeforeId: "",
        cardTypeAfterId: "",
        createTime: ["", ""]
      },
      rules: {
        mobile: [{ required: false, message: "请输入手机号", trigger: "foucus" }],
        createTime: [{ validator: checkCreateTime, trigger: "blur" }]
      },
      poolsOptions: [],
      gradeChangeTypeOptions: [
        { id: 1, name: "自动升降" },
        { id: 2, name: "手动调整" }
      ],
      gradeTypeOptions: [
        { id: 1, name: "升级" },
        { id: 2, name: "降级" },
        { id: 3, name: "保级" }
      ],
      cardOptions: [],
      table: {
        loading: true,
        data: [],
        total: 0
      },
      pageIndex: 1,
      pageSize: 10,
      pagePreIndex: 1,
      disabled: true,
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
  created() {
    this.formData.cardNo = this.$route.query.cardno;
    this.getOptions();
    this.initCreateTimeRange();
    this.getList();
  },
  computed: {
    ...mapGetters(["groupId"])
  },
  methods: {
     inputHandle(val) {
      if (val && val != "") {
        this.datePickLimit = false;
        this.formData.createTime = null;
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
      this.formData.createTime = [dayStart, dayEnd];
    },
    pagination(val) {
      this.pageSize = val.limit;
      this.pageIndex = val.page;

      this.getList();
    },
    getOptions() {
      getGrouppoolsList({
        groupId: this.$store.getters.groupId
      })
        .then(res => {
          // console.log(res)
          if (res && res.bizCode == 1) {
            this.poolsOptions = res.data.filter(f => f.businessType == 1 || f.businessType == 3);
          }
        })
        .catch(res => {});
      getCardListByGroup({
        groupId: this.$store.getters.groupId,
        projectId: this.$store.getters.projectId
      })
        .then(res => {
          if (res && res.bizCode == 1) {
            this.cardOptions = res.data.map(m => {
              let group = [];
              if (m.memberCardConfigs && m.memberCardConfigs.length) {
                group = m.memberCardConfigs.map(_m => {
                  return {
                    id: _m.id,
                    name: _m.title
                  };
                });
              }
              return {
                name: m.memberPoolName,
                id: m.memberPoolId,
                group: group
              };
            });
          }
        })
        .catch(res => {});
    },
    searchTable() {
      this.$refs.form.validate(valid => {
        if (!valid) {
          return false;
        }
        this.table.data = [];
        this.pageIndex = 1;
        this.pageSize = 10;

        this.getList();
      });
    },
    getList() {
      this.table.loading = true;
      this.disabled = true;
      const createTimeStart =
        this.formData.createTime && this.formData.createTime[0]
          ? parseTime(this.formData.createTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const createTimeEnd =
        this.formData.createTime && this.formData.createTime[1]
          ? parseTime(this.formData.createTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      getLevelChangeList({
        cardNo: this.formData.cardNo,
        cardTypeAfterId: this.formData.cardTypeAfterId,
        cardTypeBeforeId: this.formData.cardTypeBeforeId,
        createTimeEnd: createTimeEnd,
        createTimeStart: createTimeStart,
        gradeChangeType: this.formData.gradeChangeType,
        groupId: this.$store.getters.groupId || this.$route.query.groupId,
        memberPoolId: this.formData.memberPoolId,
        mobile: this.formData.mobile,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        prePageIndex: this.pagePreIndex,
        gradeType: this.formData.gradeType
      })
        .then(res => {
          // console.log(res)
          this.table.loading = false;
          this.disabled = false;
          if (res && res.bizCode == 1) {
            this.pagePreIndex = this.pageIndex;
            this.table.data = res.data.list;
            this.table.total = res.data.totalCount;
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(err => {
          this.table.loading = false;
          this.disabled = false;
          this.table.data = [];
          this.table.total = 0;
        });
    },
    gradeChangeTypeFilter(val) {
      if (!val) return "";
      return this.gradeChangeTypeOptions.find(f => f.id == val).name;
    },
    gradeTypeFilter(val) {
      if (!val) return "";
      return this.gradeTypeOptions.find(f => f.id == val).name;
    },
    exportHandle() {
      this.$showExport
        .show({
          totalNum: this.table.total
        })
        .then(res => {
          if (res.type) {
            this.exportGradeRecords(res.type);
          }
        });
    },
    async exportGradeRecords(exportCount) {
      const createTimeStart =
        this.formData.createTime && this.formData.createTime[0]
          ? parseTime(this.formData.createTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const createTimeEnd =
        this.formData.createTime && this.formData.createTime[1]
          ? parseTime(this.formData.createTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const submitdata = {
        cardNo: this.formData.cardNo,
        cardTypeAfterId: this.formData.cardTypeAfterId,
        cardTypeBeforeId: this.formData.cardTypeBeforeId,
        createTimeEnd: createTimeEnd,
        createTimeStart: createTimeStart,
        gradeChangeType: this.formData.gradeChangeType,
        groupId: this.$store.getters.groupId || this.$route.query.groupId,
        memberPoolId: this.formData.memberPoolId,
        mobile: this.formData.mobile,
        pageIndex: this.pageIndex,
        pageSize: exportCount,
        prePageIndex: this.pagePreIndex,
        gradeType: this.formData.gradeType
      };
      let res = await exportGroupGradeRecords(submitdata),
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
.memberpool-list-main {
  .memberpool-search-form {
    padding-top: 20px;
    padding-right: 20px;
  }
  .under-line {
    color: #409eff;
    text-decoration: underline;
  }
}
</style>

<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box wd-1000">
          <el-form ref="form" :model="form" :rules="rules" label-width="230px" size="large">
            <el-form-item label="延期产品">
              <el-radio-group v-model="form.prodType" @change="OnRadioChange">
                <el-radio :label="1">集团产品</el-radio>
                <el-radio :label="2">应用产品</el-radio>
                <el-radio :label="3">数据产品</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item v-if="form.prodType == 1" label="集团" prop="groupId">
              <el-select
                v-model="form.groupId"
                style="width: 50%"
                clearable
                placeholder="请选择集团"
                filterable
                @change="onSelectChange"
              >
                <el-option
                  v-for="item in groupBriList"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item v-if="form.prodType == 2" label="项目" prop="mallId">
              <el-select
                v-model="form.mallId"
                style="width: 50%"
                clearable
                placeholder="请选择项目"
                filterable
                @change="onSelectChange"
              >
                <el-option
                  v-for="item in mallBriList"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item v-if="form.prodType == 3" label="BI项目组" prop="projectId">
              <el-select
                v-model="form.projectId"
                style="width: 50%"
                clearable
                placeholder="请选择BI项目组"
                filterable
                @change="onSelectChange"
              >
                <el-option
                  v-for="item in projectBriList"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="选择延期的产品" prop="maintPlanIdList">
              <el-table ref="dataList" :data="dataList" @selection-change="handleSelectionChange">
                <el-table-column type="selection" width="50" />
                <el-table-column prop="prodId" width="100" label="产品ID" />
                <el-table-column prop="prodName" width="227" label="产品名称" />
                <el-table-column prop="planNo" width="150" label="维保计划编号" />
                <el-table-column prop="expiredTime" width="200" label="后台到期时间" />
              </el-table>
            </el-form-item>
            <el-form-item label="延期方式">
              <el-select
                v-model="form.delayType"
                clearable
                placeholder="请选择"
                @change="onTypeChange"
              >
                <el-option :value="1" label="指定时长"></el-option>
                <el-option :value="2" label="指定日期"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item v-if="form.delayType == 1" label="申请延期天数" prop="delayDays">
              <el-input
                v-model="form.delayDays"
                placeholder="请输入延期天数"
                clearable
                style="width: 50%"
                maxlength="10"
              ></el-input>
            </el-form-item>
            <el-form-item v-if="form.delayType == 2" label="申请延期至" prop="delayTime">
              <el-date-picker
                style="width: 50%"
                type="date"
                v-model="form.delayTime"
                placeholder="选择日期"
                value-format="yyyy-MM-dd HH:mm:ss"
              />
            </el-form-item>
            <el-form-item label="延期原因分类" prop="delayReasonId">
              <el-select
                v-model="form.delayReasonId"
                style="width: 50%"
                clearable
                placeholder="请选择延期原因分类"
                filterable
                multiple
                :multiple-limit="20"
              >
                <el-option
                  v-for="item in delayReasonList"
                  :key="item.code"
                  :label="item.name"
                  :value="Number(item.code)"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="原因" prop="remark">
              <el-input
                v-model="form.remark"
                placeholder="请输入原因"
                clearable
                maxlength="200"
                style="width: 50%"
              ></el-input>
            </el-form-item>
            <el-form-item>
              <el-button @click="$router.push({ name: 'maintList' })">返回</el-button>
              <el-button type="primary" @click="save">提交</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getEffectMaintPlanList, delayMaintPlan } from "@/api/maintplan";
import { getMallBriList, getGroupBriList, getProjectBriList, getBasicData } from "@/api/service";
export default {
  data() {
    let checkGroupId = (rule, value, callback) => {
      if (this.form.prodType == 1) {
        if (!value) {
          callback(new Error("请选择集团"));
        }
      }
      callback();
    };
    let checkMallId = (rule, value, callback) => {
      if (this.form.prodType == 2) {
        if (!value) {
          callback(new Error("请选择项目"));
        }
      }
      callback();
    };
    let checkProjectId = (rule, value, callback) => {
      if (this.form.prodType == 3) {
        if (!value) {
          callback(new Error("请选择BI项目组"));
        }
      }
      callback();
    };
    return {
      form: {
        maintPlanIdList: null,
        dateRange: null,
        delayType: 1,
        delayDays: null,
        delayTime: null,
        remark: null,
        delayReasonId: null,
        delayReasons: null
      },
      rules: {
        maintPlanIdList: [{ required: true, message: "请选择延期的产品", trigger: "blur" }],
        delayDays: [
          { required: true, message: "请输入延期天数", trigger: "blur" },
          { pattern: /^[1-9]\d*$/, message: "请输入数字格式" }
        ],
        delayTime: [{ required: true, message: "请选择延期日期", trigger: "blur" }],
        delayReasonId: [{ required: true, message: "请选择延期原因分类", trigger: "blur" }]
      },
      mallBriList: [],
      groupBriList: [],
      projectBriList: [],
      dataList: [],
      delayReasonList: []
    };
  },
  created() {
    this.LoadSelectData();
  },
  methods: {
    //加载下拉框数据
    LoadSelectData() {
      //加载项目下拉数据
      getMallBriList().then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.mallBriList = res.d.data;
        }
      });
      //加载集团下拉数据
      getGroupBriList().then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.groupBriList = res.d.data;
        }
      });
      // 加载项目下拉数据
      getProjectBriList().then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.projectBriList = res.d.data;
        }
      });
      // 加载延期原因分类数据
      getBasicData({ code: 24 }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.delayReasonList = res.d.data;
        }
      });
    },
    OnRadioChange() {
      this.form.groupId = null;
      this.form.mallId = null;
      this.form.projectId = null;
      this.dataList = null;
    },
    async onSelectChange() {
      var form = this.form;
      var req = { groupId: form.groupId, mallId: form.mallId, projectId: form.projectId };
      await getEffectMaintPlanList(req).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dataList = res.d.data;
        }
      });
    },
    handleSelectionChange(selecrRows) {
      if (selecrRows.length > 0) {
        this.form.maintPlanIdList = selecrRows.map(function (x) {
          return x.id;
        });
      } else {
        this.form.maintPlanIdList = [];
      }
    },
    async save() {
      this.$refs.form.validate(async val => {
        if (!val) return;

        this.form.delayReasonIds = this.form.delayReasonId.join();

        let temp = "";
        this.form.delayReasonId.forEach(id => {
          var delayReason = this.delayReasonList.find(item => item.code == id);
          if (delayReason != null) {
            temp += delayReason.name + ",";
          }
        });

        this.form.delayReasons = temp.substring(0, temp.lastIndexOf(","));

        var req = this.form;
        await delayMaintPlan(req).then(res => {
          if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
            this.$message({
              message: "提交成功！",
              type: "success"
            });
            //location.reload();
            this.OnRadioChange();
            this.form = {
              maintPlanIdList: null,
              dateRange: null,
              delayType: 1,
              delayDays: null,
              delayTime: null,
              remark: null,
              delayReasonId: null,
              delayReasons: null
            };
          } else {
            this.$message.error(res.msg || res.d.msg);
          }
        });
      });
    },
    onTypeChange() {
      this.form.delayDays = null;
      this.form.delayTime = null;
    },
    change(e) {
      this.$forceUpdate();
    }
  }
};
</script>

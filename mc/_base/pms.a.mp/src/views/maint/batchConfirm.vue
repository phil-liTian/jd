<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box wd-1000">
          <el-form ref="form" :model="form" :rules="rules" label-width="230px">
            <el-form-item label="维保确认产品">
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
            <el-form-item label="选择确认的产品" prop="maintIdList">
              <el-table
                ref="dataList"
                style="width: 80%"
                :data="dataList"
                @selection-change="handleSelectionChange"
              >
                <el-table-column type="selection" width="50"></el-table-column>
                <el-table-column prop="prodId" width="100" label="产品ID"> </el-table-column>
                <el-table-column prop="prodName" width="200" label="产品名称"> </el-table-column>
                <el-table-column prop="startTime" width="232" label="开通时间"> </el-table-column>
                <!-- <el-table-column prop="amount" width="220" label="付费金额"
                  ><template slot-scope="scope"
                    ><el-input
                      v-model="scope.row.amount"
                      type="number"
                      size="mini"
                      style="width: 150px"
                      placeholder="0"
                    ></el-input>
                    元</template
                  ></el-table-column
                > -->
              </el-table>
            </el-form-item>
            <el-form-item label="维保时段" prop="dateRange">
              <el-date-picker
                v-model="form.dateRange"
                type="daterange"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                value-format="yyyy-MM-dd"
              >
              </el-date-picker>
            </el-form-item>
            <el-form-item label="维保到期预警" prop="alertDays">
              <el-input
                v-model="form.alertDays"
                placeholder="请输入预警天数"
                clearable
                style="width: 30%"
                maxlength="10"
              ></el-input>
              天
            </el-form-item>
            <el-form-item>
              <el-button @click="$router.push({ name: 'maintList' })">返回</el-button>
              <el-button type="primary" @click="save">通过</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getListByMall, confirmMaint } from "@/api/maint";
import { getMallBriList, getGroupBriList, getProjectBriList } from "@/api/service";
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
        dateRange: [],
        maintIdList: [],
        alertDays: null,
        groupId: null,
        mallId: null,
        projectId: null
      },
      rules: {
        groupId: [
          { required: true, message: "请选择集团", trigger: "blur", validator: checkGroupId }
        ],
        mallId: [
          { required: true, message: "请选择项目", trigger: "blur", validator: checkMallId }
        ],
        projectId: [
          { required: true, message: "请选择BI项目组", trigger: "blur", validator: checkProjectId }
        ],
        maintIdList: [{ required: true, message: "请选择续保的产品", trigger: "blur" }],
        dateRange: [{ required: true, message: "请选择维保时段", trigger: "blur" }],
        alertDays: [{ required: true, message: "请输入预警天数", trigger: "blur" }]
      },
      mallBriList: [],
      groupBriList: [],
      projectBriList: [],
      dataList: [],
      pickerOptions: {
        disabledDate(time) {
          return time.getTime() < Date.now() - 8.64e7;
        }
      }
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
    },
    OnRadioChange() {
      this.form.dateRange = [];
      this.form.groupId = null;
      this.form.mallId = null;
      this.form.projectId = null;
      this.form.maintIdList = [];
      this.form.amountList = [];
      this.form.alertDays = null;
      this.dataList = [];
    },
    onSelectChange() {
      var form = this.form;
      var req = {
        groupId: form.groupId,
        mallId: form.mallId,
        projectId: form.projectId,
        useType: 2,
        maintStatus: 0
      };
      getListByMall(req).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dataList = res.d.data;
        }
      });
    },
    handleSelectionChange(selecrRows) {
      if (selecrRows.length > 0) {
        this.form.maintIdList = selecrRows.map(function (x) {
          return x.id;
        });
      } else {
        this.form.maintIdList = [];
      }
    },
    save() {
      this.$refs.form.validate(async val => {
        if (!val) return;
        var req = this.form;
        req.maintIdList.forEach(id => {
          var m = this.dataList.filter(x => {
            if (id == x.id) {
              return x;
            }
          });
        });
        req.startTime = req.dateRange[0] + " 00:00:00";
        req.endTime = req.dateRange[1] + " 00:00:00";
        confirmMaint(req).then(res => {
          if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
            this.$message({
              message: "提交成功！",
              type: "success"
            });
            this.OnRadioChange();
          } else {
            this.$message.error("提交失败！");
          }
        });
      });
    }
  }
};
</script>

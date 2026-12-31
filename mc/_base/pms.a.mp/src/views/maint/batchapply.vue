<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box wd-1000">
          <el-form ref="form" :model="form" :rules="rules" label-width="230px" size="large">
            <el-form-item label="续保产品">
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
            <el-form-item v-if="form.prodType == 3" label=" BI项目组" prop="projectId">
              <el-select
                v-model="form.projectId"
                style="width: 50%"
                clearable
                placeholder="请选择 BI项目组"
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
            <el-form-item label="选择续保的产品" prop="maintIdList">
              <el-table
                ref="dataList"
                :data="dataList"
                width="600"
                @selection-change="handleSelectionChange"
              >
                <el-table-column type="selection" width="55"></el-table-column>
                <el-table-column prop="prodId" width="100" label="产品ID"> </el-table-column>
                <el-table-column prop="prodName" width="200" label="产品名称"> </el-table-column>
                <el-table-column label="维保有效时段" show-overflow-tooltip>
                  <template slot-scope="scope">
                    <el-popover placement="top" title="" width="300" trigger="hover">
                      <p class="tipck" v-for="(item, i) in scope.row.planOrderList" :key="i">
                        {{ item.startTime + "~" + item.endTime }}
                      </p>
                      <span
                        v-if="scope.row.planOrderList && scope.row.planOrderList.length > 0"
                        slot="reference"
                        >{{ scope.row.planOrderList[0].startTime }}~{{
                          scope.row.planOrderList[0].endTime
                        }}</span
                      >
                      <span v-else slot="reference">已过期</span>
                    </el-popover>
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item label="续保时段" prop="effectTime">
              <el-date-picker
                style="width: 50%"
                v-model="form.effectTime"
                type="daterange"
                range-separator="至"
                value-format="yyyy-MM-dd"
                :picker-options="pickerOptions"
                @change="onEffectTimeChange"
              ></el-date-picker>
            </el-form-item>
            <el-form-item label="使用周期" prop="contractDays">
              <el-input v-model="form.contractDays" disabled style="width: 47.5%"></el-input> 天
            </el-form-item>
            <!-- <el-form-item label="付费金额" prop="amount">
              <el-input
                v-model="form.amount"
                placeholder="请输入维保金额"
                clearable
                style="width: 47.5%"
                maxlength="10"
              ></el-input>
              元
            </el-form-item> -->
            <el-form-item label="维保合同编号" prop="contractNo">
              <el-input
                v-model="form.contractNo"
                placeholder="请输入维保合同编号"
                clearable
                style="width: 50%"
                maxlength="32"
              ></el-input>
            </el-form-item>
            <el-form-item label="备注" prop="remark">
              <el-input
                v-model="form.remark"
                placeholder="请输入备注"
                clearable
                style="width: 50%"
                maxlength="200"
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
import { getListByMall, renewFeeBatch } from "@/api/maint";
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
          callback(new Error("请选择 BI项目组"));
        }
      }
      callback();
    };
    return {
      form: {
        maintIdList: [],
        effectTime: null,
        contractDays: null,
        amount: null,
        contractNo: null,
        remark: null,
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
          { required: true, message: "请选择 BI项目组", trigger: "blur", validator: checkProjectId }
        ],
        maintIdList: [{ required: true, message: "请选择续保的产品", trigger: "blur" }],
        effectTime: [{ required: true, message: "请选择维保生效时段", trigger: "blur" }],
        contractDays: [
          { required: true, message: "请输入维保周期", trigger: "blur" },
          { pattern: /^[1-9]\d*$/, message: "请输入数字格式" }
        ],
        amount: [
          { required: true, message: "请输入维保金额", trigger: "blur" },
          {
            pattern: /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/,
            message: "请输入正确的金额格式"
          }
        ],
        contractNo: [{ required: true, message: "请输入合同编号", trigger: "blur" }],
        remark: [{ required: true, message: "请输入备注", trigger: "blur" }]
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
      this.form.groupId = null;
      this.form.mallId = null;
      this.form.projectId = null;
    },
    onSelectChange() {
      var form = this.form;
      var req = { groupId: form.groupId, mallId: form.mallId, projectId: form.projectId };
      getListByMall(req).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          //筛选掉付费和赠送的
          var list = res.d.data.filter(obj => {
            return obj.useType == 2;
          });
          this.dataList = list;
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
    onEffectTimeChange(effectTime) {
      if (effectTime == null || effectTime.length == 0) return;
      var start = new Date(effectTime[0]);
      var end = new Date(effectTime[1]);
      var days = end.getTime() - start.getTime();
      var day = parseInt(days / (1000 * 60 * 60 * 24));
      this.form.contractDays = day + 1;
    },
    save() {
      var f = this.form;
      this.$refs.form.validate(async val => {
        if (!val) return;
        var req = this.form;
        req.startTime = req.effectTime[0] + " 00:00:00";
        req.endTime = req.effectTime[1] + " 00:00:00";
        req.amountList = [];
        req.maintIdList.forEach(obj => {
          req.amountList.push(req.amount);
        });
        renewFeeBatch(req).then(res => {
          if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
            this.$message({
              message: "保存成功！",
              type: "success"
            });
            this.$router.push({ name: "maintList" });
          } else {
            this.$message.error("保存失败！");
          }
        });
      });
    }
  }
};
</script>

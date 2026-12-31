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
            <el-form-item label="选择延期的产品" prop="maintIdList">
              <el-table ref="dataList" :data="dataList" @selection-change="handleSelectionChange">
                <el-table-column type="selection" width="50"></el-table-column>
                <el-table-column prop="prodId" width="100" label="产品ID"> </el-table-column>
                <el-table-column prop="prodName" width="227" label="产品名称"> </el-table-column>
                <el-table-column prop="startTime" width="350" label="维保有效时段">
                  <template slot-scope="scope">
                    <div v-html="scope.row.startTime + ' ~ ' + scope.row.endTime" />
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item label="申请延期天数" prop="delayDays">
              <el-input
                v-model="form.delayDays"
                type="number"
                placeholder="请输入延期天数"
                clearable
                style="width: 50%"
                maxlength="10"
              ></el-input>
              天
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
import { getListByMall, delay } from "@/api/maint";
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
        maintIdList: [],
        delayDays: null,
        remark: null,
        groupId: null,
        mallId: null,
        projectId: null,
        delayReasonId: []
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
        maintIdList: [{ required: true, message: "请选择延期的产品", trigger: "blur" }],
        delayDays: [{ required: true, message: "请输入延期天数", trigger: "blur" }],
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
      this.dataList = [];
    },
    onSelectChange() {
      var form = this.form;
      var req = { groupId: form.groupId, mallId: form.mallId, projectId: form.projectId };
      getListByMall(req).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          //筛选掉有计划的,有计划的不在这里延期
          var list = res.d.data.filter(obj => {
            return !obj.planCount;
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
    save() {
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
        delay(req).then(res => {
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
    },
    change(e) {
      this.$forceUpdate();
    }
  }
};
</script>

<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-steps
            :active="curactive"
            style="width: 1000px; margin: 0 auto 50px"
            finish-status="success"
          >
            <el-step title="创建工单"></el-step>
            <el-step title="销管审核"></el-step>
            <el-step title="项目/运营审核"></el-step>
            <el-step title="完成"></el-step>
          </el-steps>
          <div class="mg-tit-bar">
            <h1>工单审核</h1>
          </div>

          <div class="mg-edit-box">
            <el-form
              style="width: 1100px; margin: 0 auto"
              ref="form"
              :rules="rules"
              :model="form"
              label-width="230px"
              size="large"
            >
              <el-form-item label="申请人姓名" prop="applicantName">
                <span>{{ form.applicantName }}</span>
              </el-form-item>
              <el-form-item label="BI项目组名称" prop="applyName">
                <span>{{ form.applyName }}</span>
              </el-form-item>
              <el-form-item label="选择项目" prop="mallNames">
                <span v-for="item in form.mallNames" :key="item">{{ item }}<br /></span>
              </el-form-item>
              <el-form-item label="开通原因" prop="reasonTypeId">
                <span>{{ showEnumData.projectReasonType[form.reasonTypeId] }} </span>
              </el-form-item>
              <el-form-item label="描述" prop="remark" v-if="form.reasonTypeId == 3">
                <span>{{ form.remark }}</span>
              </el-form-item>

              <div v-if="form.approveStatus == 3">
                <div class="mg-tit-bar">
                  <h1>项目 / 运营审核</h1>
                </div>
                <el-form-item label=""> </el-form-item>
                <el-form-item label="项目名称" prop="projectName">
                  <el-input
                    v-model="form.projectName"
                    clearable
                    placeholder="请输入项目名称"
                    class="wd-500"
                    maxlength="30"
                  ></el-input>
                </el-form-item>
                <el-form-item label="英文名称" prop="projectEnName">
                  <el-input
                    v-model="form.projectEnName"
                    clearable
                    placeholder="请输入英文名称"
                    class="wd-500"
                    maxlength="30"
                  ></el-input>
                </el-form-item>
                <el-form-item label="项目用途" prop="projectEntType">
                  <el-radio-group v-model="form.projectEntType">
                    <el-radio :label="1" :value="1">正式</el-radio>
                    <el-radio :label="2" :value="2">演示</el-radio>
                    <el-radio :label="3" :value="3">测试</el-radio>
                  </el-radio-group>
                  <el-popover placement="top-start" width="400" trigger="hover" content="">
                    <div>
                      <p>正式项目支持BI报表、标签等数据输出</p>
                      <p>演示/测试项目不支持数据输出</p>
                    </div>
                    <i slot="reference" class="el-icon-question mg-l-10"></i>
                  </el-popover>
                </el-form-item>
                <el-form-item label="项目类型" prop="projectGroupType">
                  <el-radio-group v-model="form.projectGroupType">
                    <el-radio :label="1" :value="1">单项目</el-radio>
                    <el-radio :label="2" :value="2">多项目组</el-radio>
                  </el-radio-group>
                  <el-popover placement="top-start" width="400" trigger="hover" content="">
                    <div>
                      <p>单项目：只能绑定单个项目，一个项目只能申请一个“单项目”；</p>
                      <p>
                        多项目组：可以绑定多个项目，即多个项目的数据聚合分析，一个项目可以绑定到多个“多项目组”。
                      </p>
                    </div>
                    <i slot="reference" class="el-icon-question mg-l-10"></i>
                  </el-popover>
                </el-form-item>
                <el-form-item
                  label="运营区域 :"
                  prop="optAreaId"
                  v-if="form.projectGroupType === 2"
                >
                  <el-select
                    v-model="form.optAreaId"
                    class="wd-500"
                    clearable
                    placeholder="请选择"
                    filterable
                    @change="changeOpt"
                  >
                    <el-option
                      v-for="item in signAreaList"
                      :key="item.id"
                      :label="item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
                <el-form-item
                  label="运营经理 :"
                  prop="custManagerVal"
                  v-if="form.projectGroupType === 2 && form.optAreaId"
                >
                  <el-select
                    v-model="form.custManagerVal"
                    class="wd-500"
                    clearable
                    placeholder="请选择"
                    filterable
                    @change="handleCus"
                  >
                    <el-option
                      v-for="item in custManagerIdList"
                      :key="item.id"
                      :label="`[${item.name}]${item.realName|| item.nickName}`"
                      :value="`${item.id}__${item.name}__${item.realName|| item.nickName}`">
                    </el-option>
                  </el-select>
                </el-form-item>
                <el-form-item
                  label="客户主责区域 :"
                  prop="signAreaId"
                  v-if="form.projectGroupType === 2"
                >
                  <el-select
                    v-model="form.signAreaId"
                    class="wd-500"
                    clearable
                    placeholder="请选择"
                    filterable
                  >
                    <el-option
                      v-for="item in signAreaList"
                      :key="item.id"
                      :label="item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
                <el-form-item label="数据统计开始时间" prop="projectStartDate">
                  <el-date-picker
                    v-model="form.projectStartDate"
                    type="date"
                    style="width: 50%"
                    value-format="yyyy-MM-dd"
                  ></el-date-picker>
                  <el-popover placement="top-start" width="400" trigger="hover" content="">
                    <div>
                      <p>指项目数据统计分析的开始时间</p>
                      <p>填写时需要跟项目确认后填写</p>
                    </div>
                    <i slot="reference" class="el-icon-question mg-l-10"></i>
                  </el-popover>
                </el-form-item>
              </div>

              <el-form-item label="审核意见" prop="approveRemark">
                <el-input
                  type="textarea"
                  v-model="form.approveRemark"
                  clearable
                  placeholder="通过"
                  class="wd-500"
                ></el-input>
              </el-form-item>
              <el-form-item>
                <el-button @click="approve(2)">驳回</el-button>
                <el-button type="primary" @click="approve(1)">通过</el-button>
              </el-form-item>
            </el-form>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Over from "@/components/Over";
import { queryProjectDetail, approvalProject, getCmsUserList, getArea } from "@/api/projectapply";
import { getMallBriList } from "@/api/service";
import enumData from "@/utils/enum";
export default {
  components: {
    Over
  },
  data() {
    return {
      curactive: 0,
      id: null,
      mallList: [],
      form: {
        projectName: '',
        projectEnName: "",
        projectGroupType: 2,
        optAreaId: "",
        optArea: "",
        signAreaId: "",
        signArea: "",
        custManagerVal: "",
        custManagerId: "",
        custManager: "",
        custManagerName: '',
        projectStartDate: '',
        projectEntType: '',
      },
      showEnumData: "",
      rules: {
        projectName: [{ required: true, message: "请输入项目名称", trigger: "blur" }],
        projectEnName: [
          { required: true, message: "请输入项目英文名称", trigger: "blur" },
          {
            pattern: /^[A-Za-z]*(\s[A-Za-z]*)*$/,
            message: "请输入正确的项目英文名称"
          }
        ],
        projectEntType: [{ required: true, message: "请选择项目用途", trigger: "change" }],
        projectStartDate: [{ required: true, message: "请输入数据统计开始时间", trigger: "blur" }],
        projectGroupType: [{ required: true, message: "请选择项目类型", trigger: "change" }],
        custManagerVal: [{ required: true, message: "请选择运营经理", trigger: "change" }],
        signAreaId: [{ required: true, message: "请选择客户主责区域", trigger: "change" }],
        optAreaId: [{ required: true, message: "请选择运营区域", trigger: "change" }]
      },
      custManagerIdList: [],
      signAreaList: [],
    };
  },
  created() {
    this.showEnumData = enumData;
    this.id = this.$route.query.id;
  },
  mounted() {
    this.getDetail();
    this.getMallList();
    this.getArea();
  },
  methods: {
    async getCmsUserList() {
      const area = this.signAreaList.find(f => f.id === this.form.optAreaId)
      if(!area) {
        this.custManagerIdList = []
      }
      let res = await getCmsUserList({ areaName: area.name });
      this.custManagerIdList = res.d?.data || [];
    },
    handleCus(val) {
      if(val) {
        if(val.split('__').length > 2) {
          this.form.custManager = val.split('__')[1]
          this.form.custManagerId = val.split('__')[0]
          this.form.custManagerName = val.split('__')[2]
        }else {
          this.form.custManager = val
        }
      }
    },
    async getArea() {
      let res = await getArea({ code: 1 });
      this.signAreaList = res.d?.data || [];
    },
    changeOpt(val) {
      this.form.custManagerVal = ''
      if (val) {
        this.getCmsUserList();
      }
    },
    async getMallList() {
      let res = await getMallBriList();
      this.mallList = res.d.data || {};
    },
    async getDetail() {
      var req = {
        id: this.id
      };

      let res = await queryProjectDetail(req);
      Object.assign(this.form, res.d.data || {})
      this.form.mallIds = this.form.mallIds.split(",");
      this.form.projectEntType = 1;
      this.form.projectName = this.form.applyName;
      this.curactive = +this.$route.query.curactive;
      if (this.form.signAreaId === 0) {
        this.form.signAreaId = "";
      }
      if (this.form.optAreaId) {
        this.getCmsUserList();
      }
      if(this.form.custManager && this.form.custManagerId) {
        this.form.custManagerVal = `${this.form.custManagerId}__${this.form.custManager}__${this.form.custManagerName}`
      }else {
        this.form.custManagerVal = this.form.custManager
      }
    },
    // 审核
    async approve(value) {
      this.form.auditStatus = value;
      if (this.form.signAreaId) {
        this.form.signArea = this.signAreaList.find(f => f.id === this.form.signAreaId)?.name || "";
      }
      if (this.form.optAreaId) {
        this.form.optArea = this.signAreaList.find(f => f.id === this.form.optAreaId)?.name || "";
      }

      // 审核拒绝时不校验参数
      if (value == 2) {
        let res = await approvalProject(this.form);
        this.resultCallback(res);
      } else {
        this.$refs.form.validate(async valid => {
          if (!valid) {
            return;
          }
          // var sameGroup = false;
          // if (this.form.mallIds.length > 1) {
          //   await checkSameGroup({ mallIds: this.form.mallIds }).then(res => {
          //     sameGroup = res.m == 1 && res.data == null;
          //   });
          // }
          // if (sameGroup == true) {
          //   this.$confirm("所选项目不属于同一个MP集团，是否继续", "提示", {
          //     confirmButtonText: "确定",
          //     cancelButtonText: "取消",
          //     type: "warning"
          //   }).then(async () => {
          //     let res = await approvalProject(this.form);
          //     this.resultCallback(res);
          //   });
          // } else {
          //   let res = await approvalProject(this.form);
          //   this.resultCallback(res);
          // }
          let res = await approvalProject(this.form);
          this.resultCallback(res);
        });
      }
    },
    resultCallback(res, info) {
      let { bizCode, msg } = res.d || {};
      if (bizCode == 1) {
        this.$message.success(info == null ? "成功" : info);
        this.goBack();
      } else {
        this.$message.error(msg);
      }
    },
    goBack() {
      this.$router.push({
        name: "projectApplyList",
        query: { a: "2" }
      });
    }
  }
};
</script>
<style lang="scss" scoped>
::v-deep .avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 200px;
  height: 200px;
  line-height: 200px;
  text-align: center;
}
.avatar {
  width: 200px;
  height: 200px;
  display: block;
}
</style>

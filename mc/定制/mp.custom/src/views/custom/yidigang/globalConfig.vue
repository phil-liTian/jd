<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1 style="font-size:18px">{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="form" :model="form" label-width="120px" :rules="rules">
          <div class="portlet-title">基本信息管理</div>
          <el-form-item label="单次最大续租时长" label-width="170px" prop="durationMonth">
            <el-input id="durationMonthId" type="number" min="0" v-model="form.durationMonth" @change="handleChangeId()"
              style="width:150px"></el-input>
            &nbsp;&nbsp;个月
          </el-form-item>

          <!-- 
          <el-form-item label="每月开放续约开始日" label-width="170px" prop="beginReletDay">
            <el-input id="beginReletDayId" v-model="form.beginReletDay" style="width:150px" type="number" min="0"
              max="31" @change="handleChangeOne()"></el-input>
            &nbsp;&nbsp;号
          </el-form-item>

          <el-form-item prop="endReletDay" label="每月开放续约结束日" label-width="170px">
            <el-input id="endReletDayId" v-model="form.endReletDay" style="width:150px" type="number" min="0" max="31"
              @change="handleChangeTwo()"></el-input>
            &nbsp;&nbsp;号
          </el-form-item> -->


          <el-form-item label="月租车业务头图" label-width="170px" prop="topPhoto">
            <custom-upload :height="712" :width="750" :Iconfontsize="60" :ShowSty="{
              width: 150,
              height: 140
            }" fKey="ImgPath" v-model="addModel"></custom-upload>
          </el-form-item>


          <div class="portlet-title">分类管理</div>
          <el-form-item label="用户组" label-width="170px" prop="ordinaryUserusergroupId">
            <el-select v-model="form.ordinaryUserusergroupId" filterable placeholder="请选择">
              <el-option v-for="item in userGroup"  :key="item.usergroupId" :label="item.groupName"
                :value="item.usergroupId">
              </el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="普通用户" label-width="170px" prop="ordinaryUserMonthMoney">
            <el-input id="changeOne" type="number" v-model="form.ordinaryUserMonthMoney" style="width:23%" min="0"
              @change="changeValueOne()"></el-input>
            &nbsp;&nbsp;元/月
          </el-form-item>
          <el-form-item label="协议名称" label-width="170px" prop="ordinaryUserAgreementName">
            <el-input v-model="form.ordinaryUserAgreementName" style="width:23%"></el-input>
          </el-form-item>
          <el-form-item label="协议管理" label-width="170px" prop="ordinaryUserAgreementManager">
            <quill-editor id="ydg01" ref="text" v-model="form.ordinaryUserAgreementManager"
              class="myQuillEditor wd-600" />
          </el-form-item>

          <br />
          <el-form-item label="用户组" label-width="170px" prop="internalUserusergroupId">
            <el-select v-model="form.internalUserusergroupId" filterable placeholder="请选择">
              <el-option v-for="item in userGroup"  :key="item.usergroupId" :label="item.groupName"
                :value="item.usergroupId">
              </el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="内部员工" label-width="170px" prop="internalUserMonthMoney">
            <el-input id="changeTwo" v-model="form.internalUserMonthMoney" style="width:23%" min="0" type="number"
              @change="changeValueTwo()"></el-input>
            &nbsp;&nbsp;元/月
          </el-form-item>
          <el-form-item label="公司编号" label-width="170px" prop="internalUserCompanyIds">
            <el-select style="width: 65%" v-model="form.internalUserCompanyIds" multiple filterable allow-create
              default-first-option placeholder="请输入公司编号">
              <el-option v-for="item in options" :key="item.value" :label="item.label" :value="item.value">
              </el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="协议名称" label-width="170px" prop="internalUserAgreementName">
            <el-input v-model="form.internalUserAgreementName" style="width:23%"></el-input>
          </el-form-item>
          <el-form-item label="协议管理" label-width="170px" prop="internalUserAgreementManager">
            <quill-editor id="ydg02" ref="text" v-model="form.internalUserAgreementManager"
              class="myQuillEditor  wd-600" />
          </el-form-item>

          <br />
          <el-form-item label="用户组" label-width="170px" prop="tenantUserusergroupId">
            <el-select v-model="form.tenantUserusergroupId" filterable placeholder="请选择">
              <el-option v-for="item in userGroup"  :key="item.usergroupId" :label="item.groupName"
                :value="item.usergroupId">
              </el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="租户员工" label-width="170px" prop="tenantUserMonthMoney">
            <el-input id="changeThree" v-model="form.tenantUserMonthMoney" style="width:23%" min="0" type="number"
              @change="changeValueThree()"></el-input>
            &nbsp;&nbsp;元/月
          </el-form-item>
          <el-form-item label="协议名称" label-width="170px" prop="tenantUserAgreementName">
            <el-input v-model="form.tenantUserAgreementName" style="width:23%"></el-input>
          </el-form-item>
          <el-form-item label="协议管理" label-width="170px" prop="tenantUserAgreementManager">
            <quill-editor id="ydg03" ref="text" v-model="form.tenantUserAgreementManager"
              class="myQuillEditor  wd-600" />
          </el-form-item>
        </el-form>
        <el-divider></el-divider>
        <div class="top20">
          <el-button type="primary" @click="saveConfig()" round>保 存</el-button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import QuillEditor from "@/components/QuillEditor";
import customUpload from "@/components/customUpload";
import {
  saveGlobalConfig,
  qryGlobalConfig,
  queryUsergroup
} from "@/api/yidifangCompany";

export default {
  components: {
    QuillEditor,
    customUpload
  },
  data() {
    return {
      rules: {
        durationMonth: [
          {
            required: true,
            message: '单次最大续租时长必填',
            trigger: 'blur',
          }
        ],
        ordinaryUserusergroupId: [
          {
            required: true,
            message: '普通用户组不能为空',
            trigger: 'blur',
          }
        ],
        internalUserusergroupId: [
          {
            required: true,
            message: '内部员工用户组不能为空',
            trigger: 'blur',
          }
        ],
        tenantUserusergroupId: [
          {
            required: true,
            message: '租户员工用户组不能为空',
            trigger: 'blur',
          }
        ],
        beginReletDay: [
          {
            required: true,
            message: '每月开放续约开始日必填',
            trigger: 'blur',
          }
        ],
        endReletDay: [
          {
            required: true,
            message: '每月开放续约结束日必填',
            trigger: 'blur',
          }
        ],
        ordinaryUserMonthMoney: [
          {
            required: true,
            message: '普通用户金额不能为空',
            trigger: 'blur',
          }
        ],
        ordinaryUserAgreementName: [
          {
            required: true,
            message: '普通用户协议名称不能为空',
            trigger: 'blur',
          }
        ],
        ordinaryUserAgreementManager: [
          {
            required: true,
            message: '普通用户协议内容不能为空',
            trigger: 'blur',
          }
        ],
        internalUserMonthMoney: [
          {
            required: true,
            message: '内部员工金额不能为空',
            trigger: 'blur',
          }
        ],
        internalUserAgreementName: [
          {
            required: true,
            message: '内部员工协议名称不能为空',
            trigger: 'blur',
          }
        ],
        internalUserAgreementManager: [
          {
            required: true,
            message: '内部员工协议内容不能为空',
            trigger: 'blur',
          }
        ],
        internalUserCompanyIds: [
          {
            required: true,
            message: '内部员工公司编号不能为空',
            trigger: 'blur',
          }
        ],
        tenantUserMonthMoney: [
          {
            required: true,
            message: '租户员工金额不能为空',
            trigger: 'blur',
          }
        ],
        tenantUserAgreementName: [
          {
            required: true,
            message: '租户员工协议名称不能为空',
            trigger: 'blur',
          }
        ],
        tenantUserAgreementManager: [
          {
            required: true,
            message: '租户员工协议内容不能为空',
            trigger: 'blur',
          }
        ]
      },
      addModel: {
        limit: false,
        Name: null,
        Logo: null,
        Begin: null,
        End: null,
        ImgPath: null,
        Content: null
      },
      form: {
        durationMonth: null,
        beginReletDay: null,
        endReletDay: null,
        topPhoto: "",
        ordinaryUserMonthMoney: null,
        ordinaryUserusergroupId:null,
        ordinaryUserAgreementName: "",
        ordinaryUserAgreementManager: "",
        internalUserMonthMoney: null,
        internalUserusergroupId:null,
        internalUserAgreementName: "",
        internalUserAgreementManager: "",
        internalUserCompanyIds: [],
        tenantUserMonthMoney: null,
        tenantUserusergroupId:null,
        tenantUserAgreementName: "",
        tenantUserAgreementManager: ""
      },
      options: [],
      userGroup: []
    }
  },
  methods: {
    saveConfig() {
      this.$refs.form.validate(valid => {
        if (valid) {
          this.selectGroup('internalUser')
          this.selectGroup('tenantUser')
          this.selectGroup('ordinaryUser')
          this.form.topPhoto = this.addModel.ImgPath;
          saveGlobalConfig(this.form).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message.success("保存成功");
                this.getConfig();
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        } else {
          return false;
        }
      });
    },
    handleChangeId() {
      var elementById = document.getElementById("durationMonthId");
      if (elementById.value < 0) {
        this.form.durationMonth = 1;
      }
    },
    handleChangeOne() {
      var elementByIdBegin = document.getElementById("beginReletDayId");
      if (elementByIdBegin.value > 31) {
        this.form.beginReletDay = 31;
      } else if (elementByIdBegin.value < 1) {
        this.form.beginReletDay = 1;
      }
    },
    handleChangeTwo() {
      var elementByIdEnd = document.getElementById("endReletDayId");
      if (elementByIdEnd.value > 31) {
        this.form.endReletDay = 31;
      } else if (elementByIdEnd.value < 1) {
        this.form.endReletDay = 1;
      }
    },
    changeValueOne() {
      var elementById = document.getElementById("changeOne");
      if (elementById.value < 0) {
        this.form.ordinaryUserMonthMoney = 0;
      }
    },
    changeValueTwo() {
      var elementById = document.getElementById("changeTwo");
      if (elementById.value < 0) {
        this.form.internalUserMonthMoney = 0;
      }
    },
    changeValueThree() {
      var elementById = document.getElementById("changeThree");
      if (elementById.value < 0) {
        this.form.tenantUserMonthMoney = 0;
      }
    },
    getConfig() {
      qryGlobalConfig(this.form).then(res => {
        if (res.m === 1) {
          if (res.d.bizCode === 1) {
            this.form.durationMonth = res.d.data.durationMonth;
            this.form.beginReletDay = res.d.data.beginReletDay;
            this.form.endReletDay = res.d.data.endReletDay;
            this.addModel.ImgPath = res.d.data.topPhoto;
            this.form.ordinaryUserMonthMoney = res.d.data.userTypeManagerOne.monthMoney;
            this.form.ordinaryUserusergroupId = res.d.data.userTypeManagerOne.usergroupId;
            this.form.ordinaryUserAgreementName = res.d.data.userTypeManagerOne.agreementName;
            this.form.ordinaryUserAgreementManager = res.d.data.userTypeManagerOne.agreementManager;

            this.form.internalUserMonthMoney = res.d.data.userTypeManagerTwo.monthMoney;
            this.form.internalUserusergroupId = res.d.data.userTypeManagerTwo.usergroupId;
            this.form.internalUserAgreementName = res.d.data.userTypeManagerTwo.agreementName;
            this.form.internalUserAgreementManager = res.d.data.userTypeManagerTwo.agreementManager;
            this.form.internalUserCompanyIds = res.d.data.userTypeManagerTwo.companyIds;
            this.options = res.d.data.userTypeManagerTwo.companyIdsResList;

            this.form.tenantUserMonthMoney = res.d.data.userTypeManagerThree.monthMoney;
            this.form.tenantUserusergroupId = res.d.data.userTypeManagerThree.usergroupId;
            this.form.tenantUserAgreementName = res.d.data.userTypeManagerThree.agreementName;
            this.form.tenantUserAgreementManager = res.d.data.userTypeManagerThree.agreementManager;
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.e);
        }
      })
    },
    selectGroup(type) {
      let usergroupId = "";
      switch (type) {
        case "ordinaryUser":
          usergroupId = this.form.ordinaryUserusergroupId
          break;
        case "tenantUser":
          usergroupId = this.form.tenantUserusergroupId
          break;
        case "internalUser":
          usergroupId = this.form.internalUserusergroupId
          break;
      }
      let tempusergroupId = this.userGroup.filter(x => x.usergroupId == usergroupId);
      if (tempusergroupId.length > 0) {
        switch (type) {
          case "ordinaryUser":
            this.form.ordinaryUserpmParkId = tempusergroupId[0].pmParkId
            this.form.ordinaryUsergroupName = tempusergroupId[0].groupName
            break;
          case "tenantUser":
            this.form.tenantUserpmParkId = tempusergroupId[0].pmParkId
            this.form.tenantUsergroupName = tempusergroupId[0].groupName
            break;
          case "internalUser":
            this.form.internalUserpmParkId = tempusergroupId[0].pmParkId
            this.form.internalUsergroupName = tempusergroupId[0].groupName
            break;
        }
      }
    }
  },
  created() {
    queryUsergroup({}).then(res => {
      res.d.data = res.d.data.filter((currentValue, currentIndex, sourceArr) => {
        return sourceArr.findIndex(x => x.usergroupId === currentValue.usergroupId) === currentIndex
      });
      this.userGroup = res.d.data
      this.getConfig()
    })

  }
};
</script>
<style scoped>
.mg-search-box {
  margin-left: 60px;
  width: 67%;
}

.status {
  font-size: 28px;
  position: relative;
  top: 5px;
}

.status2 {
  color: rgb(255, 0, 0);
}

.status1 {
  color: rgb(132, 135, 138);
}

.status1 {
  color: #00fb00;
}

.statusfalse {
  color: red;
}

.top20 {
  margin-top: 20px;
  margin-left: 170px;
  margin-bottom: 20px;
}

.portlet-title {
  margin-bottom: 10px;
  padding: 0 10px;
  background: #eee;
  color: #666;
  font-size: 16px;
  line-height: 40px;
}
</style>
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form
            style="width: 1200px; margin: 0 auto"
            ref="form"
            :model="form"
            :rules="rules"
            label-width="230px"
            size="large"
          >
            <el-form-item label="运营区域" prop="optAreaId">
              <el-select
                v-model="form.optAreaId"
                placeholder="请选择运营区域"
                class="wd-500"
                clearable=""
                @change="selectOptArea($event)"
              >
                <el-option
                  v-for="item in optAreaOptions"
                  :key="item.code"
                  :label="item.name"
                  :value="Number(item.code)"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="运营片区" prop="optAreaCityId" v-if="form.optAreaId == 3">
              <el-select
                v-model="form.optAreaCityId"
                placeholder="请选择运营片区"
                class="wd-500"
                @change="selectOptAreaCity($event)"
                @visible-change="$forceUpdate()"
              >
                <el-option
                  v-for="item in optAreaCityOptions"
                  :key="item.code"
                  :label="item.name"
                  :value="Number(item.code)"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="客户主责区域" prop="signAreaId">
              <el-select
                v-model="form.signAreaId"
                placeholder="请选择客户主责区域"
                class="wd-500"
                clearable=""
                @change="selectSignArea($event)"
              >
                <el-option
                  v-for="item in optAreaOptions"
                  :key="item.code"
                  :label="item.name"
                  :value="Number(item.code)"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="签约片区" prop="signAreaCityId" v-if="form.signAreaId == 3">
              <el-select
                v-model="form.signAreaCityId"
                placeholder="请选择签约片区"
                class="wd-500"
                @change="selectSignAreaCity($event)"
                @visible-change="$forceUpdate()"
              >
                <el-option
                  v-for="item in optAreaCityOptions"
                  :key="item.code"
                  :label="item.name"
                  :value="Number(item.code)"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="项目分级" prop="projectTypeId">
              <el-radio-group v-model="form.projectTypeId">
                <el-radio
                  v-for="item in projectTypeOptions"
                  :key="item.code"
                  :label="Number(item.code)"
                  :value="Number(item.code)"
                  >{{ item.name }}</el-radio
                >
              </el-radio-group>
            </el-form-item>
            <el-form-item label="项目能级" prop="projectLevelId">
              <el-radio-group v-model="form.projectLevelId">
                <el-radio
                  v-for="item in projectLevelOptions"
                  :key="item.code"
                  :label="Number(item.code)"
                  :value="Number(item.code)"
                  >{{ item.name }}</el-radio
                >
              </el-radio-group>
            </el-form-item>
            <el-form-item label="项目类型" prop="itemTypePrimaryId">
              <el-select
                v-model="form.itemTypePrimaryId"
                placeholder="一级分类"
                style="width: 30%"
                @change="selectItemTypePrimary($event)"
              >
                <el-option
                  v-for="item in itemPrimaryOptions"
                  :key="item.code"
                  :label="item.name"
                  :value="Number(item.code)"
                />
              </el-select>
              <el-select
                v-model="form.itemTypeSecondId"
                v-if="form.itemTypePrimaryId == 1"
                placeholder="二级分类"
                class="mg-l-10"
                style="width: 30%"
                @change="selectItemTypeSecond($event)"
              >
                <el-option
                  v-for="item in itemSecondOptions"
                  :key="item.code"
                  :label="item.name"
                  :value="Number(item.code)"
                />
              </el-select>
              <el-popover placement="top-start" width="400" trigger="hover" content="">
                <div>
                  <p>
                    实体商业：有实体线下建筑的商业，包括：购物中心，百货，奥特莱斯，专业市场，商超
                  </p>
                  <p>平台：内部建设的项目，如：金币乐园</p>
                  <p>
                    虚拟：项目没有实际线下业务，仅搭建线上平台。举例：和我们已经合作了一个项目，客户又希望做一个电商，需要重新创建项目用于电商使用。
                  </p>
                  <p>其他：除以上类型以外的合作项目</p>
                </div>
                <i slot="reference" class="el-icon-question mg-l-10"></i>
              </el-popover>
            </el-form-item>
            <el-form-item label="商务经理" prop="bizManagerVal">
              <el-select v-model="form.bizManagerVal" placeholder="请输入商务经理" clearable filterable class="wd-500" @change="handleCus($event, 'bizManager')">
                <el-option v-for="item in managerOptions"
                  :key="item.id"
                  :label="`[${item.name}]${item.realName|| item.nickName}`"
                  :value="`${item.id}__${item.name}__${item.realName|| item.nickName}`">
                </el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="项目经理" prop="projectManagerVal">
              <el-select v-model="form.projectManagerVal" placeholder="请输入项目经理" clearable filterable class="wd-500" @change="handleCus($event, 'projectManager')">
                <el-option v-for="item in managerOptions"
                  :key="item.id"
                  :label="`[${item.name}]${item.realName|| item.nickName}`"
                  :value="`${item.id}__${item.name}__${item.realName|| item.nickName}`">
                </el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="运营经理" prop="custManagerVal" v-if="form.optAreaId">
              <el-select v-model="form.custManagerVal" placeholder="请输入运营经理" clearable filterable class="wd-500" @change="handleCus($event, 'custManager')">
                <el-option v-for="item in custManagerOptions"
                  :key="item.id"
                  :label="`[${item.name}]${item.realName|| item.nickName}`"
                  :value="`${item.id}__${item.name}__${item.realName|| item.nickName}`">
                </el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="客户负责人" prop="managerName">
              <el-input
                v-model="form.managerName"
                clearable
                placeholder="请输入客户负责人"
                class="wd-500"
              ></el-input>
            </el-form-item>
            <el-form-item label="负责人职位" prop="managerPosition">
              <el-input
                v-model="form.managerPosition"
                clearable
                placeholder="请输入负责人职位"
                class="wd-500"
              ></el-input>
            </el-form-item>
            <el-form-item label="负责人电话" prop="managerPhone">
              <el-input
                v-model="form.managerPhone"
                clearable
                placeholder="请输入负责人电话"
                class="wd-500"
              ></el-input>
            </el-form-item>
            <el-form-item label="负责人邮箱" prop="managerEmail">
              <el-input
                v-model="form.managerEmail"
                clearable
                placeholder="请输入负责人邮箱"
                class="wd-500"
              ></el-input>
            </el-form-item>
            <el-form-item label="客户对接人" prop="connectorName">
              <el-input
                v-model="form.connectorName"
                clearable
                placeholder="请输入客户对接人"
                class="wd-500"
              ></el-input>
            </el-form-item>
            <el-form-item label="对接人职位" prop="connectorPosition">
              <el-input
                v-model="form.connectorPosition"
                clearable
                placeholder="请输入对接人职位"
                class="wd-500"
              ></el-input>
            </el-form-item>
            <el-form-item label="对接人电话" prop="connectorPhone">
              <el-input
                v-model="form.connectorPhone"
                clearable
                placeholder="请输入对接人电话"
                class="wd-500"
              ></el-input>
            </el-form-item>
            <el-form-item label="对接人邮箱" prop="connectorEmail">
              <el-input
                v-model="form.connectorEmail"
                clearable
                placeholder="请输入对接人邮箱"
                class="wd-500"
              ></el-input>
            </el-form-item>
            <el-form-item label="项目面积" prop="mallArea">
              <el-input v-model="form.mallArea" clearable placeholder="" class="wd-500"></el-input>
              <el-popover placement="top-start" width="400" trigger="hover" content="">
                <div>
                  <p>单位为万平方米，例如：3表示3万平方米</p>
                </div>
                <i slot="reference" class="el-icon-question mg-l-10"></i>
              </el-popover>
            </el-form-item>
            <el-form-item label="开业时间" prop="mallOpenTime">
              <el-date-picker
                v-model="form.mallOpenTime"
                type="date"
                class="wd-500"
                value-format="yyyy-MM-dd"
              ></el-date-picker>
            </el-form-item>
            <el-form-item label="服务到期时间" prop="mallEndTime">
              <el-date-picker
                v-model="form.mallEndTime"
                type="date"
                class="wd-500"
                value-format="yyyy-MM-dd"
                disabled
              ></el-date-picker>
            </el-form-item>
            <el-form-item>
              <el-button @click="$router.go(-1)">取消</el-button>
              <el-button type="primary" @click.prevent="onSubmit()">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import Over from "@/components/Over";
import { getDetail, editOperateInfo } from "@/api/operate";
import { getMultipleBasicData, getCmsUserList } from "@/api/service";
export default {
  components: {
    Over
  },
  data() {
    let checkOptAreaCityId = (rule, value, callback) => {
      if (this.form.optAreaId == 3) {
        if (!value) {
          callback(new Error("请选择运营片区"));
        }
      }
      callback();
    };
    let checkSignAreaCityId = (rule, value, callback) => {
      if (this.form.signAreaId == 3) {
        if (!value) {
          callback(new Error("请选择签约片区"));
        }
      }
      callback();
    };
    let checkItemTypeId = (rule, value, callback) => {
      if (!value) {
        callback(new Error("请选择项目类型"));
      }
      if (this.form.itemTypePrimaryId == 1) {
        if (!this.form.itemTypeSecondId) {
          callback(new Error("请选择项目类型"));
        }
      }
      callback();
    };
    return {
      optAreaOptions: [],
      optAreaCityOptions: [],
      projectTypeOptions: [],
      projectLevelOptions: [],
      itemPrimaryOptions: [],
      itemSecondOptions: [],
      form: {
        optAreaId: null,
        optAreaCityId: null,
        signAreaId: null,
        signAreaCityId: null,
        projectTypeId: '',
        projectLevelId: '',
        itemTypePrimaryId: null,
        itemTypeSecondId: null,
        bizManagerVal: '',
        custManagerVal: '',
        projectManagerVal: '',
        managerName: '',
        managerPosition: '',
        managerPhone: '',
        managerEmail: '',
        connectorName: '',
        connectorPosition: '',
        connectorPhone: '',
        connectorEmail: '',
        mallArea: '',
        mallOpenTime: '',
        mallEndTime: ''
      },
      rules: {
        optAreaId: [{ required: true, message: "请选择运营区域", trigger: "blur" }],
        optAreaCityId: [
          { required: true, message: "", trigger: "blur", validator: checkOptAreaCityId }
        ],
        signAreaId: [{ required: true, message: "请选择客户主责区域", trigger: "blur" }],
        signAreaCityId: [
          { required: true, message: "", trigger: "blur", validator: checkSignAreaCityId }
        ],
        itemTypePrimaryId: [
          { required: true, message: "", trigger: "blur", validator: checkItemTypeId }
        ],
        projectTypeId: [
          {
            required: true,
            message: "请选择项目分级",
            trigger: "change"
          }
        ],
        projectLevelId: [
          {
            required: true,
            message: "请选择项目能级",
            trigger: "change"
          }
        ],
        managerName: [
          { required: true, message: "请输入客户负责人", trigger: "blur" },
          { max: 20, message: "长度不能超过20个字符", trigger: "blur" }
        ],
        managerPosition: [
          { required: true, message: "请输入负责人职位", trigger: "blur" },
          { max: 20, message: "长度不能超过20个字符", trigger: "blur" }
        ],
        managerPhone: [
          { required: true, message: "请输入负责人电话", trigger: "blur" },
          {
            pattern: /^([1]\d{10}|([\(（]?0[0-9]{2,3}[）\)]?[-]?)?([2-9][0-9]{6,7})+(\-[0-9]{1,4})?)$/,
            message: "请输入正确的电话号码"
          },
          { max: 20, message: "长度不能超过20个字符", trigger: "blur" }
        ],
        managerEmail: [
          { required: true, message: "请输入负责人邮箱", trigger: "blur" },
          {
            pattern: /^[a-zA-Z0-9_.-]+@[a-zA-Z0-9_-]+(\.[a-zA-Z0-9_-]+)+$/,
            message: "请输入正确的邮箱"
          },
          { max: 64, message: "长度不能超过64个字符", trigger: "blur" }
        ],
        mallArea: [{ pattern: /^[1-9][0-9]*(\.[0-9]{1,5})?$/, message: "请输入正确的格式" }],
        connectorPhone: [
          {
            pattern: /^([1]\d{10}|([\(（]?0[0-9]{2,3}[）\)]?[-]?)?([2-9][0-9]{6,7})+(\-[0-9]{1,4})?)$/,
            message: "请输入正确的电话号码"
          },
          { max: 20, message: "长度不能超过20个字符", trigger: "blur" }
        ],
        connectorEmail: [
          {
            pattern: /^[a-zA-Z0-9_.-]+@[a-zA-Z0-9_-]+(\.[a-zA-Z0-9_-]+)+$/,
            message: "请输入正确的邮箱"
          },
          { max: 64, message: "长度不能超过64个字符", trigger: "blur" }
        ],
        bizManagerVal: [{ validator: (rule, value, callback) => {
          if(value && value.split('_').length < 3 && value.length > 20) {
            callback(new Error("长度不能超过20个字符"))
          }
          callback()
        } }],
        projectManagerVal: [{ validator: (rule, value, callback) => {
          if(value && value.split('_').length < 3 && value.length > 20) {
            callback(new Error("长度不能超过20个字符"))
          }
          callback()
        } }],
        custManagerVal: [{ validator: (rule, value, callback) => {
          if(value && value.split('_').length < 3 && value.length > 20) {
            callback(new Error("长度不能超过20个字符"))
          }
          callback()
        } }],
        connectorName: [{ max: 20, message: "长度不能超过20个字符", trigger: "blur" }],
        connectorPosition: [{ max: 20, message: "长度不能超过20个字符", trigger: "blur" }]
      },
      custManagerOptions: [],
      managerOptions: [],
    };
  },
  created() {
    this.id = this.$route.query.id;
  },
  mounted() {
    this.getDetail();
    this.getMultipleBasicData();
    this.getCmsUserList()
  },
  methods: {
    async getCmsUserList(areaName) {
      const _data = areaName ? {areaName} : {}
      const res = await getCmsUserList(_data)
      if(res.m === 1 && res.d?.data) {
        if(areaName) {
          this.custManagerOptions = res.d.data
        }else {
          this.managerOptions = res.d.data
        }
      }
    },
    handleCus(val, prop) {
      if(val) {
        if(val.split('__').length > 2) {
          this.form[prop] = val.split('__')[1]
          this.form[prop+'Id'] = val.split('__')[0]
          this.form[prop+'Name'] = val.split('__')[2]
        }else {
          this.form[prop] = val
        }
      }
    },
    async getMultipleBasicData() {
      // 1-运营区域 12-运营片区 13-项目分级 14-项目能级 22-项目一级分类 23-项目二级分类
      let req = { codeArray: [1, 12, 13, 14, 22, 23] };
      let res = await getMultipleBasicData(req);

      this.optAreaOptions = res.d.data["1"] || {};
      this.optAreaCityOptions = res.d.data["12"] || {};
      this.projectTypeOptions = res.d.data["13"] || {};
      this.projectLevelOptions = res.d.data["14"] || {};
      this.itemPrimaryOptions = res.d.data["22"] || {};
      this.itemSecondOptions = res.d.data["23"] || {};
    },
    async selectOptArea(optAreaId) {
      let optArea = this.optAreaOptions.find(item => item.code == optAreaId);
      this.form.optArea = optArea.name;

      if (optAreaId != 3) {
        this.form.optAreaCity = "";
        this.form.optAreaCityId = "";
      }
      this.form.custManagerVal = ''
      this.form.custManager = ''
      this.form.custManagerId = ''
      this.form.custManagerName = ''
      this.getCmsUserList(optArea.name)
    },
    selectOptAreaCity(optAreaCityId) {
      let optAreaCity = this.optAreaCityOptions.find(item => item.code == optAreaCityId);
      this.form.optAreaCity = optAreaCity.name;
    },
    selectSignArea(signAreaId) {
      let optArea = this.optAreaOptions.find(item => item.code == signAreaId);
      this.form.signArea = optArea.name;

      if (signAreaId != 3) {
        this.form.signAreaCity = "";
        this.form.signAreaCityId = "";
      }
    },
    selectSignAreaCity(signAreaCityId) {
      let optAreaCity = this.optAreaCityOptions.find(item => item.code == signAreaCityId);
      this.form.signAreaCity = optAreaCity.name;
    },
    selectItemTypePrimary(itemTypePrimaryId) {
      let itemPrimary = this.itemPrimaryOptions.find(item => item.code == itemTypePrimaryId);
      this.form.itemTypePrimary = itemPrimary.name;

      if (itemTypePrimaryId != 1) {
        this.form.itemTypeSecond = "";
        this.form.itemTypeSecondId = "";
      }
    },
    selectItemTypeSecond(itemTypeSecondId) {
      let itemSecond = this.itemSecondOptions.find(item => item.code == itemTypeSecondId);
      this.form.itemTypeSecond = itemSecond.name;
    },
    async getDetail() {
      var req = {
        id: this.id
      };
      let res = await getDetail(req);
      Object.assign(this.form, res.d.data || {})

      if (this.form.mallArea == 0) {
        this.form.mallArea = null;
      }
      if (this.form.optAreaId == 0) {
        this.form.optAreaId = null;
      }
      if (this.form.optAreaCityId == 0) {
        this.form.optAreaCityId = null;
      }
      if (this.form.signAreaId == 0) {
        this.form.signAreaId = null;
      }
      if (this.form.signAreaCityId == 0) {
        this.form.signAreaCityId = null;
      }
      if (this.form.projectTypeId == 0) {
        this.form.projectTypeId = null;
      }
      if (this.form.projectLevelId == 0) {
        this.form.projectLevelId = null;
      }
      if (this.form.itemTypePrimaryId == 0) {
        this.form.itemTypePrimaryId = null;
      }
      if (this.form.itemTypeSecondId == 0) {
        this.form.itemTypeSecondId = null;
      }
      if(this.form.projectManager && this.form.projectManagerId) {
        this.form.projectManagerVal = `${this.form.projectManagerId}__${this.form.projectManager}__${this.form.projectManagerName}`
      }else {
        this.form.projectManagerVal = this.form.projectManager
      }
      if(this.form.bizManager && this.form.bizManagerId) {
        this.form.bizManagerVal = `${this.form.bizManagerId}__${this.form.bizManager}__${this.form.bizManagerName}`
      }else {
        this.form.bizManagerVal = this.form.bizManager
      }
      if(this.form.custManager && this.form.custManagerId) {
        this.form.custManagerVal = `${this.form.custManagerId}__${this.form.custManager}__${this.form.custManagerName}`
      }else {
        this.form.custManagerVal = this.form.custManager
      }
      if(this.form.optArea) {
        this.getCmsUserList(this.form.optArea)
      }
    },
    // 提交工单
    onSubmit() {
      this.$refs.form.validate(async valid => {
        if (!valid) {
          return;
        }
        var form = this.form;
        var projectTypeItem = this.projectTypeOptions.find(item => item.code == form.projectTypeId);

        if (projectTypeItem != null) {
          form.projectType = projectTypeItem.name;
        }

        var projectLevelItem = this.projectLevelOptions.find(
          item => item.code == form.projectLevelId
        );

        if (projectLevelItem != null) {
          form.projectLevel = projectLevelItem.name;
        }

        if (form.optAreaId != 3) {
          form.optAreaCityId = 0;
        }

        if (form.signAreaId != 3) {
          form.signAreaCityId = 0;
        }

        if (form.itemTypePrimaryId != 1) {
          form.itemTypeSecondId = 0;
        }

        if (form.mallOpenTime && form.mallOpenTime.length <= 10) {
          form.mallOpenTime += " 00:00:00";
        }

        let res = await editOperateInfo(this.form);
        this.resultCallback(res);
      });
    },
    resultCallback(res, info) {
      let { bizCode, msg } = res.d || {};
      if (bizCode == 1) {
        this.$message.success(info == null ? "保存成功" : info);
        this.$router.go(-1);
      } else {
        this.$message.error(msg);
      }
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

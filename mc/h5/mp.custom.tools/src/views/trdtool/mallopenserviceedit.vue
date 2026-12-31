<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="form" :model="form" label-width="140px" size="large">
            <el-form-item label="业务模块" prop="Business">
              <el-select v-model="form.Business" disabled style="width: 26%">
                <el-option v-for="busItem in businessList" :key="busItem.Value" :label="busItem.Name"
                  :value="busItem.Value">
                </el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="商场" prop="MallID" :rules="{ required: true, message: '请选择商场', trigger: 'change' }">
              <el-select v-model="form.MallID" placeholder="请选择" @change="changMall" style="width: 26%" clearable
                filterable>
                <el-option v-for="item in mallList" :key="item.MallID" :label="'[' + item.MallID + ']' + item.MallName"
                  :value="item.MallID">
                </el-option>
              </el-select>
            </el-form-item>

            <div v-if="form.ProviderList.length > 0" style="width: 80%">
              <div v-for="(item, index) in form.ProviderList" :key="index" :name="index" :style="form.Business == 100
          ? ''
          : 'border: solid 2px #ddd; padding-top: 6px;margin-bottom: 10px; margin-top: 20px; border-radius: 6px'
          ">
                <el-form-item label="服务商" :prop="'ProviderList[' + index + '].ServiceProvider'"
                  :rules="{ required: true, message: '请选择服务商', trigger: 'change' }">
                  <el-select v-model="item.ServiceProvider" placeholder="请选择" style="width: 210px"
                    @change="changeServiceProvider($event, index)" clearable>
                    <el-option v-for="spitem in selectProviderList" :key="spitem.Value" :label="spitem.Name"
                      :value="spitem.Value">
                    </el-option>
                  </el-select>
                  <el-select v-if="item.ServiceProvider" v-model="item.ServiceVersion"
                    @change="changeServiceVersion($event, index)" style="width: 80px">
                    <el-option v-for="Vitem in item.VersionList" :key="Vitem.Value" :label="Vitem.Name"
                      :value="Vitem.Value">
                    </el-option>
                  </el-select>
                  <span v-if="item.VerDiagram" style="
                      padding-left: 10px;
                      font-size: 12px;
                      color: #409eff;
                      text-decoration: underline;
                      cursor: pointer;
                    " @click="showImg(item.VerDiagram)">查看版本示意图</span>
                  <el-button style="float: right; margin-right: 10px" @click="addService" type="success"
                    v-if="index == form.ProviderList.length - 1 && form.Business != 100" title="新增服务商"
                    icon="el-icon-plus" circle></el-button>
                  <el-button v-if="form.ProviderList.length != 1" style="float: right; margin-right: 10px"
                    @click="deleteSP(index)" type="danger" title="删除" icon="el-icon-delete" circle></el-button>
                </el-form-item>
                <!-- 集团商场配置 -->
                <el-form-item label="是否集团商场" v-if="form.Business == 100">
                  <el-switch v-model="item.IsGroupMall"></el-switch>
                </el-form-item>
                <div v-if="form.Business == 100 && item.IsGroupMall">
                  <el-form-item label="选择集团" :prop="'ProviderList[' + index + '].GroupCode'"
                    :rules="{ required: true, message: '请选择集团', trigger: 'change' }">
                    <el-select v-model="item.GroupCode" placeholder="请选择" style="width: 210px" filterable clearable>
                      <el-option v-for="spitem in groupList" :key="spitem.GroupKey" :label="spitem.GroupName"
                        :value="spitem.GroupKey">
                      </el-option>
                    </el-select>
                  </el-form-item>
                  <el-form-item label="Crm项目ID" :prop="'ProviderList[' + index + '].ProjectID'"
                    :rules="{ required: true, message: '请输入Crm项目ID', trigger: 'change' }">
                    <el-input v-model="item.ProjectID" style="width: 34.6%; padding-right: 10px"></el-input> </el-form-item>
                </div>


                <el-form-item v-if="item.ServiceProvider" :prop="'ProviderList[' + index + '].BaseUrl'" label="服务地址">
                  <el-input v-model="item.BaseUrl" style="width: 34.6%; padding-right: 10px"></el-input>
                  <el-tag size="mini" type="danger">注:此处输入地址的格式如http(s)://www.mallcoo.cn</el-tag>
                </el-form-item>
                <el-form-item label="参数设定" v-if="item.ServiceProvider">
                  <el-table :data="item.ParamList" style="width: 90%" empty-text="无参数配置">
                    <el-table-column prop="Name" label="参数名称">
                      <template slot-scope="{ row }">
                        <el-input v-model="row.Name" placeholder="请输入参数名称"></el-input>
                      </template>
                    </el-table-column>
                    <el-table-column prop="Key" label="参数变量">
                      <template slot-scope="{ row }">
                        <el-input v-model="row.Key" readonly placeholder="请输入参数变量"></el-input>
                      </template>
                    </el-table-column>
                    <el-table-column prop="Value" label="参数值(默认值)">
                      <template slot-scope="{ row }">
                        <el-input v-model="row.Value" placeholder="请输入参数值"></el-input>
                      </template>
                    </el-table-column>
                  </el-table>
                </el-form-item>
              </div>
            </div>

            <el-form-item>
              <el-button type="primary" @click="onSubmit">保存</el-button>
              <el-button @click="Cancel">返回</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <el-dialog :visible.sync="dialogVisible">
      <img width="100%" :src="dialogImageUrl" alt="" />
    </el-dialog>
  </div>
</template>

<script>
import {
  MallOpenServiceSaveOrUpdate,
  GetBusinessList,
  GetLittleProviderList,
  GetServiceVersionList,
  GetServiceProviderFixedParamList,
  GetMallOpenServiceByID
} from "@/api/thirdtool";
import { GetMallList,GetGroupList } from "@/api/customtools";
export default {
  data() {
    return {
      form: {
        ID: 0,
        Business: null,
        MallID: null,
        MallName: null,
        ProviderList: []
      },
      businessList: [],
      selectProviderList: [],
      providerList: [],
      mallList: [],
      dialogImageUrl: "",
      dialogVisible: false,
      groupList:[]
    };
  },
  created() { },
  mounted() {
    this.form.ID = this.$route.query.id || "0";
    this.initDate();

    if (parseInt(this.form.ID) > 0) {
      GetMallOpenServiceByID({ ID: this.form.ID }).then(response => {
        if (response.d != null) {
          this.form = response.d;
        }
      });
    } else {
      this.addService();
    }

    GetMallList({}).then(response => {
      if (response.m == 1) {
        this.mallList = response.d;
      }
    });

    GetGroupList({}).then(response => {
      if (response.m == 1) {
        this.groupList = response.d;
      }
    });
  },
  methods: {
    initDate() {
      GetBusinessList({ Type: 1 }).then(response => {
        this.businessList = response.d;
        this.form.Business = parseInt(this.$route.query.type);
      });
      GetLittleProviderList({ Type: 1, Business: this.$route.query.type }).then(response => {
        this.selectProviderList = this.providerList = response.d;
        this.form.Business = parseInt(this.$route.query.type);
        //this.changeBusiness();
      });
    },
    changMall(e) {
      if (e) {
        GetMallOpenServiceByID({ MallID: e, Business: this.form.Business }).then(response => {
          if (response.d != null) {
            this.form = response.d;
          } else {
            this.form.ID = 0;
            var mall = this.mallList.find(x => x.MallID == e);
            this.form.MallName = mall.Name;
          }
        });
      }
    },
    addService() {
      this.form.ProviderList.push({
        ParamList: [],
        BaseUrl: "",
        ParamList: [],
        ServiceProvider: null,
        ServiceVersion: null,
        VerDiagram: null,
        IsGroupMall: false,
        GroupCode: null,
        ProjectID: null,
      });
    },
    deleteSP(index) {
      console.log(index);
      this.form.ProviderList.splice(index, 1);
    },
    // changeBusiness() {
    //   var e = this.form.Business;
    //   if (e == 100) {
    //     // 会员服务
    //     this.selectProviderList = this.providerList.filter(item => {
    //       return item.Value >= 300 && item.Value < 800;
    //     });
    //   } else if (e == 101) {
    //     // 会员消费
    //     this.selectProviderList = this.providerList.filter(item => {
    //       return item.Value < 300;
    //     });
    //   } else if (e == 102) {
    //     // 无牌车
    //     this.selectProviderList = this.providerList.filter(item => {
    //       return item.Value >= 800 && item.Value <= 990;
    //     });
    //   } else if (e == 1000) {
    //     // 其他
    //     this.selectProviderList = this.providerList.filter(item => {
    //       return item.Value > 999;
    //     });
    //   }
    //   //this.form.ProviderList[index].ServiceProvider = null;
    // },
    onSubmit() {
      this.$refs["form"].validate(valid => {
        if (valid) {
          var postData = this.form;
          var provider = this.selectProviderList.find(x => x.Value == postData.ServiceProvider);
          if (postData && provider) {
            postData.ServiceProviderStr = provider.Name;
            postData.ServiceProviderName = provider.Name;
          }
          var mall = this.mallList.find(x => x.MallID == postData.MallID);
          if (mall && postData) {
            postData.MallName = mall.MallName
          }
          MallOpenServiceSaveOrUpdate(postData).then(response => {
            if (response.m == 1 && response.d) {
              this.$message({
                message: "保存成功",
                type: "success",
                onClose: () => {
                  this.$router.push(`/trdtool/mallopenservicelist`);
                },
                duration: 700
              });
            }
          });
        }
      });
    },
    Cancel() {
      this.$router.go(-1);
    },
    showImg(img) {
      this.dialogImageUrl = img;
      this.dialogVisible = true;
    },
    changeServiceProvider(e, index) {
      debugger;
      var provider = this.selectProviderList.find(x => x.Value == e);
      var item = this.form.ProviderList[index];
      if (item && provider) {
        item.ServiceProviderStr = provider.Name;
        item.ServiceProviderName = provider.Name;
      }
      // 查询是否已存在同一服务商
      var ckr = this.form.ProviderList.some((iitm, iidx) => {
        return index != iidx && iitm.ServiceProvider == item.ServiceProvider;
      });
      if (ckr) {
        this.$message({
          message: "服务商重复",
          type: "error",
          duration: 700
        });
        item.ServiceProvider = null;
        return;
      }
      // 查询版本
      GetServiceVersionList({
        Business: this.form.Business,
        Type: 1,
        ServiceProvider: item.ServiceProvider
      }).then(response => {
        if (response.m == 1) {
          item.VersionList = response.d || [];
          if (response.d && response.d.length > 0) {
            item.ServiceVersion = response.d[0].Value;
          } else {
            item.ServiceVersion = null;
          }
          // 查询参数
          console.log(item);
          this.getProviderParams(item, index);
        }
      });
    },
    changeServiceVersion(e, index) {
      var item = this.form.ProviderList[index];
      console.log(item);
      this.getProviderParams(item, index);
    },
    getProviderParams(item, index) {
      GetServiceProviderFixedParamList({
        Business: this.form.Business,
        ServiceProvider: item.ServiceProvider,
        ServiceVersion: item.ServiceVersion
      }).then(response => {
        if (response.m == 1) {
          item.ParamList = response.d.Params;
          item.BaseUrl = response.d.BaseUrl;
          item.VerDiagram = response.d.VerDiagram;
          this.form.ProviderList[index] = item;
          console.log(this.form.ProviderList);
        }
      });
    }
  }
};
</script>
<style></style>
<template>
  <div class="app-container">
    <div class="pg-box">
      <page-head :name="$route.meta.title" :link="-1" />
      <div class="pg-edit-box">
        <el-form
          ref="form"
          :model="form"
          :rules="rules"
          label-width="210px"
        >
        <!--用户信息栏管理-->
          <div>
            <el-row>
              <el-col :span="24" class="content-title">
                <span>用户信息栏管理</span>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="可见用户资料管理">
                    <el-button type="text" class="mg-b-10" @click="selectFieldBtnHandle">
                已选择{{ fieldNumber }}字段，点击管理
                   </el-button>
                </el-form-item>
              </el-col>
            </el-row>
             <el-row>
              <el-col :span="8">
                <el-form-item label="脱敏可见用户资料管理">
                    <el-button type="text" class="mg-b-10" @click="selectSensFieldBtnHandle">
                已选择{{ sensFieldNumber }}字段，点击管理
                   </el-button>
                </el-form-item>
              </el-col>
            </el-row>
          
          </div>
        
        <!--会员卡信息栏管理-->
          <div>
            <el-row>
              <el-col :span="24" class="content-title">
                <span>会员卡信息栏管理</span>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8" >
                <el-form-item label="支持查看用户消费积分记录" prop="canViewConsume">
                  <el-switch v-model="form.canViewConsume" />
                </el-form-item>
              </el-col>
            </el-row>
          </div>

           <!--操作台管理-->
          <div>
            <el-row>
              <el-col :span="24" class="content-title">
                <span>操作台管理</span>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24" >
                <el-form-item label="客服台可操作">
                  <span slot="label">
                     <span>客服台可操作</span>
                      <el-tooltip placement="top">
                        <div slot="content"> 含有”会员客服台操作“权限的账号，可于会员客服台页面直接进行已勾选的操作项</div>
                        <i class="el-icon-question" />
                      </el-tooltip>
                  </span>
                   <el-checkbox-group v-model="form.operateList">
                    <el-checkbox v-for="item in msdCanOperateActionFilter" :key="item[0]" :label="Number(item[0])">{{
                      item[1]
                    }}</el-checkbox>
                  </el-checkbox-group>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24" >
                <el-form-item label="客服台可跳转业务操作">
                   <span slot="label">
                     <span>客服台可跳转业务操作</span>
                      <el-tooltip placement="top">
                        <div slot="content"> 操作台仅做入口展示，点击操作将新开标签页，业务页面操作权限需单独管理</div>
                        <i class="el-icon-question" />
                      </el-tooltip>
                  </span>
                   <el-checkbox-group v-model="form.jumpList">
                    <el-checkbox v-for="item in msdCanJumpActionFilter" :key="item[0]" :label="Number(item[0])">{{
                      item[1]
                    }}</el-checkbox>
                  </el-checkbox-group>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24" >
                <el-form-item label="自定义跳转业务管理">
                   <span slot="label">
                     <span>自定义跳转业务管理</span>
                      <el-tooltip placement="top">
                        <div slot="content"> 操作台仅做入口展示，点击操作将新开标签页，业务页面操作权限需单独管理，如选择带参，请按照示例格式输入业务地址并确认目标业务地址带参可生效</div>
                        <i class="el-icon-question" />
                      </el-tooltip>
                  </span>
                 <el-button
                    v-if="form.customJumpList.filter(t => t.bizStatus === 1).length<8"
                    size="small"
                    type="primary"
                    :disabled="disabled"
                    plain
                    @click="addJumpConfig"
                    >新增
                  </el-button>
                   <div class="hasloading" style="padding-top: 10px">
                <transition name="fade">
                  <el-table ref="table" :data="filteredJumpList" stripe :filter="handleFilterChange">
                    <el-table-column prop="id" width="50" label="编号" />
                    <el-table-column prop="name" width="200" label="操作名称" />
                    <el-table-column prop="url"   label="后台地址" />
                    <!-- <el-table-column prop="fieldList"  width="180"  label="带参" :formatter="formattedFieldList"/> -->
                    <el-table-column prop="sort" width="50"  label="排序" />
                    <el-table-column label="操作" fixed="right" width="150">
                      <template slot-scope="scope">
                        <el-button  
                          v-if="scope.row.bizStatus == 1"
                          type="text"
                          size="small"
                          @click="editJumpConfig(scope.row,scope.$index)"
                          >编辑</el-button
                        >
                        <el-button  v-if="scope.row.bizStatus == 1"
                          type="text"
                          size="small"
                          @click="deleteJumpConfig(scope.row,scope.$index)"
                          >删除</el-button
                        >
                        <el-button  v-if="scope.row.bizStatus == 3"
                          type="text"
                          size="small"
                          @click="restoreJumpConfig(scope.row,scope.$index)"
                          >恢复</el-button
                        >
                      </template>
                    </el-table-column>
                  </el-table>
                </transition>
              </div>
                </el-form-item>
              </el-col>
            </el-row>

          </div>
          <!--提交-->
          <div class="bottom-btn">
            <el-row>
              <el-col :span="24">
                <el-form-item class="mg-t-30">
                  <el-button
                    type="primary"
                    size="medium"
                    :disabled="disabled"
                    @click="save()"
                  >
                    提交
                  </el-button>
                  <!-- <el-button size="medium" :disabled="disabled" @click="cancel">取消</el-button> -->
                </el-form-item>
              </el-col>
            </el-row>
          </div>
        </el-form>
      </div>

      <el-dialog
        :title="'自定义跳转业务管理'"
        :visible.sync="jumpConfigForm.dialogVisible"
        width="1000px"
        :before-close="addFormhandleClose"
        :close-on-click-modal="false">
        <div class="dialog-form">
          <el-form
            ref="jumpConfigForm"
            :model="jumpConfigForm"
            label-width="140px"
            :rules="jumpConfigFormRules"
            @submit.native.prevent
          >
            <el-form-item label="操作名称" prop="name" aria-placeholder="最多20个字符">
              <el-input v-model.trim="jumpConfigForm.name" placeholder="最多20个字符" maxlength="20" show-word-limit />
            </el-form-item>
             <el-form-item label="业务地址" prop="url">
              <el-input v-model.trim="jumpConfigForm.url" maxlength="100" show-word-limit />
              <!-- <div class="gray-tip">示例：https://coupon.mp.mallcoo.cn/CardVoucher/VoucherDetailsList?mallID=10008&groupID=1&mobile={mobile}</div> -->
            </el-form-item>
            <el-form-item label="排序" prop="sort">
               <el-input
                  v-model="jumpConfigForm.sort"
                  placeholder="排序值越大越靠前"
                  class="wd-350 mg-b-5"
                  maxlength="3"
                  clearable
                />
            </el-form-item>
            <!-- <el-form-item label="带参" prop="fieldList">
               <el-checkbox-group v-model="jumpConfigForm.fieldList">
                  <el-checkbox label="userId" value="userId" />
                  <el-checkbox label="mobile" value="mobile" />
                  <el-checkbox label="CardNo" value="CardNo" />
                </el-checkbox-group>
            </el-form-item> -->
          </el-form>
        </div>
        <span slot="footer" class="dialog-footer">
          <el-button @click="addFormhandleClose">取 消</el-button>
          <el-button type="primary" :loading="jumpConfigForm.loading" @click="saveJumpConfig">确 定</el-button>
        </span>
      </el-dialog>

      <select-field
        ref="selectFieldCom"
        :alldata="allFieldsList"
        :activeids="activeids"
        :is-remove-selected="false"
        dtitle="可见用户资料管理"
        @select="selectFieldHandle"
      />
      <select-field
        ref="selectSensFieldCom"
        :alldata="allSensFieldsList"
        :activeids="activeSensIds"
        :is-remove-selected="false"
        dtitle="脱敏可见用户资料管理"
        @select="selectSensFieldHandle"
      />
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { msdCanOperateActionEnumList, msdCanJumpActionEnumList } from "@/utils/enum.js";
import {
  getMSDConfig,
  updateMSDConfig
} from "@/api/msd";
import SelectField from "@/components/SelectField";
import {
  validateUrl
} from "@/utils/validate";

export default {
  name: "MsdConfig",
  components: {
    SelectField
  },
  props: {},
  data() {
    // 排序值校验
    const validateSort = (rule, value, callback) => {
      if (value && /^-?\d+$/.test(value) == false) {
        callback(new Error("排序值是数字"));
      } else if (value && Number(value) < 0) {
        callback(new Error("请输入一个大于0的整数"));
      } else {
        callback();
      }
    };
    return {
      allFieldsList: [],//所有可见字段
      activeids: [], // 需要高亮的可见字段
      fieldNumber: 0, //已选择的可见字段数量

      allSensFieldsList: [],//所有脱敏字段
      activeSensIds: [], // 需要高亮的脱敏字段
      sensFieldNumber: 0, //已选择的脱敏字段数量
    
      disabled: false,
  
      title: "", // 页面标题
      form: {
        id:0,
        groupId:0,
        projectId:0,
        visibleFieldsList: [],
        sensitiveFieldsList:[],
        canViewConsume:false,
        operateList:[],
        jumpList:[],
        customJumpList:[]
      },
      filteredJumpList: [],

      jumpConfigForm: {
        dialogVisible:false,
        index:-1,
        id:0,
        groupId:0,
        projectId:0,
        msdConfigId:0,
        name: "",
        url: "",
        fieldList: [],
        sort:"",
        bizStatus:0,

        isUpdate:false
      },
      
      jumpConfigFormRules: {
        name: [{ required: true, message: "请输入名称", trigger: "blur" }],
        url: [{ validator: validateUrl,required: true,  trigger: "blur" }],
        sort: [
          {
            validator: validateSort,
            required: false,
            trigger: "blur"
          }
        ],
      },
      visFields_SelectList: [],
      sensFields_SelectList: [],
      rules: {
      },
      msdCanOperateActionFilter: Object.entries(msdCanOperateActionEnumList), // 客服台可操作
      msdCanJumpActionFilter: Object.entries(msdCanJumpActionEnumList), // 客服台可跳转业务操作
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId"])
  },
  created() {},
  mounted() {
    this.form.id = this.$route.query.id;
    this.getMsdConfig();
  },
  methods: {
     handleFilterChange(filters) {
      debugger;
      this.filteredJumpList = this.form.customJumpList.filter(jumpList => jumpList.bizStatus === 1);
      this.showDiv = this.filteredJumpList.length > 0;
    },
     formattedFieldList(item) {
      return item.fieldList.join(",");
    },
    getMsdConfig(){
      getMSDConfig({ groupId: this.$store.getters.groupId, projectId: this.$store.getters.projectId })
        .then(res => {
          if (res && res.bizCode == 1) {
            this.allFieldsList = res.data.allFieldsList!=null? Object.entries(res.data.allFieldsList).map(([key, value]) => ({ id: key, name: value })): [];
            this.activeids = res.data.config != null && res.data.config.visibleFieldsList!=null ? res.data.config.visibleFieldsList : [];
            this.fieldNumber= this.activeids.length;

            this.allSensFieldsList = res.data.allSensitiveFieldsList!=null? Object.entries(res.data.allSensitiveFieldsList).map(([key, value]) => ({ id: key, name: value })): [];
            this.activeSensIds = res.data.config != null && res.data.config.sensitiveFieldsList!=null ? res.data.config.sensitiveFieldsList : [];
            this.sensFieldNumber= this.activeSensIds.length;

            this.form.id=res.data.config.id;
            this.form.groupId=res.data.config.groupId;
            this.form.projectId=res.data.config.projectId;
            this.form.visibleFieldsList=res.data.config.visibleFieldsList!=null?res.data.config.visibleFieldsList:[];
            this.form.sensitiveFieldsList=res.data.config.sensitiveFieldsList!=null?res.data.config.sensitiveFieldsList:[];
            this.form.canViewConsume=res.data.config.canViewConsume==1?true:false;
            this.form.operateList=res.data.config.operateList!=null?res.data.config.operateList:[];
            this.form.jumpList=res.data.config.jumpList!=null?res.data.config.jumpList:[];
            this.form.customJumpList=res.data.config.customJumpList!=null?res.data.config.customJumpList:[];

            this.handleFilterChange();

          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(err => {
          this.$message.error(err.msg);
        });
    },
    selectFieldBtnHandle() {
      this.$refs.selectFieldCom.show();
    },
    selectSensFieldBtnHandle(){
      this.$refs.selectSensFieldCom.show();
    },
    // 可见用户资料选择的数据
    selectFieldHandle(data) {
      const { selecteddata } = data;
      this.visFields_SelectList = [...selecteddata];
      this.activeids = this.visFields_SelectList.map(item => item.id);
      this.form.visibleFieldsList = this.activeids;
      this.fieldNumber = this.visFields_SelectList.length;
    },
    // 脱敏用户资料选择的数据
    selectSensFieldHandle(data) {
      const { selecteddata } = data;
      this.sensFields_SelectList = [...selecteddata];
      this.activeSensIds = this.sensFields_SelectList.map(item => item.id);
      this.form.sensitiveFieldsList = this.activeSensIds;
      this.sensFieldNumber = this.sensFields_SelectList.length;
    },
   
    cancel() {
      this.$router.back();
    },
   
    // 选中商户事件
    handleFieldsSelectionChange(value) {
      this.form.shopIds = value.map(item => {
        return item.id;
      });
    },
    // 保存
    save() {
      let data = {...this.form };
      data.groupId=this.groupId;
      data.projectId=this.projectId;
      // if(this.form.visibleFieldsList.length<1){
      //   this.$message.error("请至少选择一个可见用户资料字段");
      //   return;
      // }

      const names = new Set();
  
      for (const item of this.form.customJumpList) {
        if (item.name && names.has(item.name)) {
          this.$message({
              message: "操作名称不可以重复",
              type: "warning"
            });
            return;
        } else if (item.name) {
          names.add(item.name);
        }
      }
      let normalCustomJumpList=this.form.customJumpList.filter(t => t.bizStatus==1);
        if(normalCustomJumpList.length>8){
        this.$message.error("最多八个自定义业务");
        return;
      }

      data.customJumpList= this.form.customJumpList.filter(t => t.hasUpdate);

      data.canViewConsume=this.form.canViewConsume?1:0;
      debugger;
      updateMSDConfig(data).then(res => {
          const { bizCode, msg } = res;
          if (res && res.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success"
                });
                this.getMsdConfig();
              } else {
                this.$message.error(res.msg);
              }
        })
        .catch(err => {
              this.loading = false;
            });
    },

    goBack() {
      this.$router.back();
    },
    
    // 客服台自定义跳转业务 -关闭页面
    addFormhandleClose() {
      this.jumpConfigForm.dialogVisible = false;
    },

    //客服台自定义跳转业务-保存
    saveJumpConfig(){
        this.$refs["jumpConfigForm"].validate(async valid => {
        if (valid) {        
          let index=this.jumpConfigForm.index;
          if(index>=0 && this.form.customJumpList[index]){
            // 获取要修改的元素
            const elementToUpdate = this.form.customJumpList[index];
            // 更新元素内容
            elementToUpdate.name = this.jumpConfigForm.name;
            elementToUpdate.url = this.jumpConfigForm.url;
            elementToUpdate.fieldList = this.jumpConfigForm.fieldList;
            elementToUpdate.sort = this.jumpConfigForm.sort;
            elementToUpdate.hasUpdate = true;

          }else{
            this.form.customJumpList.push({
              id:0,
              groupId:this.groupId,
              projectId:this.projectId,
              msdConfigId:this.form.id,
              name: this.jumpConfigForm.name,
              url: this.jumpConfigForm.url,
              fieldList: this.jumpConfigForm.fieldList,
              sort:this.jumpConfigForm.sort,
              bizStatus:1,
              hasUpdate:true
            });
          }
          
          this.jumpConfigForm.dialogVisible = false;
          this.handleFilterChange();
        }
      });
    },
    //客服台自定义跳转业务-编辑页面
     editJumpConfig(item,index) {
      this.jumpConfigForm.id = item.id;
      this.jumpConfigForm.name = item.name;
      this.jumpConfigForm.url = item.url;
      this.jumpConfigForm.fieldList = item.fieldList;
      this.jumpConfigForm.dialogVisible = true;
      this.jumpConfigForm.sort=item.sort;
      this.jumpConfigForm.index=index;
    },
     //客服台自定义跳转业务-新增页面
     addJumpConfig() {
      this.jumpConfigForm.id = 0;
      this.jumpConfigForm.groupId = this.groupId;
      this.jumpConfigForm.projectId = this.projectId;
      this.jumpConfigForm.msdConfigId = this.form.id;

      this.jumpConfigForm.name = "";
      this.jumpConfigForm.url = "";
      this.jumpConfigForm.fieldList = [];
      this.jumpConfigForm.sort="";

      this.jumpConfigForm.dialogVisible = true;
      this.jumpConfigForm.index=-1;
    },
    // 客服台自定义跳转业务-删除
    deleteJumpConfig(item,index) {
      
      this.$confirm("是否删除?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          //this.form.customJumpList.splice(index, 1);
          // 获取要修改的元素
          //const elementToUpdate = this.form.customJumpList.find(t=>t.id === item.id);
          const elementToUpdate = this.form.customJumpList[index];
          // 标记为需要更新为删除
          elementToUpdate.bizStatus=3;
          elementToUpdate.hasUpdate=true;
          this.handleFilterChange();
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消删除"
          });
        });
    },
    // 客服台自定义跳转业务-恢复
    restoreJumpConfig(item,index) {
      const elementToUpdate = this.form.customJumpList[index];
          // 标记为需要更新为删除
      elementToUpdate.bizStatus=1;
      elementToUpdate.hasUpdate=true;
    },
    // 提交前校验
    checkSubmit() {
      //todo
      return true;
    },
  }
};
</script>

<style lang="scss" scoped>
.content-title {
  margin: 10px 0;
  padding: 10px 0;
  border-bottom: 1px solid #ddd;
  font-size: 14px;
  font-weight: bold;
}
  .gray-tip {
    color: #a0a0a0;
  }
</style>

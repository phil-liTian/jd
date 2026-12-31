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
              <el-form-item label="APPID" prop="id" v-if="form.id != null">
                <el-input
                  v-model="form.id"
                  v-if="form.id"
                  disabled
                  clearable
                  class="wd-400"
                ></el-input>
              </el-form-item>
              <el-form-item label="应用名称" prop="name">
                <el-input
                  v-model="form.name"
                  clearable
                  placeholder="请输入应用名称"
                  class="wd-400"
                ></el-input>
              </el-form-item>
              <el-form-item label="应用logo" prop="logo">
                <el-upload
                  style="float: left"
                  action="#"
                  :show-file-list="false"
                  class="avatar-uploader"
                  :http-request="handleAvatarSuccess"
                  :before-upload="beforeAvatarUpload"
                >
                  <img v-if="form.logo" :src="form.oriLogo" class="avatar" alt width="100%" />
                  <i v-else class="el-icon-plus avatar-uploader-icon" />
  
                  <div slot="tip" class="el-upload__tip">
                    请上传100PX*100PX，大小在1M以内的图片。仅支持PNG/JPG/JPEG/GIF格式
                  </div>
                </el-upload>
              </el-form-item>
              <el-form-item label="应用简介" prop="desc">
                <el-input
                  v-model="form.desc"
                  clearable
                  placeholder="请输入应用简介"
                  class="wd-400"
                  type="textarea"
                  :autosize="{ minRows: 2, maxRows: 10 }"
                ></el-input>
              </el-form-item>
              <el-form-item label="所属项目" prop="mallId" v-if="orgType == 2">
                <el-select
                  v-model="form.mallId"
                  class="wd-400"
                  clearable
                  filterable
                  :disabled="form.id != null"
                  placeholder="请选择"
                  @change="selectMall($event)"
                >
                  <el-option
                    v-for="item in mallList"
                    :key="item.id"
                    :label="'[' + item.id + ']' + item.name"
                    :value="item.id"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="所属集团" prop="mallGroupId" v-if="orgType == 1">
                <el-select
                  v-model="form.mallGroupId"
                  class="wd-400"
                  clearable
                  filterable
                  :disabled="form.id != null"
                  placeholder="请选择"
                  @change="selectGroup($event)"
                >
                  <el-option
                    v-for="item in groupList"
                    :key="item.id"
                    :label="'[' + item.id + ']' + item.name"
                    :value="item.id"
                  />
                </el-select>
              </el-form-item>
              <!-- <el-form-item label="项目权限" prop="mallIdList" v-if="orgType != 2">
                <el-select
                  v-model="form.mallIdList"
                  class="wd-400"
                  clearable
                  filterable
                  multiple
                  placeholder="请选择"
                >
                  <el-option
                    v-for="item in mallList"
                    :key="item.id"
                    :label="'[' + item.id + ']' + item.name"
                    :value="item.id"
                  />
                </el-select>
              </el-form-item> -->
              <el-form-item label="选择应用类型" prop="isBaseType">
                <el-radio-group v-model="form.isBaseType" @change="selectBaseAppType()">
                  <el-radio :label="true">基础应用类型</el-radio>
                  <el-radio :label="false">开发者应用类型</el-radio>
                </el-radio-group>
              </el-form-item>
              <el-form-item label="应用类型" prop="appTypeId">
                <el-select
                  v-model="form.appTypeId"
                  v-if="form.isBaseType"
                  class="wd-400"
                  clearable
                  filterable
                  placeholder="请选择"
                >
                  <el-option
                    v-for="item in baseAppTypeList"
                    :key="item.id"
                    :label="item.name"
                    :value="item.id"
                  />
                </el-select>
                <el-select
                  v-model="form.appTypeId"
                  v-if="!form.isBaseType"
                  class="wd-400"
                  clearable
                  filterable
                  placeholder="请选择"
                >
                  <el-option
                    v-for="item in devAppTypeList"
                    :key="item.id"
                    :label="item.name"
                    :value="item.id"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="是否永久有效" prop="isPerpetual">
                <el-switch v-model="form.isPerpetual" active-color="#13ce66" inactive-color="#ff4949">
                </el-switch>
                <p>开启永久有效，代表此应用永久有效不会过期。</p>
              </el-form-item>
              <el-form-item label="有效期" prop="effectiveDate" v-if="!form.isPerpetual">
                <el-date-picker
                  v-model="form.effectiveDate"
                  type="daterange"
                  range-separator="至"
                  class="wd-400"
                  value-format="yyyy-MM-dd"
                  align="right"
                ></el-date-picker>
              </el-form-item>
              <el-form-item label="密钥列表" v-if="form.id != null">
                <el-button
                  type="primary"
                  size="small"
                  @click="updateAppKeys"
                  v-if="checkPermission('ResetAppKey')"
                  >重置</el-button
                >
              </el-form-item>
              <el-form-item label="">
                <el-table :data="form.appKeyDTOList">
                  <el-table-column prop="publicKey" label="公钥" width="150">
                    <template slot-scope="scope">
                      <p>
                        {{ scope.row.showFlag ? scope.row.publicKey : "******" }}
                      </p>
                    </template>
                  </el-table-column>
                  
                  <el-table-column prop="privateKey" label="私钥" width="150">
                    <template slot-scope="scope">
                      <p>
                        {{ scope.row.showFlag ? scope.row.privateKey : "******" }}
                      </p>
                    </template>
                  </el-table-column>
                  
                  <el-table-column prop="bodyKey" label="消息体密钥" width="150">
                    <template slot-scope="scope">
                      <p>
                        {{ scope.row.showFlag ? scope.row.bodyKey : "******" }}
                      </p>
                    </template>
                  </el-table-column>
                  
                  <el-table-column prop="isTemporary" label="是否临时有效" width="150">
                    <template slot-scope="scope">
                      <p>{{ scope.row.isTemporary ? "是" : "否" }}</p>
                    </template>
                  </el-table-column>
                  
                  <el-table-column prop="endTime" label="失效时间" width="150">
                    <template slot-scope="scope">
                      <p>{{ scope.row.isTemporary ? scope.row.endTime : "-" }}</p>
                    </template>
                  </el-table-column>
                  
                  <el-table-column label="废弃人/废弃时间" width="230">
                    <template slot-scope="scope">
                      <p>
                        {{
                          !scope.row.isTemporary
                            ? "-"
                            : scope.row.annulName + "，" + scope.row.annulTime
                        }}
                      </p>
                    </template>
                  </el-table-column>
                  
                  <el-table-column label="操作" fixed="right" width="150"
                    ><template slot-scope="scope">
                      <el-button
                        type="text"
                        size="small"
                        @click="showKey(scope.row, true)"
                        v-if="!scope.row.showFlag && checkPermission('ShowAppKey')"
                        >显示</el-button
                      >
                      <el-button
                        type="text"
                        size="small"
                        @click="showKey(scope.row, false)"
                        v-if="scope.row.showFlag && checkPermission('ShowAppKey')"
                        >隐藏</el-button
                      >
                    </template></el-table-column
                  >
                </el-table>
              </el-form-item>
            <el-form-item label="添加券" prop="addquan" v-if="form.mallId">
              <el-form-item label="">
                <el-button
                  type="primary"
                  size="small"
                  @click="selectCoupon"
                  >选择券</el-button
                >
              </el-form-item>
              <el-form-item label="">
                <el-table :data="couponList">
                  <el-table-column prop="couponTypeName" label="种类">
                  </el-table-column>
                  
                  <el-table-column prop="couponRuleNo" label="券编号" width="200">
                  </el-table-column>
                  
                  <el-table-column prop="couponName" label="券名称">
                  </el-table-column>
                  
                  <el-table-column prop="storeCount" label="库存">
                  </el-table-column>
                  
                  <el-table-column prop="storeOverCount" label="可用">
                  </el-table-column>
                  
                  <el-table-column prop="putInStoreCount" label="投放库存">
                    <template slot-scope="scope">
                      <div style="display: flex; align-items: center;">
                        <span>{{ scope.row.putInStoreCount || 0 }}</span>
                        <el-button
                          type="text"
                          size="small"
                          @click="openStockDialog(scope.row)"
                          style="margin-left: 8px; padding: 0; color: #409EFF;"
                        >
                          <i class="el-icon-edit"></i>
                        </el-button>
                      </div>
                    </template>
                  </el-table-column>
                  
                  <!-- <el-table-column prop="isEPMaxGetInfinite" label="开启每人无限领取" width="140">
                    <template slot-scope="scope">
                      <el-switch
                        v-model="scope.row.isEPMaxGetInfinite"
                        active-color="#13ce66"
                        inactive-color="#ff4949"
                        @change="handleUnlimitedPerPersonChange(scope.row)"
                      ></el-switch>
                    </template>
                  </el-table-column>
                  
                  <el-table-column prop="epMaxGet" label="每人最多领取量" width="130">
                    <template slot-scope="scope">
                      <el-input
                        v-model="scope.row.epMaxGet"
                        size="small"
                        placeholder="请输入"
                      ></el-input>
                    </template>
                  </el-table-column>
                  
                  <el-table-column prop="isEDMaxGetInfinite" label="开启每日无限领取" width="140">
                    <template slot-scope="scope">
                      <el-switch
                        v-model="scope.row.isEDMaxGetInfinite"
                        active-color="#13ce66"
                        inactive-color="#ff4949"
                        @change="handleUnlimitedDailyChange(scope.row)"
                      ></el-switch>
                    </template>
                  </el-table-column>
                  
                  <el-table-column prop="edMaxGet" label="每日最多领取数量" width="140">
                    <template slot-scope="scope">
                      <el-input
                        v-model="scope.row.edMaxGet"
                        size="small"
                        placeholder="请输入"
                      ></el-input>
                    </template>
                  </el-table-column>
                  
                  <el-table-column prop="edMaxGetOverplus" label="每日剩余" width="100">
                    <template slot-scope="scope">
                      <span>{{ scope.row.edMaxGetOverplus !== null ? scope.row.edMaxGetOverplus : '--' }}</span>
                    </template>
                  </el-table-column>
                  
                  <el-table-column prop="verification" label="发放方" width="120">
                  </el-table-column>
                  
                  <el-table-column prop="isPwdForVerify" label="支持口令验证" width="120">
                    <template slot-scope="scope">
                      <el-switch
                        v-model="scope.row.isPwdForVerify"
                        active-color="#13ce66"
                        inactive-color="#ff4949"
                      ></el-switch>
                    </template>
                  </el-table-column> -->
                  
                  <el-table-column label="操作" fixed="right" width="150">
                    <template slot-scope="scope">
                      <el-button
                        type="text"
                        size="small"
                        @click="saveCoupon(scope.row, scope.$index)"
                        style="color: #409EFF; margin-right: 8px;"
                        >保存</el-button
                      >
                      <el-button
                        type="text"
                        size="small"
                        @click="deleteCoupon(scope.$index)"
                        style="color: #f56c6c;"
                        >删除</el-button
                      >
                    </template>
                  </el-table-column>
                  
                </el-table>
              </el-form-item>
            </el-form-item>
            <el-form-item>
              <el-button @click="$router.go(-1)">取消</el-button>
              <el-button type="primary" @click.prevent="onSubmit()">保存</el-button>
            </el-form-item>
            </el-form>
          </div>
        </div>
      </div>
    <!-- 券选择组件 -->
      <CouponIframe
        ref="couponIframeRef"
        :mall-id="form.mallId"
        @confirm="handleCouponConfirm"
      />
      
      <!-- 更新库存弹框 -->
      <el-dialog
        title="更新库存"
        :visible.sync="stockDialogVisible"
        width="800px"
        :before-close="handleStockDialogClose"
      >
        <el-table :data="[stockForm]" border>
          <el-table-column prop="couponRuleNo" label="券编号" align="center">
          </el-table-column>
          <el-table-column prop="couponName" label="券名称" align="center">
          </el-table-column>
          <el-table-column prop="storeCount" label="总库存" align="center">
          </el-table-column>
          <el-table-column prop="storeOverCount" label="可用库存" align="center">
          </el-table-column>
          <el-table-column prop="putInStoreCount" label="投放可用库存" align="center">
          </el-table-column>
        </el-table>
        
        <div style="margin-top: 20px; padding: 15px; border: 1px solid #EBEEF5; border-radius: 4px; background-color: #FAFAFA;">
          <div style="margin-bottom: 10px; font-weight: bold; color: #303133;">库存调整操作</div>
          <div style="display: flex; align-items: center; gap: 15px;">
            <el-radio-group v-model="adjustType">
              <el-radio label="add">增加</el-radio>
              <el-radio label="reduce">减少</el-radio>
            </el-radio-group>
            <el-input-number
              v-model="adjustAmount"
              :min="1"
              :max="1000"
              placeholder="调整数量"
              controls-position="right"
              style="width: 150px;"
            ></el-input-number>
          </div>
          <div style="margin-top: 8px; color: #909399; font-size: 12px;">
            提示：选择操作类型，输入数量后点击执行调整按钮
          </div>
        </div>
        <div slot="footer" class="dialog-footer">
          <el-button @click="handleStockDialogClose">取 消</el-button>
          <el-button type="primary" @click="saveStockUpdate">确 定</el-button>
        </div>
      </el-dialog>
    </div>
  </template>
  <script>
  import Over from "@/components/Over";
  import CouponIframe from "@/components/CouponIframe";
  import { getApp, addApp, updateApp, resetAppKeys } from "@/api/app";
  import { getAppTypeListByDevId, getCouponPageList, addCoupon ,deleteCoupon, updateCoupon} from "@/api/appType";
  import { getEnableBaseAppTypeList } from "@/api/baseAppType";
  import { getMallBriList, getGroupBriList, getMallBriListByGroupId } from "@/api/mall";
  import { parseFilePath, formatImgUrl, uploadSuccess } from "@/utils/img";
  export default {
    components: {
      Over,
      CouponIframe
    },
    data() {
      return {
        devId: "",
        orgType: "",
        form: {
          name: "",
          desc: "",
          logo: "",
          isPerpetual: true,
          isBaseType: true,
          appTypeId: "",
          mallIdList: null,
          effectiveDate: []
        },
        rules: {
          name: [{ required: true, message: "请输入应用名称", trigger: "blur" }],
          desc: [{ required: true, message: "请输入应用简介", trigger: "blur" }],
          isBaseType: [{ required: true, message: "请选择应用类型", trigger: "blur" }],
          appTypeId: [{ required: true, message: "请选择应用类型", trigger: "blur" }],
          mallId: [{ required: true, message: "请选择所属项目", trigger: "blur" }],
          mallGroupId: [{ required: true, message: "请选择所属集团", trigger: "blur" }],
          isPerpetual: [{ required: true, message: "请选择是否永久有效", trigger: "blur" }],
          effectiveDate: [{ required: true, message: "请选择有效期", trigger: "blur" }]
        },
        baseAppTypeList: [],
        devAppTypeList: [],
        mallList: [],
        groupList: [],
        couponList: [],
        stockDialogVisible: false,
        stockForm: {
          couponRuleNo: '',
          couponName: '',
          storeCount: 0,
          storeOverCount: 0,
          putInStoreCount: 0
        },
        stockRules: {
          putInStoreCount: [
            { required: true, message: '请输入投放库存', trigger: 'blur' }
          ]
        },
        adjustAmount: 1,
        adjustType: 'add'
      };
    },
    computed: {
      stockTableData() {
        return [
          { label: '券编号', value: this.stockForm.couponRuleNo, editable: false },
          { label: '券名称', value: this.stockForm.couponName, editable: false },
          { label: '总库存', value: this.stockForm.storeCount, editable: false },
          { label: '可用库存', value: this.stockForm.storeOverCount, editable: false },
          { label: '投放可用库存', value: this.stockForm.putInStoreCount, editable: true }
        ];
      }
    },
    created() {},
    mounted() {
      this.devId = this.$route.query.devId;
      this.orgType = this.$route.query.orgType;
      this.getDetail();
      this.getAppTypeListByDevId();
      this.getEnableBaseAppTypeList();
      if (this.orgType == 1) {
        this.getGroupBriList();
      } else {
        this.getMallBriList();
      }
    },
    methods: {
      async getDetail() {
        var id = this.$route.query.id;
        if (id) {
          let res = await getApp({ id: id });
          let data = res.d.data;
          this.form = { ...data };
  
          if (this.form.logo) {
            let file = parseFilePath(this.form.logo);
            this.form.oriLogo = `${file.prev}`;
          }
  
          if (this.form.orgType == 1 && this.form.mallGroupId > 0) {
            this.getMallBriListByGroupId(this.form.mallGroupId);
          }
          
          // 获取应用的券列表
          this.getCouponList();
        }
      },
      async getCouponList() {
        if (this.form.id) {
          try {
            let res = await getCouponPageList({
              appId: this.form.id,
              pageIndex: 1,
              pageSize: 100
            });
            if (res.d && res.d.data && res.d.data.data) {
              this.couponList = res.d.data.data;
            }
          } catch (error) {
            console.error("获取券列表失败：", error);
          }
        }
      },
      selectMall(mallId) {
        let mall = this.mallList.find(item => item.id == mallId);
        this.form.mallName = mall.name;
      },
      selectGroup(groupId) {
        this.getMallBriListByGroupId(groupId);
        let group = this.groupList.find(item => item.id == groupId);
        this.form.mallGroupName = group.name;
      },
      async getMallBriList() {
        let res = await getMallBriList({});
        this.mallList = res.d.data;
      },
      async getMallBriListByGroupId(groupId) {
        let groupIdList = [];
        groupIdList.push(groupId);
        let res = await getMallBriListByGroupId({ groupIdList: groupIdList });
        this.mallList = res.d.data;
      },
      async getGroupBriList() {
        let res = await getGroupBriList({});
        this.groupList = res.d.data;
      },
      async getAppTypeListByDevId() {
        let res = await getAppTypeListByDevId({ devId: this.devId });
        this.devAppTypeList = res.d.data;
      },
      async getEnableBaseAppTypeList() {
        let res = await getEnableBaseAppTypeList({});
        this.baseAppTypeList = res.d.data;
      },
      onSubmit() {
        this.$refs.form.validate(async valid => {
          if (!valid) {
            return;
          }
  
          this.form.devId = this.devId;
          this.form.orgType = this.orgType;
  
          if (!this.form.isPerpetual) {
            if (this.form.effectiveDate[0].length < 11) {
              this.form.beginTime = this.form.effectiveDate[0] + " 00:00:00";
            }
            if (this.form.effectiveDate[1].length < 11) {
              this.form.endTime = this.form.effectiveDate[1] + " 23:59:59";
            }
          }
  
          if (this.form.id != null) {
            await updateApp(this.form).then(res => {
              let { bizCode, msg } = res.d || {};
              if (bizCode == 1) {
                this.$message.success("保存成功");
                this.$router.go(-1);
              } else {
                this.$message.error(msg);
              }
            });
          } else {
            await addApp(this.form).then(res => {
              let { bizCode, msg } = res.d || {};
              if (bizCode == 1) {
                this.$message.success("保存成功");
                this.$router.go(-1);
              } else {
                this.$message.error(msg);
              }
            });
          }
        });
      },
      // 上传图片
      async handleAvatarSuccess(obj) {
        try {
          const res = await uploadSuccess(obj, { width: 100, height: 100 });
          let prev = formatImgUrl(res.path, 100, 100);
          // 图片原始路径，带http://域名，例如https://i1-t.mallcoo.cn/sp_mall/6bydf351-b036-4e2d-a125-26baa1135078.png
          let oriLogo = `${prev}`;
          this.form = { ...this.form, oriLogo };
          // 处理后的图片路径，不带http://域名，例如sp_mall/6bydf351-b036-4e2d-a125-26baa1135078.png
          let logo = res.path;
          this.form = { ...this.form, logo };
        } catch (err) {
          this.$message({ message: err, type: "warning" });
        }
      },
      beforeAvatarUpload(file) {
        const isPNG = file.type === "image/png";
        const isJPG = file.type === "image/jpg";
        const isJPEG = file.type === "image/jpeg";
        const isGIF = file.type === "image/gif";
        const isLt1M = file.size / 1024 / 1024;
        const isPic = true;
  
        if (!isPNG && !isJPG && !isJPEG && !isGIF) {
          isPic = false;
          this.$message.error("上传图片仅支持PNG/JPG/JPEG/GIF格式!");
        }
        if (!isLt1M) {
          this.$message.error("上传图片大小不能超过1MB!");
        }
        return isLt1M && isPic;
      },
      selectBaseAppType() {
        this.form.appTypeId = "";
      },
      showKey(row, flag) {
        row.showFlag = flag;
      },
      async updateAppKeys() {
        await resetAppKeys({ appId: this.form.id }).then(res => {
          let { bizCode, msg, data } = res.d || {};
          if (bizCode == 1) {
            this.form.appKeyDTOList = data;
            this.$message.success("密钥重置成功");
          } else {
            this.$message.error(msg);
          }
        });
      },
      // 券管理相关方法
      selectCoupon() {
        // 打开券选择对话框
        if (this.form.id) {
          // 准备已选择的券数据，用于自动勾选
          const selectedCoupons = this.couponList.map(coupon => ({
            ID: coupon.cvrId,
            RuleNo: coupon.couponRuleNo,
            Name: coupon.couponName,
            Type: coupon.couponType || 0
          }));
          
          this.$refs.couponIframeRef.showData(selectedCoupons);
        } else {
          this.$message.warning("请先保存应用后再选择券");
        }
      },
      // 处理从CouponIframe组件返回的选中券数据
      async handleCouponConfirm(data) {
        console.log("选中的券数据：", data);
        
        // 准备要保存到后端的券数据
        if (data && data.returnItem && Array.isArray(data.returnItem)) {
          const putInfoList = [];
          
          data.returnItem.forEach((coupon) => {
            // 检查是否已存在相同的券
            const existingIndex = this.couponList.findIndex(item => {
              const ruleNoMatch = coupon.RuleNo && item.couponRuleNo && item.couponRuleNo === coupon.RuleNo;
              const idMatch = coupon.id && item.id && item.id === coupon.id;
              return ruleNoMatch || idMatch;
            });
            
            if (existingIndex === -1) {
              const putInfo = {
                couponName: coupon.Name,
                couponRuleNo: coupon.RuleNo,
                couponType: coupon.Type || 0,
                cvrId: coupon.ID
              };
              
              putInfoList.push(putInfo);
            }
          });
          
          // 如果有新券需要添加，调用addCoupon接口保存
          if (putInfoList.length > 0) {
            try {
              const res = await addCoupon({
                appId: this.form.id,
                devId: this.devId,
                mallId: this.form.mallId,
                name: this.form.name,
                putInfoList: putInfoList
              });
              
              if (res.d && res.d.bizCode === 1) {
                this.$message.success(`成功添加 ${putInfoList.length} 张券`);
                
                // 关闭弹框
                if (this.$refs.couponIframeRef && this.$refs.couponIframeRef.closeDialog) {
                  this.$refs.couponIframeRef.closeDialog();
                }
                
                // 重新获取券列表数据更新表格
                await this.getCouponList();
              } else {
                this.$message.error(res.d.msg || "添加券失败");
              }
            } catch (error) {
              console.error("添加券失败：", error);
              this.$message.error("添加券失败，请稍后重试");
            }
          } else {
            this.$message.info("没有新券需要添加");
            // 关闭弹框
            if (this.$refs.couponIframeRef && this.$refs.couponIframeRef.closeDialog) {
              this.$refs.couponIframeRef.closeDialog();
            }
          }
        } else {
          console.log("数据格式不正确或没有returnItem");
          this.$message.warning("选择的券数据格式不正确");
        }
      },
      handleReleaseStockChange(row) {
        // 投放库存变更时的处理逻辑
        if (row.releaseStock > row.stock) {
          this.$message.warning("投放库存不能超过总库存");
          row.releaseStock = row.stock;
        }
        // 更新投放可用库存
        row.releaseAvailable = Math.min(row.releaseStock, row.available);
      },
      handleUnlimitedPerPersonChange(row) {
        // 每人无限领取开关变更时的处理
        if (row.unlimitedPerPerson) {
          row.maxPerPerson = null;
        } else {
          row.maxPerPerson = 1;
        }
      },
      handleUnlimitedDailyChange(row) {
        // 每日无限领取开关变更时的处理
        if (row.unlimitedDaily) {
          row.maxDaily = null;
        } else {
          row.maxDaily = 1;
        }
      },
      async deleteCoupon(index) {
        const coupon = this.couponList[index];
        this.$confirm('确定要删除这张券吗？', '提示', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning'
        }).then(async () => {
          try {
            const res = await deleteCoupon({
              appId: this.form.id,
              cvrId: coupon.cvrId
            });
            
            if (res.d && res.d.bizCode === 1) {
              this.couponList.splice(index, 1);
              this.$message.success('删除成功');
            } else {
              this.$message.error(res.d.msg || '删除失败');
            }
          } catch (error) {
            console.error('删除券失败：', error);
            this.$message.error('删除失败，请稍后重试');
          }
        }).catch(() => {
          this.$message.info('已取消删除');
        });
      },
      async saveCoupon(row, index) {
        try {
          const res = await updateCoupon({
            appId: this.form.id,
            cvrId: row.cvrId,
            edMaxGet: row.edMaxGet || 0,
            epMaxGet: row.epMaxGet || 0,
            isEDMaxGetInfinite: row.isEDMaxGetInfinite || false,
            isEPMaxGetInfinite: row.isEPMaxGetInfinite || false,
            operationCount: 0 // 保存时不调整库存，只更新其他字段
          });
          
          if (res.d && res.d.bizCode === 1) {
            this.$message.success('保存成功');
            // 重新获取券列表数据
            await this.getCouponList();
          } else {
            this.$message.error(res.d.msg || '保存失败');
          }
        } catch (error) {
          console.error('保存券信息失败：', error);
          this.$message.error('保存失败，请稍后重试');
        }
      },
      // 库存管理相关方法
      openStockDialog(row) {
        this.stockForm = {
          couponRuleNo: row.couponRuleNo,
          couponName: row.couponName,
          storeCount: row.storeCount,
          storeOverCount: row.storeOverCount,
          putInStoreCount: row.putInStoreCount || 0,
          cvrId: row.cvrId,
          edMaxGet: row.edMaxGet,
          epMaxGet: row.epMaxGet,
          isEDMaxGetInfinite: row.isEDMaxGetInfinite,
          isEPMaxGetInfinite: row.isEPMaxGetInfinite
        };
        this.stockDialogVisible = true;
      },
      handleStockDialogClose() {
        this.stockDialogVisible = false;
        this.stockForm = {
          couponRuleNo: '',
          couponName: '',
          storeCount: 0,
          storeOverCount: 0,
          putInStoreCount: 0
        };
        this.adjustAmount = 1;
      },
      async saveStockUpdate() {
        try {
          // 计算操作数量：增加为正数，减少为负数
          let operationCount = this.adjustAmount;
          if (this.adjustType === 'reduce') {
            operationCount = -this.adjustAmount;
          }
          
          // 调用更新库存的API
          const res = await updateCoupon({
            appId: this.form.id,
            cvrId: this.stockForm.cvrId,
            edMaxGet: this.stockForm.edMaxGet || 0,
            epMaxGet: this.stockForm.epMaxGet || 0,
            isEDMaxGetInfinite: this.stockForm.isEDMaxGetInfinite || false,
            isEPMaxGetInfinite: this.stockForm.isEPMaxGetInfinite || false,
            operationCount: operationCount
          });
          
          if (res.d && res.d.bizCode === 1) {
            this.handleStockDialogClose();
            // 重新获取券列表数据
            await this.getCouponList();
          }else{
            this.$message.error(res.d.msg);
          }
        } catch (error) {
          console.error('更新库存失败：', error);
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

<template>
  <div class="lz-pane operation-catering" v-loading="loading" element-loading-text="正在获取信息。。。">
    <el-form
      ref="formData"
      :rules="rules"
      :model="formDatas"
      label-position="right"
      style="margin-left:50px;"
      :label-width="150"
    >
      <h3>商品基础信息</h3>
      <el-form-item label="商品名称：" prop="goodsTitle">
        <el-input
          v-clearEmoij
          v-model.trim="formDatas.goodsTitle"
          class="w300"
          clearable
          placeholder="请输入商品名称"
          maxlength="20"
          show-word-limit />
      </el-form-item>
      <el-form-item label="封面主图：" prop="goodsImg">
        <pic-select
          :pic-type="1"
          v-model="formDatas.goodsImg"
          @change="handlePicChange"
          :square="true"
          :picType="2"
          picFormatTip="请上传jpg/png/jpeg格式文件，建议尺寸750*750，比例为1：1，大小不超过1MB" />
      </el-form-item>
      <el-form-item label="商品宣传图：" prop="publicityImgList">
        <div>
          <pic-list-select
            v-model="formDatas.publicityImgList"
            :isShowTip="false"
            :square="true"
            :proportionW="1"
            :proportionH="1"
          />
          <div style="font-size: 12px;">请上传jpg/png/jpeg格式文件，建议尺寸750*750，比例为1：1，大小不超过1MB</div>
        </div>
      </el-form-item>
      <el-form-item label="售卖单位：" prop="sellingUnit">
        <el-input
          v-clearEmoij
          v-model.trim="formDatas.sellingUnit"
          class="w300"
          clearable
          placeholder="件/个/盒"
          maxlength="4"
          show-word-limit />
      </el-form-item>
      <el-form-item label="所属分类：" prop="goodsCategoryId">
        <el-select placeholder="请选择所属分类" v-model="formDatas.goodsCategoryId" clearable>
          <el-option
            v-for="item in goodsCategoryList"
            :key="item.id"
            :value="item.id"
            :label="item.name"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="商品售价：" prop="goodsPrice">
        <el-input-number
          v-clearEmoij
          :min="0.00"
          :max="99999.99"
          :precision="2"
          v-model.trim="formDatas.goodsPrice"
          class="w300"
          :controls="false"
          clearable
          placeholder="请输入商品售价"
          maxlength="30"
          show-word-limit />
      </el-form-item>
      <el-form-item label="商品划线价：">
        <el-input-number
          v-clearEmoij
          :min="0.00"
          :max="99999.99"
          :precision="2"
          v-model.trim="formDatas.goodsSalesAmt"
          class="w300"
          :controls="false"
          clearable
          placeholder="请输入商品划线价"
          maxlength="30"
          show-word-limit />
      </el-form-item>
      <h3>其他信息</h3>
      <!--      <el-form-item label="商品库存：" v-if="operation === 0" prop="inventory">-->
      <!--        <el-input-number-->
      <!--          v-clearEmoij-->
      <!--          :min="0"-->
      <!--          :max="99999"-->
      <!--          :precision="0"-->
      <!--          v-model.trim="formDatas.inventory"-->
      <!--          class="w300"-->
      <!--          :controls="false"-->
      <!--          clearable-->
      <!--          placeholder="请输入商品库存"-->
      <!--          maxlength="30"-->
      <!--          show-word-limit />-->
      <!--      </el-form-item>-->
      <el-form-item label="商品规格：">
        <el-input
          v-clearEmoij
          type="textarea"
          v-model.trim="formDatas.specification"
          class="w400"
          clearable
          placeholder="请输入商品规格"
          maxlength="50"
          show-word-limit />
      </el-form-item>
      <el-form-item label="商品销项税率：">
        <el-input-number
          v-clearEmoij
          :min="0"
          :max="100"
          :precision="0"
          v-model.trim="formDatas.taxRate"
          class="w300"
          :controls="false"
          clearable
          placeholder="请输入商品销项税率"
          maxlength="30"
          show-word-limit />
      </el-form-item>
      <el-form-item label="商品简介：">
        <el-input
          class="w400"
          v-model="formDatas.goodsIntroduce"
          placeholder="请输入商品简介"
          maxlength="100"
          show-word-limit
          type="textarea" />
      </el-form-item>

    </el-form>
    <div class="center-all">
      <el-button type="primary" size="default" @click="submitForm(formData)">保存</el-button>
      <el-button size="default" @click="handleCancel">取消</el-button>
    </div>
  </div>
</template>
<script setup lang="ts">
import { reactive, ref, defineProps, onMounted, defineEmits } from 'vue';
import type { FormInstance } from 'element-plus';
import { createGoods, etGoodsCategoryList, getAllCategories, getInfoById, updateRepastGoods } from '@/api/goods';
import { isArray } from 'lodash';

// ------>起始处 description:接口
interface formDataInterface {
  goodsTitle: string, // 商品名称
  goodsImg: string, // 商品图片
  publicityImgList: string, // 商品宣传图
  sellingUnit: string, // 售卖单位
  goodsCategoryId: number | string, // 所属分类的id
  goodsPrice: number | string, // 商品售价
  goodsSalesAmt?: number | string, // 商品划线价格
  inventory: number | string, // 商品库存
  specification: string | number, // 商品规格
  goodsType: number | string, // 商品类型。先传2 是餐饮，以后估计拆多个接口
  taxRate: number | string, // 税率显示百分数,给后台传小数
  goodsIntroduce: string, // 商品简介
  packageCode: string | undefined,
  id: string | undefined
}

interface gooosStateObj {
  'id': number, // 商品类目id
  'goodsType': number, // 商品所属类型；1:自营商超,2:餐饮,3:住宿
  'goodsTypeName': string, // 商品类目名称
  'level': number, // 级别；1:一级类目
  'sort': number, // 排序值
  'isDeleted': number, // 逻辑删除
  'createTime': string, // 创建时间
  'updateTime': string // 更新时间
}

// ======>结束处 description:接口

const props = defineProps({
  operation: {
    type: Number,
    default: 0,
  },
  goodsId: {
    type: String,
    default: '',
  },
});
const handleCancelEmit = defineEmits<{(e: 'saveOver'): void }>();

// ------------------------------------------>起始处 description:变量
const formData = ref<FormInstance>();
const formDatas = reactive<formDataInterface>({
  goodsTitle: '', // 商品名称
  goodsImg: '', // 商品图片
  publicityImgList: '', // 商品宣传图
  sellingUnit: '', // 售卖单位
  goodsCategoryId: '', // 所属分类的id
  goodsPrice: '', // 商品售价
  goodsSalesAmt: undefined, // 商品划线价格
  inventory: '', // 商品库存
  specification: '', // 商品规格
  goodsType: 2, // 商品类型。先传2 是餐饮，以后估计拆多个接口
  taxRate: '', // 税率显示百分数,给后台传小数
  goodsIntroduce: '', // 商品简介
  packageCode: undefined,
  id: undefined,
});
const formRef = ref<FormInstance>();
const goodsCategoryList = reactive<Array<gooosStateObj>>([]);
const loading = ref(false);

const rules = reactive({
  goodsTitle: [
    { required: true, message: '商品名称不可为空', trigger: ['blur', 'change'] },
  ],
  goodsImg: [
    { required: true, message: '商品图片不可为空', trigger: ['change'] },
  ],
  publicityImgList: [
    { required: true, message: '商品宣传图不可为空', trigger: ['change'] },
  ],
  sellingUnit: [
    { required: true, message: '售卖单位不可为空', trigger: ['blur', 'change'] },
  ],
  goodsCategoryId: [
    { required: true, message: '所属分类不可为空', trigger: ['blur', 'change'] },
  ],
  goodsPrice: [
    { required: true, message: '商品售价不可为空', trigger: ['change'] },
  ],
  inventory: [
    { required: true, message: '商品库存不可为空', trigger: ['blur', 'change'] },
  ],
});
const tempImg = ref('');
const pageParams = reactive({
  pageNum: 1,
  pageSize: 20,
});

// ==========================================>结束处 description:变量

// ------------------------------------------>起始处 description:函数
/**
 * @description:表单提交
 * @date: 2023-07-28 15:16:23
 * @params:formEl
 */
async function submitForm(formEl: FormInstance | undefined) {
  if (!formEl) return;
  await formEl.validate((valid, fields) => {
    if (valid) {
      loading.value = true;
      const param: any = { ...formDatas };
      const shopInfo: any = JSON.parse(localStorage.getItem('shopInfo') || '');
      param.serviceId = shopInfo.serviceAreaId;
      param.serviceName = shopInfo.serviceAreaName;
      param.shopId = shopInfo.id;
      param.shopName = shopInfo.shopName;
      if (!isArray(param.publicityImgList)) {
        param.publicityImgList = param.publicityImgList?.split(',');
      }
      param.taxRate = (param.taxRate / 100).toFixed(2);
      if (props.operation === 1) {
        updateRepastGoods(param).then((res) => {
          if (res.data.errno === 0) {
            ElMessage.success('修改成功');
            handleCancelEmit('saveOver');
          }
        }).finally(() => {
          loading.value = false;
        });
      } else {
        createGoods(param).then((res) => {
          if (res.data.errno === 0) {
            ElMessage.success('保存成功');
            handleCancelEmit('saveOver');
          }
        }).finally(() => {
          loading.value = false;
        });
      }
    } else {
      console.log('error submit!', fields);
    }
  });
}

/**
 * @description: 关闭弹窗
 * @date: 2023-07-28 17:49:15
 * @params:
 */
function handleCancel() {
  handleCancelEmit('saveOver');
}

/**
 * @description: 获取品类
 * @date: 2023-07-29 10:46:17
 * @params:
 */
function getClassify() {
  const param = {
    ...pageParams,
    goodsType: 2,
  };
  getAllCategories(param).then((res) => {
    if (res.data.errno === 0) {
      goodsCategoryList.push(...res.data.data);
    }
  });
}

/**
 * @description: 获取详细信息
 * @date: 2023-07-29 15:29:38
 * @params:
 */
function getInfo() {
  loading.value = true;
  getInfoById({
    id: props.goodsId,
  }).then((res) => {
    if (res.data.errno === 0) {
      Object.assign(formDatas, res.data.data);
    }
  }).finally(() => {
    loading.value = false;
  });
}

// ==========================================>结束处 description:函数

onMounted(() => {
  getClassify();
  if (props.operation === 0) {
    // 创建
  } else {
    // 修改
    getInfo();
  }
});
</script>

<style scoped lang="scss">
.operation-catering {
  .ml-20 {
    margin-left: -20px;
  }

  .w300 {
    width: 300px;
  }

  .w400 {
    width: 400px;
  }

  :deep(.el-input__inner) {
    text-align: left;
  }
}

.pos-abs {
  position: absolute;
}

.pos-rlt {
  position: relative;
}

//水平居中
.center-horizontally {
  display: flex;
  align-items: center;
}

//垂直居中
.centre-horizontal {
  display: flex;
  flex-direction: column;
  align-items: center;
}

//水平垂直居中
.center-all {
  display: flex;
  align-items: center;
  justify-content: center;
}

//底部对齐
.bottom-align {
  display: flex;
  align-items: baseline;
}
</style>

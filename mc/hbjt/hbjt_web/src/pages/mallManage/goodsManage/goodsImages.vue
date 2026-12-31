<template>

  <div class="lz-pane">

    <div class="goods-images">

      <el-card style="flex: 1">
        <el-radio-group v-model="radio" @change="changeType">
          <el-radio :label="0">根据商品ID</el-radio>
          <el-radio :label="1">根据商品编码</el-radio>
          <el-radio :label="2">根据商品名称</el-radio>
        </el-radio-group>

        <el-form
          status-icon
          :model="listQuery">
          <el-form-item>
            <el-input v-if="radio==0" style="width: 80%;margin-right: 20px" v-clearEmoij v-model="listQuery.sList" placeholder="请输入商品ID，支持多个，用,隔开"
                      onkeyup="value=value.replace(/[^\d,]/g,'')"
                      clearable/>
            <el-input v-else-if="radio==1" style="width: 80%;margin-right: 20px" v-clearEmoij v-model="listQuery.goodsCode" placeholder="请输入商品编码，支持多个，用,隔开"
                      onkeyup="value=value.replace(/[^\d,]/g,'')"
                      clearable/>
            <el-input v-else style="width: 80%;margin-right: 20px" v-clearEmoij v-model="listQuery.goodsTitle" placeholder="请输入商品名称" clearable/>
            <el-button type="primary" @click="search">查询</el-button>
          </el-form-item>
        </el-form>
        <el-table v-loading="listLoading" :data="goodsList" element-loading-text="正在查询中。。。" border fit
                  @selection-change="handleSelectionChange">
          <el-table-column align="center" type="selection" width="50"/>

          <el-table-column align="center" label="商品ID" prop="goodsSkuId"/>
          <el-table-column align="center" label="商品名称" prop="goodsTitle"/>
          <el-table-column align="center" label="商品编码" prop="goodsCode"/>
          <el-table-column align="center" label="商品图片" prop="goodsImg">
            <template v-slot="scope">
              <el-image :src="scope.row.goodsImg" style="width: 50px; height: 50px" alt="" fit="cover">
                <template #error>
                  <div style="line-height: 50px">--</div>
                </template>
              </el-image>
            </template>
          </el-table-column>
          <el-table-column align="center" label="商品售价" prop="goodsPrice"/>
          <el-table-column align="center" label="品牌名称" prop="goodsBrand"/>
        </el-table>

        <pagination
          v-show="total > 0"
          :total="total"
          v-model:current-page="listQuery.pageNo"
          v-model:page-size="listQuery.pageSize"
          @pagination="getList"/>

      </el-card>

      <el-card style="flex: 1;margin-left: 10px">
        <el-form
          :label-width="150"
        >
          <el-form-item label="商品主图：" prop="goodsImg">
            <pic-select
              :pic-type="1"
              v-model="picDatas.goodsImg"
              :picType="2"
              picFormatTip="请上传jpg/png/jpeg格式文件，建议尺寸750*750，比例为1：1，大小不超过1MB"/>
          </el-form-item>
          <el-form-item label="商品宣传图：" prop="publicityImgList">
            <div>
              <pic-list-select
                v-model="picDatas.publicityImgList"
                :isShowTip="false"
                :proportionW="1"
                :proportionH="1"
              />
              <div style="font-size: 12px;">请上传jpg/png/jpeg格式文件，建议尺寸750*750，比例为1：1，大小不超过1MB</div>
            </div>
          </el-form-item>
          <el-form-item label="商品图片简介：" prop="pictureIntroductionList">
            <div>
              <pic-list-select
                v-model="picDatas.pictureIntroductionList"
                :isShowTip="false"
                :proportionW="0"
                :proportionH="0"
                :limit="10"
              />
              <div style="font-size: 12px;">请上传jpg/png/jpeg格式文件，建议尺寸宽750，高度不限，大小不超过1MB</div>
            </div>
          </el-form-item>
        </el-form>

      </el-card>


    </div>

    <div class="btn-div">
      <el-button type="primary" v-debounce @click="setImage">确定</el-button>
      <el-button @click="cancel">取消</el-button>
    </div>

  </div>


</template>

<script lang="ts" setup>

import { getSupermarketList, setGoodsImgBatch } from '@/api/zbGoodsManage';
import { reactive, ref } from 'vue';
import { closeCurTab } from '@/components/tagNav';

const listQuery = reactive<any>({
  sList: '',
  skuIdList: [],
  goodsCode: '',
  goodsTitle: '',
  pageNo: 1, //分页页码
  pageSize: 20 //分页条数
});

const picDatas = reactive<any>({
  goodsIdList: '',
  goodsImg: '',
  publicityImgList: '',
  pictureIntroductionList: ''
});

const total = ref(0);

const radio = ref(0);

const goodsList = reactive<any[]>([]);
const listLoading = ref(false);

const goodsIdList = ref<any>([]);

const handleSelectionChange = (val: any) => {
  goodsIdList.value = [];
  val.map((item: any) => {
    goodsIdList.value.push(item.id);
    return goodsIdList;
  });
};

const changeType = (value: any) => {
  if (value == 0) {
    listQuery.goodsCode = '';
    listQuery.goodsTitle = '';
  } else if (value == 1) {
    listQuery.sList = '';
    listQuery.skuIdList = [];
    listQuery.goodsTitle = '';
  } else {
    listQuery.sList = '';
    listQuery.skuIdList = [];
    listQuery.goodsCode = '';
  }
};

const getList = () => {
  listLoading.value = true;
  listQuery.skuIdList = listQuery.sList ? listQuery.sList?.split(',') : [];
  const param = {
    ...listQuery,
  };
  getSupermarketList(param)
    .then((res) => {
      if (res.data.errno === 0) {
        goodsList.length = 0;
        goodsList.push(...res.data.data.records);
      }
      total.value = res.data.data.total;
    })
    .catch(() => {
      goodsList.length = 0;
      total.value = 0;
    })
    .finally(() => {
      listLoading.value = false;
    });
};
const setImage = () => {
  if (goodsIdList.value.length === 0) {
    ElMessage.error({
      message: '请选择商品',
    });
    return;
  }

  if (!picDatas.publicityImgList && !picDatas.goodsImg && !picDatas.pictureIntroductionList) {
    ElMessage.error({
      message: '请上传图片',
    });
    return;
  }
  let imgList0 = picDatas.publicityImgList ? picDatas.publicityImgList?.split(',') : [];

  let img0 = imgList0.map((item: string, index: number) => ({
    imgUrl: item,
    imgSort: index + 1,
  }));

  let imgList1 = picDatas.pictureIntroductionList ? picDatas.pictureIntroductionList?.split(',') : [];

  let img1 = imgList1.map((item: string, index: number) => ({
    imgUrl: item,
    imgSort: index + 1,
  }));

  const param = {
    goodsIdList: goodsIdList.value,
    goodsImg: picDatas.goodsImg,
    publicityImgList: img0,
    pictureIntroductionList: img1
  };

  setGoodsImgBatch(param)
    .then((res) => {
      if (res.data.errno === 0) {
        ElMessage.success({
          message: '操作成功',
        });
        getList();
      }
    })
    .catch(() => {
    })
    .finally(() => {
    });
};
import { useRouter } from 'vue-router';

const router = useRouter();
const cancel = () => {
  closeCurTab()
    .finally(() => {
      router.push({
        path: '/mallManage/zbGoodsManage'
      });
    });
};

const search = () => {
  getList();
};

onMounted(() => {
  getList();
});
</script>

<style lang="scss" scoped>

.goods-images {
  display: flex;
}

.btn-div {
  margin-top: 20px;
  justify-content: center;
  display: flex;
}
</style>

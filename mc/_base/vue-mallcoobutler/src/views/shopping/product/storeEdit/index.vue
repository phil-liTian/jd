<template>
  <div class="wrap">
    <van-cell-group inset>
      <van-card style="background: #fff;" :title="detailData.name" :thumb="detailData.img">
      </van-card>
    </van-cell-group>
    <van-cell-group inset title="商品信息">
      <van-cell-group v-for="(item, index) in stores" :key="index">
        <template #title v-if="item.propertyValueNamesOneStyle === 'display'">{{ item.propertyValueNamesOne
          }}</template>
        <van-cell :title="item.propertyValueNamesTwo">
          <template #value>
            <van-space :gutter="[20, 20]" style="width:300px">
              <div>当前库存：{{ item.StoreCount }}</div>
              <div>已销售量：{{ item.SaleCount }}</div>
            </van-space>
          </template>
        </van-cell>
        <van-row style="margin-bottom: 12px;padding: 0 ;" justify="center">
          <van-radio-group v-model="item.addCount" shape="square" direction="horizontal">
            <van-radio name="1" style="margin-bottom:12px ;">增加:<van-stepper theme="round" button-size="22"
                v-model="item.addNumber" min="1" />
            </van-radio>
            <van-radio name="2">减少:<van-stepper theme="round" button-size="22" v-model="item.reduceNumber" min="1"
                :max="item.StoreCount" />
            </van-radio>
          </van-radio-group>
        </van-row>
      </van-cell-group>
    </van-cell-group>
    <van-action-bar>
      <van-action-bar-button @click="handlebtmBtn" type="primary" text="确定调整" />
    </van-action-bar>
  </div>

</template>
<script lang="ts" setup>
const route = useRoute()
const detailData = ref<any>({})
const stores = ref<any>([])
onMounted(() => {
  getProductDetail()
})
const getProductDetail = async () => {
  const res: any = await shoppingGetProductOneDomainAPI({ mallID: useUserStore().mid, id: route.query.id })
  if (res?.Code === 1 && res?.Data) {
    const result = res.Data
    let url = ''
    url = result.Photos.find((item: any) => item.IsDefault)?.Url
    url = isNullOrEmpty(url) ? '' : formatImgUrl(url, 160, 160, 0, 100)
    let allSaleCount = 0
    let productSpecs = result.ProductSpecs
    let propertyNamesArray = []
    productSpecs.forEach((item: any) => {
      allSaleCount += item.SaleCount
      item.addNumber = 0
      item.reduceNumber = 0
      let propertyNames = item.PropertyNames
      propertyNamesArray = propertyNames.split(',')
      let propertyValueNames = item.PropertyValueNames
      let propertyValueNamesArray = propertyValueNames.split(',')
      if (propertyNamesArray.length > 1) {
        item.propertyValueNamesOne = propertyValueNamesArray[0]
        item.propertyValueNamesTwo = propertyValueNamesArray[1]
        item.propertyValueNamesTwoStyle = 'display'
      } else {
        item.propertyValueNamesOne = propertyValueNamesArray[0]
        item.propertyValueNamesTwo = ''
        item.propertyValueNamesTwoStyle = 'none'
      }
    })
    if (propertyNamesArray.length > 1) {
      restructureStore(productSpecs)
    } else {
      stores.value = productSpecs
    }
    detailData.value = { name: result.Product.Name, img: url }
  }
}
const restructureStore = (arr: any) => {

  if (arr?.length) {
    let value = arr[0].propertyValueNamesOne
    const array = arr.filter((item: any) => item.propertyValueNamesOne === value)
    const newArr = arr.filter((item: any) => item.propertyValueNamesOne !== value)
    array[0].rowspan = array.length
    array[0].propertyValueNamesOneStyle = 'display'
    for (let i in array) {
      if (i != 0) {
        array[i].propertyValueNamesOneStyle = 'none'
      }
      stores.value.push(array[i])
    }
    restructureStore(newArr)
  }
}
const handlebtmBtn = async () => {

}
</script>
<style lang="scss">
.wrap {
  padding-bottom: 50px;
}
</style>

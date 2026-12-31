<template>
  <el-select
    :value="selectedShop"
    @change="emitChange($event)"
    filterable
    :remote="selected.Remote"
    :remote-method="searchShops"
    clearable
    :multiple="!singel"
    placeholder="请选择"
    style="min-width:300px;"
    @blur="blur"
  >
    <el-option v-for="item in options" :key="item.value" :label="item.Name" :value="item.ID + '_' + item.Name + '_' + item.Code"></el-option>
  </el-select>
</template>

<script>
import { searchshoplist } from '@/api/bi'
export default {
  name: 'selectShop',
  model: {
    prop: 'selected',
    event: 'change',
  },
  props: {
    selected: {},
    singel: Boolean,
  },
  data() {
    return {
      options: [],
      value: '',
      selectedShop: '',
      loading: false,
      defaultData: [],
    }
  },
  mounted() {
    if (this.selected.Num === undefined) {
      this.selected.Num = 0
    }
    if (this.singel) {
      this.selectedShop = ''
    } else {
      this.selectedShop = []
    }
    this.loadShops()
    //console.log(this.options)
  },
  methods: {
    async searchShops(query) {
      if (query !== '') {
        this.loading = true
        let res = await searchshoplist({
          MallID: this.selected.MallID,
          Keyword: query,
          FloorName: this.selected.FloorName,
          Num: this.selected.Num,
          Loading: false,
          FirstCategory: this.selected.FirstCategory,
          SecondCategory: this.selected.SecondCategory,
          ThirdCategory: this.selected.ThirdCategory,
        })
        this.loading = false
        this.options = res.d
      } else {
        this.options = this.selected.Shops
      }
    },
    async loadShops() {
      // if (this.singel) {
      //   this.selectedShop = ''
      // } else {
      //   this.selectedShop = []
      // }
      if (this.selected.AutoLoad || this.selected.FloorName || this.selected.ThirdCategory) {
        // 搜索
        let _tc = []
        if (this.singel) {
          _tc.push(this.selected.ThirdCategory)
        } else {
          _tc = this.selected.ThirdCategory
        }
        let res = await searchshoplist({
          MallID: this.selected.MallID,
          Keyword: '',
          FloorName: this.selected.FloorName,
          Num: this.selected.Num,
          Loading: false,
          FirstCategory: this.selected.FirstCategory,
          SecondCategory: this.selected.SecondCategory,
          ThirdCategory: _tc,
        })
        // let _options = [];
        // res.d.forEach(o=>{
        //   _options.push()
        // })
        this.options = res.d
        this.defaultData = res.d
      } else {
        this.options = this.selected.Shops
      }
    },
    emitChange(e) {
      //console.log(e)
      var selects = []
      if (!this.singel) {
        e.forEach(value => {
          //console.log(value)
          var _temp = value.split('_')
          var _select = { ID: 0, Name: '' }
          if (_temp.length > 0) {
            _select.ID = Number(_temp[0])
            _select.Name = _temp[1]
            _select.Code = _temp[2]
            selects.push(_select)
          }
        })
      } else {
        var _temp = e.split('_')
        var _select = { ID: 0, Name: '' }
        if (_temp.length > 0) {
          _select.ID = Number(_temp[0])
          _select.Name = _temp[1]
          _select.Code = _temp[2]
          selects.push(_select)
        }
      }
      if (selects[0]) {
        this.$emit(
          'change',
          Object.assign({}, this.selected, { SelShops: selects, ShopID: selects[0].ID, ShopName: selects[0].Name, ShopCode: selects[0].Code })
        )
      } else {
        this.$emit('change', Object.assign({}, this.selected, { SelShops: selects, ShopID: 0, ShopName: '', ShopCode: '' }))
      }
      //console.log(e)
      this.selectedShop = e
      // if (this.singel) {
      // } else {
      //   this.selectedShop.push(e)
      // }
    },
    blur(event) {
      setTimeout(() => {
        if (this.options == undefined || this.options.length === 0) {
          this.defaultData.forEach(o => {
            this.options.push(o)
          })
        }
      }, 500)
      //this.$nextTick(() => {})
    },
  },
  watch: {
    selected: {
      handler: function(val, olVal) {
        //console.log('shopwatch', val)
        if (
          val.MallID != olVal.MallID ||
          val.FloorName != olVal.FloorName ||
          val.SecondCategory != olVal.SecondCategory ||
          val.ThirdCategory != olVal.ThirdCategory
        ) {
          if (this.singel) {
            this.selectedShop = ''
          } else {
            this.selectedShop = []
          }
          this.options = []
        }
        //if (val.MallID != olVal.MallID || val.FloorName != olVal.FloorName) {
        this.loadShops()
        //}
      },
      deep: true,
    },
  },
}
</script>

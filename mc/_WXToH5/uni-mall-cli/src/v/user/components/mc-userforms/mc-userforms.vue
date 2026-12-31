<template>
  <!--成为会员-->
  <view class="" :style="keybordPaddingBottom">
    <!-- 开卡字段页step-2 -->
    <view class="r_step-item">
      <view class="r_content">
        <view class="inforbox">
          <block v-for="(item, index) in bindCardFieldsList" :key="index">
            <!--Type=1表示input-->
            <block v-if="item.Type == 1">
              <view :class="'enterbar ' + (item.IsMust ? 'required' : '')">
                <view class="type">{{ item.Desc }}</view>
                <input
                  :id="item.Name"
                  type="text"
                  :class="'sm-input font16 ' + (!!item.Value && !item.IsModify ? 'r_place-holder' : '')"
                  :placeholder="item.PlaceHolder || item.Desc"
                  placeholder-class="r_place-holder"
                  :data-val="arrText[item.Name]"
                  @input="bindText"
                  @focus="inputFocus"
                  :value="item.Value"
                  :disabled="!!item.Value && !item.IsModify"
                  :enableNative="false"
                />
              </view>
            </block>
            <!--Type=2表示 Area多行文本输入框 -->
            <block v-if="item.Type == 2">
              <view :class="'r_title r_title--white ' + (item.IsMust ? 'required' : '')">{{ item.Desc }}</view>
              <view class="enterbar" v-if="!item.Hidden">
                <textarea
                  :maxlength="item.MaxLength"
                  :id="item.Name"
                  class="r_textarea"
                  :placeholder="item.PlaceHolder || item.Desc"
                  placeholder-class="r_place-holder"
                  @input="bindText"
                  @focus="inputFocus"
                  @blur="textareaTap(index)"
                  :disabled="!!item.Value && !item.IsModify"
                  :value="item.Value"
                  :enableNative="false"
                ></textarea>
              </view>
              <view v-else :class="'enterbar ' + (arrText[item.Name] ? '' : 'r_place-holder')">
                <view class="r_textarea" @click="textareaCopyTap(index)">{{ arrText[item.Name] ? arrText[item.Name] : item.PlaceHolder }}</view>
              </view>
            </block>
            <!--Type=4表示 Radiobutton单选钮-->
            <block v-if="item.Type == 4">
              <view :class="'r_title r_title--white ' + (item.IsMust ? 'required' : '')">{{ item.Desc }}</view>
              <view class="pick-group--check clearfix" @click="pickerinput" v-for="(itemName4, index2) in arrRadioBtn.range[item.Name]" :key="index2">
                <view
                  :class="'pick-item dis_flex ' + (arrRadioBtn.selectVal[item.Name] == itemName4.ID ? 'cur' : '')"
                  :data-boxname="item.Name"
                  :data-id="itemName4.ID"
                  @click="bindRadioBtnTap"
                  :data-isdisable="!!item.Value && !item.IsModify"
                >
                  <view class="pick-circle"></view>
                  <view class="pick-name box_flex">{{ itemName4.Name }}</view>
                </view>
              </view>
            </block>
            <!--Type=5表示多选框-->
            <block v-if="item.Type == 5">
              <view :class="'r_title r_title--white ' + (item.IsMust ? 'required' : '')">{{ item.Desc }}</view>
              <view class="pick-group--bar clearfix" :id="item.Name" @click="pickerinput">
                <view
                  v-for="(itemName5, index2) in multiSelector.range[item.Name]"
                  :key="index2"
                  :class="'pick-item ' + (itemName5.Status == '1' ? 'cur' : '')"
                  :data-type="item.Type"
                  @click="bindMultiSelectorTap"
                  :data-isdisable="!!item.Value && !item.IsModify"
                  :data-boxname="item.Name"
                  :data-id="itemName5.ID"
                  :data-val="multiSelector.selectVal[item.Name]"
                >
                  {{ itemName5.Name }}
                </view>
              </view>
            </block>
            <!--Type=6表示日期-->
            <block v-if="item.Type == 6">
              <view :class="'enterbar ' + (item.IsMust ? 'required' : '')" @click="pickerinput(item, index)">
                <view class="type">{{ item.Desc }}</view>
                <view :data-name="item.Name" :data-isdisable="!!item.Value && !item.IsModify" :class="'sm-input ' + ((!!item.Value && !item.IsModify) || !arrDate[item.Name] ? 'r_place-holder' : '')" ref="datapicker">{{
                  arrDate[item.Name] ? arrDate[item.Name] : item.PlaceHolder || item.Desc
                }}</view>
                <mc-picker
                  :visible.sync="item.isShowPicker"
                  startYear="1930"
                  mode="date"
                  :value="arrDate[item.Name] ? arrDate[item.Name] : date"
                  fields="day"
                  @confirm="bindDateChange($event, item)"
                  :disabled-after="false"
                  @cancle="pickerCancle(index)"
                >
                </mc-picker>
              </view>
            </block>
            <!--Type=7表示下拉框 arrSelector.range[item.Name][arrSelector.selectVal[item.Name]]["Name"] -->
            <block v-if="item.Type == 7">
              <view :class="'enterbar ' + (item.IsMust ? 'required' : '')" @click="pickerinput(item, index)">
                <view class="type">{{ item.Desc }}</view>
                <view
                  :data-name="item.Name"
                  :data-isdisable="!!item.Value && !item.IsModify"
                  :class="'sm-input ' + ((item.IsModify || !item.Value) && !!arrSelector.selectVal && (!!arrSelector.selectVal[item.Name] || arrSelector.selectVal[item.Name] == 0) ? '' : 'r_place-holder')"
                  ref="datapicker"
                  >{{ !!arrSelector.selectVal && (!!arrSelector.selectVal[item.Name] || arrSelector.selectVal[item.Name] == 0) ? arrSelector.range[item.Name][arrSelector.selectVal[item.Name]].Name : item.PlaceHolder || item.Desc }}</view
                >
                <mc-picker
                  :visible.sync="item.isShowPicker"
                  class="selector_single"
                  mode="selector"
                  :default-props="defaultProps"
                  :options="arrSelector.range[item.Name]"
                  :disabled="!!item.Value && !item.IsModify"
                  :value="!!arrSelector.selectVal && (!!arrSelector.selectVal[item.Name] || arrSelector.selectVal[item.Name] == 0) ? arrSelector.range[item.Name][arrSelector.selectVal[item.Name]].Name : ''"
                  default-type="Name"
                  :data-name="item.Name"
                  @confirm="changeSelectorRange($event, item)"
                >
                </mc-picker>
              </view>
            </block>
            <!--Type=9表示数字格式-->
            <block v-if="item.Type == 9">
              <view :class="'enterbar ' + (item.IsMust ? 'required' : '')">
                <view class="type">{{ item.Desc }}</view>
                <input
                  type="number"
                  :id="item.Name"
                  class="sm-input font16"
                  :data-val="arrText[item.Name]"
                  :placeholder="item.PlaceHolder || item.Desc"
                  placeholder-class="r_place-holder"
                  @input="bindText"
                  @focus="inputFocus"
                  :disabled="!!item.Value && !item.IsModify"
                  :value="item.Value"
                  :enableNative="false"
                />
              </view>
            </block>
            <!--Type=10表示多图片上传-->
            <block v-if="item.Type == 10">
              <view :class="'enterbar ' + (item.IsMust ? 'required' : '')" @click="pickerinput">
                <view class="type">{{ item.Desc }}</view>
                <view class="r_imgbar">
                  <mc-uploadImg :id="'uploadImgComponet' + item.Name" :data-name="item.Name" imgCount="1" :initImgs="item.initImgs" @uploadevent="uploadStatus($event, item.Name)"></mc-uploadImg>
                </view>
                <view v-if="!!item.Value && !item.IsModify" style="position: absolute; top: 0; left: 0; bottom: 0; right: 0; z-index: 2"></view>
              </view>
            </block>
            <!--Type=12表示省市区-->
            <block v-if="item.Type == 12">
              <view :class="'enterbar ' + (item.IsMust ? 'required' : '')" @click="pickerinput(item, index)">
                <view class="type">{{ item.Desc }}</view>
                <view
                  @click="getSelecedData"
                  :data-name="item.Name"
                  :data-isdisable="!item.noRegionData && !item.IsModify"
                  :class="'sm-input ' + ((item.IsModify || !item.Value) && areaPicker.address ? '' : 'r_place-holder')"
                  ref="provincialAreas"
                  >{{ areaPicker.address ? areaPicker.address : item.PlaceHolder }}</view
                >
                <mc-area-picker
                  @cancelAreaPicker="canceltap"
                  :isHidden="!showAreaPicker"
                  :loadData="loadAreaData"
                  :defaultValue="areaPicker.codes"
                  @confirmAreaPicker="cfmbtap"
                  @areaWrong="areaCodesWrong"
                  :ref="'provincialAreas' + index"
                  @touchmove.stop.prevent="preventTouchMove"
                ></mc-area-picker>
              </view>
            </block>
            <!--13 输入停车牌 -->
            <block v-if="item.Type == 13">
              <view :class="'enterbar ' + (item.IsMust ? 'required' : '')">
                <view class="type" style="padding-bottom: 10rpx">{{ item.Desc }}</view>
                <mc-platekeyboard
                  :ref="'platekeyBoard' + index"
                  :scrollTop="scrollTop"
                  :disabled="!!item.Value && !item.IsModify"
                  :plate="!!arrPlateNo[item.Name] ? arrPlateNo[item.Name] : ''"
                  @load="handleParkKeyboardLoad($event, index)"
                  @show="handleParkKeyboardShow"
                  @hide="handleParkKeyboardHide"
                  @input="tapEventFun($event, item.Name)"
                ></mc-platekeyboard>
              </view>
            </block>
            <!--14 多选Checkbox   -->
            <block v-if="item.Type == 14">
              <view :class="'r_title r_title--white ' + (item.IsMust ? 'required' : '')">{{ item.Desc }}</view>
              <view class="pick-group--check clearfix" @click="pickerinput">
                <block v-for="(itemName14, index2) in arrCheckBox.range[item.Name]" :key="index2">
                  <view class="dis_flex pick-item" :data-boxname="item.Name" :data-id="itemName14.ID" @click="bindCheckboxTap" :data-isdisable="!!item.Value && !item.IsModify">
                    <view class="uiconfont uicon-solidcheck" v-if="itemName14.Status == '1'"></view>
                    <view class="pick-circle" v-else></view>
                    <view class="pick-name box_flex">{{ itemName14.Name }}</view>
                  </view>
                </block>
              </view>
            </block>
            <!--Type=15表示多级联动-->
            <block v-if="item.Type == 15">
              <view :class="'enterbar ' + (item.IsMust ? 'required' : '')" @click="pickerinput">
                <view class="type">{{ item.Desc }}</view>
                <view
                  @click="bindMultiDropdownRange"
                  :data-name="item.Name"
                  :data-isdisable="!!item.Value && !item.IsModify"
                  :data-id="'multi_' + item.Name"
                  :class="'sm-input ' + ((item.IsModify || !item.Value) && !!arrMultiDropdown.selectVal[item.Name] && arrMultiDropdown.selectVal[item.Name].address ? '' : 'r_place-holder')"
                  id="multiDropdown"
                  >{{ arrMultiDropdown.selectVal[item.Name] && arrMultiDropdown.selectVal[item.Name].address ? arrMultiDropdown.selectVal[item.Name].address : item.PlaceHolder || item.Desc }}</view
                >
                <mc-multi-dropdown :ref="'multi_' + item.Name" @multiDropdownPicker="confirmMultiDropdownPicker($event, item.Name)" :multiDropdownData="arrMultiDropdown.range[item.Name]"></mc-multi-dropdown>
              </view>
            </block>
            <!--16 证件选择以及证件号填写 -->
            <block v-if="item.Type == 16">
              <view :class="'enterbar ' + (item.IsMust ? 'required' : '')">
                <view class="type">{{ item.Desc }}</view>
                <view class="clickview" @click="pickerinput(item, index)"></view>
                <view @click="pickerinput(item, index)">
                  <view
                    :data-name="item.Name"
                    :data-isdisable="!!item.Value && !item.IsModify && item.Value.length > 2"
                    :class="'sm-input ' + (!(!!item.Value && !item.IsModify && item.Value.length > 2) && !!arrSelector.selectVal && (!!arrSelector.selectVal[item.Name] || arrSelector.selectVal[item.Name] == 0) ? '' : 'r_place-holder')"
                    ref="datapicker"
                    >{{ !!arrSelector.selectVal && (!!arrSelector.selectVal[item.Name] || arrSelector.selectVal[item.Name] == 0) ? arrSelector.range[item.Name][arrSelector.selectVal[item.Name]].Name : item.PlaceHolder1 || item.Desc }}</view
                  >
                </view>
                <mc-picker
                  :visible.sync="item.isShowPicker"
                  class="selector_single"
                  mode="selector"
                  :default-props="defaultProps"
                  :options="arrSelector.range[item.Name]"
                  :disabled="!!item.Value && item.Value.length > 2 && !item.IsModify"
                  :value="!!arrSelector.selectVal && (!!arrSelector.selectVal[item.Name] || arrSelector.selectVal[item.Name] == 0) ? arrSelector.range[item.Name][arrSelector.selectVal[item.Name]].Name : ''"
                  default-type="Name"
                  @confirm="changeSelectorRange($event, item)"
                >
                </mc-picker>
                <input
                  :id="item.Name"
                  type="text"
                  :class="'sm-input font16  ' + (!!item.Value && item.Value.length > 2 && !item.IsModify ? 'r_place-holder' : '')"
                  :placeholder="item.PlaceHolder || item.Desc"
                  placeholder-class="r_place-holder"
                  :data-val="arrText[item.Name]"
                  @input="bindText"
                  @focus="inputFocus"
                  :value="item.Value != null && item.Value.length > 2 ? arrText[item.Name] : ''"
                  :disabled="!!item.Value && item.Value.length > 2 && !item.IsModify"
                  :enableNative="false"
                />
              </view>
            </block>
          </block>
        </view>
      </view>
    </view>
  </view>
</template>
<script>
  export default {
    data() {
      return {
        bindCardFieldsList: [],
        defaultPlateNo: '',
        date: '1985-01-01',
        arrSelector: {
          range: {},
          selectVal: {},
        },
        arrSelectorIndex: 0,
        arrText: {},
        arrDate: {},
        multiSelector: {
          range: {},
          selectVal: {},
        },
        arrRadioBtn: {
          range: {},
          selectVal: {},
        },
        arrCheckBox: {
          range: {},
          selectVal: {},
        },
        arrRegion: {
          range: {},
          selectVal: {},
          customItem: '全部',
        },
        arrPlateNo: {},
        arrPhoto: {
          Photo: {},
        },
        arrMultiDropdown: {
          range: {},
          selectVal: {},
          selectFinal: {},
        },
        settings: '',
        areaPicker: {
          address: '',
          codes: '',
        },
        defaultProvince: '',
        showAreaPicker: false, //省市区选择控件
        loadAreaData: false, //读取省市区数据
        addressTemp: '',
        defaultProps: { label: 'Name', value: 'Name' },
        pick7visible: true,
        keybordPaddingBottom: '',
      }
    },
    components: {},
    props: {
      openCardList: {
        type: Array,
        default: () => [],
      },
      scrollTop: {
        type: [String, Number],
        default: 0,
      },
    },
    watch: {
      openCardList: {
        handler: function (newVal) {
          if (!!newVal && this.bindCardFieldsList.length < 1) {
            this.bindCardFieldsList = newVal
            this.handelOpenCardList(newVal)
          }
        },
        immediate: true,
      },
    },
    methods: {
      // 以数字和字母开头
      startsWithLetterOrNumber(str) {
        const regex = /^[A-Z0-9]/
        return regex.test(str)
      },
      handleParkKeyboardLoad(e, index) {
        this.hideParkKeyboard(index)
      },
      handleParkKeyboardShow(e) {
        this.keybordPaddingBottom = `padding-bottom:${e.bottom}px;`
        this.$nextTick(() => {
          this.$emit('plateKeyboardShow', { scrollTop: e.scrollTop })
          uni.hideKeyboard()
        })
      },
      handleParkKeyboardHide(e) {
        this.keybordPaddingBottom = ''
      },
      hideParkKeyboard(keyboardIndex = '') {
        this.bindCardFieldsList.forEach((item, index) => {
          const platekeyBoardid = 'platekeyBoard' + index
          if (item.Type == 13 && !!this.$refs[platekeyBoardid]) {
            if (keyboardIndex !== index) {
              this.$refs[platekeyBoardid][0].handleFinish()
            }
          }
        })
      },
      handelOpenCardList(newVal) {
        const openCardList = newVal
        const radioBtnList = []
        const selectorList = []
        const multiSelectorList = []
        const checkBoxList = []
        const dateList = []
        const multiDropdownList = []
        for (const i in openCardList) {
          const item = openCardList[i]
          switch (item.Type) {
            case 1:
              this.arrText[item.Name] = item.Value
              break
            case 2:
              // let Hidden = item.name + 'Hidden'
              item.Hidden = true
              this.arrText[item.Name] = item.Value
              break
            //单选框RadioBtn
            case 4:
              {
                const activeValue = this.$common.isNullOrEmpty(item.Value) ? (item.IsDefaultValue ? (this.$common.isNullOrEmpty(item.DefaultValue) ? '' : item.DefaultValue) : '') : item.Value
                this.arrRadioBtn.selectVal[item.Name] = activeValue
                radioBtnList.push(JSON.parse('{"' + item.Name + '":' + JSON.stringify(item.OptionsRelationsCModel) + '}'))
              }

              break
            //日期控件
            case 6:
              dateList.push(JSON.parse('{"' + item.Name + '":""}'))
              break
            //下拉框
            case 7:
              selectorList.push(JSON.parse('{"' + item.Name + '":' + JSON.stringify(item.OptionsRelationsCModel) + '}'))
              break
            //多选框
            case 5:
              multiSelectorList.push(JSON.parse('{"' + item.Name + '":' + JSON.stringify(item.OptionsRelationsCModel) + '}'))
              break
            //省市区选择
            case 12:
              //判断是否有省市区数据之前的数据返回的null或者空 现在返回同样的格式只是省市区的ID为0
              item.noRegionData = this.handleAddressDataIsNull(item.Value)
              break
            //多选类 checkbox
            case 13:
              //动态给某个对象的key赋值
              this.arrPlateNo[item.Name] = item.Value
              this.defaultPlateNo = item.Value
              break
            case 14:
              checkBoxList.push(JSON.parse('{"' + item.Name + '":' + JSON.stringify(item.OptionsRelationsCModel) + '}'))
              break
            //多级联动下拉框

            case 15:
              multiDropdownList.push(JSON.parse('{"' + item.Name + '":' + JSON.stringify(item.OptionsRelationsCModel) + '}'))
              break

            case 16:
              item.PlaceHolder1 = `请选择证件类型${item.IsMust ? '(必填)' : ''}`
              selectorList.push(JSON.parse('{"' + item.Name + '":' + JSON.stringify(item.OptionsRelationsCModel) + '}'))
              break
          }
        } //日期 start
        const dateObj = {}
        for (const item of dateList) {
          for (const i in item) {
            dateObj[i] = item[i]
          }
        } //日期 end
        //下拉框 start
        const selectorObj = {}
        for (const item of selectorList) {
          for (const i in item) {
            selectorObj[i] = item[i]
          }
        } //下拉框 end
        //多选框 start
        const multiSelector = {}
        for (const item of multiSelectorList) {
          for (const i in item) {
            multiSelector[i] = item[i]
          }
        } //多选框 end
        //单选类Radio button start
        const radioBtnObj = {}
        for (const item of radioBtnList) {
          for (const i in item) {
            radioBtnObj[i] = item[i]
          }
        } //单选类Radio button end
        //多选类 checkbox start
        const checkboxObj = {}
        for (const item of checkBoxList) {
          for (const i in item) {
            checkboxObj[i] = item[i]
          }
        } //多选类 checkbox end
        //多级联动下拉框 start
        const multiDropdownObj = {}
        for (const item of multiDropdownList) {
          for (const i in item) {
            multiDropdownObj[i] = JSON.parse(item[i][0].Name)
          }
        }
        this.arrDate = dateObj
        this.arrSelector.range = selectorObj
        this.multiSelector.range = multiSelector
        this.arrRadioBtn.range = radioBtnObj
        this.arrCheckBox.range = checkboxObj
        this.arrMultiDropdown.range = multiDropdownObj
        for (const i in openCardList) {
          const item = openCardList[i]
          switch (item.Type) {
            case 3:
            case 9:
              if (!this.$common.isNullOrEmpty(item.Value)) {
                this.arrText[item.Name] = item.Value
              }
              break
            case 4:
              break
            case 5:
              {
                const activeValue5 = this.$common.isNullOrEmpty(item.Value) ? (item.IsDefaultValue ? (this.$common.isNullOrEmpty(item.DefaultValue) ? '' : item.DefaultValue) : '') : item.Value

                if (!this.$common.isNullOrEmpty(activeValue5)) {
                  const idlistmore = activeValue5.split(',')
                  for (const j in idlistmore) {
                    this.bindMultiSelectorTap(
                      {
                        currentTarget: {
                          dataset: {
                            boxname: item.Name,
                            id: idlistmore[j],
                          },
                        },
                      },
                      false
                    )
                  }
                }
              }

              break
            case 6:
              {
                const activeValue6 = this.$common.isNullOrEmpty(item.Value) ? (item.IsDefaultValue ? (this.$common.isNullOrEmpty(item.DefaultValue) ? '' : item.DefaultValue) : '') : item.Value

                if (!this.$common.isNullOrEmpty(activeValue6)) {
                  this.bindDateChange({ value: activeValue6 }, item)
                }
              }

              break
            case 7:
              {
                const activeValue7 = this.$common.isNullOrEmpty(item.Value) ? (item.IsDefaultValue ? (this.$common.isNullOrEmpty(item.DefaultValue) ? '' : item.DefaultValue) : '') : item.Value

                if (!this.$common.isNullOrEmpty(activeValue7)) {
                  let value = ''
                  for (let j = 0; j < item.OptionsRelationsCModel.length; j++) {
                    const itemarr = item.OptionsRelationsCModel[j]
                    if (itemarr.ID == activeValue7) {
                      value = itemarr.Name
                    }
                  }
                  //crm3返回的value 有值但是无效
                  if (!this.$common.isNullOrEmpty(value)) {
                    this.changeSelectorRange({ result: this.$common.isNullOrEmpty(value) ? activeValue7 : value }, item)
                  }
                }
              }

              break

            case 10:
              if (!this.$common.isNullOrEmpty(item.Value)) {
                const idlistmore = item.Value.split(',')
                const imgUrl = this.$common.formatImgUrl(idlistmore[0], 160, 160, 1, 100, '_raw')
                item.initImgs = [
                  {
                    path: imgUrl,
                    filePath: idlistmore[0].replace('sp_mall/', ''),
                  },
                ]
                this.arrPhoto.Photo[item.Name] = item.Value
              }

              break
            //省市区选择

            case 12:
              {
                const activeValue12 = item.noRegionData ? (item.IsDefaultValue ? (this.handleAddressDataIsNull(item.DefaultValue) ? '' : item.DefaultValue) : '') : item.Value
                if (!this.$common.isNullOrEmpty(activeValue12) && activeValue12.length > 5) {
                  const dataare = JSON.parse(String(activeValue12))
                  if (dataare?.ProvinceID > 0 && dataare?.CityID > 0) {
                    const districts = dataare.Districts ? dataare.Districts : ''
                    this.addressTemp = dataare.Province + ' ' + dataare.City + ' ' + districts
                    const districtsID = dataare.DistrictsID ? dataare.DistrictsID : ''
                    this.$set(this.areaPicker, 'codes', dataare.ProvinceID + ' ' + dataare.CityID + ' ' + districtsID)
                    this.$set(this.areaPicker, 'selected', [
                      {
                        code: dataare.ProvinceID,
                        name: dataare.Province,
                      },
                      {
                        code: dataare.CityID,
                        name: dataare.City,
                      },
                      {
                        code: dataare.DistrictsID,
                        name: dataare.Districts,
                      },
                    ])
                  }
                }
                this.loadAreaData = true
              }

              break
            case 14:
              {
                const activeValue14 = this.$common.isNullOrEmpty(item.Value) ? (item.IsDefaultValue ? (this.$common.isNullOrEmpty(item.DefaultValue) ? '' : item.DefaultValue) : '') : item.Value
                if (!this.$common.isNullOrEmpty(activeValue14)) {
                  const idlistmore = activeValue14.split(',')
                  for (const j in idlistmore) {
                    this.bindCheckboxTap({
                      currentTarget: {
                        dataset: {
                          boxname: item.Name,
                          id: idlistmore[j],
                        },
                      },
                    })
                  }
                }
              }

              break

            case 15:
              {
                const activeValue15 = this.$common.isNullOrEmpty(item.Value) ? (item.IsDefaultValue ? (this.$common.isNullOrEmpty(item.DefaultValue) ? '' : item.DefaultValue) : '') : item.Value

                if (!this.$common.isNullOrEmpty(activeValue15) && activeValue15.length > 5) {
                  try {
                    const dataare = JSON.parse(String(activeValue15))
                    const diss = this.$common.isNullOrEmpty(dataare.Districts) ? '' : dataare.Districts
                    const address = dataare.Province + ' ' + dataare.City + ' ' + diss
                    const dissID = this.$common.isNullOrEmpty(dataare.Districts) ? '' : dataare.DistrictsID
                    const codes = dataare.ProvinceID + ' ' + dataare.CityID + ' ' + dissID
                    const disid = dataare.Districts
                    let selected = []
                    if (this.$common.isNullOrEmpty(disid)) {
                      selected = [
                        {
                          code: dataare.ProvinceID,
                          name: dataare.Province,
                        },
                        {
                          code: dataare.CityID,
                          name: dataare.City,
                        },
                      ]
                    } else {
                      selected = [
                        {
                          code: dataare.ProvinceID,
                          name: dataare.Province,
                        },
                        {
                          code: dataare.CityID,
                          name: dataare.City,
                        },
                        {
                          code: dataare.DistrictsID,
                          name: diss,
                        },
                      ]
                    }
                    this.confirmMultiDropdownPicker(
                      {
                        detail: {
                          address: address,
                          codes: codes,
                          selected: selected,
                        },
                      },
                      item.Name
                    )
                  } catch (e) {
                    // console.log('eeeeee')
                  }
                }
              }
              break
            case 16:
              if (!this.$common.isNullOrEmpty(item.Value) && item.Value.length >= 2) {
                let value = ''
                const valAll = item.Value.split(',')
                if (valAll.length > 1) {
                  const selectVal = valAll[0]
                  const findItem = item.OptionsRelationsCModel.find((itemarr) => {
                    return itemarr.ID === selectVal
                  })
                  if (!this.$common.isNullOrEmpty(findItem)) {
                    value = findItem?.Name
                    this.arrText[item.Name] = valAll[1]
                    this.changeSelectorRange({ result: this.$common.isNullOrEmpty(value) ? '-1' : value }, item)
                  }
                }
              }

              break
          }
        }
        this.bindCardFieldsList = openCardList
      },
      textareaCopyTap(index) {
        this.$forceUpdate()
        this.$set(this.bindCardFieldsList[index], 'Hidden', false)
      },

      textareaTap(index) {
        this.$forceUpdate()
        this.$set(this.bindCardFieldsList[index], 'Hidden', true)
      },
      // 判断返回的地址是否为有效地址之前返回的都是‘{’,现在返回的是 整个对象但是对应id为0
      handleAddressDataIsNull(item) {
        let noRegionData = true
        if (!this.$common.isNullOrEmpty(item) && item?.length > 5) {
          let dataitem = JSON.parse(String(item))
          if (dataitem.ProvinceID > 0 && dataitem.CityID > 0) {
            noRegionData = false
          }
        }
        return noRegionData
      },

      //绑定多级下拉框的选项值
      bindMultiDropdownRange: function (e) {
        const ismodify = e.currentTarget.dataset.isdisable

        if (ismodify) {
          return
        }
        const id = e.currentTarget.dataset.id
        this.$refs[id][0].showMultiDropDown()
      },
      //多级下拉框选中值
      confirmMultiDropdownPicker: function (e, name) {
        if (!e) {
          return false
        }
        this.$set(this.arrMultiDropdown.selectVal, name, {
          address: e.detail.address,
          selected: e.detail.selected,
          codes: e.detail.codes,
        })
      },
      //绑定下拉框的选项值
      bindSelectorRange: function (e) {
        this.arrSelectorIndex = 1
      },
      //多选类
      bindMultiSelectorTap: function (e, isClick = true) {
        const ismodify = e.currentTarget.dataset.isdisable
        if (ismodify) {
          return
        }
        const target = e.currentTarget.dataset.boxname
        const dataList = this.multiSelector.range[target]
        let idList = this.multiSelector.selectVal[target] || [] // let idList = [];
        const resArr = []
        for (const item of dataList) {
          if (item.ID == e.currentTarget.dataset.id) {
            if (item.Status == 0) {
              item.Status = 1
              idList.push(item.ID)
              idList = [...new Set(idList)]
            } else {
              item.Status = 0
              if (idList.indexOf(item.ID) >= 0) {
                idList.splice(idList.indexOf(item.ID), 1)
              }
            }
          }
          resArr.push(item)
        }
        this.multiSelector.range[target] = resArr
        this.multiSelector.selectVal[target] = idList
        if (isClick) {
          this.hideParkKeyboard() //隐藏车牌键盘
        }
      },
      pickerinput: function (itemdata, index) {
        uni.hideKeyboard()
        if (
          (itemdata.Type === 16 && ((!itemdata.IsModify && (!itemdata?.Value || itemdata?.Value?.length < 3)) || itemdata.IsModify)) ||
          ((this.$common.isNullOrEmpty(itemdata.Value) || itemdata.IsModify) && (itemdata.Type === 7 || itemdata.Type === 6))
        ) {
          this.$set(this.bindCardFieldsList[index], 'isShowPicker', true)
        }
        this.hideParkKeyboard() //隐藏车牌键盘
      },
      //修改下拉框选值
      changeSelectorRange: function (e, item) {
        const value = item.OptionsRelationsCModel.findIndex((item1) => {
          return item1.Name === e.result
        })
        this.arrSelector.selectVal[item.Name] = value > -1 ? value : ''
      },
      //获取输入框焦点
      inputFocus: function (e) {
        this.hideParkKeyboard() //隐藏车牌键盘
      },
      //单行文本
      bindText: function (e) {
        this.hideParkKeyboard() //隐藏车牌键盘
        const tarName = e.currentTarget.id
        this.arrText[tarName] = e.detail.value
      },
      //日期控件
      bindDateChange: function (e, item) {
        this.arrDate[item.Name] = e?.value
      },
      //picker 取消
      pickerCancle(index) {
        this.cardFieldsList[index].isShowPicker = false
      },
      //车牌号
      tapEventFun: function (e, name) {
        uni.hideKeyboard()
        this.arrPlateNo[name] = e.plateNo
      },
      //单选类 radio button
      bindRadioBtnTap: function (e) {
        uni.hideKeyboard()
        const target = e.currentTarget.dataset.boxname
        const ismodify = e.currentTarget.dataset.isdisable
        if (ismodify) {
          return
        }
        const dataList = this.arrRadioBtn.range[target]
        const resArr = []
        let idList = ''
        dataList.forEach((item, index) => {
          if (item.ID == e.currentTarget.dataset.id) {
            if (item.Status == 0) {
              item.Status = 1
              idList = item.ID
            } else {
              item.Status = 0
              idList = ''
            }
          } else {
            item.Status = 0
          }
          resArr.push(item)
        })
        this.arrRadioBtn.selectVal[target] = idList
        this.arrRadioBtn.range[target] = resArr
        this.$forceUpdate()
      },
      //多选类 checkbox
      bindCheckboxTap: function (e) {
        const target = e.currentTarget.dataset.boxname
        const ismodify = e.currentTarget.dataset.isdisable
        if (ismodify) {
          return
        }
        const dataList = this.arrCheckBox.range[target]
        let idList = []
        for (const item of dataList) {
          if (item.Status == 1) {
            idList.push(item.ID)
          }
        }
        const resArr = []
        for (const item of dataList) {
          if (item.ID == e.currentTarget.dataset.id) {
            if (item.Status == 0) {
              item.Status = 1
              idList.push(item.ID)
              idList = [...new Set(idList)]
            } else {
              item.Status = 0
              if (idList.indexOf(item.ID) >= 0) {
                idList.splice(idList.indexOf(item.ID), 1)
              }
            }
          }
          resArr.push(item)
        }
        this.arrCheckBox.selectVal[target] = idList
        this.arrCheckBox.range[target] = resArr
      },

      //上传图片和删除图片时判断提交按钮状态，以及留言状态
      uploadStatus: function (e, name) {
        if (e.detail.hasOwnProperty('folderFilePaths')) {
          const value = e.detail.folderFilePaths.length ? e.detail.folderFilePaths.join(',') : ''
          this.arrPhoto.Photo[name] = value
        }
      },

      /**
       * 点击地址选择框的确定按钮
       */
      cfmbtap: function (e) {
        this.areaPicker.address = e?.detail?.address
        this.areaPicker.selected = e?.detail?.selected
        this.areaPicker.codes = e?.detail?.codes
        this.showAreaPicker = false
      },
      /**
       * 点击地址选择框的取消按钮
       */
      canceltap: function () {
        this.showAreaPicker = false
      },
      /**
       * 历史省市区数据存在问题
       */
      areaCodesWrong: function (e) {
        const isAreaWrong = e?.detail?.isAreaWrong
        if (isAreaWrong) {
          this.$set(this.areaPicker, 'address', '')
          this.$set(this.areaPicker, 'codes', '')
          this.$set(this.areaPicker, 'selected', '')
        } else {
          if (this.addressTemp) {
            this.$set(this.areaPicker, 'address', this.addressTemp)
          }
        }
      },
      /**
       * 点击选择地区
       */
      getSelecedData: function (e) {
        const ismodify = e.currentTarget.dataset.isdisable // wx.hideKeyboard();
        if (ismodify) {
          return
        }
        this.showAreaPicker = true
      },
      submit() {
        const cardFieldsList = this.bindCardFieldsList
        const arrText = this.arrText
        const arrDate = this.arrDate
        const arrSelector = this.arrSelector
        const arrSelectorVal = this.arrSelector.selectVal
        const arrPhoto = this.arrPhoto
        const arrPlateNo = this.arrPlateNo
        const arrRadioBtn = this.arrRadioBtn.selectVal
        const arrMultiSelector = this.multiSelector.selectVal
        const arrCheckbox = this.arrCheckBox.selectVal
        let settings = '{'
        for (const item of cardFieldsList) {
          let val = ''
          if (item.IsMust) {
            switch (item.Type) {
              case 1:
              case 2:
              case 3: //数字
              case 9:
                val = arrText[item.Name]
                if (!val) {
                  this.disabled = false
                  this.$common.showToast('请输入' + item.Desc)
                  return false
                }
                break
              //单选类 radiobutton
              case 4:
                val = arrRadioBtn[item.Name]
                if (this.$common.isNullOrEmpty(val)) {
                  this.disabled = false
                  this.$common.showToast('请选择' + item.Desc)
                  return false
                }
                break
              //日期
              case 6:
                val = arrDate[item.Name]
                if (!val) {
                  this.disabled = false
                  this.$common.showToast('请选择' + item.Desc)
                  return false
                }
                break
              //单选类 Dropdownbox下拉框
              case 7:
                {
                  const arrSel = arrSelector.range[item.Name]
                  for (const i in arrSel) {
                    if (i == arrSelectorVal[item.Name]) {
                      val = arrSel[i].ID
                    }
                  }
                  if (!val) {
                    this.disabled = false
                    this.$common.showToast('请选择' + item.Desc)
                    return false
                  }
                }
                break
              //图片
              case 10:
                val = arrPhoto.Photo[item.Name]
                if (!val) {
                  this.disabled = false
                  this.$common.showToast('请选择' + item.Desc)
                  return false
                }
                break
              //省市区
              case 12:
                {
                  const arrRegionArea = this.areaPicker.selected
                  if (!arrRegionArea) {
                    this.disabled = false
                    this.$common.showToast('请选择' + item.Desc)
                    return false
                  }
                  let strArea = '{'
                  for (const i in arrRegionArea) {
                    if (i == 0) {
                      strArea += '"ProvinceID":' + arrRegionArea[i].code + ','
                    } else if (i == 1) {
                      strArea += '"CityID":' + arrRegionArea[i].code + ','
                    } else if (i == 2) {
                      strArea += '"DistrictsID":' + arrRegionArea[i].code + ','
                    }
                  }
                  for (const i in arrRegionArea) {
                    if (i == 0) {
                      strArea += '"Province":"' + arrRegionArea[i].name + '",'
                    } else if (i == 1) {
                      strArea += '"City":"' + arrRegionArea[i].name + '",'
                    } else if (i == 2) {
                      strArea += '"Districts":"' + arrRegionArea[i].name + '",'
                    }
                  }
                  strArea = strArea.substring(0, strArea.lastIndexOf(','))
                  strArea += '}'
                  this.arrRegion.selectVal[item.Name] = strArea
                  val = strArea
                }
                break
              //车牌号

              case 13:
                val = arrPlateNo[item.Name]
                if (this.$common.isNullOrEmpty(val) || (!this.startsWithLetterOrNumber(val) && val?.length < 7)) {
                  this.disabled = false
                  this.$common.showToast('请输入' + item.Desc)
                  return false
                }
                break
              case 5:
                val = arrMultiSelector[item.Name]
                if (this.$common.isNullOrEmpty(val)) {
                  this.disabled = false
                  this.$common.showToast('请选择' + item.Desc)
                  return false
                }
                break
              case 14:
                val = arrCheckbox[item.Name]
                if (this.$common.isNullOrEmpty(val)) {
                  this.disabled = false
                  this.$common.showToast('请选择' + item.Desc)
                  return false
                }
                break
              //多级联动下拉框
              case 15:
                {
                  const multiDropdownList = this.arrMultiDropdown.selectVal
                  if (multiDropdownList && multiDropdownList.hasOwnProperty(item.Name)) {
                    for (const key in multiDropdownList) {
                      if (key == item.Name) {
                        const arrRegionArea = multiDropdownList[key].selected
                        if (!arrRegionArea) {
                          this.disabled = false
                          this.$common.showToast('请选择' + item.Desc)
                          return false
                        }
                        let strArea = '{'
                        for (const i in arrRegionArea) {
                          if (i == 0) {
                            strArea += '"ProvinceID":"' + arrRegionArea[i].code + '",'
                          } else if (i == 1) {
                            strArea += '"CityID":"' + arrRegionArea[i].code + '",'
                          } else if (i == 2) {
                            strArea += '"DistrictsID":"' + arrRegionArea[i].code + '",'
                          }
                        }
                        for (const i in arrRegionArea) {
                          if (i == 0) {
                            strArea += '"Province":"' + arrRegionArea[i].name + '",'
                          } else if (i == 1) {
                            strArea += '"City":"' + arrRegionArea[i].name + '",'
                          } else if (i == 2) {
                            strArea += '"Districts":"' + arrRegionArea[i].name + '",'
                          }
                        }
                        strArea = strArea.substring(0, strArea.lastIndexOf(','))
                        strArea += '}'
                        this.arrMultiDropdown.selectFinal[item.Name] = strArea
                        val = strArea
                      }
                    }
                  } else {
                    this.disabled = false
                    this.$common.showToast('请选择' + item.Desc)
                    return false
                  }
                }
                break
              case 16:
                {
                  const arrSel16 = arrSelector.range[item.Name] // var selectIDName = '';
                  for (const i in arrSel16) {
                    if (i == arrSelectorVal[item.Name]) {
                      val = arrSel16[i].ID // selectIDName = arrSel[i].Name
                    }
                  }
                  if (this.$common.isNullOrEmpty(val)) {
                    this.disabled = false
                    this.$common.showToast('请选择证件类型')
                    return false
                  }
                  const val1 = arrText[item.Name]
                  if (this.$common.isNullOrEmpty(val1)) {
                    this.disabled = false
                    this.$common.showToast('请输入证件号')
                    return false
                  }
                  val = val + ',' + val1
                }

                break
            }
          } else {
            switch (item.Type) {
              case 1:
              case 2:
              case 3: //数字
              case 9:
                val = arrText[item.Name] || ''
                break
              //单选类 radiobutton
              case 4:
                val = arrRadioBtn[item.Name] || ''
                break
              //日期
              case 6:
                val = arrDate[item.Name] || ''
                break
              //单选类 Dropdownbox下拉框
              case 7:
                {
                  const arrSel = arrSelector.range[item.Name]
                  for (const i in arrSel) {
                    if (i == arrSelectorVal[item.Name]) {
                      val = arrSel[i].ID
                    }
                  }
                }
                break
              //图片
              case 10:
                val = arrPhoto.Photo[item.Name] || ''
                break
              //省市区
              case 12:
                {
                  const arrRegionArea = this.areaPicker.selected
                  let strArea = '{'
                  for (const i in arrRegionArea) {
                    if (i == 0) {
                      strArea += '"ProvinceID":' + arrRegionArea[i].code + ',"Province":"' + arrRegionArea[i].name + '",'
                    } else if (i == 1) {
                      strArea += '"CityID":' + arrRegionArea[i].code + ',"City":"' + arrRegionArea[i].name + '",'
                    } else if (i == 2) {
                      strArea += '"DistrictsID":' + arrRegionArea[i].code + ',"Districts":"' + arrRegionArea[i].name + '",'
                    }
                  }
                  strArea = strArea.substring(0, strArea.lastIndexOf(','))
                  strArea += '}'
                  this.arrRegion.selectVal[item.Name] = strArea
                  val = strArea
                }
                break
              //车牌号
              case 13:
                val = arrPlateNo[item.Name] || ''
                break
              case 5:
                val = arrMultiSelector[item.Name] || ''
                break
              case 14:
                val = arrCheckbox[item.Name] || ''
                break
              //多级联动下拉框
              case 15:
                {
                  const multiDropdownList = this.arrMultiDropdown.selectVal
                  for (const key in multiDropdownList) {
                    if (key == item.Name) {
                      const arrRegionArea = multiDropdownList[key].selected
                      let strArea = '{'
                      for (const i in arrRegionArea) {
                        if (i == 0) {
                          strArea += '"ProvinceID":"' + arrRegionArea[i].code + '","Province":"' + arrRegionArea[i].name + '",'
                        } else if (i == 1) {
                          strArea += '"CityID":"' + arrRegionArea[i].code + '","City":"' + arrRegionArea[i].name + '",'
                        } else if (i == 2) {
                          strArea += '"DistrictsID":"' + arrRegionArea[i].code + '","Districts":"' + arrRegionArea[i].name + '",'
                        }
                      }
                      strArea = strArea.substring(0, strArea.lastIndexOf(','))
                      strArea += '}'
                      this.arrMultiDropdown.selectFinal[item.Name] = strArea
                      val = strArea
                    }
                  }
                }

                break
              case 16:
                {
                  const arrSelS = arrSelector.range[item.Name]
                  for (const i in arrSelS) {
                    if (i == arrSelectorVal[item.Name]) {
                      val = arrSelS[i].ID //selectIDName = arrSel[i].Name
                    }
                  }
                  let val1 = arrText[item.Name]
                  if (this.$common.isNullOrEmpty(val1)) {
                    val1 = ''
                  }
                  val = val + ',' + val1
                }
                break
            }
          }
          switch (item.Type) {
            case 1:
            case 2:
            case 3:
            case 9:
              val = arrText[item.Name] || ''
              if (!val && this.$common.isSpecialChars(val)) {
                this.disabled = false
                this.$common.showToast('不能输入含有特殊字符的' + item.Desc)
                return false
              }

              break
          }
          if (!(item.MaxLength == 0 && item.MinLength == 0)) {
            if (!this.$common.isNullOrEmpty(val)) {
              val += ''
              //新增省市区不做长度判断
              if (item.Type == 10 || item.Type == 4 || item.Type == 5 || item.Type == 7 || item.Type == 12 || item.Type == 14 || item.Type == 15) {
                // console.log('')
              } else if (val.length >= item.MinLength && val.length <= item.MaxLength) {
                // console.log('')
              } else {
                if ((item.Type === 13 && !this.startsWithLetterOrNumber(val)) || item.Type !== 13) {
                  this.disabled = false
                  this.$common.showToast(item.Desc + '的指定长度为' + item.MinLength + '至' + item.MaxLength)
                  return false
                }
              }
            }
          }

          switch (item.OpenMallCardField) {
            //如果是邮箱，判断邮箱的正确性
            case 9:
              if (val && !this.$common.isEmail(val)) {
                this.disabled = false
                this.$common.showToast('您的电子邮件格式不正确')
                return false
              }

              break
            //判断 身份证 的正确性

            case 3:
              if (!this.$common.isNullOrEmpty(val)) {
                if (this.$common.isCardNo(val)) {
                  // console.log('')
                } else {
                  if (val.length == 8 && !this.$common.isCardNoForHK(val)) {
                    this.disabled = false
                    this.$common.showToast('您的身份证格式不正确')
                    return false
                  }

                  if (val.length != 8) {
                    this.disabled = false
                    this.$common.showToast('您的身份证格式不正确')
                    return false
                  }
                }
              }
              break
            case 48:
              if (!this.$common.isNullOrEmpty(val)) {
                let cType
                const cTValue = arrText[item.Name]
                const arrSel = arrSelector.range[item.Name]
                for (const i in arrSel) {
                  if (i == arrSelectorVal[item.Name]) {
                    cType = arrSel[i].ID
                  }
                }
                if (item.IsMust || !this.$common.isNullOrEmpty(cTValue)) {
                  if (cType == '1') {
                    if (this.$common.isCardNo(cTValue)) {
                      // console.log('')
                    } else {
                      if (cTValue.length == 8 && !this.$common.isCardNoForHK(cTValue)) {
                        this.disabled = false
                        this.$common.showToast('您的身份证格式不正确')
                        return false
                      }

                      if (!(cTValue.length == 8 || cTValue.length == 10)) {
                        this.disabled = false
                        this.$common.showToast('您的身份证格式不正确')
                        return false
                      }
                    }
                  } else if (cType == '2' && !this.$common.isOfficerCard(cTValue)) {
                    this.disabled = false
                    this.$common.showToast('您的军官证格式不正确')
                    return false
                  } else if (cType == '3' && !this.$common.isPassPortCard(cTValue)) {
                    this.disabled = false
                    this.$common.showToast('您的护照格式不正确')
                    return false
                  } else if (cType == '4' && !this.$common.isHKMacaoCard(cTValue)) {
                    this.disabled = false
                    this.$common.showToast('您的港澳居民通行证格式不正确')
                    return false
                  } else if (cType == '5' && !this.$common.isTaiwanCard(cTValue)) {
                    this.disabled = false
                    this.$common.showToast('您的台湾居民通行证格式不正确')
                    return false
                  }
                }
              }

              break
            //出生日期
            case 4:
              if (!this.$common.isNullOrEmpty(val)) {
                const valstr = val.replace(/-/g, '/')
                const curstr = this.$common.dateFormat(new Date(), 'yyyy/MM/dd')
                const valtms = new Date(valstr).getTime()
                const curtms = new Date(curstr).getTime()
                if (curtms - valtms < 24 * 60 * 60 * 1000) {
                  this.disabled = false
                  this.$common.showToast(item.Desc + '：请选择至少当前时间的前一天')
                  return false
                }
              }
              break
          } //单选类 radio button
          let each = ''
          switch (item.Type) {
            case 12:
              each = '"' + item.Name + '":\'' + val + "',"
              break
            case 15:
              each = '"' + item.Name + '":\'' + val + "',"
              break

            case 5:
            case 14:
              if (item.Name.indexOf('Remark') == 0) {
                each = '"' + item.Name + '":\'' + val + "',"
              } else {
                each = '"' + item.Name + 'List":\'' + val + "',"
              }
              break
            case 16:
              {
                let cType
                let cTValue = arrText[item.Name]
                const arrSel = arrSelector.range[item.Name]
                for (const i in arrSel) {
                  if (i == arrSelectorVal[item.Name]) {
                    cType = arrSel[i].ID
                  }
                }
                if (!this.$common.isNullOrEmpty(cType)) {
                  each = '"CredentialsType":"' + cType + '",'
                }
                cTValue = this.$common.isNullOrEmpty(cTValue) ? '' : cTValue
                each += '"Credentials":"' + cTValue + '",'
              }
              break
            default:
              each = '"' + item.Name + '":"' + val + '",'
              break
          }
          settings += each
        }
        settings = settings.lastIndexOf(',') > -1 ? settings.substring(0, settings.lastIndexOf(',')) + '}' : '{ }'
        return settings
      },
    },
  }
</script>
<style lang="scss" scoped>
  .uicon-solidcheck {
    margin-right: 26rpx;
    font-size: 40rpx;
    color: $theme-color;
  }

  /* 开卡信息填写 */
  .r_place-holder {
    color: $gray-200;
  }
  .r_title {
    padding: 24rpx $padlr_normal;
    font-size: $h4-font-size;
    color: $gray-300;
    &.required:after {
      content: '*';
      color: #f76a49;
      font-size: $h5-font-size;
      display: inline-block;
      vertical-align: middle;
    }
    &.r_title--white {
      background: $block-bg-white;
    }
  }
  .r_content {
    overflow: hidden;
  }
  .r_content .enterbar {
    padding: 24rpx 32rpx;
    position: relative;
    border: 0;
    background-color: $block-bg-white;
  }
  .r_content .enterbar .type {
    font-size: $h4-font-size;
    color: $gray-300;
    margin-bottom: 4rpx;
  }
  .r_content .enterbar.required .type::after {
    content: '*';
    color: #f76a49;
    font-size: $h5-font-size;
    display: inline-block;
    vertical-align: middle;
  }
  .r_content .enterbar {
    .sm-input {
      position: relative;
      font-size: $h3-font-size;
      border: 0;
      height: 72rpx;
      padding: 0;
      line-height: 72rpx;
      width: 100%;
      &:not(.sm-input--disabled) {
        border-bottom: 2rpx $bg-gray-color solid;
        &.sm-input--picker:after {
          content: '';
          position: absolute;
          right: 15px;
          top: 50%;
          border: 12rpx solid;
          border-color: $bg-gray-color transparent transparent transparent;
          transform: translateY(-50%);
          margin-top: 9rpx;
        }
      }
    }
  }
  .r_content--2 .enterbar {
    position: relative;
    padding: 64rpx 64rpx 0;
    border: 0;
    background-color: $block-bg-white;
  }
  .r_content--2 .enterbar .type {
    font-size: $h4-font-size;
    color: $gray-300;
  }
  .r_content--2 .enterbar .sm-input {
    height: 100rpx;
    padding: 32rpx 0;
    font-size: $h2-font-size;
    border-bottom: 2rpx $bg-gray-color solid;
  }

  /* 业余爱好 */
  .pick-group--bar {
    background-color: $block-bg-white;
    padding: 28rpx 32rpx 4rpx;
  }
  .pick-group--bar .pick-item {
    float: left;
    margin-right: 20rpx;
    margin-bottom: 20rpx;
    padding: 10rpx 22rpx;
    border-radius: 200rpx;
    color: $gray-300;
    font-size: $h5-font-size;
    border: 1rpx solid #eee;
    line-height: 1;
  }
  .pick-group--bar .pick-item.cur {
    background-color: $theme-color;
    color: $white;
    border-color: transparent;
  }

  .pick-group--check {
    background-color: $block-bg-white;
    padding: 14rpx $padlr_normal;
  }
  .pick-group--check .pick-item {
    padding: 20rpx 0;
  }
  .pick-group--check .pick-circle {
    position: relative;
    display: inline-block;
    margin-right: 26rpx;
    width: 40rpx;
    height: 40rpx;
    border: 1rpx solid #ccc;
    border-radius: 50%;
  }
  .pick-group--check .pick-item.cur .pick-circle.Siconv2-check {
    border-color: transparent;
  }
  .pick-group--check .pick-item.cur .pick-circle:not(.Siconv2-check) {
    border: 1rpx solid $theme-color;
  }
  .pick-group--check .pick-item.cur .pick-circle:not(.Siconv2-check):before {
    content: '';
    position: absolute;
    top: 50%;
    left: 50%;
    width: 16rpx;
    height: 16rpx;
    transform: translate(-50%, -50%);
    background-color: $theme-color;
    border-radius: 50%;
  }
  .pick-group--check .pick-item.cur .pick-circle.Siconv2-check::before {
    font-size: $h1-font-size;
    color: $theme-color;
  }
  .pick-group--check .pick-item:not(.cur) .pick-circle.Siconv2-check::before {
    content: '';
  }
  .pick-group--check .pick-name {
    display: inline-block;
    font-size: $h4-font-size;
    color: $gray-500;
    @extend %ellipsis;
  }

  /* 备注信息 */
  .r_textarea {
    font-size: $h3-font-size;
    min-height: 140rpx;
    width: 100%;
    height: 100%;
    word-break: break-all;
    line-height: 1.2 !important;
  }
  .r_imgbar {
    margin-top: 32rpx;
  }

  /* 选择卡列表 */
  .carditems {
    padding: 0 $padlr_normal;
  }
  .carditems .item {
    position: relative;
    margin-top: 32rpx;
    padding: $padlr_normal;
    box-shadow: 0 4rpx 64rpx 0 rgba(0, 0, 0, 0.08);
    border-radius: 16rpx;
    background-color: $block-bg-white;
  }
  .carditems .item.cur {
    box-shadow: none;
    border-radius: 12rpx;
  }
  .carditems .item.cur::after {
    content: '';
    position: absolute;
    top: -4rpx;
    left: -4rpx;
    right: -4rpx;
    bottom: -4rpx;
    background: $btn-bg;
    border-radius: 16rpx;
    z-index: -1;
  }
  .carditems .item .inner {
    position: relative;
    margin: 32rpx 0 16rpx;
  }
  .carditems .item .img {
    width: 432rpx;
    height: 256rpx;
    border-radius: 16rpx;
  }
  .carditems .item .icon {
    display: none;
    position: absolute;
    right: 54rpx;
    top: 50%;
    transform: translate(0, -50%);
  }
  .carditems .item .icon::before {
    font-size: 48rpx;
    color: $theme-color;
  }
  .carditems .item.cur .icon {
    display: block;
  }
  .carditems .item .cardtype {
    font-size: $h2-font-size;
    color: $gray-500;
    @extend %ellipsis;
  }
  .carditems .item .cardno {
    width: 432rpx;
    text-align: center;
    font-size: $h5-font-size;
    color: $gray-400;
  }
</style>

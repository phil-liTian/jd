const {getBlockAndFloor, getListMallCategory} = require('../../../extra/apis/shop/index')
import common from '../../../utils/common'

export default Behavior({
  methods: {
    /**
     * @describe: 楼层
     * @user: holmes
     * @date: 2023/6/9
     * @return:
     */
    getBlockAndFloor () {
      getBlockAndFloor().then(res => {
        if (res.d) {
          var blockList = res.d.BlockList // 街区数据
          var floorList = res.d.FloorList // 楼层数据
          var allBFoorList = res.d.AllBFloorList // 全部楼层数据

          var blockData = []
          var floorData = []
          var hasAll = true

          // 全部街区选项（默认）
          var defaultBlockData = {
            ID: '',
            Name: '全部',
            Description: '',
            FloorList: [],
            selected: this.data.blockID === null,
          }

          // 全部楼层选项（默认）
          var defaultFloorData = {
            ID: '',
            Name: '全部楼层',
            Tag: null,
          }

          if (blockList !== null && blockList.length > 0) {
            // 有街区数据
            // 处理全部楼层数据
            if (allBFoorList !== null && allBFoorList.length > 0) {
              if (hasAll) {
                allBFoorList.unshift(defaultFloorData)
              }
              for (var item of allBFoorList) {
                item.blockID = ''
              }
              floorData.push({data: allBFoorList})
            }

            for (var item of blockList) {
              blockData.push(item)
              if (hasAll) {
                item.FloorList.unshift({ID: '', Name: '全部', Tag: null, blockID: item.ID})
              }
              for (var item2 of item.FloorList) {
                item2.blockID = item.ID
              }

              floorData.push({data: item.FloorList})
            }

            // 处理街区数据
            blockData.forEach((item) => {
              if (this.data.blockID !== null && +item.ID === +this.data.blockID) {
                item.selected = true
              } else {
                item.selected = false
              }
            })

            blockData.unshift(defaultBlockData)

            // 判断左侧算中了哪项，对应显示该项对应的2级楼层
            blockData.forEach(function (item, index) {
              if (item.selected === true) {
                floorData.forEach(function (itemF, indexF) {
                  if (index === indexF) {
                    itemF.hasShow = true
                  } else {
                    itemF.hasShow = false
                  }
                })
              }
            })

            this.setData({
              firColData: blockData,
              secColData: floorData,
            })
          } else if (floorList && floorList.length > 0) {
            // 无街区数据,有楼层数据
            var arr = []
            for (var item of floorList) {
              arr.push(item)
            }
            arr.unshift(defaultFloorData)
            this.setData({
              onlyFloorData: arr,
            })
          } else {
            // 无街区和楼层数据
            blockData.push(defaultBlockData)
            this.setData({
              firColData: blockData,
            })
          }
        }

        this.setData({
          hiddenFloorBox: false,
          hiddenSortBox: true,
          hiddenCateBox: true,
          hiddenMask: false,
          scrollTop: 0,
        })
      })
    },
    selectedBlockMenu (e) {
      var key = e.currentTarget.dataset.key
      var name = e.currentTarget.dataset.name
      var data = []

      this.data.firColData.forEach((item, index) => {
        if (item.ID === key && item.Name === name) {
          item.selected = true
          // 显示对应的2级菜单
          this.data.secColData.forEach(function (itemF, indexF) {
            if (index === indexF) {
              itemF.hasShow = true
            } else {
              itemF.hasShow = false
            }
          })
        } else {
          item.selected = false
        }
      })

      data = this.data.firColData

      this.setData({
        firColData: data,
        secColData: this.data.secColData,
      })
    },
    selectedFloorMenu (e) {
      var key = e.currentTarget.dataset.key
      var name = e.currentTarget.dataset.name
      var blockid = e.currentTarget.dataset.blockid

      var data = []

      this.data.secColData.forEach(function (item) {
        item.data.forEach(function (item2) {
          if (item2.ID === key && item2.Name === name && item2.blockID === blockid) {
            item2.selected = true
          } else {
            item2.selected = false
          }
        })
      })
      this.setData({
        ['dropDownList[1].label']: name,
      })
      data = this.data.secColData
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', key, blockid)
      this.setData({
        ['params.floorID']: key,
        blockID: blockid,
        secColData: data,
        hiddenFloorBox: true,
        hiddenMask: true,
      })
      this.clearDropDown()
      this.resetDataStatus()
    },
    /**
     * @describe: 业态
     * @user: holmes
     * @date: 2023/6/9
     * @return:
     */

    getListMallCategory () {
      getListMallCategory().then(res => {
        if (!res.d) {
          return
        }
        var defCateUrl = 'https://i1.mallcoo.cn/mc/0bf298f5-0e94-4bd3-bc67-4822416a2fe0_60x60_1_0_0.png'
        if (!common.isNullOrEmpty(res.d.Icon)) {
          defCateUrl = common.formatImgUrl(res.d.Icon, 64, 64, 2)
        }
        var result = res.d.List
        for (var i = 0; i < result.length; i++) {
          result[i].imgURL = common.formatImgUrl(result[i].Icon, 64, 64, 2)
        }
        var defaultObj = {
          Code: '',
          Name: '全部业态',
          imgURL: defCateUrl,
        }
        result.unshift(defaultObj)
        for (var j = 0; j < result.length; j++) {
          result[j].selected = false
        }
        this.setData({
          ['dropDownList[0].list']: result,
          scrollTop: 0,
        })
      })
    },
    selectedOnlyFloorMenu: function (e) {
      var key = e.currentTarget.dataset.key
      var name = e.currentTarget.dataset.name

      var data

      this.data.onlyFloorData.forEach(function (item) {
        if (item.ID === key && item.Name === name) {
          item.selected = true
        } else {
          item.selected = false
        }
      })

      this.setData({
        ['dropDownList[1].label']: name,
        scrollTop: 0,
      })

      data = this.data.onlyFloorData
      this.setData({
        ['params.floorID']: key,
        onlyFloorData: data,
        hiddenFloorBox: true,
        hiddenMask: true,
      })
      this.clearDropDown()
      this.resetDataStatus()
    },
    resetDataStatus () {
      this.data.params.pageIndex = 1
      this.getList(true)
    },
  },

})

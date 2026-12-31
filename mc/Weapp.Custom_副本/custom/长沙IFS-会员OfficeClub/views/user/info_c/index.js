const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const { getRect } = require('../../../utils/utils')
const { getLikeList, getCompanyList, applyUserInfo, updateUser, getAddressList, getFloorList } = require('../../../extra/apis/user/info')
const { getRegistorStatus } = require('../../../extra/apis/home/index')
const { getUserAndMallcardSetting, getUserAndMallCard, getMallExtentionConfig } = require('../../../extra/apis/common')
Page(
  master.build({
    data: {
      defaultFloor: '',
      showErrorType: 1,
      showcropper: false,
      avatarImg: false,
      floorList: [{ value: '请先选择公司地址', label: '请先选择公司地址' }],
      approvalComments: '',
      validateError: false,
      showValidateErrorModal: false,
      showSubmitStatusModal: false,
      notEmit: false,
      showEmptyValueModal: false,
      emptyValueMessage: '请填上公司名称',
      showSubmitDialog: false,
      scrollHeight: 0,
      showTitle: '个人信息',
      // 埋点信息
      _st_data: {
        _cp: 'wsk_custom/views/user/info_c',
        _signid: 0,
        _tit: '个人信息',
      },
      companyList: [{ value: '请先选择楼层', label: '请先选择楼层' }],
      userInfo: {
        userGender: '',
        userAvatarShow: 'https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_300x300_0_0_80.jpg',
        userBirthday: '',
        userAddress: [],
        activeLike: [],
        shoppingLike: [],
        companyName: '',
        companyNameIndex: null,
        floorNumber: '',
        companyAddress: '',
        cardImage1: '',
        cardImage2: '',
      },
      genderList: [
        { label: 'M', value: 'M' },
        { label: 'F', value: 'F' },
      ],
      shoppingLikeList: [],
      activeLikeList: [],
      infoDetail: {
        userInfo: [
          {
            label: '姓名',
            key: 'userName',
            errorMessage: '请填写正确的姓名',
          },
          {
            label: '性别',
            key: 'userGender',
            errorMessage: '请选择性别',
          },
          { label: '出生日期', key: 'userBirthday', errorMessage: '请选择出生日期' },
          { label: '原籍所在地', key: 'userAddress', errorMessage: '请选择原籍所在地' },
          { label: '公司地址', key: 'companyAddress', errorMessage: '请填写正确的公司地址' },
          { label: '楼层', key: 'floorNumber', errorMessage: '请填写正确的楼层' },
          { label: '公司名称', key: 'companyName', errorMessage: '请填写正确的公司名称' },
          { label: '门禁卡正面', key: 'cardImage1', noRequire: true },
          { label: '门禁卡背面', key: 'cardImage2', noRequire: true },
        ],
        likeInfo: [
          { label: '购物喜好', key: 'shoppingLike', errorMessage: '请选择购物喜好' },
          { label: '活动喜好', key: 'activeLike', errorMessage: '请选择活动喜好' },
        ],
        addressList: [],
      },
    },
    /**
     * @describe: 重新上传
     * @user: holmes
     * @date: 2021/10/25
     * @params:
     * @return:
     */

    resetAvatar () {
      this.setData({
        ['userInfo.cardImage1']: '',
        ['userInfo.cardImage1Show']: '',
        ['userInfo.cardImage2']: '',
        ['userInfo.cardImage2Show']: '',
      })
    },
    loop () {
      return
    },
    resetForm () {
      this.closeSubmitDialog()
      this.setData({
        validateError: 1,
        notEmit: false,
        // userInfo: {
        //   userGender: '',
        //   userAvatarShow: 'https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_300x300_0_0_80.jpg',
        //   userBirthday: '',
        //   userAddress: [],
        //   activeLike: [],
        //   shoppingLike: [],
        //   companyName: '',
        //   companyIndex: null,
        //   floorNumber: '',
        //   companyAddress: '',
        //   cardImage1: '',
        //   cardImage2: '',
        // },
      })
    },
    closeSubmitDialog () {
      this.setData({
        showSubmitDialog: false,
        showEmptyValueModal: false,
        showSubmitStatusModal: false,
        showValidateErrorModal: false,
      })
    },
    showMoreInfo () {
      this.setData({
        showValidateErrorModal: true,
      })
    },
    inputChange (e) {
      const { name } = e.currentTarget.dataset
      this.setData({
        [`userInfo.${name}`]: e.detail.value,
      })
    },
    floorChange (e) {
      const value = e.detail.value
      const item = this.data.floorList[value]
      this.getCompanyList(item.value, this.data.userInfo.companyAddress)
      this.setData({
        ['userInfo.floorNumber']: item.value === '请先选择公司地址' ? '' : item?.label === '其他' ? '' : item?.label,
        ['userInfo.floorNumberIndex']: item.value === '请先选择公司地址' ? '' : item?.label,
        ['userInfo.companyName']: '',
        ['userInfo.companyNameIndex']: '',
        companyList: [{ value: '请先选择楼层', label: '请先选择楼层' }],
      })
    },
    addressChange (e) {
      const { name } = e.currentTarget.dataset
      const value = this.data.addressList[e.detail.value]?.value
      this.getFloorList(value)
      this.setData({
        [`userInfo.${name}`]: value,
        ['userInfo.floorNumber']: '',
        ['userInfo.floorNumberIndex']: '',
        ['userInfo.companyName']: '',
        ['userInfo.companyNameIndex']: '',
        floorList: [{ value: '请先选择公司地址', label: '请先选择公司地址' }],
        companyList: [{ value: '请先选择楼层', label: '请先选择楼层' }],
      })
    },
    companyChange (e) {
      const value = e.detail.value
      const item = this.data.companyList[value]
      this.setData({
        ['userInfo.companyName']: item.value === '请先选择楼层' ? '' : item?.label === '其他' ? '' : item?.label,
        ['userInfo.companyNameIndex']: item.value === '请先选择楼层' ? '' : item.value,
      })
    },
    dealWidthImage (src) {
      if (src?.indexOf('http') < 0) {
        return (
          getApp().globalData.domain_dynamicImagePath +
          src
            .replace(/\//g, '')
            .replace(/sp_mall/g, 'sp_mall/')
            .replace(/mc/g, 'mc/')
        )
      }
      return src
    },
    /* checkbox 选中 */
    checkboxTapHandler (e) {
      const { name, value } = e.currentTarget.dataset
      this.setData({
        [`userInfo.${name}`]: value,
      })
    },
    checkboxTapMultiHandler (e) {
      const { name, value } = e.currentTarget.dataset
      const list = this.data.userInfo[name]
      const index = list.findIndex(n => n === value)
      if (index !== -1) {
        list.splice(index, 1)
      } else {
        list.push(value)
      }

      this.setData({
        [`userInfo.${name}`]: list,
      })
    },
    /* 上传图片 */
    selectImage (e) {
      const { name } = e.currentTarget.dataset
      wx.chooseImage({
        count: 1,
        sizeType: ['original', 'compressed'],
        sourceType: ['album', 'camera'],
        success: res => {
          const tempFilePath = res.tempFilePaths[0]
          wx.getFileSystemManager().readFile({
            filePath: tempFilePath, // 选择图片返回的相对路径
            encoding: 'base64', // 编码格式
            success: res => {
              let base64 = res.data
              common.uploadBase64(null, 'sp_mall', `data:image/jpg;base64,${base64}`, {
                successCallback: res => {
                  console.log(this.dealWidthImage(`sp_mall/${res.filePath}`))
                  this.setData({
                    [`userInfo.${name}Show`]: common.formatImgUrl(this.dealWidthImage(`sp_mall/${res.filePath}`), 90, 90, 1, 100, '_raw'),
                    [`userInfo.${name}`]: `sp_mall/${res.filePath}`,
                  })
                },
                errorCallback: function (res) {
                  console.log(res)
                },
              })
            },
          })
        },
      })
    },
    scrollHandler () {
      const { scrollHeight } = this.data
      getRect(this, '.userLike-point').then(res => {
        const title = res.top <= scrollHeight + 50 ? '喜好信息' : '个人信息'
        if (title !== this.data.showTitle) {
          this.setData({
            showTitle: title,
          })
        }
      })
    },
    getAddressList () {
      getAddressList().then(res => {
        if (res.d && res.m) {
          this.setData({
            addressList: res.d.map(n => ({
              label: n,
              value: n,
            })),
          })
        }
      })
    },
    getFloorList (value) {
      getFloorList({
        Value: value,
      }).then(res => {
        if (res.d && res.m) {
          const { userInfo } = this.data
          if (userInfo.floorNumber) {
            this.setData({
              'userInfo.floorNumberIndex': !res.d?.includes(userInfo.floorNumber) ? '其他' : userInfo.floorNumber,
            })
          }

          res.d?.push('其他')
          this.setData({
            floorList: res.d?.filter(n => n).map(n => ({ label: n, value: n })) || [{ value: '请先选择公司地址', label: '请先选择公司地址' }],
          })
        }
      })
    },
    onLoad: function () {
      getRect(this, '.content-container').then(res => {
        this.setData({
          scrollHeight: res.top,
        })
      })
      // 获取喜好
      this.getLikeList()
      // 获取地址
      this.getAddressList()
      // 获取之前提交的信息
      this.getRegistorStatus()
      // 获取用户信息
      this.getUserAndMallcardSetting()
      // 获取用户性别
      this.getUserAndMallCard()
      //  获取form的配置项
      this.getUserInfoDetailConfig()
    },
    /**
     * @describe: 获取form的配置项
     * @user: holmes
     * @date: 2021/11/22
     * @params:
     * @return:
     */

    getUserInfoDetailConfig () {
      getMallExtentionConfig({
        ConfigKey: 'IFS_OC_INFO_FORM',
      }).then(res => {
        if (res.m && res.d) {
          this.setData({
            infoDetail: Object.assign(this.data.infoDetail, JSON.parse(res.d?.ConfigValue)),
          })
        }
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', res)
      })
    },
    getUserAndMallCard () {
      getUserAndMallCard().then(res => {
        if (!res.d || !res.m) {
          return
        }
        let userInfo = res.d
        userInfo.cardImage = this.dealWidthImage(userInfo.CardPhoto)
        if (userInfo.Gender) {
          this.setData({
            ['userInfo.userGender']: userInfo.Gender === 1 ? 'F' : 'M',
          })
        }
      })
    },
    getUserAndMallcardSetting () {
      getUserAndMallcardSetting().then(res => {
        if (!res.d || !res.m) {
          return
        }
        let userInfo = res.d
        // userInfo.cardImage = this.dealWidthImage(userInfo.CardPhoto)
        this.setData({
          ['userInfo.userAvatarShow']: this.dealWidthImage(userInfo.Avatar),
          ['userInfo.userAvatar']: userInfo.Avatar,
          // ['userInfo.userName']: userInfo.Name || userInfo.NickName,
        })
      })
    },
    getRegistorStatus () {
      getRegistorStatus({}).then(res => {
        if (res.d && res.m) {
          const {
            userName,
            birthday: userBirthday,
            sex: userGender,
            city: userAddress,
            companyName: companyName,
            companyAddress: companyAddress,
            floor: floorNumber,
            positive: cardImage1,
            verso: cardImage2,
            shoppingInterestList: shoppingLike,
            activeInterestList: activeLike,
            status: validateError,
            approvalComments,
            updateStatus,
          } = res.d

          this.setData(
            {
              // notEmit: validateError !== -1,
              // validateError  0 待审核 1审核通过 -1审核不通过 2 作废
              // updateStatus 0 未更新 1 已更新 2 更新通过 3更新审核不通过
              notEmit: !(updateStatus === 0 || updateStatus === 3 || validateError !== 1),
              showErrorType: 2,
              validateError,
              showValidateErrorModal: validateError === -1,
              approvalComments,
              approvalCommentsList: approvalComments?.split('\n'),
              showSubmitStatusModal: validateError === 0,
              userInfo: {
                ...this.data.userInfo,
                userName,
                userBirthday,
                userAddress: userAddress.split(','),
                userGender: userGender === 1 ? 'M' : 'F',
                companyName,
                companyAddress,
                floorNumber,
                cardImage1,
                cardImage1Show: this.dealWidthImage(cardImage1),
                cardImage2,
                cardImage2Show: this.dealWidthImage(cardImage2),
                shoppingLike: shoppingLike || [],
                activeLike: activeLike || [],
              },
            },
            () => {
              if (companyAddress) {
                this.getFloorList(companyAddress)
              }
              if (floorNumber) {
                this.getCompanyList(floorNumber, companyAddress)
              }
            }
          )
        }
      })
    },
    /**
     * @describe: 获取公司列表
     * @user: holmes
     * @date: 2021/10/15
     * @params:
     * @return:
     */

    getCompanyList (floor, address) {
      getCompanyList({
        Value: {
          Address: address,
          Floor: floor,
        },
      }).then(res => {
        if (res.d && res.m) {
          res.d.push('其他')
          const { userInfo } = this.data
          if (userInfo.companyName) {
            this.setData({
              'userInfo.companyNameIndex': !res.d?.includes(userInfo.companyName) ? '其他' : userInfo.companyName,
            })
          }
          this.setData({
            companyList: res.d
              ?.filter(n => n)
              ?.map(n => ({
                label: n,
                value: n,
              })) || [{ value: '请先选择楼层', label: '请先选择楼层' }],
          })
        }
      })
    },
    /**
     * @describe: 获取爱好列表
     * @user: holmes
     * @date: 2021/10/15
     * @params:
     * @return:
     */

    getLikeList () {
      getLikeList({}).then(res => {
        if (res.d && res.m) {
          const shoppingInterestList = res?.d?.shoppingInterestList
          const activeInterestList = res?.d?.activeInterestList
          this.setData({
            shoppingLikeList:
              Object.keys(shoppingInterestList).map(n => {
                return {
                  label: shoppingInterestList[n],
                  value: +n,
                }
              }) || [],
            activeLikeList:
              Object.keys(activeInterestList).map(n => {
                return {
                  label: activeInterestList[n],
                  value: +n,
                }
              }) || [],
          })
        }
      })
    },
    /**
     * @describe: 提交审核
     * @user: holmes
     * @date: 2021/10/15
     * @params:
     * @return:
     */

    validateValue () {
      const {
        userInfo,
        infoDetail: { userInfo: userInfoDetail, likeInfo },
      } = this.data
      const emptyItem = [...userInfoDetail, ...likeInfo].find(n => {
        const item = userInfo[n.key]
        if (((!item && item !== 0) || (Array.isArray(item) && item.length === 0)) && !n.noRequire) {
          this.setData({
            showEmptyValueModal: true,
            emptyValueMessage: n.errorMessage,
          })
          return true
        }
      })
      if (emptyItem) {
        return
      }
      return true
    },
    submitConfirm () {
      const {
        userAvatar,
        userName: UserName,
        userBirthday: Birthday,
        userGender: Sex,
        userAddress: City,
        companyName: CompanyName,
        companyAddress: CompanyAddress,
        floorNumber: Floor,
        cardImage1: Positive,
        cardImage2: Verso,
        shoppingLike: ShoppingInterestList,
        activeLike: ActiveInterestList,
      } = this.data.userInfo
      applyUserInfo({
        UserName,
        Birthday,
        Sex: Sex === 'M' ? 1 : 0,
        City: City?.join(','),
        CompanyName,
        CompanyAddress,
        Floor,
        Positive,
        Verso,
        ShoppingInterestList,
        ActiveInterestList,
      })
        .then(res => {
          if (res.d && res.m) {
            // 设置头像
            updateUser({
              Avatar: userAvatar,
            }).then(console.log)

            this.setData({
              showSubmitStatusModal: true,
              showSubmitDialog: false,
            })
          }
        })
        .catch(res => {
          if (res.e) {
            const validateError = -1
            const approvalComments = res.e
            this.setData({
              showSubmitDialog: false,
              showErrorType: 1,
              notEmit: false,
              validateError,
              showValidateErrorModal: validateError === -1,
              approvalComments,
              approvalCommentsList: approvalComments?.split('\n'),
            })
          }
        })
    },
    submit () {
      const isPass = this.validateValue()
      // 有空值
      if (!isPass) {
        return
      }
      this.setData({
        showSubmitDialog: true,
      })
    },
    // 修改头像按钮点击事件
    changeAvatar () {
      wx.chooseImage({
        count: 1,
        sizeType: ['original', 'compressed'],
        sourceType: ['album', 'camera'],
        success: res => {
          const tempFilePaths = res.tempFilePaths
          this.setData({
            avatarImg: tempFilePaths,
            showcropper: true,
          })
          this.cropper = this.selectComponent('#image-cropper')
          // 重置图片角度、缩放、位置
          this.cropper.imgReset()
        },
      })
    },

    cropperload () {
      console.log('cropper初始化完成')
    },
    loadimage (e) {
      console.log('图片加载完成', e.detail)
      // wx.hideLoading()
      // 重置图片角度、缩放、位置
      this.cropper.imgReset()
    },
    // 取消
    cancelCropper () {
      this.setData({
        showcropper: false,
      })
    },
    // 提交裁剪图片
    submitCropper () {
      this.cropper.getImg(obj => {
        let imgSrc = obj.url
        this.setData({
          showcropper: false,
        })
        this.setImgData([imgSrc])
      })
    },
    // 设置图片值
    setImgData (arr) {
      wx.showLoading({
        title: '头像上传中',
      })
      var fs = wx.getFileSystemManager(),
        base64Array = []

      arr.forEach(item => {
        let base64 = [`data:image/jpg;base64,${fs.readFileSync(item, 'base64')}`]
        base64Array = base64Array.concat(base64)
      })
      common.uploadBase64('1.jpg', common.img_folder, base64Array[0], {
        successCallback: res => {
          console.log(this.dealWidthImage(`sp_mall/${res.filePath}`))
          this.setData({
            ['userInfo.userAvatarShow']: common.formatImgUrl(this.dealWidthImage(`sp_mall/${res.filePath}`), 90, 90, 1, 100, '_raw'),
            ['userInfo.userAvatar']: `sp_mall/${res.filePath}`,
          })
        },
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {},
  })
)

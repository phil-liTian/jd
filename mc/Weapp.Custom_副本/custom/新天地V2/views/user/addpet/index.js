const app = getApp()
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
let { domain, windowHeight } = app.globalData,
  UID = common.getUid(),
  pageGroupScrollTimer = null;

Page(
  master.build({
    data: {
      showcropper: false,
      isShowImg: false,
      isShowDeleteBtn: true,
      isShowDelConfirm: false,
      isShowReleaseTip: false,
      isShowSubmitSuccess: false,
      isSubmiting: false,
      isIphone11: false,
      arrPicSubmit: {},
      arrPic: {},
      ID: 0,
      //单行文本框的值
      arrText: {},
      //时间控件
      arrDate: {},
      //下拉框的值
      arrSelector: {
        range: {}, //[{ Gender: [{ id: 1, name: '男' }, { id: 2, name: '女' }] }, { Education: [{ id: 1, name: '1111' }, { id: 2, name: '2222' }] }]
        selectVal: {
          // Gender:1,
          // Education:2
        }
      },
      submitID:0,
    },
    onLoad: function (options) {
      let { SID = 0, InfoID = 0 } = options,
        careLength = common.getCookie('carelength');
      careLength = careLength ? careLength : 0

      common.setCookie('carelength', careLength);

      this.setData({
        SID,
        InfoID,
        careLength,
        submitID:SID
      }, () => {
        this.getField();
      })
      wx.getSystemInfo({
        success: (res) => {
          let bool = /iPhone 11|iPhone X/.test(res.model);
          this.setData({
            isIphone11: bool
          })
        },
      })
    },
    //取消删除
    cancelDelete() {
      this.setData({
        isShowDelConfirm: false
      })
    },
    //确认删除
    confirmDelete() {
      let { InfoID: ID, careLength } = this.data,
        data = { MallID: getApp().globalData.mallId, ID };

      common.invokeAPI(domain + "api/custom/xtd/DelAncillaryInfo", data, {
        successCallback: (res) => {
          if (res && res.m == 1) {
            wx.showToast({
              icon: 'none',
              duration: 3000,
              title: "删除成功",
              complete: () => {

                if (careLength == 1) {
                  common.setCookie('carelength', 0)
                  common.goRoutePage(domain + 'a/user/' + getApp().globalData.mallId + '/center', 'redirectTo');
                  return;
                }
                wx.navigateBack();
              }
            });
          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg
          });
        }
      });
      this.setData({
        isShowDelConfirm: false
      })
    },
    //显示删除确认
    showDelConfirm() {
      this.setData({
        isShowDelConfirm: true
      })
    },
    //单行文本
    inputHandle: function (e) {
      let { name } = e.currentTarget.dataset;
      this.setData({
        ['arrText.' + name]: e.detail.value
      })
    },
    //修改下拉框选值
    changeSelectorRange: function (e) {
      let { name } = e.currentTarget.dataset;
      this.setData({
        ['arrSelector.selectVal.' + name]: e.detail.value
      });
    },
     //修改下拉框选值
    changePetTypeSelectorRange: function (e) {
      let { name } = e.currentTarget.dataset;
      let value=this.data.arrSelector.range[name][e.detail.value].ID
      this.setData({
        submitID:value
      }, () => {
        this.getSelectField();
      })
    },
    //日期控件
    bindDateChange: function (e) {
      let { name } = e.currentTarget.dataset;
      this.setData({
        ['arrDate.' + name]: e.detail.value
      })
    },
    getField() {
      let { SID, InfoID, arrSelector,submitID} = this.data,
        selectVal = {},
        arrPic = {},
        arrPicSubmit = {},
        data = { MallID: getApp().globalData.mallId, SID:submitID, InfoID };
      common.invokeAPI(domain + "api/custom/xtd/EditAncillaryInfo", data, {
        successCallback: (res) => {
          if (res && res.m == 1) {
            let { InfoFieldsSettings,Type,PetType} = res.d,
              selectorList = [],
              dateList = [],
              selectorObj = {},
              dateObj = {};
            if (Type == 1) {//表示宠物信息
              //判断有没有图片
              var imgField = {};
              var isHasPetHeadImg = InfoFieldsSettings.some(item => {
                if (item.Name == 'PetHeadImg') {
                  imgField = item
                  return true
                } else {
                  return false
                }
              })
              var index = -1;
              if (isHasPetHeadImg) {
                 index = InfoFieldsSettings.indexOf(imgField)
              }
              InfoFieldsSettings.splice(index+1, 0, {
                Type: 100,
                Name: "SID",
                ShowName: "宠物类型",
                PlaceHolder: "请选择宠物类型",
                IsModify: (InfoID && InfoID > 0) || (!PetType || PetType.length <= 0)?false:true,
                IsMust: true,
                Options: PetType,
                IsDefaultValue: false,
                DefaultValue: null,
                MinLength: 0,
                MaxLength: 0,
                Value: res.d.SID
              });
            }
            InfoFieldsSettings.forEach((item) => {
              switch (item.Type) {
                //普通文本、数字文本
                case 1:
                case 20:
                  this.setData({
                    ['arrText.' + item.Name]: item.Value
                  })
                  break;
                //单选下拉框
                case 5:
                  selectorList.push({
                    [item.Name]: item.Options
                  });
                  item.Options.forEach((single, index) => {
                    if (item.Value == single.ID) {
                      selectVal[item.Name] = index
                    }
                  });
                  break;
                //日期
                case 10:
                  dateList.push({
                    [item.Name]: item.Value
                  });
                  break;
                case 15:
                  arrPic[item.Name] = item.Value ? common.formatImgUrl(item.Value) : '';
                  arrPicSubmit[item.Name] = item.Value;
                  break;
                case 100:
                  selectorList.push({
                    [item.Name]: item.Options
                  });
                  item.Options.forEach((single, index) => {
                    if (item.Value == single.ID) {
                      selectVal[item.Name] = index
                    }
                  });
                  break;
              }
            });

            selectorList.forEach((item) => {
              for (let key in item) {
                selectorObj[key] = item[key]
              }
            });

            dateList.forEach((item) => {
              for (let key in item) {
                dateObj[key] = item[key]
              }
            });

            this.setData({
              selectorList,
              selectorObj,
              dateList,
              dateObj,
              ['arrSelector.range']: selectorObj,
              ['arrSelector.selectVal']: selectVal,
              arrDate: dateObj,
              arrPic,
              arrPicSubmit,
              ...res.d
            })
          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg
          });
        }
      });
    },
    //获取选择表单提交
    getSelectField(){
      let { submitID} = this.data,
      selectVal = {},
      arrPic = {},
      arrPicSubmit = {},
      data = { MallID: getApp().globalData.mallId, SID:submitID};
    common.invokeAPI(domain + "api/custom/xtd/GetAncillaryInfoSetting", data, {
      successCallback: (res) => {
        if (res && res.m == 1) {
          let { InfoFieldsSettings,Type,PetType} = res.d,
            selectorList = [],
            dateList = [],
            selectorObj = {},
            dateObj = {};
          if (Type == 1) {//表示宠物信息
            //判断有没有图片
            var imgField = {};
            var isHasPetHeadImg = InfoFieldsSettings.some(item => {
              if (item.Name == 'PetHeadImg') {
                imgField = item
                return true
              } else {
                return false
              }
            })
            var index = -1;
            if (isHasPetHeadImg) {
               index = InfoFieldsSettings.indexOf(imgField)
            }
            InfoFieldsSettings.splice(index+1, 0, {
              Type: 100,
              Name: "SID",
              ShowName: "宠物类型",
              PlaceHolder: "请选择宠物类型",
              IsModify: (!PetType || PetType.length <= 0)?false:true,
              IsMust: true,
              Options: PetType,
              IsDefaultValue: false,
              DefaultValue: null,
              MinLength: 0,
              MaxLength: 0,
              Value: res.d.SID
            });
          }
          InfoFieldsSettings.forEach((item) => {
            switch (item.Type) {
              //普通文本、数字文本
              case 1:
              case 20:
                this.setData({
                  ['arrText.' + item.Name]: item.Value
                })
                break;
              //单选下拉框
              case 5:
                selectorList.push({
                  [item.Name]: item.Options
                });
                item.Options.forEach((single, index) => {
                  if (item.Value == single.ID) {
                    selectVal[item.Name] = index
                  }
                });
                break;
              //日期
              case 10:
                dateList.push({
                  [item.Name]: item.Value
                });
                break;
              case 15:
                arrPic[item.Name] = item.Value ? common.formatImgUrl(item.Value) : '';
                arrPicSubmit[item.Name] = item.Value;
                break;
              case 100:
                selectorList.push({
                  [item.Name]: item.Options
                });
                item.Options.forEach((single, index) => {
                  if (item.Value == single.ID) {
                    selectVal[item.Name] = index
                  }
                });
                break;
            }
          });

          selectorList.forEach((item) => {
            for (let key in item) {
              selectorObj[key] = item[key]
            }
          });

          dateList.forEach((item) => {
            for (let key in item) {
              dateObj[key] = item[key]
            }
          });

          this.setData({
            selectorList,
            selectorObj,
            dateList,
            dateObj,
            ['arrSelector.range']: selectorObj,
            ['arrSelector.selectVal']: selectVal,
            arrDate: dateObj,
            arrPic,
            arrPicSubmit,
            ...res.d
          })
        }
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg
        });
      }
    });
    },
    //返回修改
    backUpdateHandle() {
      let { ID, InfoID } = this.data;
      InfoID = ID ? ID : 0;
      this.setData({
        InfoID,
        isShowSubmitSuccess: false
      })
    },
    //查看详情
    viewDetailHandle() {
      let { SID, ID, InfoID } = this.data,
        carelength = common.getCookie('carelength');
      if (carelength != 0) {
        wx.navigateBack();
        return;
      };
      common.goRoutePage(domain + 'a/custom/' + getApp().globalData.mallId + '/care?SID=' + SID + '&ID=' + ID, 'redirectTo');
    },
    clolseTip() {
      setTimeout(() => {
        this.setData({
          isShowReleaseTip: false,
          tipText: ''
        })
      }, 1500)
    },
    submitHandle() {
      let { arrText, arrSelector, arrPic, arrDate, arrPicSubmit, SID, InfoID, ID, InfoFieldsSettings, isSubmiting } = this.data,
        { selectVal, submitSelectVal = {}, range } = arrSelector,
        isSubmit = true,
        value = '';

      if (isSubmiting) {
        return;
      }
      for (let item of InfoFieldsSettings) {
        if (item.IsMust) {
          switch (item.Type) {
            case 1:
              value = arrText[item.Name];
              if (!value) {
                this.setData({
                  isShowReleaseTip: true,
                  tipText: item.PlaceHolder
                }, () => {
                  this.clolseTip();
                })
                isSubmit = false;
                return false;
              }
              let minLength = item.MinLength;
              if (value.length < minLength && minLength != 0) {
                this.setData({
                  isShowReleaseTip: true,
                  tipText: item.ShowName + '最小长度为' + minLength
                }, () => {
                  this.clolseTip();
                })
                isSubmit = false;
                return false;
              }

              let maxLength = item.MaxLength;
              if (value.length > maxLength && maxLength != 0) {
                this.setData({
                  isShowReleaseTip: true,
                  tipText: item.ShowName + '最大长度为' + maxLength
                }, () => {
                  this.clolseTip();
                })
                isSubmit = false;
                return false;
              }
              break;
            case 20:
              value = arrText[item.Name];
              if (!value) {
                this.setData({
                  isShowReleaseTip: true,
                  tipText: item.PlaceHolder
                }, () => {
                  this.clolseTip();
                })
                isSubmit = false;
                return false;
              }
              break;
            case 5:
              value = arrSelector['selectVal'][item.Name];
              if (value === '' || value == undefined) {
                this.setData({
                  isShowReleaseTip: true,
                  tipText: item.PlaceHolder
                }, () => {
                  this.clolseTip();
                })
                isSubmit = false;
                return false;
              }
              break;
            case 10:
              value = arrDate[item.Name];
              if (!value) {
                this.setData({
                  isShowReleaseTip: true,
                  tipText: item.PlaceHolder
                }, () => {
                  this.clolseTip();
                })
                isSubmit = false;
                return false;
              }
              break;
            case 15:
              value = arrPic[item.Name];
              if (!value) {
                this.setData({
                  isShowReleaseTip: true,
                  tipText: item.PlaceHolder
                }, () => {
                  this.clolseTip();
                })
                isSubmit = false;
                return false;
              }
              break;
            case 100:
              value = arrSelector['selectVal'][item.Name];
              if (value === '' || value == undefined) {
                this.setData({
                  isShowReleaseTip: true,
                  tipText: item.PlaceHolder
                }, () => {
                  this.clolseTip();
                })
                isSubmit = false;
                return false;
              }
              break;
          }
        }
      }

      if (!isSubmit) {
        return;
      }

      this.setData({
        isSubmiting: true
      });

      for (let valkey in selectVal) {
        for (let key in range) {
          if (valkey == key) {
            submitSelectVal[valkey] = range[key][selectVal[valkey]].ID
          }
        }
      }

      ID = InfoID == 0 ? ID : InfoID;
      let data = { MallID: getApp().globalData.mallId, SID, ID, ...arrText, ...arrPicSubmit, ...submitSelectVal, ...arrDate };
      common.invokeAPI(domain + "api/custom/xtd/SubmitAncillaryInfo", data, {
        successCallback: (res) => {
          if (res && res.m == 1) {
            let ID = res.d;
            common.setCookie('ID', ID);
            this.setData({
              ID,
              isSubmiting: false,
              isShowSubmitSuccess: true
            })
          }
        },
        errorCallback: function (res) {
          this.setData({
            isSubmiting: false
          })
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg
          });
        }
      });
    },
    //添加图片
    addPetPic(e) {
      let { name } = e.currentTarget.dataset;
      wx.chooseImage({
        count: 1,
        sizeType: ['compressed'],
        sourceType: ['album', 'camera'],
        success: (res) => {
          let url = res.tempFiles[0].path;
          this.setData({
            picName: name,
            cropperImgSrc: url,
            showcropper: true
          }, () => {
            this.cropper = this.selectComponent('#uploadimage-cropper');
            //重置图片角度、缩放、位置
            this.cropper.imgReset();
          });
        }
      })
    },
    cropperload() {

    },
    loadimage(e) {
      this.cropper.imgReset()
    },
    //取消
    cancelCropper() {
      this.setData({
        showcropper: false,
      });
      wx.navigateBack();
    },
    //提交裁剪图片
    submitCropper() {
      this.cropper.getImg(res => {
        let ahaImgSrc = res.url;
        this.setData({
          ahaImgSrc,
          isShowImg: true,
          showcropper: false,
        }, () => {
          this.upLoadImg({ ahaImgSrc });
        });
      })
    },
    //上传图片
    upLoadImg({ ahaImgSrc }) {
      wx.getFileSystemManager().readFile({
        filePath: ahaImgSrc,//选择图片返回的相对路径
        encoding: 'base64', //编码格式
        success: (res) => {
          let base64 = res.data;
          common.uploadBase64(null, 'sp_mall', 'data:image/jpg;base64,' + base64, {
            successCallback: (res) => {
              let ahaImgUrl = 'sp_mall/' + res.filePath,
                { picName, arrPic, arrPicSubmit } = this.data;
              arrPic[picName] = common.formatImgUrl(ahaImgUrl, 690, 460);
              arrPicSubmit[picName] = ahaImgUrl;
              this.setData({
                arrPic,
                arrPicSubmit
              })

            },
            errorCallback: function (res) {
              console.log(res);
            }
          })
        }
      });
    },
    //更换图片
    imgChangeHandle(e) {
      let { name } = e.currentTarget.dataset;
      wx.chooseImage({
        count: 1,
        sizeType: ['compressed'],
        sourceType: ['album', 'camera'],
        success: (res) => {
          let url = res.tempFiles[0].path;
          this.setData({
            picName: name,
            cropperImgSrc: url,
            showcropper: true
          }, () => {
            this.cropper = this.selectComponent('#uploadimage-cropper');
            // //重置图片角度、缩放、位置
            this.cropper.imgReset();

          });
        }
      })
    }
  })
)
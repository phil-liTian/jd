// formePackage/pages/j_scan/index.js
const app = getApp();
let Base64 = require('../../utils/base64');
import {debounce,eventTracking} from '../../utils/utils';
import {
  requestUrl
} from '../../utils/global';
import _interface from '../../utils/interface';
import Ajax from '../../utils/ajax.js';
import * as THREE from '../../utils/three/three.weapp'
import getOBJLoader from '../../utils/loaders/MTLLoader'
import registerOrbit from '../../utils/three/orbit'
import modelInit from '../../utils/loaders/modelInit';
import toImage from './toImage.js';
import {
  screenshot
} from './screenshot.js';
let window = THREE.global
let OBJLoader = getOBJLoader(THREE);
let group = new THREE.Object3D();
let disposing = false
let frameId;
let controls;
let renderer;
let scene;
let camera;
let mixer;
let clock;
Page({
  ...toImage,
  ...modelInit,
  /**
   * 页面的初始数据
   */
  data: {
    isShow:false,
    alertData:{
      cancelText:'取消',
      submitText:'确认',
      title:'',
    },
    //是否实名认证
    isVerified:false,
    initData:null,
    canvasBackground:'',
    imgBgUrl:'',
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad(options) {
    this.getUserVerified();
    group = new THREE.Object3D();
    scene = null;
    eventTracking({
      event_id:'100030',
      event_type:'onShow',
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady() {
    wx.createSelectorQuery()
      .select('#myCanvas')
      .node()
      .exec((res) => {
        this.canvas = new THREE.global.registerCanvas(res[0].node)
        this.renderModel(this.canvas, THREE)
       
      })
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow() {
    disposing = false;
  },
  onUnload() {
    this.disposeAll();
    this.setData({
      imgBgUrl:''
    })
  },
  //获取用户是否实名认证
  async getUserVerified(){
    wx.showLoading();
    try{
      let res = await new Ajax({
        path: _interface.myIsVerified,
        reqtype:"GET",
        data: {}
      })
      this.setData({
        isVerified:res.isVerified || false
      })
    }catch(err){}finally{
      wx.hideLoading();
    }
  },
  getVerified(){
    this.setData({
      isVerified:true,
    })
    setTimeout(() => {
      this.scanCode();
    }, 2000);
  },
  //上屏
  async upScreen(id,coverImgUrl,timestamp,sign,bigBackgroupId,uuid){
    wx.showLoading({
      title: '上屏中...',
      mask:true,
    })
    try{
      let res = await new Ajax({
        path: _interface.scanUpScreen,
        data: {
          bigScreenId: id,
          uuid:uuid,
          coverImgUrl:coverImgUrl,
          modelData:``,
          timestamp:timestamp || '',
          sign:sign || '',
          bigBackgroupId:bigBackgroupId || ''
        }
      })
      wx.hideLoading();
      //上屏 失败
      if(res.code != 0){
        this.setData({
          alertData:{
            cancelText:'稍后重试',
            submitText:'重新扫描',
            title:'当前网络信号较差请稍后重试',
          },
          isShow:true,
          initData:null
        })
        return;
      }
      
      let paramsData = JSON.stringify(res.data);
      eventTracking({
        event_id:'100031',
        event_type:'onShow',
        works_id:res.data.productionId,
        share_id:id || '',
      })
      if(res.data.hash){
        wx.navigateTo({
          url: `/formePackage/pages/j_scan/upsuccess`,
          success: (r)=> {
            r.eventChannel.emit('detail', { data: res.data || {}})
          }
        })
      }else{
        wx.navigateTo({
          url: `/formePackage/pages/j_scan/upfail`,
          success: (r)=> {
            r.eventChannel.emit('detail', { data: res.data || {}})
          }
        })
      }
      // this.setData({
      //   alertData:{
      //     cancelText:'去商店',
      //     submitText:'确认',
      //     title:'确认以您的当前装扮上传至大屏',
      //   },
      //   isShow:true,
      //   initData:res.data || {}
      // })

    }catch(err){
      wx.hideLoading()
      this.setData({
        alertData:{
          cancelText:'稍后重试',
          submitText:'重新扫描',
          title:'当前网络信号较差请稍后重试',
        },
        isShow:true,
        initData:null
      })
    }
  },
  submitHandle(){
    let initData = this.data.initData || null;
    if(initData == null){
      this.setData({
        isShow:false,
      })
      this.scanCode();
    }else if(initData == 'verified'){
      this.selectComponent("#verifiedComponent").showVerified();
      this.setData({
        initData:null,
        isShow:false,
      })
    }else{
      this.getScanBackground(initData._id,initData._timestamp,initData._sign,initData._uuid);
    }
  },
  cancelHandle(){
    if(this.data.initData == null){
      this.setData({
        isShow:false,
        status:null,
      })
    }else if(this.data.initData == 'verified'){
      this.setData({
        isShow:false,
        initData:null,
        status:null,
      })
      wx.reLaunch({
        url: '/formePackage/pages/j_index/index',
      })
    }else{
      wx.navigateTo({
        url: '/formePackage/pages/j_shop/index',
      })
    }
  },
  //AR
  async arScreen(id,timestamp,sign){
    wx.showLoading({
      title: '请求中...',
      mask:true,
    })
    try{
      let res = await new Ajax({
        path: _interface.scanAr,
        data: {
          arUuid: id,
          timestamp:timestamp || '',
          sign:sign || '',
        }
      })
      wx.hideLoading();
      //上屏 失败
      if(res.code != 0){
        this.setData({
          alertData:{
            cancelText:'稍后重试',
            submitText:'重新扫描',
            title:'您已获得过该品牌贴纸奖励',
            subtitle:'请更换品牌贴纸重新扫描！'
          },
          isShow:true,
          initData:null
        })
        return;
      }
      wx.navigateTo({
        url: `/formePackage/pages/j_scan/arsuccess?initData=${JSON.stringify(res.data || {})}`,
      })

    }catch(err){
      this.setData({
        alertData:{
          cancelText:'稍后重试',
          submitText:'重新扫描',
          title:'当前网络信号较差请稍后重试',
        },
        isShow:true,
        initData:null
      })
    }
  },
  scanCode:debounce(function(e){
    let that = this;
    wx.scanCode({
      success (res) {
        console.log(res)
        let arrayBuffer = Base64.decode(res.result)
        
        if(arrayBuffer != ''){
          let _type = that.getQueryString(arrayBuffer,'type');
          let _timestamp = that.getQueryString(arrayBuffer,'timestamp');
          let _sign = that.getQueryString(arrayBuffer,'sign');
          let _id = that.getQueryString(arrayBuffer,'bigScreenId');
          let _uuid = that.getQueryString(arrayBuffer,'uuid');
          if(_type == 'up_screen'){
            if(!that.data.isVerified){
              that.setData({
                alertData:{
                  cancelText:'稍后认证',
                  submitText:'实名认证',
                  title:'您还没有实名认证,是无法生成',
                  subtitle:'数字藏品的哦'
                },
                isShow:true,
                initData:'verified'
              })
              
              return;
            }
            that.setData({
              alertData:{
                cancelText:'去商店',
                submitText:'确认',
                title:'确认以您的当前装扮上传至大屏',
              },
              isShow:true,
              initData:{
                _id,
                _timestamp,
                _sign,
                _uuid,
              }
            })
            return;
          }
          if(_type == 'ar_scan'){
            let _id = that.getQueryString(arrayBuffer,'arUuid');
            that.arScreen(_id,_timestamp,_sign);
            return;
          }
          wx.showToast({
            title: '请扫描正确二维码',
            icon: 'none',
            duration: 3000
          })
        }
      },
      fail(){
        // wx.showToast({
        //   title: '请扫描正确二维码',
        //   icon: 'none',
        //   duration: 3000
        // })
      }
    })
  }),
  getQueryString(str,type){
    let reg = new RegExp("(^|&)"+ type +"=([^&]*)(&|$)");
    let r = str.match(reg)
    if(r != null)return unescape(r[2]);
    return null;
  },
  async getScanBackground(id,timestamp,sign,uuid){
    try{
      let res = await new Ajax({
        path: _interface.scanUpScreenBackground,
        // reqtype:"GET",
        data: {
          bigScreenId: id
        }
      })
      let url = res.data.url;
      if(url){
        this.setData({
          imgBgUrl:url
        },()=>{
          this.pageToPhoto(id,timestamp,sign,res.data.bigBackgroupId || '',uuid);
        })
       
      }else{
        this.setData({
          alertData:{
            cancelText:'稍后重试',
            submitText:'重新扫描',
            title:'当前网络信号较差请稍后重试',
          },
          isShow:true,
          initData:null
        })
      }
    }catch(err){
      this.setData({
        alertData:{
          cancelText:'稍后重试',
          submitText:'重新扫描',
          title:'当前网络信号较差请稍后重试',
        },
        isShow:true,
        initData:null
      })
    }
  },
  onHide() {
    this.setData({
      isShow:false,
      initData:null,
      imgBgUrl:''
    })
  },
  async pageToPhoto(id,timestamp,sign,bigBackgroupId,uuid) {
    wx.showLoading({
      title: '保存中...',
      mask:true,
    })
    this.clipWebgl().then(webglImg => {
      this.stickAndBgToImg(webglImg.path, (res) => {
        this.upLoadImg(res,id,timestamp,sign,bigBackgroupId,uuid);
      })
    });

  },
  async upLoadImg(imgUrl,id,timestamp,sign,bigBackgroupId,uuid) {
    let that = this;
    wx.uploadFile({
      url: `${requestUrl}${_interface.homeUpload}`,
      filePath: imgUrl,
      header: {
        "Authorization": getApp().JGlobalData.token || '',
        "MiniApp": getApp().JGlobalData.miniapp || '',
        "Platform": 'miniapp',
      },
      name: 'file',
      success(res) {
        const data = res.data
        let d = JSON.parse(data || '{}');
        that.upScreen(id,d.filePath,timestamp,sign,bigBackgroupId,uuid);
      },
      fail() {
        wx.hideLoading();
        wx.showToast({
          title: '上传失败,请稍后重试',
          icon: 'none',
          duration: 3000
        })
      }
    })
  },
   //模型转图片
   async clipWebgl() {
    let {
      node: helperCanvas
    } = await this.getCanvas('webgl');
    return new Promise((resolve, reject) => {
      const [data, w, h] = screenshot(renderer, scene, camera, THREE.WebGLRenderTarget);
      const ctx = helperCanvas.getContext('2d');
      const imgData = helperCanvas.createImageData(data, w, h);
      helperCanvas.height = imgData.height;
      helperCanvas.width = imgData.width;
      ctx.putImageData(imgData, 0, 0);
      wx.canvasToTempFilePath({
        canvas: helperCanvas,
        success(res) {
          resolve({
            path: res.tempFilePath,
            width: imgData.width,
            height: imgData.height
          })
        },
        fail(err) {
          reject(err);
        }
      })
    })
  },
  touchStart(e) {
    THREE.global.touchEventHandlerFactory('canvas', 'touchstart')(e)
  },
  touchMove(e) {
    THREE.global.touchEventHandlerFactory('canvas', 'touchmove')(e)
    // this.animate();
  },
  touchEnd(e) {
    THREE.global.touchEventHandlerFactory('canvas', 'touchend')(e)

  },
  renderModel(canvas, THREE) {
    this.init(canvas, THREE);
    this.creatModel({
      url: app.JGlobalData?.modelFileUrl?.fileUrl,
      scale: 1,
      x: 0,
      y: -1,
      z: 0
    });
  },
  init(canvas, THREE) {

    camera = new THREE.PerspectiveCamera(45, canvas.width / canvas.height, 0.25, 100);
    camera.position.set(0, 2, 2);
    camera.lookAt(new THREE.Vector3(0, 0, 0));
    scene = new THREE.Scene();

    clock = new THREE.Clock();
    // lights
    let light = new THREE.HemisphereLight(0xfffaeb, 0x333333, 1);
    light.position.set(0, 10, 0);
    scene.add(light);
    light = new THREE.DirectionalLight(0xff8585,.5);
    light.position.set(5, 10, 7.5);
    scene.add(light);

    scene.environment = null;
    scene.environmentBlendMode = null;



    // 创建渲染器
    renderer = new THREE.WebGLRenderer({
      antialias: true,
      preserveDrawingBuffer: true,
      alpha: true
    });
    renderer.setPixelRatio(window.devicePixelRatio);
    // renderer.setPixelRatio(wx.getSystemInfoSync().pixelRatio);
    // renderer.setSize(canvas.width, canvas.height);
    renderer.gammaOutput = true;
    renderer.gammaFactor = 2.2;
    renderer.shadowMap.enabled = true;



    //绑定鼠标事件
    const {
      OrbitControls
    } = registerOrbit(THREE)
    controls = new OrbitControls(camera, renderer.domElement);
    //锁定x轴旋转
    controls.minPolarAngle = Math.PI / 2;
    controls.maxPolarAngle = Math.PI / 2;
    controls.enableZoom = false;
    controls.enablePan = false;
    this.animate();


  },
  creatModel({
    url,
    scale,
    x,
    y,
    z
  }) {
    wx.showLoading({
      title: '模型加载..',
    })
    let loader = new OBJLoader();
    loader.load(url, (gltf) => {
      let model = gltf;
    
      model.traverse((object) => {
        if (object instanceof THREE.Mesh) {
          this.globalModelInit({
            object,
            THREE
          });

        }
      });
      group.add(model);
      group.scale.set(scale, scale, scale)
      group.position.set(x, y, z)
      scene.add(group);
      this.globalModelClothInit({group,OBJLoader,THREE,fn:()=>{
        wx.hideLoading();
      }});

    }, undefined, function (e) {
      wx.hideLoading();
      console.error(e);
    });
  },
  animate() {
    if (!disposing) frameId = this.canvas.requestAnimationFrame(this.animate);
    let dt = clock.getDelta();
    if (mixer) mixer.update(dt);
    // this.canvas.requestAnimationFrame(this.animate);
    controls.update()

    renderer.render(scene, camera);
  },
  disposeAll() { // 闪退需要及时做内存清理
    disposing = true;
    THREE.global.clearCanvas()
    return;
  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage() {

  }
})
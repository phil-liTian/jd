const app = getApp();
export default {
  //绘制五官
  globalModelInit({
    object,
    THREE,
    memberImage
  }) {
    let modelData = JSON.parse(memberImage ? memberImage : app.JGlobalData.memberImage.modelData);
    if (!modelData) return;
    let modelMathMesh = modelData.find(item => item.mesh == object.name);
    object.visible = false;
    let _l = object.name.split('_');
    if (modelMathMesh) {
      let textureLoader = new THREE.TextureLoader();
      object.visible = true;
      object.material =
        new THREE.MeshStandardMaterial({
          //色彩
          map: textureLoader.load(modelMathMesh.cStickerUrl || ''),
          // 高光
          specularMap: textureLoader.load(modelMathMesh.sStickerUrl || ''),
          // // 法线
          normalMap: textureLoader.load(modelMathMesh.nStickerUrl || ''),
          // normalScale: new THREE.Vector2(3, 3),
          // // 金属度
          metalnessMap: textureLoader.load(modelMathMesh.mStickerUrl || ''),
          
        });
    }
    if (object.name == 'shenti_001') {
      // let dataNameList = modelMathMesh.mesh.split('_');
      let textureLoader = new THREE.TextureLoader();
      object.visible = true;
      let faceModel = modelData.find(item => item.type == 'face');
      object.material =
        new THREE.MeshStandardMaterial({
          //色彩
          map: textureLoader.load(faceModel.faceCStickerUrl || faceModel.cStickerUrl),
          // 高光
          specularMap: textureLoader.load(faceModel.faceSStickerUrl || faceModel.sStickerUrl),
          // // 法线
          normalMap: textureLoader.load(faceModel.faceNStickerUrl || faceModel.nStickerUrl),
          // normalScale: new THREE.Vector2(3, 3),
          // // 金属度
          metalnessMap: textureLoader.load(faceModel.faceMStickerUrl || faceModel.mStickerUrl),
          // metalness:2.0
        });
    }
  },
  //绘制黑色五官
  globalModelInitBlack({
    object,
    THREE,
    memberImage
  }) {
    let modelData = JSON.parse(memberImage ? memberImage : app.JGlobalData.memberImage.modelData);
    if (!modelData) return;
    let modelMathMesh = modelData.find(item => item.mesh == object.name);
    object.visible = false;
    let _l = object.name.split('_');

    if (modelMathMesh) {
      object.visible = true;
      object.material.color = new THREE.Color("rgb(9,9,9)")
    }
    if (object.name == 'shenti_001') {
      object.visible = true;
      object.material.color = new THREE.Color("rgb(9,9,9)")
    }
  },
  //绘制衣服
  globalModelClothInit({
    baseModelId,
    group = {},
    OBJLoader,
    THREE,
    memberImage,
    fn,
    isFriend=false
  }) {
    let _promiseAll = [];
    let modelData = JSON.parse(memberImage ? memberImage : app.JGlobalData.memberImage.modelData);
    let clothTypeList = ["coat", "trousers", "shoes", "suit"];
    if (!modelData) return;
    modelData.forEach(item => {
      if (clothTypeList.indexOf(item.type) != -1) {
        _promiseAll.push(isFriend?this.globalCreateBlackClothModel({
          data: item,
          group,
          OBJLoader,
          THREE,
          baseModelId
        }):this.globalCreateClothModel({
          data: item,
          group,
          OBJLoader,
          THREE,
          baseModelId
        }))
      }
    })
    Promise.all([..._promiseAll]).then(res=>{
      fn && fn();
    })
  },
  
  globalCreateClothModel({
    data = {},
    group = {},
    OBJLoader,
    THREE,
    baseModelId
  }) {
    return new Promise((resolve, reject) => {
      let textureLoader = new THREE.TextureLoader();
      let groupModel = group.children.find(item => item.name == data.type);

      if (!data.modelList || data.modelList.length == 0) {
        resolve();
        return;
      };
      let modelFileUrl = data.modelList.find(item => item.baseModelId == (baseModelId?baseModelId:app.JGlobalData.modelFileUrl.baseModelId));
      
      if (!modelFileUrl) {
        resolve();
        return;
      };
      let loader = new OBJLoader();
      loader.load(modelFileUrl.fileUrl, (gltf) => {
        let model = gltf;
        model.name = data.type;
        model.traverse((object) => {
          if (object instanceof THREE.Mesh) {
            object.material =
              new THREE.MeshStandardMaterial({
                //色彩
                map: textureLoader.load(data.cStickerUrl || ''),
                metalness:0,
                environment:null,
                color:0xffffff,
                // emissive:0xffffff,
                // 高光
                // specularMap: textureLoader.load(data.sStickerUrl || ''),
                // 法线
                // normalMap: textureLoader.load(data.nStickerUrl || ''),
                // 金属度
                // metalnessMap: textureLoader.load(data.mStickerUrl || ''),
              });
          }
        });
        groupModel && group.remove(groupModel);
        if (data.type == 'suit') {
          group.remove(group.children.find(item => item.name == 'coat'))
          group.remove(group.children.find(item => item.name == 'trousers'))
        }
        if (data.type == 'coat' || data.type == 'trousers') {
          group.remove(group.children.find(item => item.name == 'suit'))
        }
        group.add(model);
        resolve();

      }, undefined, function (e) {
        console.error(e);
        resolve();
      });
    });

  },
  globalCreateBlackClothModel({
    data = {},
    group = {},
    OBJLoader,
    THREE,
    baseModelId
  }) {
    return new Promise((resolve, reject) => {
      let groupModel = group.children.find(item => item.name == data.type);

      if (!data.modelList || data.modelList.length == 0) {
        resolve();
        return;
      };
      let modelFileUrl = data.modelList.find(item => item.baseModelId == (baseModelId?baseModelId:app.JGlobalData.modelFileUrl.baseModelId));
      
      if (!modelFileUrl) {
        resolve();
        return;
      };
      let loader = new OBJLoader();
      loader.load(modelFileUrl.fileUrl, (gltf) => {
        let model = gltf;
        model.name = data.type;
        model.traverse((object) => {
          if (object instanceof THREE.Mesh) {
            object.material.color = new THREE.Color("rgb(9,9,9)")
          }
        });
        groupModel && group.remove(groupModel);
        if (data.type == 'suit') {
          group.remove(group.children.find(item => item.name == 'coat'))
          group.remove(group.children.find(item => item.name == 'trousers'))
        }
        if (data.type == 'coat' || data.type == 'trousers') {
          group.remove(group.children.find(item => item.name == 'suit'))
        }
        group.add(model);
        resolve();

      }, undefined, function (e) {
        console.error(e);
        resolve();
      });
    });

  },
}
import config from './config'
const version = wx.getAccountInfoSync();
const env = version.miniProgram.envVersion !== 'release' ? 'test' : '';
const cacheTime = 1000 * 60 * 60 * 24; // 缓存一天
const cacheKey = "JUMP_INFO";

/**
 * 获取缓存使用的key
 * @param {string} project_id 
 * @param {string} env 
 */
function getCacheKey(project_id, env) {
  return `${cacheKey}__${project_id}__${env}`;
}

/**
 * 设置缓存jump数据
 * @param {*} jumpInfo 
 */
function setStorageJump(jumpInfo) {
  if (!jumpInfo) { return }
  const key = getCacheKey(jumpInfo.project_id, jumpInfo.env);
  wx.setStorage({
    key,
    data: { data: jumpInfo, time: Date.now() },
  })
}

/**
 * 从缓存中获取jump数据
 * @param {string} project_id 
 */
function getStorageJump(project_id) {
  const key = getCacheKey(project_id, env);
  const data = wx.getStorageSync(key);
  if (!data || Date.now() - data.time >= cacheTime) {
    return null;
  }
  return data.data
}

/**
 * 获取jump接口数据
 */

export default {
  getJumpInfo({ project_id = config.project_id, qid, source } = {}) {
    console.log('project_id', project_id);
    return new Promise((resolve, reject) => {
      if (!qid) {
        const data = getStorageJump(project_id);
        if (data && !env) {
          config.group = data.group;
          config.project_id = data.project_id;
          config.place_id = data.place_id
          return resolve(data);
        }
      }
      wx.request({
        method: "GET",
        url: `${config.request_domain}/jump?project_id=${project_id}&qid=${qid}&env=${env}&source=${source}`,
        success: (res) => {
          if (res.data.code === 200) {
            setStorageJump(res.data.data[0]);
            if (res.data.data[0]) {
              config.group = res.data.data[0].group;
              config.project_id = res.data.data[0].project_id;
              config.place_id = res.data.data[0].place_id
            }
            resolve(res.data.data[0]);
          }
        },
        fail: reject
      })
    })
  }
} 
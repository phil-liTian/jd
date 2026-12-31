/**
 * POS OAuth 配置
 * 根据 mallId 获取对应的 AppID 和 PublicKey
 */

export const oAuthConfig = {
  // 商场ID: { AppID, PublicKey }
  11113: {
    AppID: '64c8c63e1c415a4b4411aa1b',
    PublicKey: 'tLc6Kr',
  },
  11033: {
    AppID: '61760909c3b5f547f4e5209d',
    PublicKey: 'JgDlCz',
  },
  11240: {
    AppID: '5ebba12b4ba1f259b0454018',
    PublicKey: 'hyYDCG',
  },
  12065: {
    AppID: '626225f61c415a824cc32d8d',
    PublicKey: 'HqacJr',
  },
  12072: {
    AppID: '613efe911c415a241c35f256',
    PublicKey: '6pCMh2',
  },
  12073: {
    AppID: '613efe73c3b5f52610ad1a1e',
    PublicKey: 'Nch8fg',
  },
  12994: {
    AppID: '68916d2bc624d64324e43af5',
    PublicKey: 'LkMrDc',
  },
  11701: {
    AppID: '613efd6a1c415a241c35f252',
    PublicKey: 'h-kjaY',
  },
  12074: {
    AppID: '613efe311c415a241c35f254',
    PublicKey: 'kdc7JN',
  },
  12075: {
    AppID: '613efeb2c3b5f52610ad1a20',
    PublicKey: 'E3kL3d',
  },
  12797: {
    AppID: '6801cb97e6239a32a81b98ce',
    PublicKey: '9b1mqg',
  },
  10431: {
    AppID: '61357304c3b5f513f8a2c114',
    PublicKey: 'UXC_KE',
  },
  11405: {
    AppID: '5ea54bd34ba1f24eac1a3fc2',
    PublicKey: 'zsNLnl',
  },
  11996: {
    AppID: '626225d7c3b5f5b940adeb90',
    PublicKey: '6dcXlN',
  },
  11187: {
    AppID: '64ad2c201c415a43a444e782',
    PublicKey: 'iC5lLI',
  },
  12447: {
    AppID: '64cb85a2c3b5f5f1e86d51a9',
    PublicKey: 'NXkDRp',
  },
  12226: {
    AppID: '63241f9c1c415a04304001a3',
    PublicKey: 'onbxXq',
  },
  12141: {
    AppID: '64cb86271c415a18cc762e25',
    PublicKey: 'Cq5awI',
  },
  12792: {
    AppID: '668f42983e216448c44e54f0',
    PublicKey: '5kSOCN',
  },
  11027: {
    AppID: '5f2d072a4ba1f25550da21ac',
    PublicKey: 'AR7m8i',
  },
  11994: {
    AppID: '6423a00dc3b5f51dc87405bc',
    PublicKey: 'yxvhkG',
  },
  11026: {
    AppID: '6017ef314bae7056f873a3de',
    PublicKey: 'ZTM9xF',
  },
  11031: {
    AppID: '5e942fe44ba1f21924fdc42b',
    PublicKey: 'NnbLJ0',
  },
  12225: {
    AppID: '631ae96f1c415acb00dfe3f9',
    PublicKey: 'qMq9Dl',
  },
  12140: {
    AppID: '67d3f1fd98238e46be9c8e7c',
    PublicKey: 'jL7HaG',
  },
  11992: {
    AppID: '61b1604f1c415adab443005a',
    PublicKey: 'LVjWxT',
  },
  12653: {
    AppID: '6670f6485e621a2583a8c4b3',
    PublicKey: '64JsiC',
  },
  10724: {
    AppID: '613572c3c3b5f513f8a2c112',
    PublicKey: 'h6635P',
  },
  12616: {
    AppID: '66594195b70548d6477cbd9a',
    PublicKey: 'ZRpYBC',
  },
  12373: {
    AppID: '6a16536fbd70f054c18998d0',
    PublicKey: 'vmfxk4',
  },
  // 上海泗泾招商花园城
  50004: {
    AppID: '6a44f2cd543c490a86b835fe',
    PublicKey: 'M9K8Ng',
  },
  // 三亚崖州招商花园里
  12649: {
    AppID: '6a44f2c1543c490a86b835fc',
    PublicKey: 'jTk2xM',
  },
  // 湛江招商花园城
  12350: {
    AppID: '6a44f2b5bd70f054c189994a',
    PublicKey: 'mBErlo',
  },
  // 宁波秀水街
  13150: {
    AppID: '6a44f2a9bd70f054c1899948',
    PublicKey: 'JGxJmL',
  },
  // 成都天府招商花园城
  12414: {
    AppID: '6a44f29cbd70f054c1899946',
    PublicKey: 'Gv3eTU',
  },
  // 少荃体育中心花园里
  12655: {
    AppID: '6a44f28ebd70f054c1899944',
    PublicKey: '_Bhyw5',
  },
  // 苏州金融小镇
  12147: {
    AppID: '6a44f279bd70f054c1899942',
    PublicKey: 'Y77onz',
  },
  // 宁波鄞州花园里
  12515: {
    AppID: '6a44f264543c490a86b835fa',
    PublicKey: '89twg4',
  },
  // 成都金牛招商花园城
  12795: {
    AppID: '6a44e9a6543c490a86b835f8',
    PublicKey: 'pDS-uj',
  },
}

/**
 * 根据 mallId 获取 OAuth 配置
 * @param {number} mallId - 商场ID
 * @returns {Object} { AppID, PublicKey }
 */
export function getOAuthConfig (mallId) {
  const config = oAuthConfig[mallId]
  if (!config) {
    console.warn(`未找到 mallId ${mallId} 的 OAuth 配置，使用默认配置`)
    // 返回默认配置或抛出错误
    return {
      // AppID: '699ffe48bd70f054c1899383',
      // PublicKey: 'SJ4Rku',
    }
  }
  return config
}
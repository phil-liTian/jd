const abieeRoute = [
    {
        // 天环地图
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/THGC\\/Map',
        path: '/abieeMap/index',
        isNew: true,
        subpackage: 'custom',
      },
      {
        // 天环地图
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/THGC\\/shopMap',
        path: '/map/index',
        isNew: true,
        subpackage: 'pages',
      },
      {
        // 天环地图
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/THGC\\/Guide',
        path: '/guide/subview',
        isNew: true,
        subpackage: 'pages',
      },
      {
        // 天环地图
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/THGC\\/LocationSharing',
        path: '/location-sharing/index',
        isNew: true,
        subpackage: 'pages',
      },
      {
        // 天环地图
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/THGC\\/FindCar',
        path: '/find-car/subview',
        isNew: true,
        subpackage: 'pages',
      }
    ]

module.exports = abieeRoute
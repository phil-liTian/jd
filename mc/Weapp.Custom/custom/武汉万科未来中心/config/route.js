const customRoute = [
  {
    "rule": "mallcoo.cn\\/a\\/custom\\/\\d*\\/invite\\/index",
    "path": "/invitereward/index_c/index",
    "auth": true,
    "subpackage": 'views/content',
  },
  {
    "rule": "mallcoo.cn\\/a\\/custom\\/\\d*\\/invite\\/poster",
    "shortRule": "\\d*\\/ivt\\/pst",
    "path": "/invitereward/poster_c/index",
    "subpackage": 'views/content',
  }
]
module.exports = customRoute
